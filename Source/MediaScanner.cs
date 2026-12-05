using System;
using System.Collections.Generic;
using System.IO;

namespace MediaTip
{
    internal sealed class RootStat
    {
        internal string Path;
        internal int Count;
        internal long Bytes;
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
        internal List<RootStat> Roots = new List<RootStat>();
        internal List<DuplicateGroup> Duplicates = new List<DuplicateGroup>();
        internal List<FileStat> Largest = new List<FileStat>();
        internal List<string> Errors = new List<string>();
    }

    internal static class MediaScanner
    {
        private static readonly HashSet<string> VideoExtensions = new HashSet<string>(
            new[] { ".mkv", ".avi", ".mp4", ".ts", ".wmv", ".mov", ".m4v", ".mpg", ".mpeg", ".iso" },
            StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> MusicExtensions = new HashSet<string>(
            new[] { ".mp3", ".flac", ".wav", ".m4a", ".ogg", ".wma", ".aac", ".ape" },
            StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> PictureExtensions = new HashSet<string>(
            new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tif", ".tiff", ".webp" },
            StringComparer.OrdinalIgnoreCase);

        internal static ScanResult Scan(List<string> roots)
        {
            ScanResult result = new ScanResult();
            Dictionary<string, List<string>> byNameAndSize = new Dictionary<string, List<string>>();

            foreach (string root in roots)
            {
                if (!Directory.Exists(root))
                {
                    continue;
                }

                RootStat stat = new RootStat();
                stat.Path = root;
                try
                {
                    foreach (string path in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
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

                        string extension = file.Extension;
                        if (VideoExtensions.Contains(extension))
                        {
                            result.Videos++;
                        }
                        else if (MusicExtensions.Contains(extension))
                        {
                            result.Music++;
                        }
                        else if (PictureExtensions.Contains(extension))
                        {
                            result.Pictures++;
                        }
                        else
                        {
                            result.Other++;
                        }

                        if (file.Length > 0)
                        {
                            string key = file.Name.ToLowerInvariant() + "|" + file.Length;
                            List<string> paths;
                            if (!byNameAndSize.TryGetValue(key, out paths))
                            {
                                paths = new List<string>();
                                byNameAndSize[key] = paths;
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
            }

            foreach (KeyValuePair<string, List<string>> entry in byNameAndSize)
            {
                if (entry.Value.Count < 2)
                {
                    continue;
                }
                string[] parts = entry.Key.Split('|');
                DuplicateGroup group = new DuplicateGroup();
                group.Name = parts[0];
                long size;
                long.TryParse(parts[1], out size);
                group.Size = size;
                group.Paths.AddRange(entry.Value);
                result.Duplicates.Add(group);
            }
            result.Duplicates.Sort(delegate(DuplicateGroup left, DuplicateGroup right)
            {
                return right.Size.CompareTo(left.Size);
            });

            result.Largest.Sort(delegate(FileStat left, FileStat right)
            {
                return right.Size.CompareTo(left.Size);
            });
            if (result.Largest.Count > 10)
            {
                result.Largest.RemoveRange(10, result.Largest.Count - 10);
            }
            return result;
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
