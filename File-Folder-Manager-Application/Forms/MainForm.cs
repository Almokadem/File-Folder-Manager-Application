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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace OS_project
{
    public partial class MainForm : Form
    {
        FileOperations fileOps = new FileOperations();
        FolderOperations folderOps = new FolderOperations();
        DriveOperations driveOps = new DriveOperations();
        LogManager logManager = new LogManager();
        public MainForm()
        {
            InitializeComponent();
        }
    }
    class FileOperations
    {
        public void CreateFile(string path)
        {
            if (File.Exists(path))
            {
                MessageBox.Show("File already exists.");
            }

            File.Create(path);
        }
        public void DeleteFile(string path)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show("File not found!");
            }
         
            File.Delete(path);
        }
        public string ReadFile(string path)
        {
            if (!File.Exists(path))
            {
                return "File not found!";
            }

            StreamReader read = new StreamReader(path);
            string r = read.ReadToEnd();
            read.Close();
            return r;
        }
        public void WriteFile(string path,string content)
        {
            StreamWriter write = new StreamWriter(path);  
            write.WriteLine(content);
            write.Close();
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
        public void CopyFile(string sourcePath, string destinationPath)
        {
            File.Copy(sourcePath,destinationPath);
        }
        public void MoveFile(string sourcePath, string destinationPath)
        {
            File.Move(sourcePath,destinationPath);
        }
        public void SearchFiles(string folder, string searchFile)
        {
            string[] files = Directory.GetFiles(folder,searchFile);  //the searched file
            foreach (string file in files)
            {
                MessageBox.Show(file);
            }
        }
        public void DisplayFileDetails(string path)  
        {
            DirectoryInfo dirInfo = new DirectoryInfo(path);  //path here is the path of folder (like @"C:\\Windows")
            FileInfo[] files = dirInfo.GetFiles();

            string details = "";
            foreach (FileInfo file in files)
            {
                details += "name: " + file.Name + "\n";
                details += "size: " + file.Length + "\n";
                details += "last accessed at: " + file.LastAccessTime.ToString() + "\n";
                details += "last written at: " + file.LastWriteTime.ToString() + "\n";
            }
            MessageBox.Show(details);
        }
    }
    class FolderOperations
    {
        public void CreateFolder(string path)
        {
            if (Directory.Exists(path))
            {
                MessageBox.Show("File already exists.");
            }

            Directory.CreateDirectory(path);
        }
        public void DeleteFolder(string path, bool recursive)   //normal deletion would delete the folder when its empty only, using bool recursive will delete the folder and any files/data inside it
        {
            if (!Directory.Exists(path))
            {
                MessageBox.Show("File not found!");
            }

            Directory.Delete(path,recursive);   //deletes folder (recursive false -> Only deletes an empty folder, recursive true -> Deletes the folder and its contents)
        }
        public void OpenFolder(string path)
        {

        }
        public void DisplayFolderDetails(string path)   
        {
            DirectoryInfo dirInfo = new DirectoryInfo(path);  //path here is the path of folder (like @"C:\\Windows")
            string details = "fullname of directory is: " + dirInfo.Name + "\n" + "last access time: " + dirInfo.LastAccessTime.ToString() + "\n" ;
            MessageBox.Show(details);            
        }
    }
    class DriveOperations
    {
        public void DriveInformation()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();
            string details = "";
            foreach (DriveInfo drive in drives)
            {
                details += "drive name: " + drive.Name + "\n";
                details += "drive type: " + drive.DriveType + "\n";            
            }
            MessageBox.Show(details);
        }
    }
    class LogManager
    {
        public void ClearLog()
        {

        }
    }
}
