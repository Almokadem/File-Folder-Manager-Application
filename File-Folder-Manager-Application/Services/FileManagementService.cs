using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace File_Folder_Manager_Application.Services
{
    internal class FileManagementService
    {
        public void CreateFile(string path)
        {
            if (File.Exists(path))
            {
                MessageBox.Show("File already exists.");
                return;  //stops the method from running
            }

            FileStream fs = File.Create(path);
            fs.Close();

        }
        public void DeleteFile(string path)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show("File not found!");
                return;  //stops the method from running
            }

            File.Delete(path);
        }
        public FileStream OpenFile(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);  //opens a file whether for read or write operations
            return fs;
        }
        public void DisplayFileDetails(string path)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show("File not found!");
                return;
            }

            FileInfo files = new FileInfo(path);

            string details = "";
            details += "name: " + files.Name + "\n";
            details += "size: " + files.Length + "\n";
            details += "last accessed at: " + files.LastAccessTime.ToString() + "\n";
            details += "last written at: " + files.LastWriteTime.ToString() + "\n";
            details += "Extension: " + files.Extension + "\n";
            details += "Creation time: " + files.CreationTime + "\n";
            MessageBox.Show(details);
        }
        public void CreateFolder(string path)
        {
            if (Directory.Exists(path))
            {
                MessageBox.Show("Folder already exists.");
                return;
            }

            Directory.CreateDirectory(path);
        }
        public void DeleteFolder(string path, bool recursive)   //normal deletion would delete the folder when its empty only, using bool recursive will delete the folder and any files/data inside it
        {
            if (!Directory.Exists(path))
            {
                MessageBox.Show("Folder not found!");
                return;
            }

            Directory.Delete(path, recursive);   //deletes folder (recursive false -> Only deletes an empty folder, recursive true -> Deletes the folder and its contents)
        }
        public void OpenFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                MessageBox.Show("Folder not found!");
                return;
            }

            System.Diagnostics.Process.Start("explorer.exe", path);
        }
        public void DisplayFolderDetails(string path)
        {
            if (!Directory.Exists(path))
            {
                MessageBox.Show("Folder not found!");
                return;
            }

            DirectoryInfo dirInfo = new DirectoryInfo(path);

            string details =
                "Full name: " + dirInfo.FullName + "\n" +
                "Creation time: " + dirInfo.CreationTime + "\n" +
                "Last access time: " + dirInfo.LastAccessTime + "\n" +
                "Last modified: " + dirInfo.LastWriteTime;

            MessageBox.Show(details);
        }
    }
}
