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
            _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        }
        // Copy File Using Thread
        public Thread CopyFileInBackground(string sourcePath, string destinationPath, Action onSuccess, Action<Exception> onError)
        {
            Thread thread = new Thread(() =>
            {
                int threadId = Thread.CurrentThread.ManagedThreadId;
                _manager.AddLog(new OperationLogEntry("Copy", sourcePath, threadId, "Started"));

                try
                {
                    File.Copy(sourcePath, destinationPath, true);
                    _manager.AddLog(new OperationLogEntry("Copy", sourcePath, threadId, "Completed"));
                    
                }
                catch (Exception ex) 
                {
                    _manager.AddLog(new OperationLogEntry("Copy", sourcePath, threadId, "Failed: " + ex.Message));

                    onError?.Invoke(ex);
                    return;
                }
                onSuccess?.Invoke();

            });

            thread.IsBackground = true;
            thread.Start();

            return thread;
        }
        public Thread MoveFileInBackground(string sourcePath, string destinationPath, Action onSuccess, Action<Exception> onError)
        {
            Thread thread = new Thread(() =>
            {
                int threadId = Thread.CurrentThread.ManagedThreadId;

                _manager.AddLog(new OperationLogEntry("Move", sourcePath, threadId, "Started"));

                try
                {
                    File.Move(sourcePath, destinationPath);

                    _manager.AddLog(new OperationLogEntry("Move", sourcePath, threadId, "Completed"));

                }
                catch (Exception ex)
                {
                    _manager.AddLog(new OperationLogEntry("Move", sourcePath, threadId, "Failed: " + ex.Message));

                    onError?.Invoke(ex);
                    return;
                }
                onSuccess?.Invoke();

            });

            thread.IsBackground = true;
            thread.Start();

            return thread;
        }
    }
}
