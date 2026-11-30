using System;
using System.IO;
using System.Threading;
using File_Folder_Manager_Application.Managers;
using File_Folder_Manager_Application.Models;

namespace File_Folder_Manager_Application.Services
{
    internal class CopyMoveService
    {
        private readonly OperationManager _manager;
        public CopyMoveService(OperationManager manager)
        {
            _manager = manager;
        }
        // Copy File Using Thread
        public void CopyFileInBackground(string sourcePath, string destinationPath, Action onSuccess, Action<Exception> onError)
        {
            Thread thread = new Thread(() =>
            {
                int threadId = Thread.CurrentThread.ManagedThreadId;
                _manager.AddLog(new OperationLogEntry("Copy", sourcePath, threadId, "started"));

                try
                {
                    File.Copy(sourcePath, destinationPath);
                    _manager.AddLog(new OperationLogEntry("Copy", sourcePath, threadId, "Completed"));
                    
                    onSuccess?.Invoke();
                }
                catch (Exception ex) 
                {
                    _manager.AddLog(new OperationLogEntry("Copy", sourcePath, threadId, "Failed: " + ex.Message));

                    onError?.Invoke(ex);
                }
            });
            thread.IsBackground = true;
            thread.Start();
        }
        public void MoveFileInBackground(string sourcePath, string destinationPath, Action onSuccess, Action<Exception> onError)
        {
            Thread thread = new Thread(() =>
            {
                int threadId = Thread.CurrentThread.ManagedThreadId;

                _manager.AddLog(new OperationLogEntry(
                    "Move", sourcePath, threadId, "Started"));

                try
                {
                    File.Move(sourcePath, destinationPath);

                    _manager.AddLog(new OperationLogEntry(
                        "Move", sourcePath, threadId, "Completed"));

                    onSuccess?.Invoke();
                }
                catch (Exception ex)
                {
                    _manager.AddLog(new OperationLogEntry(
                        "Move", sourcePath, threadId, "Failed: " + ex.Message));

                    onError?.Invoke(ex);
                }
            });

            thread.IsBackground = true;
            thread.Start();
        }
    }
}
