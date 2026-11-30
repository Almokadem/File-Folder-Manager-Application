using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace File_Folder_Manager_Application.Services
{
    internal class ReadWriteService
    {
        public string ReadFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("File not found!", path);
            }

            using StreamReader reader = new StreamReader(path);
            return reader.ReadToEnd();
        }
        public void WriteFile(string path, string content)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "Invalid file path.");
            }
            using StreamWriter writer = new StreamWriter(path, false);
            writer.Write(content);
        }
    }
}
