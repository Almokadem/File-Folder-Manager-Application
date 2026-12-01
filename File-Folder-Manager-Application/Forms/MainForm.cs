using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace File_Folder_Manager_Application.Forms
{
    public partial class MainForm : Form
    {
        int createCount = 0;
        int deleteCount = 0;
        int openCount = 0;

        private void UpdateCounters()
        {
            lblCreate.Text = "Created: " + createCount;
            lblDelete.Text = "Deleted: " + deleteCount;
            lblOpen.Text = "Opened: " + openCount;
        }



        public MainForm()
        {
            InitializeComponent();
            InitializeApp();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private async void btnCopyMove_Click(object sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a file to Copy or Move.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sourcePath = lvFiles.SelectedItems[0].Tag?.ToString();
            if (!File.Exists(sourcePath))
            {
                MessageBox.Show("Currently Copy/Move supports files only. Please select a file.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult choice = MessageBox.Show("Click YES to COPY the file, or NO to MOVE the file.", "Copy or Move", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (choice == DialogResult.Cancel) return;

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select destination folder";
                if (fbd.ShowDialog() != DialogResult.OK) return;

                string destPath = Path.Combine(fbd.SelectedPath, Path.GetFileName(sourcePath));
                bool isCopy = (choice == DialogResult.Yes);

                await Task.Run(() =>
                {
                    try
                    {
                        UpdateStatus("Background Thread (Copying/Moving)", 40);
                        if (isCopy)
                        {
                            File.Copy(sourcePath, destPath, true);
                            LogMessage($"Copied '{Path.GetFileName(sourcePath)}' to '{fbd.SelectedPath}'", Color.Green);
                        }
                        else
                        {
                            if (File.Exists(destPath)) File.Delete(destPath);
                            File.Move(sourcePath, destPath);
                            LogMessage($"Moved '{Path.GetFileName(sourcePath)}' to '{fbd.SelectedPath}'", Color.DarkBlue);
                        }
                        UpdateStatus("Idle", 100);
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Operation failed: {ex.Message}", Color.Red);
                        UpdateStatus("Idle", 0);
                    }
                });

                LoadDirectory(txtPath.Text);
            }
        }

        private void InitializeApp()
        {
            lstQuickAccess.Items.Clear();
            lstQuickAccess.Items.Add("Desktop");
            lstQuickAccess.Items.Add("Documents");
            lstQuickAccess.Items.Add("Downloads");
            lstQuickAccess.Items.Add(@"C:\");

            string defaultPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            LoadDirectory(defaultPath);
            LogMessage("Application started successfully.", Color.DarkBlue);
        }

        private void LogMessage(string message, Color color)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action(() => LogMessage(message, color)));
                return;
            }

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
            rtbLog.ScrollToCaret();
        }

        private void LoadDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    LogMessage($"Directory not found: {path}", Color.Red);
                    return;
                }

                txtPath.Text = path;
                lvFiles.Items.Clear();
                DirectoryInfo dirInfo = new DirectoryInfo(path);

                foreach (DirectoryInfo dir in dirInfo.GetDirectories())
                {
                    ListViewItem item = new ListViewItem(dir.Name);
                    item.SubItems.Add("Folder");
                    item.SubItems.Add("");
                    item.SubItems.Add(dir.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                    item.Tag = dir.FullName;
                    item.ForeColor = Color.DarkGoldenrod;
                    lvFiles.Items.Add(item);
                }

                foreach (FileInfo file in dirInfo.GetFiles())
                {
                    ListViewItem item = new ListViewItem(file.Name);
                    item.SubItems.Add(string.IsNullOrEmpty(file.Extension) ? "File" : file.Extension.ToUpper() + " File");
                    item.SubItems.Add(FormatSize(file.Length));
                    item.SubItems.Add(file.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                    item.Tag = file.FullName;
                    lvFiles.Items.Add(item);
                }

                LogMessage($"Loaded: {path}", Color.Green);
            }
            catch (UnauthorizedAccessException)
            {
                LogMessage($"Access denied to: {path}", Color.Red);
            }
            catch (Exception ex)
            {
                LogMessage($"Error loading directory: {ex.Message}", Color.Red);
            }
        }

        private string FormatSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select a folder to open";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    LoadDirectory(fbd.SelectedPath);
                }
            }

        }

        private void lstQuickAccess_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstQuickAccess.SelectedItem == null) return;

            string selected = lstQuickAccess.SelectedItem.ToString();
            string targetPath = "";

            switch (selected)
            {
                case "Desktop":
                    targetPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    break;
                case "Documents":
                    targetPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    break;
                case "Downloads":
                    targetPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                    break;
                default:
                    targetPath = selected; // مثل C:\
                    break;
            }

            if (Directory.Exists(targetPath))
                LoadDirectory(targetPath);
            else
                LogMessage($"Path not accessible: {targetPath}", Color.Red);

        }

        private void lvFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                lblFileDetails.Text = "Select a file to view details...";
                return;
            }

            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrEmpty(fullPath)) return;

            try
            {
                if (Directory.Exists(fullPath))
                {
                    DirectoryInfo dir = new DirectoryInfo(fullPath);
                    lblFileDetails.Text = $"Name: {dir.Name}\n" +
                                          $"Type: Folder\n" +
                                          $"Created: {dir.CreationTime:yyyy-MM-dd HH:mm}\n" +
                                          $"Modified: {dir.LastWriteTime:yyyy-MM-dd HH:mm}";
                }
                else if (File.Exists(fullPath))
                {
                    FileInfo file = new FileInfo(fullPath);
                    lblFileDetails.Text = $"Name: {file.Name}\n" +
                                          $"Type: {file.Extension.ToUpper()} File\n" +
                                          $"Size: {FormatSize(file.Length)}\n" +
                                          $"Modified: {file.LastWriteTime:yyyy-MM-dd HH:mm}";
                }
            }
            catch (Exception ex)
            {
                lblFileDetails.Text = "Unable to read details.";
                LogMessage($"Details error: {ex.Message}", Color.Red);
            }

        }

        private void lvFiles_DoubleClick(object sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0) return;

            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrEmpty(fullPath)) return;

            if (Directory.Exists(fullPath))
            {
                LoadDirectory(fullPath);
            }
            else if (File.Exists(fullPath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
                    openCount++;
                    UpdateCounters();
                    LogMessage($"Opened file: {Path.GetFileName(fullPath)}", Color.DarkBlue);
                }
                catch (Exception ex)
                {
                    LogMessage($"Cannot open file: {ex.Message}", Color.Red);
                }
            }
        }


        private System.Windows.Forms.Timer _statusResetTimer;

        private void UpdateStatus(string statusText, int progressValue)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateStatus(statusText, progressValue)));
                return;
            }
            if (_statusResetTimer == null)
            {
                _statusResetTimer = new System.Windows.Forms.Timer();
                _statusResetTimer.Interval = 1200;
                _statusResetTimer.Tick += (s, e) =>
                {
                    _statusResetTimer.Stop();
                    lblThreadInfo.Text = "Running in: Idle";
                    pbOperation.Value = 0;
                };
            }
            _statusResetTimer.Stop();

            if (statusText == "Idle" && progressValue == 100)
            {
                pbOperation.Value = 100;
                _statusResetTimer.Start();
            }
            else
            {
                lblThreadInfo.Text = $"Running in: {statusText}";
                pbOperation.Value = Math.Min(100, Math.Max(0, progressValue));
            }
        }

        private string ShowInputDialog(string title, string promptText, string defaultValue = "")
        {
            Form prompt = new Form()
            {
                Width = 420,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Width = 360, Text = promptText };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 360, Text = defaultValue };
            Button confirmation = new Button() { Text = "OK", Left = 220, Width = 75, Top = 90, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "Cancel", Left = 305, Width = 75, Top = 90, DialogResult = DialogResult.Cancel };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text.Trim() : "";
        }

        private void btnCreateFile_Click(object sender, EventArgs e)
        {
            string fileName = ShowInputDialog("Create File", "Enter file name (e.g., notes.txt):", "newfile.txt");
            if (string.IsNullOrWhiteSpace(fileName)) return;

            try
            {
                UpdateStatus("Main Thread (Creating File)", 50);
                string fullPath = Path.Combine(txtPath.Text, fileName);

                if (File.Exists(fullPath))
                {
                    MessageBox.Show("File already exists!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    UpdateStatus("Idle", 0);
                    return;
                }

                File.WriteAllText(fullPath, "");
                createCount++; 
                UpdateCounters();

                LogMessage($"Created file: {fileName}", Color.Green);
                LoadDirectory(txtPath.Text);
                UpdateStatus("Idle", 100);
            }
            catch (Exception ex)
            {
                LogMessage($"Create file failed: {ex.Message}", Color.Red);
                UpdateStatus("Idle", 0);
            }
        }

        private void btnCreateFolder_Click(object sender, EventArgs e)
        {
            string folderName = ShowInputDialog("Create Folder", "Enter folder name:", "New Folder");
            if (string.IsNullOrWhiteSpace(folderName)) return;

            try
            {
                UpdateStatus("Main Thread (Creating Folder)", 50);
                string fullPath = Path.Combine(txtPath.Text, folderName);

                if (Directory.Exists(fullPath))
                {
                    MessageBox.Show("Folder already exists!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    UpdateStatus("Idle", 0);
                    return;
                }

                Directory.CreateDirectory(fullPath);
                createCount++; // هنا
                UpdateCounters();

                LogMessage($"Created folder: {folderName}", Color.Green);
                LoadDirectory(txtPath.Text);
                UpdateStatus("Idle", 100);
            }
            catch (Exception ex)
            {
                LogMessage($"Create folder failed: {ex.Message}", Color.Red);
                UpdateStatus("Idle", 0);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a file or folder to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString();
            string name = lvFiles.SelectedItems[0].Text;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete '{name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                UpdateStatus("Main Thread (Deleting)", 50);
                if (Directory.Exists(fullPath))
                    Directory.Delete(fullPath, true);
                else if (File.Exists(fullPath))
                    File.Delete(fullPath);

                deleteCount++; //هنا
                UpdateCounters();

                LogMessage($"Deleted: {name}", Color.DarkOrange);
                LoadDirectory(txtPath.Text);
                UpdateStatus("Idle", 100);
            }
            catch (Exception ex)
            {
                LogMessage($"Delete failed: {ex.Message}", Color.Red);
                UpdateStatus("Idle", 0);
            }
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a file to read.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString();
            if (!File.Exists(fullPath))
            {
                MessageBox.Show("Please select a valid file (not a folder).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UpdateStatus("Main Thread (Reading File)", 60);
                string content = File.ReadAllText(fullPath);
                LogMessage($"Read file: {Path.GetFileName(fullPath)}", Color.DarkBlue);
                MessageBox.Show(string.IsNullOrEmpty(content) ? "[Empty File]" : content, $"Content of {Path.GetFileName(fullPath)}");
                UpdateStatus("Idle", 100);
            }
            catch (Exception ex)
            {
                LogMessage($"Read failed: {ex.Message}", Color.Red);
                UpdateStatus("Idle", 0);
            }
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a text file to write to.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString();
            if (!File.Exists(fullPath))
            {
                MessageBox.Show("Please select a valid file (not a folder).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string textToWrite = ShowInputDialog("Write File", "Enter text to write into the file:", File.ReadAllText(fullPath));
            if (string.IsNullOrEmpty(textToWrite)) return;

            try
            {
                UpdateStatus("Main Thread (Writing File)", 60);
                File.WriteAllText(fullPath, textToWrite);
                LogMessage($"Updated content of: {Path.GetFileName(fullPath)}", Color.Green);
                LoadDirectory(txtPath.Text);
                UpdateStatus("Idle", 100);
            }
            catch (Exception ex)
            {
                LogMessage($"Write failed: {ex.Message}", Color.Red);
                UpdateStatus("Idle", 0);
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            lvFiles_DoubleClick(sender, e);
        }

        private async void btnSearchFiles_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                keyword = ShowInputDialog("Search Files", "Enter file or folder name to search:");
                txtSearch.Text = keyword;
            }
            if (string.IsNullOrEmpty(keyword)) return;

            string currentDir = txtPath.Text;
            lvFiles.Items.Clear();
            LogMessage($"Searching for '{keyword}' in {currentDir}...", Color.DarkBlue);

            await Task.Run(() =>
            {
                try
                {
                    UpdateStatus("Background Thread (Searching)", 30);
                    var files = Directory.GetFiles(currentDir, $"*{keyword}*", SearchOption.TopDirectoryOnly);

                    Invoke(new Action(() =>
                    {
                        foreach (string filePath in files)
                        {
                            FileInfo file = new FileInfo(filePath);
                            ListViewItem item = new ListViewItem(file.Name);
                            item.SubItems.Add(file.Extension.ToUpper() + " File");
                            item.SubItems.Add(FormatSize(file.Length));
                            item.SubItems.Add(file.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                            item.Tag = file.FullName;
                            lvFiles.Items.Add(item);
                        }
                        LogMessage($"Search completed: {files.Length} file(s) found.", Color.Green);
                    }));

                    UpdateStatus("Idle", 100);
                }
                catch (Exception ex)
                {
                    LogMessage($"Search error: {ex.Message}", Color.Red);
                    UpdateStatus("Idle", 0);
                }
            });
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            btnSearchFiles_Click(sender, e);
        }

        private void btnDriveInfo_Click(object sender, EventArgs e)
        {
            string info = "System Drives Information:\n\n";
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady)
                {
                    info += $"Drive: {drive.Name} ({drive.DriveType})\n" +
                            $"Format: {drive.DriveFormat}\n" +
                            $"Total Size: {FormatSize(drive.TotalSize)}\n" +
                            $"Free Space: {FormatSize(drive.TotalFreeSpace)}\n" +
                            $"-----------------------------\n";
                }
            }
            LogMessage("Displayed system drive information.", Color.DarkBlue);
            MessageBox.Show(info, "Drive Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            createCount = 0;
            deleteCount = 0;
            openCount = 0;
            UpdateCounters();
            rtbLog.Clear();
            UpdateStatus("Idle", 0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string teamInfo = "فريق العمل :\n\n" +
                  "1. عبدالرحمن محمد سليمان الشاعر\n" +
                  "2. عماد الدين احمد احمد عنتر\n" +
                  "3. عمار صالح محمود علي\n" +
                  "4. عمرو محمد متولي عبدالعظيم\n" +
                  "5. محمد ابراهيم محمد عبدالرازق\n";

            MessageBox.Show(teamInfo, "حول المشروع (About)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblCounters_Click(object sender, EventArgs e)
        {

        }

        private void lblDelete_Click(object sender, EventArgs e)
        {

        }

        private void lblOpen_Click(object sender, EventArgs e)
        {

        }
    }


}
