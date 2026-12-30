using System.Diagnostics;
using System.Runtime.InteropServices;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// A copy of Fleet that stands still, as at a breakpoint: its process is there and its connections stay open, but it says nothing.
/// It goes on when this is disposed.
/// </summary>
public sealed class HungCopy : IDisposable
{
    private readonly int _processId;

    public HungCopy(int processId, Uri other)
    {
        _processId = processId;
        TheOther = new HttpClient { BaseAddress = other };
        Send(still: true);
    }

    /// <summary>The copy that is well, without Aspire's proxy between</summary>
    public HttpClient TheOther { get; }

    public void Dispose()
    {
        TheOther.Dispose();
        Send(still: false);
    }

    private void Send(bool still)
    {
        int failed;
        if (OperatingSystem.IsWindows())
        {
            using var process = Process.GetProcessById(_processId);
            failed = still ? NtSuspendProcess(process.Handle) : NtResumeProcess(process.Handle);
        }
        else
        {
            var (stop, goOn) = OperatingSystem.IsMacOS() ? (17, 19) : (19, 18);
            failed = Kill(_processId, still ? stop : goOn);
        }
        if (failed != 0) throw new InvalidOperationException($"Process {_processId} did not {(still ? "stand still" : "go on")}: {failed}");
    }

    [DllImport("ntdll")]
    private static extern int NtSuspendProcess(IntPtr process);

    [DllImport("ntdll")]
    private static extern int NtResumeProcess(IntPtr process);

    [DllImport("libc", EntryPoint = "kill")]
    private static extern int Kill(int processId, int signal);
}
