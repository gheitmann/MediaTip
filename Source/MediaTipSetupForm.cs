using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MediaTip
{
    internal sealed class MediaTipSetupForm : Form
    {
        private readonly MediaTipSettings settings;
        private readonly TextBox folderBox;

        internal MediaTipSetupForm(MediaTipSettings settings)
        {
            this.settings = settings;
            Text = "MediaTip Folders";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(620, 470);

            Label label = new Label();
            label.Text = "Folders to scan (one per line):";
            label.SetBounds(16, 12, 580, 22);
            Controls.Add(label);

            folderBox = new TextBox();
            folderBox.Multiline = true;
            folderBox.ScrollBars = ScrollBars.Vertical;
            folderBox.SetBounds(16, 38, 580, 310);
            folderBox.Text = string.Join("\r\n", settings.Roots.ToArray());
            Controls.Add(folderBox);

            CheckBox readTags = new CheckBox();
            readTags.Text = "Read music tags (artist, album, genre, title)";
            readTags.Checked = settings.ReadTags;
            readTags.SetBounds(16, 356, 330, 24);
            Controls.Add(readTags);

            Label refreshLabel = new Label();
            refreshLabel.Text = "Auto refresh (seconds, 0 = off):";
            refreshLabel.SetBounds(360, 356, 170, 22);
            Controls.Add(refreshLabel);

            NumericUpDown refreshBox = new NumericUpDown();
            refreshBox.Minimum = 0;
            refreshBox.Maximum = 3600;
            refreshBox.Value = Math.Max(0, Math.Min(3600, settings.RefreshSeconds));
            refreshBox.SetBounds(535, 353, 60, 24);
            Controls.Add(refreshBox);

            Button add = new Button();
            add.Text = "Add folder...";
            add.SetBounds(16, 400, 140, 28);
            add.Click += delegate
            {
                using (FolderBrowserDialog dialog = new FolderBrowserDialog())
                {
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        List<string> lines = new List<string>(folderBox.Lines);
                        lines.Add(dialog.SelectedPath);
                        folderBox.Text = string.Join("\r\n", lines.ToArray());
                    }
                }
            };
            Controls.Add(add);

            Button ok = new Button();
            ok.Text = "OK";
            ok.SetBounds(400, 400, 90, 28);
            ok.Click += delegate
            {
                List<string> roots = new List<string>();
                foreach (string raw in folderBox.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string path = raw.Trim();
                    if (path.Length > 0 && Directory.Exists(path))
                    {
                        roots.Add(path);
                    }
                }
                settings.Roots = roots;
                settings.ReadTags = readTags.Checked;
                settings.RefreshSeconds = (int)refreshBox.Value;
                settings.Save();
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(500, 400, 90, 28);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
        }
    }
}
