using System;
using System.Collections.Generic;
using System.Text;
using MediaPortal.GUI.Library;

namespace MediaTip
{
    public class MediaTipWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 3366;

        [SkinControl(3)] protected GUIListControl reportList = null;
        [SkinControl(4)] protected GUITextScrollUpControl detailText = null;
        [SkinControl(5)] protected GUILabelControl headerLabel = null;
        [SkinControl(6)] protected GUILabelControl statusLabel = null;

        private MediaTipSettings settings;
        private ScanResult scan;
        private List<ReportRow> rows;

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
            settings = MediaTipSettings.Load();
            headerLabel.Label = "MediaTip";
            RunScan();
        }

        private void RunScan()
        {
            GUIWaitCursor.Show();
            try
            {
                scan = MediaScanner.Scan(settings.Roots);
                BuildRows();
            }
            catch (Exception error)
            {
                statusLabel.Label = "Scan failed: " + error.Message;
            }
            finally
            {
                GUIWaitCursor.Hide();
            }
        }

        private void BuildRows()
        {
            GUIPropertyManager.SetProperty("#MediaTip.Videos", scan.Videos.ToString());
            GUIPropertyManager.SetProperty("#MediaTip.Music", scan.Music.ToString());
            GUIPropertyManager.SetProperty("#MediaTip.Pictures", scan.Pictures.ToString());
            GUIPropertyManager.SetProperty("#MediaTip.Other", scan.Other.ToString());
            GUIPropertyManager.SetProperty("#MediaTip.TotalFiles", (scan.Videos + scan.Music + scan.Pictures + scan.Other).ToString());
            GUIPropertyManager.SetProperty("#MediaTip.TotalSize", MediaScanner.FormatSize(scan.TotalBytes));
            GUIPropertyManager.SetProperty("#MediaTip.Duplicates", scan.Duplicates.Count.ToString());
            rows = new List<ReportRow>();
            rows.Add(new ReportRow("Videos: " + scan.Videos, "Video files: " + scan.Videos));
            rows.Add(new ReportRow("Music: " + scan.Music, "Audio files: " + scan.Music));
            rows.Add(new ReportRow("Pictures: " + scan.Pictures, "Picture files: " + scan.Pictures));
            rows.Add(new ReportRow("Other: " + scan.Other, "Other files: " + scan.Other));
            rows.Add(new ReportRow("Total size: " + MediaScanner.FormatSize(scan.TotalBytes),
                "Total size: " + MediaScanner.FormatSize(scan.TotalBytes) +
                "\nFiles: " + (scan.Videos + scan.Music + scan.Pictures + scan.Other)));

            StringBuilder duplicates = new StringBuilder();
            duplicates.AppendLine("Possible duplicate groups: " + scan.Duplicates.Count);
            int shown = 0;
            foreach (DuplicateGroup group in scan.Duplicates)
            {
                if (shown >= 20)
                {
                    duplicates.AppendLine("...");
                    break;
                }
                duplicates.AppendLine();
                duplicates.AppendLine(group.Name + "  (" + MediaScanner.FormatSize(group.Size) + ")");
                foreach (string path in group.Paths)
                {
                    duplicates.AppendLine("  " + path);
                }
                shown++;
            }
            rows.Add(new ReportRow("Possible duplicates: " + scan.Duplicates.Count, duplicates.ToString()));

            StringBuilder largest = new StringBuilder();
            largest.AppendLine("Largest files:");
            foreach (FileStat file in scan.Largest)
            {
                largest.AppendLine(MediaScanner.FormatSize(file.Size) + "  " + file.Path);
            }
            rows.Add(new ReportRow("Largest files", largest.ToString()));

            foreach (RootStat root in scan.Roots)
            {
                rows.Add(new ReportRow(root.Path, "Folder: " + root.Path +
                    "\nFiles: " + root.Count + "\nSize: " + MediaScanner.FormatSize(root.Bytes)));
            }

            reportList.Clear();
            for (int i = 0; i < rows.Count; i++)
            {
                GUIListItem item = new GUIListItem(rows[i].Label);
                item.ItemId = i;
                item.OnItemSelected += OnItemSelected;
                reportList.Add(item);
            }
            if (rows.Count > 0)
            {
                reportList.SelectedListItemIndex = 0;
                DisplayRow(0);
            }
            statusLabel.Label = "Folders: " + settings.Roots.Count + "   |   REC/INFO: rescan   MENU: folders";
            if (scan.Errors.Count > 0)
            {
                statusLabel.Label = scan.Errors.Count + " folder error(s): " + scan.Errors[0];
            }
        }

        private void OnItemSelected(GUIListItem item, GUIControl parent)
        {
            if (item != null)
            {
                DisplayRow(item.ItemId);
            }
        }

        private void DisplayRow(int index)
        {
            if (rows == null || index < 0 || index >= rows.Count)
            {
                return;
            }
            detailText.Label = rows[index].Details;
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            base.OnAction(action);

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_RECORD ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                RunScan();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                using (MediaTipSetupForm form = new MediaTipSetupForm(MediaTipSettings.Load()))
                {
                    if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        settings = MediaTipSettings.Load();
                        RunScan();
                    }
                }
            }
        }

        private sealed class ReportRow
        {
            internal readonly string Label;
            internal readonly string Details;

            internal ReportRow(string label, string details)
            {
                Label = label;
                Details = details;
            }
        }

        #region ISetupForm

        public string PluginName()
        {
            return "MediaTip";
        }

        public string Description()
        {
            return "Media counts, sizes, largest files and possible duplicates.";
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
}
