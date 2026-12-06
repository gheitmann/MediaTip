using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using TagLib;

namespace MediaTip
{
    internal sealed class RootStat
    {
        internal string Path;
        internal string Type;
        internal int Count;
        internal long Bytes;
        internal int MusicCount;
        internal int VideoCount;
        internal int PictureCount;
    }

    internal sealed class DuplicateGroup
    {
        internal string Name;
        internal long Size;
        internal List<string> Paths = new List<string>();
    }

    internal sealed class FileStat
    {
        internal string Path;
        internal long Size;
    }

    internal sealed class ScanResult
    {
        internal int Videos;
        internal int Music;
        internal int Pictures;
        internal int Other;
        internal long TotalBytes;
        internal int ZeroByteFiles;
        internal int MusicChecked;
        internal int MissingMusicTags;
        internal List<RootStat> Roots = new List<RootStat>();
        internal List<RootStat> MusicRoots = new List<RootStat>();
        internal List<RootStat> VideoRoots = new List<RootStat>();
        internal List<RootStat> PictureRoots = new List<RootStat>();
        internal List<DuplicateGroup> Duplicates = new List<DuplicateGroup>();
        internal List<FileStat> Largest = new List<FileStat>();
        internal List<string> Errors = new List<string>();
        internal Dictionary<string, int> MusicGenres = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
        internal Dictionary<string, int> MusicArtists = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
        internal Dictionary<string, int> MusicAlbumArtists = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
        internal Dictionary<string, int> VideoGenres = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
    }

