using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace Voidstrap.Utility;

public sealed record HardwareSnapshot(
    string CpuName,
    int PhysicalCores,
    int LogicalCores,
    double TotalRamGb,
    string PrimaryGpuName,
    double PrimaryGpuVramGb,
    bool IsDiscreteGpu,
    bool IsVirtualMachine
)
{
    public static HardwareSnapshot Capture()
    {
        string cpuName = CpuInfo.GetModelName() ?? "Unknown CPU";
        int logicalCores = Environment.ProcessorCount;
        int physicalCores = CpuInfo.GetPhysicalCoreCount();
        if (physicalCores <= 0)
            physicalCores = logicalCores;

        double totalRamGb = GetTotalRamGb();

        GpuAdapterInfo? primaryGpu = GpuInventory.Adapters
            .OrderByDescending(g => g.IsNvidia || g.IsAmd)
            .ThenByDescending(g => g.DedicatedVideoMemoryBytes)
            .FirstOrDefault();

        string gpuName = primaryGpu?.Name ?? "Unknown GPU";
        double vramGb = primaryGpu?.DedicatedVideoMemoryGb ?? 0;
        bool isDiscrete = primaryGpu != null && (primaryGpu.IsNvidia || primaryGpu.IsAmd) && vramGb >= 2.0;

        return new HardwareSnapshot(
            CpuName: cpuName,
            PhysicalCores: physicalCores,
            LogicalCores: logicalCores,
            TotalRamGb: totalRamGb,
            PrimaryGpuName: gpuName,
            PrimaryGpuVramGb: vramGb,
            IsDiscreteGpu: isDiscrete,
            IsVirtualMachine: GpuInventory.IsVirtualMachine
        );
    }

    private static double GetTotalRamGb()
    {
        try
        {
            if (Platform.IsWindows)
            {
                MEMORYSTATUSEX status = new() { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
                if (GlobalMemoryStatusEx(ref status) && status.ullTotalPhys > 0)
                    return Math.Round(status.ullTotalPhys / (1024.0 * 1024.0 * 1024.0), 1);
            }
        }
        catch { }

        long gcBytes = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        return gcBytes > 0 ? Math.Round(gcBytes / (1024.0 * 1024.0 * 1024.0), 1) : 0;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
}
