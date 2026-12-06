using System;
using System.Collections.Generic;
using System.IO;
using MediaPortal.Profile;

namespace MediaTip
{
    internal sealed class MediaTipSettings
    {
        private const string Section = "MediaTip";

        internal List<string> Roots { get; set; }
        internal bool ReadTags { get; set; }
        internal int RefreshSeconds { get; set; }

        internal MediaTipSettings()
        {
            Roots = new List<string>();
            ReadTags = true;
            RefreshSeconds = 0;
            AddDefault(Environment.SpecialFolder.MyVideos);
            AddDefault(Environment.SpecialFolder.MyMusic);
            AddDefault(Environment.SpecialFolder.MyPictures);
        }

        private void AddDefault(Environment.SpecialFolder folder)
        {
            string path = Environment.GetFolderPath(folder);
            if (!string.IsNullOrEmpty(path))
            {
                Roots.Add(path);
            }
        }

        internal static MediaTipSettings Load()
        {
            MediaTipSettings settings = new MediaTipSettings();
            try
            {
                using (Settings reader = new MPSettings())
                {
                    string stored = reader.GetValueAsString(Section, "roots", string.Empty);
                    if (!string.IsNullOrEmpty(stored))
                    {
                        List<string> roots = new List<string>();
                        foreach (string line in stored.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            string path = line.Trim();
                            if (path.Length > 0 && Directory.Exists(path))
                            {
                                roots.Add(path);
                            }
                        }
                        if (roots.Count > 0)
                        {
                            settings.Roots = roots;
                        }
                    }
                    settings.ReadTags = reader.GetValueAsBool(Section, "readTags", settings.ReadTags);
                    settings.RefreshSeconds = reader.GetValueAsInt(Section, "refreshSeconds", settings.RefreshSeconds);
                }
            }
            catch
            {
            }
            return settings;
        }

        internal void Save()
        {
            using (Settings writer = new MPSettings())
            {
                writer.SetValue(Section, "roots", string.Join("\n", Roots.ToArray()));
                writer.SetValueAsBool(Section, "readTags", ReadTags);
                writer.SetValue(Section, "refreshSeconds", RefreshSeconds);
            }
        }
    }
}
