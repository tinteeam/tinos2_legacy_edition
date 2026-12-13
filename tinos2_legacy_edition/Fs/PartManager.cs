using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cosmos.HAL.BlockDevice;
using Cosmos.System.FileSystem;
using Cosmos.System.FileSystem.VFS;

namespace tinos2_legacy_edition.Fs;

public class PartManager
{
    private static readonly Disk disk = VFSManager.GetDisks()[0];
    private static readonly BlockDevice mainBlockDevice = disk.Host;
    public Disk cosmosDisk = new Disk(mainBlockDevice: mainBlockDevice);

    public void Create(int partitionSizeInMB, string partitionNameInternally)
    {
        if (partitionSizeInMB <= 0)
        {
            throw new ArgumentException("Partition size must be greater than zero.");
        }

        if (string.IsNullOrEmpty(partitionNameInternally))
        {
            throw new ArgumentException("Partition name cannot be null or empty.");
        }

        cosmosDisk.CreatePartition(partitionSizeInMB);

        Console.WriteLine($"Partition '{partitionNameInternally}' of size {partitionSizeInMB}MB created successfully.");
    }

    public void Delete(int partitionIndex)
    {
        if (partitionIndex < 0 || partitionIndex >= cosmosDisk.Partitions.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(partitionIndex), "Invalid partition index.");
        }

        cosmosDisk.DeletePartition(partitionIndex);
        Console.WriteLine($"Partition at index {partitionIndex} deleted successfully.");
    }

    public void ListPartitions()
    {
        cosmosDisk.DisplayInformation();
    }

    public void FormatPartition(int partitionIndex, string fileSystemType)
    {
        if (partitionIndex < 0 || partitionIndex >= cosmosDisk.Partitions.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(partitionIndex), "Invalid partition index.");
        }

        if (string.IsNullOrEmpty(fileSystemType))
        {
            throw new ArgumentException("File system type cannot be null or empty.");
        }

        cosmosDisk.FormatPartition(partitionIndex, fileSystemType);
        Console.WriteLine($"Partition at index {partitionIndex} formatted with {fileSystemType} file system successfully.");
    }
}
