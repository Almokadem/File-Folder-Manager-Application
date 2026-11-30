using System;
using System.Collections.Generic;
using File_Folder_Manager_Application.Models;

namespace File_Folder_Manager_Application.Managers
{
    public class OperationManager
    {
        private readonly List<OperationLogEntry> _logs = new List<OperationLogEntry>();
        private readonly object _lockObject = new object();

        public int OperationsCount { get; private set; }

        public void AddLog(OperationLogEntry entry)
        {
            if (entry == null) return;

            lock (_lockObject)
            {
                _logs.Add(entry);
                OperationsCount++;
            }
        }

        public List<OperationLogEntry> GetLogs()
        {
            lock (_lockObject)
            {
                return new List<OperationLogEntry>(_logs);
            }
        }

        public void ClearLogs(bool resetCount = false)
        {
            lock (_lockObject)
            {
                _logs.Clear();
                if (resetCount)
                {
                    OperationsCount = 0;
                }
            }
        }
    }
}
