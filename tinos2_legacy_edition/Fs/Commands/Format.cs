using Cosmos.System.FileSystem;
using Cosmos.System.FileSystem.VFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tinos2_legacy_edition.Commands;
using tinos2_legacy_edition.Fs;

namespace tinos2_legacy_edition.Fs.Commands
{
    public class Format : Command
    {
        public Format(string name) : base(name)
        {
        }

        public override string Execute(string[] args)
        { 
            InteractiveTool();
            return "";
            
        }

        public void InteractiveTool()
        {
            PartManager partManager = new PartManager();

            while (true)
            {
                Console.WriteLine("Partition Management Tool");
                Console.WriteLine("1. Create Partition");
                Console.WriteLine("2. Delete Partition");
                Console.WriteLine("3. List Partitions");
                Console.WriteLine("4. Format Partition");
                Console.WriteLine("5. Show partition info");
                Console.WriteLine("6. Exit");
                Console.Write("Select an option: ");
                string input = Console.ReadLine();
                int option;
                if (!int.TryParse(input, out option))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }
                switch (option)
                {
                    case 1:
                        Console.Write("Enter partition size in MB: ");
                        int size = int.Parse(Console.ReadLine());
                        Console.Write("Enter partition name: ");
                        string name = Console.ReadLine();
                        partManager.Create(size, name);
                        break;
                    case 2:
                        Console.Write("Enter partition index to delete: ");
                        int deleteIndex = int.Parse(Console.ReadLine());
                        partManager.Delete(deleteIndex);
                        break;
                    case 3:
                        partManager.ListPartitions();
                        break;
                    case 4:
                        Console.Write("Enter partition index to format: ");
                        int formatIndex = int.Parse(Console.ReadLine());
                        Console.Write("Enter file system type (e.g., FAT32, NTFS): ");
                        string fsType = Console.ReadLine();
                        partManager.FormatPartition(formatIndex, fsType);
                        break;
                    case 5:
                        Disk disk = new Disk(VFSManager.GetDisks()[0].Host);
                        disk.Partitions.ForEach(p => Console.WriteLine($"Root path: {p.RootPath}, Mounted FS: {p.MountedFS} "));
                        break;
                    case 6:
                        return; // Exit the tool
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
    }
}
