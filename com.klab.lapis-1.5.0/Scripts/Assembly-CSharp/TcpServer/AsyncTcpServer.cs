// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TcpServer.AsyncTcpServer
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

namespace TcpServer
{
    public class AsyncTcpServer : IDisposable
    {
        private TcpListener _listener;                                   // 0x10
        private ConcurrentDictionary<string, TcpClientState> _clients;   // 0x18
        private bool _disposed;                                          // 0x20

        // RVA: 0x1445694 / 0x144569C
        public bool IsRunning { get; private set; }                      // 0x21

        // RVA: 0x14456A8 / 0x14456B0
        public IPAddress Address { get; private set; }                   // 0x28

        // RVA: 0x14456B8 / 0x14456C0
        public int Port { get; private set; }                            // 0x30

        // RVA: 0x14456C8 / 0x14456D0
        public Encoding Encoding { get; set; }                           // 0x38

        // RVA: 0x14468B8 add / 0x144695C remove
        public event EventHandler<TcpDatagramReceivedEventArgs<byte[]>> DatagramReceived;

        // RVA: 0x1446A00 add / 0x1446AA4 remove
        public event EventHandler<TcpDatagramReceivedEventArgs<string>> PlaintextReceived;

        // RVA: 0x1446C34 add / 0x1446CD8 remove
        public event EventHandler<TcpClientConnectedEventArgs> ClientConnected;

        // RVA: 0x1446D7C add / 0x1446E20 remove
        public event EventHandler<TcpClientDisconnectedEventArgs> ClientDisconnected;

        // RVA: 0x144552C
        public AsyncTcpServer(int listenPort)
            : this(IPAddress.Any, listenPort)
        {
        }

        // RVA: 0x1445674
        public AsyncTcpServer(IPEndPoint localEP)
            : this(localEP.Address, localEP.Port)
        {
        }

        // RVA: 0x14455AC
        public AsyncTcpServer(IPAddress localIPAddress, int listenPort)
        {
            Address = localIPAddress;
            Port = listenPort;
            Encoding = Encoding.Default;
            _clients = new ConcurrentDictionary<string, TcpClientState>();
            _listener = new TcpListener(Address, Port);
        }

        // RVA: 0x14456D8
        public AsyncTcpServer Start()
        {
            Debug.Log("start server");
            return Start(10);
        }

        // RVA: 0x1445754
        public AsyncTcpServer Start(int backlog)
        {
            if (IsRunning) return this;

            IsRunning = true;
            _listener.Start(backlog);
            ContinueAcceptTcpClient(_listener);
            return this;
        }

        // RVA: 0x1445908
        public AsyncTcpServer Stop()
        {
            if (!IsRunning) return this;

            try
            {
                _listener.Stop();

                foreach (TcpClientState state in _clients.Values)
                {
                    state.TcpClient.Client.Disconnect(false);
                }

                _clients.Clear();
            }
            catch (ObjectDisposedException ex)
            {
                Debug.LogException(ex);
            }
            catch (SocketException ex)
            {
                Debug.LogException(ex);
            }

            IsRunning = false;
            return this;
        }

        // RVA: 0x14457A4
        private void ContinueAcceptTcpClient(TcpListener tcpListener)
        {
            try
            {
                tcpListener.BeginAcceptTcpClient(
                    new AsyncCallback(HandleTcpClientAccepted), tcpListener);
            }
            catch (ObjectDisposedException ex)
            {
                Debug.LogException(ex);
            }
            catch (SocketException ex)
            {
                Debug.LogException(ex);
            }
        }

        // RVA: 0x1445CCC
        private void HandleTcpClientAccepted(IAsyncResult ar)
        {
            if (!IsRunning) return;

            TcpListener tcpListener = (TcpListener)ar.AsyncState;
            TcpClient tcpClient = tcpListener.EndAcceptTcpClient(ar);

            if (!tcpClient.Connected) return;
            var state = new TcpClientState(tcpClient, new byte[tcpClient.ReceiveBufferSize],
                new SimpleProtocolFilter());
            // RVA: 0x1447E54
            _clients.AddOrUpdate(tcpClient.Client.RemoteEndPoint.ToString(), state, (key, oldValue) => state);
            RaiseClientConnected(tcpClient);
            ContinueReadBuffer(state, state.NetworkStream);
            ContinueAcceptTcpClient(tcpListener);
        }

        // RVA: 0x14461BC
        private void ContinueReadBuffer(TcpClientState internalClient, NetworkStream networkStream)
        {
            try
            {
                networkStream.BeginRead(
                    internalClient.Buffer,
                    0,
                    internalClient.Buffer.Length,
                    new AsyncCallback(HandleDatagramReceived),
                    internalClient);
            }
            catch (ObjectDisposedException ex)
            {
                Debug.LogException(ex);
            }
        }

        // RVA: 0x1446338
        private void HandleDatagramReceived(IAsyncResult ar)
        {
            if (!IsRunning) return;

            TcpClientState state = (TcpClientState)ar.AsyncState;
            if (!state.TcpClient.Connected) return;
            NetworkStream networkStream = state.NetworkStream;
            int read;
            try
            {
                read = networkStream.EndRead(ar);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                read = 0;
            }
            if (read != 0)
            {
                byte[] datagram = new byte[read];
                Array.Copy(state.Buffer, 0, datagram, 0, read);
                state.Prot.input(datagram);
                RaiseDatagramReceived(state, datagram);
                ContinueReadBuffer(state, networkStream);
                return;
            }

            _clients.TryRemove(state.TcpClient.Client.RemoteEndPoint.ToString(), out TcpClientState removed);
            RaiseClientDisconnected(state.TcpClient);
        }

