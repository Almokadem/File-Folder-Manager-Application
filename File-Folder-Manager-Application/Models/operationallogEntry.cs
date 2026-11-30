using System;

namespace File_Folder_Manager_Application.Models
{
    public class OperationLogEntry
    {
        public string OperationName { get; set; }
        public string Path { get; set; }
        public DateTime Timestamp { get; set; }
        public int ThreadId { get; set; }
        public string Status { get; set; }

        public OperationLogEntry()
        {
            OperationName = string.Empty;
            Path = string.Empty;
            Timestamp = DateTime.Now;
            Status = string.Empty;
        }

        public OperationLogEntry(string operationName, string path, int threadId, string status, DateTime? timestamp = null)
        {
            OperationName = operationName;
            Path = path;
            ThreadId = threadId;
            Status = status;
            Timestamp = timestamp ?? DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] [Thread {ThreadId}] {OperationName} - {Path} ({Status})";
        }
    }
}