    internal static class MediaScanner
    {
        private static readonly HashSet<string> VideoExtensions = new HashSet<string>(
            new[] { ".mkv", ".avi", ".mp4", ".ts", ".wmv", ".mov", ".m4v", ".mpg", ".mpeg", ".iso", ".m2ts", ".vob", ".flv" },
            StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> MusicExtensions = new HashSet<string>(
            new[] { ".mp3", ".flac", ".wav", ".m4a", ".ogg", ".wma", ".aac", ".ape", ".opus" },
            StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> PictureExtensions = new HashSet<string>(
            new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tif", ".tiff", ".webp" },
            StringComparer.OrdinalIgnoreCase);

        internal static ScanResult Scan(List<string> roots, bool readTags)
        {
            ScanResult result = new ScanResult();
            Dictionary<long, List<string>> bySize = new Dictionary<long, List<string>>();

            foreach (string root in roots)
            {
                if (!Directory.Exists(root))
                {
                    continue;
                }

                RootStat stat = new RootStat();
                stat.Path = root;
                stat.Type = "Other";
                try
                {
                    foreach (string path in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
                    {
                        FileInfo file;
                        try
                        {
                            file = new FileInfo(path);
                            if (!file.Exists)
                            {
                                continue;
                            }
                        }
                        catch
                        {
                            continue;
                        }

                        stat.Count++;
                        stat.Bytes += file.Length;
                        result.TotalBytes += file.Length;
                        if (file.Length == 0)
                        {
                            result.ZeroByteFiles++;
                        }

                        string extension = file.Extension;
                        if (VideoExtensions.Contains(extension))
                        {
                            result.Videos++;
                            stat.VideoCount++;
                            if (stat.Type == "Other")
                            {
                                stat.Type = "Video";
                            }
                            string genre = VideoGenre(root, file.FullName);
                            Increment(result.VideoGenres, genre);
                        }
                        else if (MusicExtensions.Contains(extension))
                        {
                            result.Music++;
                            stat.MusicCount++;
                            if (stat.Type == "Other")
                            {
                                stat.Type = "Music";
                            }
                            if (readTags)
                            {
                                ReadMusicTags(result, file.FullName);
                            }
                        }
                        else if (PictureExtensions.Contains(extension))
                        {
                            result.Pictures++;
                            stat.PictureCount++;
                            if (stat.Type == "Other")
                            {
                                stat.Type = "Picture";
                            }
                        }
                        else
                        {
                            result.Other++;
                        }

                        if (file.Length > 0)
                        {
                            List<string> paths;
                            if (!bySize.TryGetValue(file.Length, out paths))
                            {
                                paths = new List<string>();
                                bySize[file.Length] = paths;
                            }
                            paths.Add(file.FullName);
                        }

                        result.Largest.Add(new FileStat { Path = file.FullName, Size = file.Length });
                    }
                }
                catch (Exception error)
                {
                    result.Errors.Add(root + ": " + error.Message);
                }
                result.Roots.Add(stat);
                if (stat.MusicCount > 0)
                {
                    result.MusicRoots.Add(stat);
                }
                if (stat.VideoCount > 0)
                {
                    result.VideoRoots.Add(stat);
                }
                if (stat.PictureCount > 0)
                {
                    result.PictureRoots.Add(stat);
                }
            }

            foreach (KeyValuePair<long, List<string>> entry in bySize)
            {
                if (entry.Value.Count < 2)
                {
                    continue;
                }
                Dictionary<string, List<string>> byHash = new Dictionary<string, List<string>>();
                foreach (string path in entry.Value)
                {
                    string hash = HashFile(path);
                    if (hash == null)
                    {
                        continue;
                    }
                    List<string> paths;
                    if (!byHash.TryGetValue(hash, out paths))
                    {
                        paths = new List<string>();
                        byHash[hash] = paths;
                    }
                    paths.Add(path);
                }
                foreach (KeyValuePair<string, List<string>> hashGroup in byHash)
                {
                    if (hashGroup.Value.Count < 2)
                    {
                        continue;
                    }
                    DuplicateGroup group = new DuplicateGroup();
                    group.Name = Path.GetFileName(hashGroup.Value[0]);
                    group.Size = entry.Key;
                    group.Paths.AddRange(hashGroup.Value);
                    result.Duplicates.Add(group);
                }
            }
            result.Duplicates.Sort(delegate(DuplicateGroup left, DuplicateGroup right)
            {
                return right.Size.CompareTo(left.Size);
            });

            result.Largest.Sort(delegate(FileStat left, FileStat right)
            {
                return right.Size.CompareTo(left.Size);
            });
            if (result.Largest.Count > 20)
            {
                result.Largest.RemoveRange(20, result.Largest.Count - 20);
            }
            return result;
        }

        private static void ReadMusicTags(ScanResult result, string path)
        {
            result.MusicChecked++;
            try
            {
                using (TagLib.File file = TagLib.File.Create(path, TagLib.ReadStyle.Average))
                {
                    string artist = file.Tag.FirstPerformer;
                    string albumArtist = file.Tag.FirstAlbumArtist;
                    string album = file.Tag.Album;
                    string genre = file.Tag.FirstGenre;
                    string title = file.Tag.Title;
                    if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(artist) ||
                        string.IsNullOrEmpty(album) || string.IsNullOrEmpty(genre))
                    {
                        result.MissingMusicTags++;
                    }
                    if (!string.IsNullOrEmpty(genre))
                    {
                        Increment(result.MusicGenres, genre);
                    }
                    if (!string.IsNullOrEmpty(artist))
                    {
                        Increment(result.MusicArtists, artist);
                    }
                    if (!string.IsNullOrEmpty(albumArtist))
                    {
                        Increment(result.MusicAlbumArtists, albumArtist);
                    }
                    else if (!string.IsNullOrEmpty(artist))
                    {
                        Increment(result.MusicAlbumArtists, artist);
                    }
                }
            }
            catch
            {
                result.MissingMusicTags++;
            }
        }

        private static string VideoGenre(string root, string path)
        {
            try
            {
                string relative = path.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                int index = relative.IndexOf(Path.DirectorySeparatorChar);
                if (index > 0)
                {
                    return relative.Substring(0, index);
                }
            }
            catch
            {
            }
            return "Videos";
        }

        private static void Increment(Dictionary<string, int> values, string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }
            int count;
            values.TryGetValue(key, out count);
            values[key] = count + 1;
        }

        private static string HashFile(string path)
        {
            try
            {
                using (MD5 md5 = MD5.Create())
                using (FileStream stream = System.IO.File.OpenRead(path))
                {
                    byte[] hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash);
                }
            }
            catch
            {
                return null;
            }
        }

        internal static List<KeyValuePair<string, int>> Top(Dictionary<string, int> values, int max)
        {
            List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(values);
            list.Sort(delegate(KeyValuePair<string, int> left, KeyValuePair<string, int> right)
            {
                return right.Value.CompareTo(left.Value);
            });
            if (list.Count > max)
            {
                list.RemoveRange(max, list.Count - max);
            }
            return list;
        }

        internal static string FormatSize(long bytes)
        {
            double size = bytes;
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            int unit = 0;
            while (size >= 1024 && unit < units.Length - 1)
            {
                size /= 1024;
                unit++;
            }
            return string.Format("{0:0.0} {1}", size, units[unit]);
        }
    }
}