        // RVA: 0x1446800
        private void RaiseDatagramReceived(TcpClientState sender, byte[] datagram)
        {
            EventHandler<TcpDatagramReceivedEventArgs<byte[]>> handler = DatagramReceived;
            if (handler != null)
            {
                handler(this, new TcpDatagramReceivedEventArgs<byte[]>(sender, datagram));
            }
        }

        // RVA: 0x1446B48
        private void RaisePlaintextReceived(TcpClientState sender, byte[] datagram)
        {
            EventHandler<TcpDatagramReceivedEventArgs<string>> handler = PlaintextReceived;
            if (handler != null)
            {
                string text = Encoding.GetString(datagram, 0, datagram.Length);
                handler(this, new TcpDatagramReceivedEventArgs<string>(sender, text));
            }
        }

        // RVA: 0x1446108
        private void RaiseClientConnected(TcpClient tcpClient)
        {
            EventHandler<TcpClientConnectedEventArgs> handler = ClientConnected;
            if (handler != null)
            {
                handler(this, new TcpClientConnectedEventArgs(tcpClient));
            }
        }

        // RVA: 0x1446768
        private void RaiseClientDisconnected(TcpClient tcpClient)
        {
            EventHandler<TcpClientDisconnectedEventArgs> handler = ClientDisconnected;
            if (handler != null)
            {
                handler(this, new TcpClientDisconnectedEventArgs(tcpClient));
            }
        }

        // RVA: 0x144703C
        private void GuardRunning()
        {
            if (!IsRunning)
            {
                throw new InvalidProgramException("This TCP server has not been started yet.");
            }
        }

        // RVA: 0x14470C0
        public void Send(TcpClient tcpClient, byte[] datagram)
        {
            GuardRunning();
            if (tcpClient == null) throw new ArgumentNullException(nameof(tcpClient));
            if (datagram == null) throw new ArgumentNullException(nameof(datagram));

            try
            {
                NetworkStream stream = tcpClient.GetStream();
                if (!stream.CanWrite) return;
                stream.BeginWrite(
                    datagram,
                    0,
                    datagram.Length,
                    new AsyncCallback(HandleDatagramWritten),
                    tcpClient);
            }
            catch (ObjectDisposedException ex)
            {
                Debug.LogException(ex);
            }
        }

        // RVA: 0x14472B8
        public void Send(TcpClient tcpClient, string datagram)
        {
            Send(tcpClient, Encoding.GetBytes(datagram));
        }

        // RVA: 0x1447308
        public void SendToAll(byte[] datagram)
        {
            GuardRunning();

            foreach (TcpClientState state in _clients.Values)
            {
                Send(state.TcpClient, datagram);
            }
        }

        // RVA: 0x144759C
        public void SendToAll(string datagram)
        {
            GuardRunning();
            SendToAll(Encoding.GetBytes(datagram));
        }

        // RVA: 0x14475E8
        private void HandleDatagramWritten(IAsyncResult ar)
        {
            try
            {
                TcpClient tcpClient = (TcpClient)ar.AsyncState;
                tcpClient.GetStream().EndWrite(ar);
            }
            catch (ObjectDisposedException ex)
            {
                Debug.LogException(ex);
            }
            catch (InvalidOperationException ex)
            {
                Debug.LogException(ex);
            }
            catch (System.IO.IOException ex)
            {
                Debug.LogException(ex);
            }
        }

        // RVA: 0x14477E4
        public void SyncSend(TcpClient tcpClient, byte[] datagram)
        {
            GuardRunning();
            if (tcpClient == null) throw new ArgumentNullException(nameof(tcpClient));
            if (datagram == null) throw new ArgumentNullException(nameof(datagram));

            try
            {
                NetworkStream stream = tcpClient.GetStream();
                if (stream.CanWrite) stream.Write(datagram, 0, datagram.Length);
            }
            catch (ObjectDisposedException ex)
            {
                Debug.LogException(ex);
            }
        }

        // RVA: 0x1447998
        public void SyncSend(TcpClient tcpClient, string datagram)
        {
            SyncSend(tcpClient, Encoding.GetBytes(datagram));
        }

        // RVA: 0x14479E8
        public void SyncSendToAll(byte[] datagram)
        {
            GuardRunning();

            foreach (TcpClientState state in _clients.Values)
            {
                SyncSend(state.TcpClient, datagram);
            }
        }

        // RVA: 0x1447C7C
        public void SyncSendToAll(string datagram)
        {
            GuardRunning();
            SyncSendToAll(Encoding.GetBytes(datagram));
        }

        // RVA: 0x1447CC8
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // RVA: 0x1447D44
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                try
                {
                    Stop();
                    _listener = null;
                }
                catch (SocketException ex)
                {
                    Debug.LogException(ex);
                }
            }

            _disposed = true;
        }
    }
}
