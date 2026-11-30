using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using File_Folder_Manager_Application.Managers;
using File_Folder_Manager_Application.Models;

namespace File_Folder_Manager_Application.Services
{
    public class SearchService
    {
        private readonly OperationManager _manager;

        public SearchService(OperationManager manager)
        {
            _manager = manager;
        }

        public void Search(string folderPath, string keyword, bool byExtension, Action<List<string>> onDone)
        {
            Thread t = new Thread(() =>
            {
                int threadId = Thread.CurrentThread.ManagedThreadId;
                List<string> results = new List<string>();

                _manager.AddLog(new OperationLogEntry("Search", folderPath, threadId, "Started"));

                try
                {
                    SearchFolder(folderPath, keyword.Trim(), byExtension, results);
                    _manager.AddLog(new OperationLogEntry("Search", folderPath, threadId, "Completed"));
                }
                catch (Exception ex)
                {
                    _manager.AddLog(new OperationLogEntry("Search", folderPath, threadId, "Failed: " + ex.Message));
                }

                onDone?.Invoke(results);
            });

            t.IsBackground = true;
            t.Start();
        }

        private void SearchFolder(string currentFolder, string keyword, bool byExtension, List<string> results)
        {
            try
            {
                foreach (string file in Directory.GetFiles(currentFolder))
                {
                    if (IsMatch(file, keyword, byExtension))
                    {
                        results.Add(file);
                    }
                }

                foreach (string subFolder in Directory.GetDirectories(currentFolder))
                {
                    SearchFolder(subFolder, keyword, byExtension, results);
                }
            }
            catch (UnauthorizedAccessException)
            {
                
            }
        }

        private bool IsMatch(string filePath, string keyword, bool byExtension)
        {
            if (string.IsNullOrEmpty(keyword)) return true;

            if (byExtension)
            {
                string ext = Path.GetExtension(filePath);
                if (!keyword.StartsWith(".")) keyword = "." + keyword;
                return ext.Equals(keyword, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                string fileName = Path.GetFileName(filePath);
                return fileName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
            }
        }
    }
}