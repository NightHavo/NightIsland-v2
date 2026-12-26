using System.Runtime.InteropServices;

namespace NightIsland.Services;

public sealed class SystemMetricsService
{
    private ulong _lastIdle, _lastKernel, _lastUser;

    public (double Cpu, double Ram, double UsedGb, double TotalGb) Read()
    {
        GetSystemTimes(out var idle, out var kernel, out var user);
        ulong i = ToUInt64(idle), k = ToUInt64(kernel), u = ToUInt64(user);
        double cpu = 0;
        if (_lastKernel != 0)
        {
            ulong total = (k - _lastKernel) + (u - _lastUser);
            ulong idleDelta = i - _lastIdle;
            if (total > 0) cpu = Math.Clamp((double)(total - idleDelta) / total * 100, 0, 100);
        }
        _lastIdle = i; _lastKernel = k; _lastUser = u;
        var memory = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        double ram = 0, used = 0, totalGb = 0;
        if (GlobalMemoryStatusEx(ref memory) && memory.TotalPhysical > 0)
        {
            totalGb = memory.TotalPhysical / 1024d / 1024 / 1024;
            used = (memory.TotalPhysical - memory.AvailablePhysical) / 1024d / 1024 / 1024;
            ram = used / totalGb * 100;
        }
        return (cpu, ram, used, totalGb);
    }

    private static ulong ToUInt64(FileTime t) => ((ulong)t.High << 32) | t.Low;
    [StructLayout(LayoutKind.Sequential)] private struct FileTime { public uint Low; public uint High; }
    [StructLayout(LayoutKind.Sequential)] private struct MemoryStatusEx
    {
        public uint Length, MemoryLoad; public ulong TotalPhysical, AvailablePhysical, TotalPageFile, AvailablePageFile, TotalVirtual, AvailableVirtual, AvailableExtendedVirtual;
    }
    [DllImport("kernel32.dll")] private static extern bool GetSystemTimes(out FileTime idle, out FileTime kernel, out FileTime user);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);
}
