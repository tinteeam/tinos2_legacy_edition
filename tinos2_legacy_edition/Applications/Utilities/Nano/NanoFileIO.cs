using System;
using System.IO;
using System.Text;
using Cosmos.System.FileSystem.VFS;

namespace tinos2_legacy_edition.Applications.Utilities.Nano
{
    internal static class NanoFileIO
    {
        private const string DefaultFilename = "default.txt";

        public static string NormalizeFilename(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return DefaultFilename;
            }

            return fileName.Trim();
        }

        public static bool TrySave(string filename, string text, out string message)
        {
            try
            {
                string path = GetFilePath(filename);
                if (!VFSManager.FileExists(path))
                {
                    VFSManager.CreateFile(path);
                }

                using (Stream stream = VFSManager.GetFileStream(path))
                {
                    stream.SetLength(0);
                    byte[] content = Encoding.UTF8.GetBytes(text);
                    stream.Write(content, 0, content.Length);
                }

                message = "Saved " + filename;
                return true;
            }
            catch (Exception ex)
            {
                message = "Save failed: " + ex.Message;
                return false;
            }
        }

        public static bool TryLoad(string filename, NanoBuffer buffer, out string message)
        {
            try
            {
                string path = GetFilePath(filename);
                if (VFSManager.FileExists(path))
                {
                    using (Stream stream = VFSManager.GetFileStream(path))
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        buffer.SetText(reader.ReadToEnd());
                    }

                    message = "Loaded " + filename;
                }
                else
                {
                    buffer.SetText("");
                    message = "New file: " + filename;
                }

                return true;
            }
            catch (Exception ex)
            {
                message = "Load failed: " + ex.Message;
                return false;
            }
        }

        private static string GetFilePath(string filename)
        {
            if (filename.StartsWith(@"0:\", StringComparison.OrdinalIgnoreCase))
            {
                return filename;
            }

            return @"0:\" + filename.TrimStart('\\', '/');
        }
    }
}
