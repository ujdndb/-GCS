using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using GCS_Mavlink_Base;


namespace GCS_ExComm
{
    public class Transceiver
    {

        public enum Ltype
        {
            Serial,
            TcpClient,
            UdpUnicast
        }

        private SerialTransceiver _serialTransceiver = new SerialTransceiver();

        private TCPTransceiver _tCPTransceiver = new TCPTransceiver();

        private UDPTransceiver _uDPTransceiver = new UDPTransceiver();

        private Ltype _linkType = Ltype.Serial;

        public bool ConnStatus => _linkType switch
        {
            Ltype.Serial => _serialTransceiver.IsConnect,
            Ltype.TcpClient => _tCPTransceiver.IsConnect,
            Ltype.UdpUnicast => _uDPTransceiver.IsConnect,
            _ => false,
        };

        public Ltype LinkType => _linkType;

        public string PortName => _serialTransceiver.PortName;

        public int BaudRate => _serialTransceiver.BaudRate;

        public string TcpRemoteIp => _tCPTransceiver.TcpRemoteIp;

        public int TcpRemotePort => _tCPTransceiver.TcpRemotePort;

        public string UdpLocalIp => _uDPTransceiver.UdpLocalIp;

        public int UdpLocalPort => _uDPTransceiver.UdpLocalPort;

        public string UdpRemoteIp => _uDPTransceiver.UdpRemoteIp;

        public int UdpRemotePort => _uDPTransceiver.UdpRemotePort;

        public void Connect(string portName, int baudRate)
        {
            if (!ConnStatus)
            {
                try
                {
                    _serialTransceiver.Connect(portName, baudRate);
                    _linkType = Ltype.Serial;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public void Connect(int port, string host)
        {
            if (!ConnStatus)
            {
                try
                {
                    _tCPTransceiver.Connect(host, port);
                    _linkType = Ltype.TcpClient;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public void Connect(string remoteAddress, int remotePort, int localPort, string localAddress)
        {
            if (!ConnStatus)
            {
                try
                {
                    _uDPTransceiver.Connect(remoteAddress, remotePort, localPort, localAddress);
                    _linkType = Ltype.UdpUnicast;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public void Close()
        {
            if (ConnStatus)
            {
                switch (_linkType)
                {
                    case Ltype.Serial:
                        _serialTransceiver.Disconnect();
                        break;
                    case Ltype.TcpClient:
                        _tCPTransceiver.Disconnect();
                        break;
                    case Ltype.UdpUnicast:
                        _uDPTransceiver.Disconnect();
                        break;
                }
            }
        }

        public Stream Data()
        {
            if (ConnStatus)
            {
                return _linkType switch
                {
                    Ltype.Serial => _serialTransceiver.ReceiveData(),
                    Ltype.TcpClient => _tCPTransceiver.ReceiveData(),
                    Ltype.UdpUnicast => _uDPTransceiver.ReceiveData(),
                    _ => null,
                };
            }

            return null;
        }

        public void Write(byte[] data)
        {
            if (ConnStatus)
            {
                switch (_linkType)
                {
                    case Ltype.Serial:
                        _serialTransceiver.SendData(data);
                        break;
                    case Ltype.TcpClient:
                        _tCPTransceiver.SendData(data);
                        break;
                    case Ltype.UdpUnicast:
                        _uDPTransceiver.SendData(data);
                        break;
                }
            }
        }
    }
}


