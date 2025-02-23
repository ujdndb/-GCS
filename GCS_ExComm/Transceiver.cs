using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using GCS_Mavlink_Base;

using System;
using System.IO;

//#nullable disable
namespace GCS_ExComm
{
    public class Transceiver
    {
        private SerialTransceiver _serialTransceiver = new SerialTransceiver();
        private TCPTransceiver _tCPTransceiver = new TCPTransceiver();
        private UDPTransceiver _uDPTransceiver = new UDPTransceiver();
        private Transceiver.Ltype _linkType = Transceiver.Ltype.Serial;

        public void Connect(string portName, int baudRate)
        {
            if (this.ConnStatus)
                return;
            try
            {
                this._serialTransceiver.Connect(portName, baudRate);
                this._linkType = Transceiver.Ltype.Serial;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Connect(int port, string host)
        {
            if (this.ConnStatus)
                return;
            try
            {
                this._tCPTransceiver.Connect(host, port);
                this._linkType = Transceiver.Ltype.TcpClient;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Connect(string remoteAddress, int remotePort, int localPort, string localAddress)
        {
            if (this.ConnStatus)
                return;
            try
            {
                this._uDPTransceiver.Connect(remoteAddress, remotePort, localPort, localAddress);
                this._linkType = Transceiver.Ltype.UdpUnicast;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ConnStatus
        {
            get
            {
                switch (this._linkType)
                {
                    case Transceiver.Ltype.Serial:
                        return this._serialTransceiver.IsConnect;
                    case Transceiver.Ltype.TcpClient:
                        return this._tCPTransceiver.IsConnect;
                    case Transceiver.Ltype.UdpUnicast:
                        return this._uDPTransceiver.IsConnect;
                    default:
                        return false;
                }
            }
        }

        public void Close()
        {
            if (!this.ConnStatus)
                return;
            switch (this._linkType)
            {
                case Transceiver.Ltype.Serial:
                    this._serialTransceiver.Disconnect();
                    break;
                case Transceiver.Ltype.TcpClient:
                    this._tCPTransceiver.Disconnect();
                    break;
                case Transceiver.Ltype.UdpUnicast:
                    this._uDPTransceiver.Disconnect();
                    break;
            }
        }

        public Transceiver.Ltype LinkType => this._linkType;

        public Stream Data()
        {
            if (!this.ConnStatus)
                return (Stream)null;
            switch (this._linkType)
            {
                case Transceiver.Ltype.Serial:
                    return this._serialTransceiver.ReceiveData();
                case Transceiver.Ltype.TcpClient:
                    return this._tCPTransceiver.ReceiveData();
                case Transceiver.Ltype.UdpUnicast:
                    return this._uDPTransceiver.ReceiveData();
                default:
                    return (Stream)null;
            }
        }

        public void Write(byte[] data)
        {
            if (!this.ConnStatus)
                return;
            switch (this._linkType)
            {
                case Transceiver.Ltype.Serial:
                    this._serialTransceiver.SendData(data);
                    break;
                case Transceiver.Ltype.TcpClient:
                    this._tCPTransceiver.SendData(data);
                    break;
                case Transceiver.Ltype.UdpUnicast:
                    this._uDPTransceiver.SendData(data);
                    break;
            }
        }

        public string PortName => this._serialTransceiver.PortName;

        public int BaudRate => this._serialTransceiver.BaudRate;

        public string TcpRemoteIp => this._tCPTransceiver.TcpRemoteIp;

        public int TcpRemotePort => this._tCPTransceiver.TcpRemotePort;

        public string UdpLocalIp => this._uDPTransceiver.UdpLocalIp;

        public int UdpLocalPort => this._uDPTransceiver.UdpLocalPort;

        public string UdpRemoteIp => this._uDPTransceiver.UdpRemoteIp;

        public int UdpRemotePort => this._uDPTransceiver.UdpRemotePort;

        public enum Ltype
        {
            Serial,
            TcpClient,
            UdpUnicast,
        }
    }
}


//namespace GCS_ExComm
//{
//    public class Transceiver
//    {

//        public enum Ltype
//        {
//            Serial,
//            TcpClient,
//            UdpUnicast
//        }

//        private SerialTransceiver _serialTransceiver = new SerialTransceiver();

//        private TCPTransceiver _tCPTransceiver = new TCPTransceiver();

//        private UDPTransceiver _uDPTransceiver = new UDPTransceiver();

//        private Ltype _linkType = Ltype.Serial;

//        public bool ConnStatus => _linkType switch
//        {
//            Ltype.Serial => _serialTransceiver.IsConnect,
//            Ltype.TcpClient => _tCPTransceiver.IsConnect,
//            Ltype.UdpUnicast => _uDPTransceiver.IsConnect,
//            _ => false,
//        };

//        public Ltype LinkType => _linkType;

//        public string PortName => _serialTransceiver.PortName;

//        public int BaudRate => _serialTransceiver.BaudRate;

//        public string TcpRemoteIp => _tCPTransceiver.TcpRemoteIp;

//        public int TcpRemotePort => _tCPTransceiver.TcpRemotePort;

//        public string UdpLocalIp => _uDPTransceiver.UdpLocalIp;

//        public int UdpLocalPort => _uDPTransceiver.UdpLocalPort;

//        public string UdpRemoteIp => _uDPTransceiver.UdpRemoteIp;

//        public int UdpRemotePort => _uDPTransceiver.UdpRemotePort;

//        public void Connect(string portName, int baudRate)
//        {
//            if (!ConnStatus)
//            {
//                try
//                {
//                    _serialTransceiver.Connect(portName, baudRate);
//                    _linkType = Ltype.Serial;
//                }
//                catch (Exception ex)
//                {
//                    throw ex;
//                }
//            }
//        }

//        public void Connect(int port, string host)
//        {
//            if (!ConnStatus)
//            {
//                try
//                {
//                    _tCPTransceiver.Connect(host, port);
//                    _linkType = Ltype.TcpClient;
//                }
//                catch (Exception ex)
//                {
//                    throw ex;
//                }
//            }
//        }

//        public void Connect(string remoteAddress, int remotePort, int localPort, string localAddress)
//        {
//            if (!ConnStatus)
//            {
//                try
//                {
//                    _uDPTransceiver.Connect(remoteAddress, remotePort, localPort, localAddress);
//                    _linkType = Ltype.UdpUnicast;
//                }
//                catch (Exception ex)
//                {
//                    throw ex;
//                }
//            }
//        }

//        public void Close()
//        {
//            if (ConnStatus)
//            {
//                switch (_linkType)
//                {
//                    case Ltype.Serial:
//                        _serialTransceiver.Disconnect();
//                        break;
//                    case Ltype.TcpClient:
//                        _tCPTransceiver.Disconnect();
//                        break;
//                    case Ltype.UdpUnicast:
//                        _uDPTransceiver.Disconnect();
//                        break;
//                }
//            }
//        }

//        public Stream Data()
//        {
//            if (ConnStatus)
//            {
//                return _linkType switch
//                {
//                    Ltype.Serial => _serialTransceiver.ReceiveData(),
//                    Ltype.TcpClient => _tCPTransceiver.ReceiveData(),
//                    Ltype.UdpUnicast => _uDPTransceiver.ReceiveData(),
//                    _ => null,
//                };
//            }

//            return null;
//        }

//        public void Write(byte[] data)
//        {
//            if (ConnStatus)
//            {
//                switch (_linkType)
//                {
//                    case Ltype.Serial:
//                        _serialTransceiver.SendData(data);
//                        break;
//                    case Ltype.TcpClient:
//                        _tCPTransceiver.SendData(data);
//                        break;
//                    case Ltype.UdpUnicast:
//                        _uDPTransceiver.SendData(data);
//                        break;
//                }
//            }
//        }
//    }
//}


