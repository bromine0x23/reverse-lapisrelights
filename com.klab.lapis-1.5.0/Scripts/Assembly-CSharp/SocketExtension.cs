// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AsyncResultWithTimeout / StateInfo / SocketExtension
//  来源：dump_model.json + IDA ARM64
//        AsyncResultWithTimeout: 0x198C394 / 0x198C484 / 0x198C4DC
//        StateInfo:              0x1D76E4C
//        SocketExtension:        0x17D8D10 / 0x17D8DA4 / 0x17D8F1C / 0x17D8FE4
// =============================================================================

using System;
using System.Net.Sockets;
using System.Threading;

public class AsyncResultWithTimeout : IAsyncResult
{
    private ManualResetEvent m_waitHandle;   // 0x10

    // RVA: 0x198C394
    public AsyncResultWithTimeout(AsyncCallback cb, object state)
    {
        m_waitHandle = new ManualResetEvent(false);
        this.AsyncState = state;
        this.Callback = cb;
    }

    // RVA: 0x198C41C
    public object AsyncState
    {
        get;
        private set;   // RVA: 0x198C424
    }

    // RVA: 0x198C42C
    public WaitHandle AsyncWaitHandle
    {
        get { return m_waitHandle; }
    }

    // RVA: 0x198C434
    public bool CompletedSynchronously
    {
        get { return false; }
    }

    // RVA: 0x198C43C
    public bool IsCompleted
    {
        get;
        private set;   // RVA: 0x198C444
    }

    // RVA: 0x198C450
    public AsyncCallback Callback
    {
        get;
        private set;   // RVA: 0x198C458
    }

    // RVA: 0x198C460
    public int ReceivedCount
    {
        get;
        private set;   // RVA: 0x198C468
    }

    // RVA: 0x198C470
    public bool TimedOut
    {
        get;
        private set;   // RVA: 0x198C478
    }

    // RVA: 0x198C484
    public void SetResult(int count)
    {
        IsCompleted = true;
        ReceivedCount = count;
        m_waitHandle.Set();

        if (this.Callback != null)
        {
            this.Callback(this);
        }
    }

    // RVA: 0x198C4DC
    public void SetTimeout()
    {
        TimedOut = true;
        IsCompleted = true;
        m_waitHandle.Set();
    }
}

public class StateInfo
{

    // RVA: 0x1D76E4C
    public StateInfo(AsyncResultWithTimeout result, Socket socket)
    {
        this.AsycResult = result;
        this.Socket = socket;
    }

    // RVA: 0x1D76E84
    public Socket Socket
    {
        get;
        private set;   // RVA: 0x1D76E8C
    }

    // RVA: 0x1D76E94
    public AsyncResultWithTimeout AsycResult
    {
        get;
        private set;   // RVA: 0x1D76E9C
    }

    // RVA: 0x1D76EA4
    public RegisteredWaitHandle RegisteredWaitHandle
    {
        get;
        set;   // RVA: 0x1D76EAC
    }
}

public static class SocketExtension
{
    // RVA: 0x17D8D10
    public static int EndReceive2(IAsyncResult ar)
    {
        AsyncResultWithTimeout result = (AsyncResultWithTimeout)ar;
        result.AsyncWaitHandle.Close();
        return result.ReceivedCount;
    }

    // RVA: 0x17D8DA4
    public static AsyncResultWithTimeout BeginReceive2(this Socket socket, int timeout, byte[] buffer,
        int offset, int size, SocketFlags flags, AsyncCallback callback, object state)
    {
        AsyncResultWithTimeout result = new AsyncResultWithTimeout(callback, state);
        StateInfo info = new StateInfo(result, socket);

        socket.BeginReceive(buffer, offset, size, flags, ReceiveCb, state);

        info.RegisteredWaitHandle = ThreadPool.RegisterWaitForSingleObject(
            result.AsyncWaitHandle, WatchTimeOut, info, timeout, true);

        return result;
    }

    // RVA: 0x17D8F1C
    private static void WatchTimeOut(object state, bool timeout)
    {
        StateInfo info = state as StateInfo;
        if (info == null)
        {
            return;
        }

        if (timeout)
        {
            info.AsycResult.SetTimeout();
        }

        if (info.RegisteredWaitHandle != null)
        {
            info.RegisteredWaitHandle.Unregister(info.AsycResult.AsyncWaitHandle);
        }
    }

    // RVA: 0x17D8FE4
    private static void ReceiveCb(IAsyncResult result)
    {
        StateInfo info = result.AsyncState as StateInfo;
        int count = info.Socket.EndReceive(result);
        info.AsycResult.SetResult(count);
    }
}
