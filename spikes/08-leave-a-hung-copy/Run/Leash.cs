using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Spike08.Run;

// Ends on Windows what this program started, or made stand still, if it dies without a chance to tidy up. Windows closes the job
// with this program, and ends the process in it, but not what that one started: Aspire tidies up after its AppHost. Each process has
// a job of its own, since Aspire has its processes in one already, and such a process goes only into a further one that is empty.
// On Linux a copy ends with its input, unless it stands still
public static class Leash
{
    private const int ExtendedLimits = 9, KillOnClose = 0x2000, ChildrenStayOut = 0x1000;

    public static void Add(Process process)
    {
        if (OperatingSystem.IsWindows() && !AssignProcessToJobObject(Make(), process.Handle)) throw new InvalidOperationException($"Process {process.Id} did not go into the job: {Marshal.GetLastPInvokeError()}");
    }

    private static IntPtr Make()
    {
        var job = CreateJobObjectW(0, 0);
        var limits = new Limits { Flags = KillOnClose | ChildrenStayOut };
        if (!SetInformationJobObject(job, ExtendedLimits, ref limits, Marshal.SizeOf<Limits>())) throw new InvalidOperationException($"No job: {Marshal.GetLastPInvokeError()}");
        return job;
    }

    // JOBOBJECT_EXTENDED_LIMIT_INFORMATION, of which only the flags are used
    [StructLayout(LayoutKind.Sequential)]
    private struct Limits
    {
        public long ProcessTime, JobTime;
        public int Flags;
        public nuint MinimumWorkingSet, MaximumWorkingSet;
        public int ActiveProcesses;
        public nuint Affinity;
        public int PriorityClass, SchedulingClass;
        public ulong ReadOperations, WriteOperations, OtherOperations, ReadBytes, WriteBytes, OtherBytes;
        public nuint ProcessMemory, JobMemory, PeakProcessMemory, PeakJobMemory;
    }

    [DllImport("kernel32", SetLastError = true)]
    private static extern IntPtr CreateJobObjectW(IntPtr attributes, IntPtr name);

    [DllImport("kernel32", SetLastError = true)]
    private static extern bool SetInformationJobObject(IntPtr job, int kind, ref Limits limits, int size);

    [DllImport("kernel32", SetLastError = true)]
    private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);
}
