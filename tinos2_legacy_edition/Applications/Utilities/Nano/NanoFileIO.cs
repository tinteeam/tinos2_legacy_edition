using System;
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

                System.IO.File.WriteAllText(path, text);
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
                    buffer.SetText(System.IO.File.ReadAllText(path));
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
