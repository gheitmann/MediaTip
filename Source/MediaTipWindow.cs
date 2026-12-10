using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using MediaPortal.GUI.Library;

namespace MediaTip
{
    public class MediaTipWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 7980;

        private MediaTipSettings settings;
        private ScanResult scan;
        private bool german;
        private System.Windows.Forms.Timer refreshTimer;
        private volatile bool scanning;
        private bool destroyed;
        private string cachedDirectoryPath;
        private string cachedDirectoryName;
        private string cachedDirectorySize;
        private string cachedDirectoryFileCount;

        public MediaTipWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\MediaTip.xml");
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            destroyed = false;
            scanning = false;
            settings = MediaTipSettings.Load();
            german = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("de", StringComparison.OrdinalIgnoreCase);
            SetTranslations();
            RunScan(false);

            if (settings.RefreshSeconds > 0)
            {
                refreshTimer = new System.Windows.Forms.Timer();
                refreshTimer.Interval = Math.Max(5000, settings.RefreshSeconds * 1000);
                refreshTimer.Tick += delegate { RunScan(false); };
                refreshTimer.Start();
            }
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            destroyed = true;
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
                refreshTimer = null;
            }
            base.OnPageDestroy(newWindowId);
        }

        private void RunScan(bool reorganize)
        {
            if (scanning)
            {
                return;
            }
            scanning = true;

            Set("Action", reorganize ? T("Reorganisiere...", "Reorganizing...") : T("Aktualisiere...", "Refreshing..."));
            Set("RefreshAction", T("Prüfe Dateiintegrität...", "Checking file integrity..."));
            Set("ReorganizeAction", string.Empty);

            MediaTipSettings activeSettings = settings;

            // Enumerating every media folder and reading tags is far too slow for
            // the render thread on a real library, so it runs on a worker thread.
            System.Threading.ThreadPool.QueueUserWorkItem(delegate
            {
                ScanResult result = null;
                Exception failure = null;
                try
                {
                    result = MediaScanner.Scan(activeSettings.Roots, activeSettings.ReadTags);
                }
                catch (Exception error)
                {
                    failure = error;
                }

                ScanRequest request = new ScanRequest();
                request.Result = result;
                request.Error = failure;
                request.Reorganize = reorganize;
                try
                {
                    GUIWindowManager.SendThreadCallback(OnScanCompleted, 0, 0, request);
                }
                catch
                {
                    scanning = false;
                }
            });
        }

        private sealed class ScanRequest
        {
            internal ScanResult Result;
            internal Exception Error;
            internal bool Reorganize;
        }

        private int OnScanCompleted(int param1, int param2, object data)
        {
            ScanRequest request = data as ScanRequest;
            scanning = false;
            if (destroyed || request == null)
            {
                return 0;
            }
            if (request.Error != null)
            {
                Set("Action", "Idle");
                Set("RefreshAction", T("Fehler: ", "Error: ") + request.Error.Message);
                Log.Error("MediaTip: " + request.Error);
                return 0;
            }

            scan = request.Result;
            Log.Info("MediaTip: scan finished, " + scan.Music + " song(s), " + scan.Videos +
                " video(s), " + scan.Pictures + " picture(s), " + scan.TotalBytes + " bytes");
            ApplyLibraryProperties(scan);
            ApplyCurrentMediaProperties();
            Set("Action", "Idle");
            Set("RefreshAction", T("Letzte Aktualisierung: ", "Last refresh: ") +
                DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
            if (request.Reorganize)
            {
                Set("ReorganizeAction", T("Musikinformationen neu aufgebaut: ", "Music information rebuilt: ") +
                    scan.Music + T(" Titel", " songs"));
            }
            return 0;
        }

        private void ApplyLibraryProperties(ScanResult result)
        {
            Set("MusicHeadline", T("Musik", "Music"));
            Set("MusicSongCount", result.Music.ToString(CultureInfo.InvariantCulture));
            Set("MusicArtistCount", result.MusicArtists.Count.ToString(CultureInfo.InvariantCulture));
            Set("MusicAlbumArtistCount", result.MusicAlbumArtists.Count.ToString(CultureInfo.InvariantCulture));
            Set("MusicGenreCount", result.MusicGenres.Count.ToString(CultureInfo.InvariantCulture));
            SetDirectory("MusicDirectory", result.MusicRoots.Count > 0 ? result.MusicRoots[0] : null);

            List<KeyValuePair<string, int>> musicGenres = MediaScanner.Top(result.MusicGenres, 20);
            for (int i = 0; i < 20; i++)
            {
                string prefix = "MusicGenre" + i.ToString(CultureInfo.InvariantCulture);
                if (i < musicGenres.Count)
                {
                    Set(prefix + "Name", musicGenres[i].Key);
                    Set(prefix + "Count", musicGenres[i].Value.ToString(CultureInfo.InvariantCulture));
                    Set(prefix + "Name.png", "mediatip_genre.png");
                }
                else
                {
                    Set(prefix + "Name", string.Empty);
                    Set(prefix + "Count", "0");
                    Set(prefix + "Name.png", "black.png");
                }
            }

            Set("VideoHeadline", T("Videos", "Videos"));
            Set("VideoCount", result.Videos.ToString(CultureInfo.InvariantCulture));
            Set("VideoGenreCount", result.VideoGenres.Count.ToString(CultureInfo.InvariantCulture));
            SetDirectory("VideoDirectory", result.VideoRoots.Count > 0 ? result.VideoRoots[0] : null);

            List<KeyValuePair<string, int>> videoGenres = MediaScanner.Top(result.VideoGenres, 10);
            for (int i = 0; i < 10; i++)
            {
                string prefix = "VideoGenre" + i.ToString(CultureInfo.InvariantCulture);
                if (i < videoGenres.Count)
                {
                    Set(prefix + "Name", videoGenres[i].Key);
                    Set(prefix + "Count", videoGenres[i].Value.ToString(CultureInfo.InvariantCulture));
                    Set(prefix + "Name.png", "mediatip_genre.png");
                }
                else
                {
                    Set(prefix + "Name", string.Empty);
                    Set(prefix + "Count", "0");
                    Set(prefix + "Name.png", "black.png");
                }
            }

            Set("PictureHeadline", T("Bilder", "Pictures"));
            SetDirectory("PictureDirectory", result.PictureRoots.Count > 0 ? result.PictureRoots[0] : null);

            for (int i = 0; i < 10; i++)
            {
                string prefix = "AdditionalDirectory" + i.ToString(CultureInfo.InvariantCulture);
                if (i < result.Roots.Count)
                {
                    RootStat root = result.Roots[i];
                    Set(prefix + "Name", root.Path);
                    Set(prefix + "Headline", root.Type);
                    Set(prefix + "FileCount", root.Count.ToString(CultureInfo.InvariantCulture));
                    Set(prefix + "Size", MediaScanner.FormatSize(root.Bytes));
                }
                else
                {
                    Set(prefix + "Name", string.Empty);
                    Set(prefix + "Headline", string.Empty);
                    Set(prefix + "FileCount", "0");
                    Set(prefix + "Size", "0 B");
                }
            }

            Set("TotalFiles", (result.Music + result.Videos + result.Pictures + result.Other).ToString(CultureInfo.InvariantCulture));
            Set("TotalSize", MediaScanner.FormatSize(result.TotalBytes));
            Set("Duplicates", result.Duplicates.Count.ToString(CultureInfo.InvariantCulture));
            Set("ZeroByteFiles", result.ZeroByteFiles.ToString(CultureInfo.InvariantCulture));
            Set("MissingTags", result.MissingMusicTags.ToString(CultureInfo.InvariantCulture));
            Set("IntegrityStatus", T("Dateien: ", "Files: ") + result.Music + " / " + result.Videos + " / " +
                result.Pictures + "   " + T("Doppelt: ", "Duplicates: ") + result.Duplicates.Count +
                "   " + T("Nullbyte: ", "Zero-byte: ") + result.ZeroByteFiles +
                "   " + T("fehlende Tags: ", "Missing tags: ") + result.MissingMusicTags);
            Set("ReportText", BuildReport(result));
        }

        private void SetDirectory(string prefix, RootStat root)
        {
            if (root == null)
            {
                Set(prefix + "0Name", string.Empty);
                Set(prefix + "FileCount", "0");
                Set(prefix + "Size", "0 B");
                return;
            }
            Set(prefix + "0Name", root.Path);
            Set(prefix + "FileCount", root.Count.ToString(CultureInfo.InvariantCulture));
            Set(prefix + "Size", MediaScanner.FormatSize(root.Bytes));
        }

        private void ApplyCurrentMediaProperties()
        {
            string title = GetProperty("#Play.Current.Title");
            string artist = GetProperty("#Play.Current.Artist");
            string album = GetProperty("#Play.Current.Album");
            string track = GetProperty("#Play.Current.Track");
            string year = GetProperty("#Play.Current.Year");
            string genre = GetProperty("#Play.Current.Genre");
            string file = GetProperty("#Play.Current.File");
            string cover = GetProperty("#Play.Current.Thumb");
            if (string.IsNullOrEmpty(cover))
            {
                cover = GetProperty("#Play.Current.Cover");
            }
            string audioCodec = GetProperty("#Play.Current.AudioCodec");
            string videoCodec = GetProperty("#Play.Current.VideoCodec");
            string audioBitrate = GetProperty("#Play.Current.AudioBitrate");
            string videoBitrate = GetProperty("#Play.Current.VideoBitrate");
            string aspect = GetProperty("#Play.Current.AspectRatio");
            string frameRate = GetProperty("#Play.Current.FrameRate");
            string resolution = GetProperty("#Play.Current.Resolution");
            string channels = GetProperty("#Play.Current.AudioChannels");
            string width = GetProperty("#Play.Current.Width");
            string height = GetProperty("#Play.Current.Height");

            Set("Title", title);
            Set("Artist", artist);
            Set("Album", album);
            Set("Track", track);
            Set("Year", year);
            Set("Genre", genre);
            Set("Cover", cover);
            Set("FileName", file);
            Set("AudioCodec", audioCodec);
            Set("VideoCodec", videoCodec);
            Set("AudioBitRate", audioBitrate);
            Set("VideoBitRate", videoBitrate);
            Set("AspectRatio", aspect);
            Set("FrameRate", frameRate);
            Set("Resolution", resolution);
            Set("Dimension", string.IsNullOrEmpty(resolution)
                ? (string.IsNullOrEmpty(width) ? string.Empty : width + " x " + height)
                : resolution);
            Set("AudioType", AudioType(channels));
            Set("AudioSamplingRate", GetProperty("#Play.Current.AudioSampleRate"));
            Set("Geometry", GetProperty("#Play.Current.Geometry"));
            Set("CameraModel", GetProperty("#Play.Current.CameraModel"));
            Set("CameraEquipment", GetProperty("#Play.Current.CameraEquipment"));
            Set("ExposureTime", GetProperty("#Play.Current.ExposureTime"));
            Set("ExposureCompensation", GetProperty("#Play.Current.ExposureCompensation"));
            Set("FStop", GetProperty("#Play.Current.FStop"));
            Set("FlashMode", GetProperty("#Play.Current.FlashMode"));
            Set("MeteringMode", GetProperty("#Play.Current.MeteringMode"));
            Set("Orientation", GetProperty("#Play.Current.Orientation"));
            Set("ShutterSpeed", GetProperty("#Play.Current.ShutterSpeed"));
            Set("Date", GetProperty("#Play.Current.Date"));

            long size = 0;
            if (!string.IsNullOrEmpty(file))
            {
                try
                {
                    FileInfo info = new FileInfo(file);
                    if (info.Exists)
                    {
                        size = info.Length;
                        if (string.IsNullOrEmpty(GetProperty("#Play.Current.Date")))
                        {
                            Set("Date", info.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                        }
                    }
                }
                catch
                {
                }
            }
            Set("FileSize", size > 0 ? MediaScanner.FormatSize(size) : string.Empty);

            Set("Station", ResolveStation());
            ApplyDirectoryProperties(file);

            string headline = title;
            string image = "mediatip_music.png";
            if (string.IsNullOrEmpty(headline))
            {
                headline = T("Medieninformationen", "Media information");
            }
            if (!string.IsNullOrEmpty(videoCodec) || !string.IsNullOrEmpty(resolution))
            {
                image = "mediatip_video.png";
            }
            else if (!string.IsNullOrEmpty(GetProperty("#Play.Current.CameraModel")))
            {
                image = "mediatip_picture.png";
            }
            Set("Headline", headline);
            Set("HeadlineImage", image);
        }

        /// <summary>
        /// Name of the TV channel or radio station for the current playback.
        /// MediaPortal exposes these under different property names depending on
        /// the playing module, so the first populated one wins.
        /// </summary>
        private string ResolveStation()
        {
            string[] candidates =
            {
                "#TV.Channel.Name",
                "#TV.Channel",
                "#Radio.Channel",
                "#Play.Current.Station"
            };
            foreach (string candidate in candidates)
            {
                string value = GetProperty(candidate);
                if (!string.IsNullOrEmpty(value))
                {
                    return value;
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// Folder of the currently playing file, with its file count and size.
        /// The values are cached per folder so the periodic refresh does not
        /// enumerate the directory on every tick.
        /// </summary>
        private void ApplyDirectoryProperties(string file)
        {
            string path = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(file))
                {
                    FileInfo info = new FileInfo(file);
                    if (info.Directory != null)
                    {
                        path = info.Directory.FullName;
                    }
                }
            }
            catch
            {
                path = string.Empty;
            }

            if (string.IsNullOrEmpty(path))
            {
                cachedDirectoryPath = null;
                Set("DirectoryName", string.Empty);
                Set("DirectorySize", string.Empty);
                Set("DirectoryFileCount", "0");
                return;
            }

            if (path != cachedDirectoryPath)
            {
                cachedDirectoryPath = path;
                cachedDirectoryName = Path.GetFileName(path);
                long bytes = 0;
                int count = 0;
                try
                {
                    foreach (string entry in Directory.EnumerateFiles(path))
                    {
                        try
                        {
                            bytes += new FileInfo(entry).Length;
                            count++;
                        }
                        catch
                        {
                        }
                    }
                }
                catch
                {
                }
                cachedDirectorySize = MediaScanner.FormatSize(bytes);
                cachedDirectoryFileCount = count.ToString(CultureInfo.InvariantCulture);
            }

            Set("DirectoryName", cachedDirectoryName);
            Set("DirectorySize", cachedDirectorySize);
            Set("DirectoryFileCount", cachedDirectoryFileCount);
        }

        private static string AudioType(string channels)
        {
            int value;
            if (int.TryParse(channels, out value))
            {
                switch (value)
                {
                    case 1: return "Mono";
                    case 2: return "Stereo";
                    case 6: return "5.1";
                    case 8: return "7.1";
                }
            }
            return string.Empty;
        }

        private static string GetProperty(string name)
        {
            string value = GUIPropertyManager.GetProperty(name);
            return value ?? string.Empty;
        }

        private string BuildReport(ScanResult result)
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine(T("MediaTip Übersicht", "MediaTip summary"));
            text.AppendLine();
            text.AppendLine(T("Musik: ", "Music: ") + result.Music + T(" Dateien, ", " files, ") +
                            MediaScanner.FormatSize(SumBytes(result.MusicRoots)) + ", " +
                            result.MusicArtists.Count + T(" Interpreten, ", " artists, ") +
                            result.MusicAlbumArtists.Count + T(" Album-Interpreten, ", " album artists, ") +
                            result.MusicGenres.Count + T(" Genres", " genres"));
            text.AppendLine(T("Video: ", "Video: ") + result.Videos + T(" Dateien, ", " files, ") +
                            MediaScanner.FormatSize(SumBytes(result.VideoRoots)) + ", " +
                            result.VideoGenres.Count + T(" Genres", " genres"));
            text.AppendLine(T("Bilder: ", "Pictures: ") + result.Pictures + T(" Dateien, ", " files, ") +
                            MediaScanner.FormatSize(SumBytes(result.PictureRoots)));
            text.AppendLine(T("Sonstiges: ", "Other: ") + result.Other + T(" Dateien", " files"));
            text.AppendLine();
            text.AppendLine(T("Integrität: ", "Integrity: ") + result.Duplicates.Count +
                            T(" Duplikatgruppen, ", " duplicate groups, ") + result.ZeroByteFiles +
                            T(" Nullbyte-Dateien, ", " zero-byte files, ") + result.MissingMusicTags +
                            T(" Musikdateien mit fehlenden Tags", " music files with missing tags"));
            text.AppendLine();
            text.AppendLine(T("Größte Dateien:", "Largest files:"));
            foreach (FileStat file in result.Largest)
            {
                text.AppendLine("  " + MediaScanner.FormatSize(file.Size) + "  " + file.Path);
            }
            text.AppendLine();
            text.AppendLine(T("Verzeichnisse:", "Directories:"));
            foreach (RootStat root in result.Roots)
            {
                text.AppendLine("  " + root.Type + "  " + root.Path + "  " +
                                root.Count + T(" Dateien, ", " files, ") + MediaScanner.FormatSize(root.Bytes));
            }
            if (result.Errors.Count > 0)
            {
                text.AppendLine();
                text.AppendLine(T("Fehler:", "Errors:"));
                foreach (string error in result.Errors)
                {
                    text.AppendLine("  " + error);
                }
            }
            return text.ToString();
        }

        private static long SumBytes(List<RootStat> roots)
        {
            long total = 0;
            foreach (RootStat root in roots)
            {
                total += root.Bytes;
            }
            return total;
        }

        private void SetTranslations()
        {
            Set("DescriptionTitle", T("Titel", "Title"));
            Set("DescriptionArtist", T("Interpret", "Artist"));
            Set("DescriptionAlbum", T("Album", "Album"));
            Set("DescriptionTrack", T("Track", "Track"));
            Set("DescriptionYear", T("Jahr", "Year"));
            Set("DescriptionGenre", T("Genre", "Genre"));
            Set("DescriptionDimension", T("Auflösung", "Resolution"));
            Set("DescriptionGeometry", T("Geometrie", "Geometry"));
            Set("DescriptionCameraModel", T("Kamera", "Camera"));
            Set("DescriptionExposureTime", T("Belichtungszeit", "Exposure time"));
            Set("DescriptionExposureCompensation", T("Belichtungskorrektur", "Exposure compensation"));
            Set("DescriptionFStop", T("Blende", "F-stop"));
            Set("DescriptionFlashMode", T("Blitz", "Flash"));
            Set("DescriptionMeteringMode", T("Messmethode", "Metering"));
            Set("DescriptionOrientation", T("Ausrichtung", "Orientation"));
            Set("DescriptionShutterSpeed", T("Verschlusszeit", "Shutter speed"));
            Set("DescriptionDirectoryFileCount", T("Dateien", "Files"));
            Set("DescriptionDirectorySize", T("Größe", "Size"));
            Set("FooterText", T("MENU: Ordner   INFO: Overlay   REC: Aktualisieren   BACK: zurück",
                "MENU: folders   INFO: overlay   REC: refresh   BACK: exit"));
        }

        private void Set(string name, string value)
        {
            GUIPropertyManager.SetProperty("#MediaTip." + name, value ?? string.Empty);
        }

        private string T(string de, string en)
        {
            return german ? de : en;
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                GUIWindowManager.ActivateWindow(79800);
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                using (MediaTipSetupForm form = new MediaTipSetupForm(settings))
                {
                    if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        settings = MediaTipSettings.Load();
                        RunScan(false);
                    }
                }
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_RECORD)
            {
                RunScan(false);
                return;
            }

            base.OnAction(action);
        }

        protected override void OnClicked(int controlId, GUIControl control,
            MediaPortal.GUI.Library.Action.ActionType actionType)
        {
            if (controlId == 2)
            {
                RunScan(false);
                return;
            }
            if (controlId == 3)
            {
                RunScan(true);
                return;
            }
            base.OnClicked(controlId, control, actionType);
        }

        #region ISetupForm

        public string PluginName()
        {
            return "MediaTip";
        }

        public string Description()
        {
            return "Media library summary, metadata, integrity checks and duplicates.";
        }

        public string Author()
        {
            return "Backdrop project";
        }

        public void ShowPlugin()
        {
            using (MediaTipSetupForm form = new MediaTipSetupForm(MediaTipSettings.Load()))
            {
                form.ShowDialog();
            }
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return true;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage,
            out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = PluginName();
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }

        #endregion
    }

    public class MediaTipOverlayWindow : GUIWindow
    {
        private const int OverlayId = 79800;

        public MediaTipOverlayWindow()
        {
            GetID = OverlayId;
        }

        public override int GetID
        {
            get { return OverlayId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\MediaTipOverlay.xml");
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }
            base.OnAction(action);
        }
    }
}
