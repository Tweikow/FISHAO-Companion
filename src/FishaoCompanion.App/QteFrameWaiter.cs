using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace FishaoCompanion.App;

// Dedicated acquisition worker only. No process-wide timer-resolution change,
// busy wait, UI blocking or queued frames. Cancellation interrupts the wait.
internal sealed class QteFrameWaiter:IDisposable
{
    private sealed class NativeTimer:WaitHandle
    {
        internal NativeTimer(SafeWaitHandle handle){SafeWaitHandle=handle;}
    }
    private readonly CancellationToken cancellation;
    private readonly NativeTimer? timer;
    private readonly WaitHandle[] handles;
    internal bool HighResolution=>timer!=null;
    internal QteFrameWaiter(CancellationToken cancellation)
    {
        this.cancellation=cancellation;
        // CREATE_WAITABLE_TIMER_HIGH_RESOLUTION, SYNCHRONIZE | TIMER_MODIFY_STATE.
        var handle=CreateWaitableTimerEx(0,null,2,0x100002);
        if(!handle.IsInvalid){timer=new NativeTimer(handle);handles=[timer,cancellation.WaitHandle];}
        else{handle.Dispose();handles=[];}
    }
    internal void Wait(double milliseconds)
    {
        cancellation.ThrowIfCancellationRequested();
        if(timer==null){if(cancellation.WaitHandle.WaitOne((int)Math.Ceiling(milliseconds)))cancellation.ThrowIfCancellationRequested();return;}
        long due=-Math.Max(1,(long)(milliseconds*10000));
        if(!SetWaitableTimer(timer.SafeWaitHandle,ref due,0,0,0,false))throw new InvalidOperationException("Cadence de capture QTE indisponible.");
        if(WaitHandle.WaitAny(handles)==1)cancellation.ThrowIfCancellationRequested();
    }
    public void Dispose()=>timer?.Dispose();
    [DllImport("kernel32.dll",EntryPoint="CreateWaitableTimerExW",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern SafeWaitHandle CreateWaitableTimerEx(nint attributes,string? name,uint flags,uint access);
    [DllImport("kernel32.dll",SetLastError=true)]
    [return:MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWaitableTimer(SafeWaitHandle timer,ref long due,int period,nint callback,nint argument,[MarshalAs(UnmanagedType.Bool)]bool resume);
}
