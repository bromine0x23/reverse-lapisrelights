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
    private object m_asyncState;             // 0x18
    private bool m_isCompleted;              // 0x20
    private AsyncCallback m_callback;        // 0x28
    private int m_receivedCount;             // 0x30
    private bool m_timedOut;                 // 0x34

    // RVA: 0x198C394
    public AsyncResultWithTimeout(AsyncCallback cb, object state)
    {
        m_waitHandle = new ManualResetEvent(false);
        m_asyncState = state;
        m_callback = cb;
    }

    // RVA: 0x198C41C
    public object AsyncState
    {
        get { return m_asyncState; }
        private set { m_asyncState = value; }   // RVA: 0x198C424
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
        get { return m_isCompleted; }
        private set { m_isCompleted = value; }   // RVA: 0x198C444
    }

    // RVA: 0x198C450
    public AsyncCallback Callback
    {
        get { return m_callback; }
        private set { m_callback = value; }   // RVA: 0x198C458
    }

    // RVA: 0x198C460
    public int ReceivedCount
    {
        get { return m_receivedCount; }
        private set { m_receivedCount = value; }   // RVA: 0x198C468
    }

    // RVA: 0x198C470
    public bool TimedOut
    {
        get { return m_timedOut; }
        private set { m_timedOut = value; }   // RVA: 0x198C478
    }

    // RVA: 0x198C484
    public void SetResult(int count)
    {
        IsCompleted = true;
        ReceivedCount = count;
        m_waitHandle.Set();

        if (m_callback != null)
        {
            m_callback(this);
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
    private Socket m_socket;                            // 0x10
    private AsyncResultWithTimeout m_asycResult;        // 0x18
    private RegisteredWaitHandle m_registeredWaitHandle; // 0x20

    // RVA: 0x1D76E4C
    public StateInfo(AsyncResultWithTimeout result, Socket socket)
    {
        m_asycResult = result;
        m_socket = socket;
    }

    // RVA: 0x1D76E84
    public Socket Socket
    {
        get { return m_socket; }
        private set { m_socket = value; }   // RVA: 0x1D76E8C
    }

    // RVA: 0x1D76E94
    public AsyncResultWithTimeout AsycResult
    {
        get { return m_asycResult; }
        private set { m_asycResult = value; }   // RVA: 0x1D76E9C
    }

    // RVA: 0x1D76EA4
    public RegisteredWaitHandle RegisteredWaitHandle
    {
        get { return m_registeredWaitHandle; }
        set { m_registeredWaitHandle = value; }   // RVA: 0x1D76EAC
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
    public static AsyncResultWithTimeout BeginReceive2(Socket socket, int timeout, byte[] buffer,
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
