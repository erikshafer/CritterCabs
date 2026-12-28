using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Spike08.Run;

// Makes a process stand still, as at a breakpoint, and go on. Each one goes on before this program ends, also when it breaks off
public static class StandStill
{
    private static readonly ConcurrentDictionary<int, byte> Still = new();

    static StandStill()
    {
        AppDomain.CurrentDomain.ProcessExit += (_, _) => AllGoOn();
        AppDomain.CurrentDomain.UnhandledException += (_, _) => AllGoOn();
    }

    public static void Stop(int processId)
    {
        Still[processId] = 0;
        Send(processId, still: true);
    }

    public static void GoOn(int processId)
    {
        if (Still.TryRemove(processId, out _)) Send(processId, still: false);
    }

    // It has ended, and another process may get its number
    public static void Forget(int processId) => Still.TryRemove(processId, out _);

    private static void AllGoOn()
    {
        foreach (var processId in Still.Keys)
        {
            try { GoOn(processId); }
            catch (Exception e) { Console.Error.WriteLine($"Process {processId} may still stand still: {e.Message}"); }
        }
    }

    private static void Send(int processId, bool still)
    {
        if (OperatingSystem.IsWindows())
        {
            using var process = Process.GetProcessById(processId);
            if (still) Leash.Add(process);
            var status = still ? NtSuspendProcess(process.Handle) : NtResumeProcess(process.Handle);
            if (status != 0) throw new InvalidOperationException($"Process {processId} did not {(still ? "stand still" : "go on")}: 0x{status:X8}");
        }
        else if (Kill(processId, (still, OperatingSystem.IsMacOS()) switch { (true, false) => 19, (false, false) => 18, (true, true) => 17, _ => 19 }) != 0)
            throw new InvalidOperationException($"Process {processId} did not {(still ? "stand still" : "go on")}: errno {Marshal.GetLastPInvokeError()}");
    }

    [DllImport("ntdll")]
    private static extern int NtSuspendProcess(IntPtr process);

    [DllImport("ntdll")]
    private static extern int NtResumeProcess(IntPtr process);

    [DllImport("libc", EntryPoint = "kill", SetLastError = true)]
    private static extern int Kill(int processId, int signal);
}
