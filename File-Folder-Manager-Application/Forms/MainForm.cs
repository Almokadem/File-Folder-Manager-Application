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
        
    }
    class FolderOperations
    {
        
    }
    class DriveOperations
    {
        
    }
}
