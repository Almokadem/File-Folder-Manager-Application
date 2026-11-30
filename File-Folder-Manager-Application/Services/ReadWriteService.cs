using System;
using System.IO;
using System.Threading;

namespace File_Folder_Manager_Application.Services
{
    internal class ReadWriteService
    {
        public string ReadFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Invalid file path.");
            }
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
                throw new ArgumentException("Invalid file path.");
            }
            using StreamWriter writer = new StreamWriter(path, false);
            writer.WriteLine(content);
        }
        // Read File Using Thread

        public Thread ReadFileInBackground(
            string path,
            Action<string> onSuccess,
            Action<Exception> onError)
        {
            Thread thread = new Thread(() =>
            {
                string result;
                try
                {
                    result = ReadFile(path);
                }
                catch (Exception ex)
                {
                    onError?.Invoke(ex);
                    return;
                }
                onSuccess?.Invoke(result);

            });

            thread.IsBackground = true;
            thread.Start();

            return thread;
        }

        // Write File Using Thread
        public Thread WriteFileInBackground(
            string path,
            string content,
            Action onSuccess,
            Action<Exception> onError)
        {
            Thread thread = new Thread(() =>
            {
                try
                {
                    WriteFile(path, content);
                }
                catch (Exception ex)
                {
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
