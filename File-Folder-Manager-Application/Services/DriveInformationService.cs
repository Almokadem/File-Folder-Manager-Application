using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace File_Folder_Manager_Application.Services
{
    internal class DriveInformationService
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
}
