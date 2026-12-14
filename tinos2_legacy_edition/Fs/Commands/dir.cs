using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tinos2_legacy_edition.Commands;
using Cosmos.System.FileSystem.VFS;

namespace tinos2_legacy_edition.Fs.Commands
{
    public class dir : Command
    {
        public dir(string name) : base(name) { }

        public override string Execute(string[] args)
        {
            string path = args.Length == 0 || string.IsNullOrEmpty(args[0]) ? @"0:\" : args[0];

            try
            {
                var entries = VFSManager.GetDirectoryListing(path);
                Console.WriteLine($"Contents of directory '{path}':");
                foreach (var entry in entries)
                {
                    Console.WriteLine(entry.mFullPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error accessing directory '{path}': {ex.Message}");
            }
            return "";
        }
    }
}
