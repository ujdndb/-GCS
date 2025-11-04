using GCS_Mavlink_Comm;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.IO;
using System.Net;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Net.Sockets;
using static GCS_Mavlink_Comm.CabinetComm;
namespace GCS_Manger
{
    public partial class CommConnect : UIForm
    {
        private MavlinkComm _mavlinkComm;
        public TcpServerTransceiver _tcpServerTransceiver = null;
        private byte[] buffer = new byte[1024];
        private int bytesRead = 0;

        //保存配置信息
        private Config _config = new Config(Directory.GetCurrentDirectory() + "\\data\\Config\\", "Comm.ini");
        TcpServerTransceiver server = new TcpServerTransceiver();
        public CommConnect(MavlinkComm mavlinkComm)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            _mavlinkComm = mavlinkComm;
        }

        private void CommConnect_Load(object sender, EventArgs e)
        {
            float dpiScaleFactor;
            using (Graphics graphics = this.CreateGraphics()) dpiScaleFactor = graphics.DpiX / 96.0f;
            this.titleHeight = (int)(this.titleHeight * dpiScaleFactor);

            _milliTimer.OpenTimer(_milliTimer, 100, TimerTick);

            //初始化通讯
            PX4Comm_Load();
            OffboardComm_Load();
            RTKComm_Load();
            RTK_Load();
            AppServerComm_Load();
            CabinetComm_Load();
            TakeoffCabinetComm_Load();
        }

        /*******************************************初始化函数******************************/
        private void PX4Comm_Load()
        {
            //串口初始化
            cb_ConnectType.SelectedIndex = 0;
            string[] ports = SerialPort.GetPortNames();
            cb_uavSerialPort.Items.AddRange(ports);
            cb_uavSerialPort.SelectedIndex = 0;
            cb_uavSerialBaud.SelectedIndex = 0;

            cb_uavSerialPort.SelectedItem = _config.ConfigRd("px4_Serial", "Port");
            cb_uavSerialBaud.SelectedItem = _config.ConfigRd("px4_Serial", "Baud");
            

            decimal _tempPort;
            // TCP预初始化
            tb_uavRemoteIP.Text = _config.ConfigRd("px4_Tcp", "ServerIP");
            if (Decimal.TryParse(_config.ConfigRd("px4_Tcp", "ServerPort"), out _tempPort)) tb_uavTeleport.Text = _tempPort.ToString();
            // UDP预初始化
            tb_uavLocalIP.Text = _config.ConfigRd("px4_Udp", "LocalIP");
            if (Decimal.TryParse(_config.ConfigRd("px4_Udp", "LocalPort"), out _tempPort)) tb_uavLocalPort.Text = _tempPort.ToString();
            tb_uavAimIP.Text = _config.ConfigRd("px4_Udp", "RemoteIP");
            if (Decimal.TryParse(_config.ConfigRd("px4_Udp", "RemotePort"), out _tempPort)) tb_uavAimPort.Text = _tempPort.ToString();

            cb_ConnectType.SelectedIndex = (int)_mavlinkComm.PX4.LinkType;

            if (_mavlinkComm.PX4.ConnStatus)        //处于连接状态
            {
                cb_ConnectType.Enabled = false;
                bt_PX4Connect.Text = "连接成功";
                bt_PX4Connect.FillColor = Color.FromArgb(80, 160, 255);
                bt_PX4Connect.FillColor2 = Color.FromArgb(80, 160, 255);

                switch ((int)_mavlinkComm.PX4.LinkType)
                {
                    case 0:     // 串口
                        {
                            cb_uavSerialPort.SelectedIndex = cb_uavSerialPort.FindStringExact(_mavlinkComm.PX4.PortName);
                            cb_uavSerialBaud.Text = _mavlinkComm.PX4.BaudRate.ToString();

                        }
                        break;
                    case 1:     // tcp
                        {
                            tb_uavRemoteIP.Text = _mavlinkComm.PX4.TcpRemoteIp;
                            tb_uavTeleport.Text = _mavlinkComm.PX4.TcpRemotePort.ToString();
                        }
                        break;
                    case 2:     // udp
                        {
                            tb_uavLocalIP.Text = _mavlinkComm.PX4.UdpLocalIp;
                            tb_uavLocalPort.Text = _mavlinkComm.PX4.UdpLocalPort.ToString();
                            tb_uavAimIP.Text = _mavlinkComm.PX4.UdpRemoteIp;
                            tb_uavAimPort.Text = _mavlinkComm.PX4.UdpRemotePort.ToString();
                        }
                        break;
                    default:
                        break;
                }
            }
            else
            {
                bt_PX4Connect.FillColor = Color.FromArgb(0, 84, 140);
                bt_PX4Connect.FillColor2 = Color.Black;
                bt_PX4Connect.Text = "连 接";
            }
        }

        private void OffboardComm_Load()
        {
            //串口初始化
            string[] ports = SerialPort.GetPortNames();
            cb_OffboardPort.Items.AddRange(ports);
            cb_OffboardPort.SelectedIndex = 0;
            cb_OffboardBauds.SelectedIndex = 0;

            cb_OffboardPort.SelectedItem = _config.ConfigRd("Offboard_Serial", "Port");
            cb_OffboardBauds.SelectedItem = _config.ConfigRd("Offboard_Serial", "Baud");


            decimal _tempPort;
            // TCP预初始化
            tb_Offboard_TCPIP.Text = _config.ConfigRd("Offboard_Tcp", "ServerIP");
            if (Decimal.TryParse(_config.ConfigRd("Offboard_Tcp", "ServerPort"), out _tempPort)) tb_Offboard_TCPPort.Text = _tempPort.ToString();
            // UDP预初始化
            tb_Offboard_UDPLocalIP.Text = _config.ConfigRd("Offboard_Udp", "LocalIP");
            if (Decimal.TryParse(_config.ConfigRd("Offboard_Udp", "LocalPort"), out _tempPort)) tb_Offboard_UDPLocalPort.Text = _tempPort.ToString();
            tb_Offboard_UDPAimIP.Text = _config.ConfigRd("Offboard_Udp", "RemoteIP");
            if (Decimal.TryParse(_config.ConfigRd("Offboard_Udp", "RemotePort"), out _tempPort)) tb_Offboard_UDPAimPort.Text = _tempPort.ToString();

            cb_OffboardType.SelectedIndex = (int)_mavlinkComm.Offboard.LinkType;

            if (_mavlinkComm.Offboard.ConnStatus)        //处于连接状态
            {
                cb_OffboardType.Enabled = false;
                bt_OffboardConnect.Text = "连接成功";
                bt_OffboardConnect.FillColor = Color.FromArgb(80, 160, 255);
                bt_OffboardConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                switch ((int)_mavlinkComm.Offboard.LinkType)
                {
                    case 0:     // 串口
                        {
                            cb_OffboardPort.SelectedIndex = cb_uavSerialPort.FindStringExact(_mavlinkComm.Offboard.PortName);
                            cb_OffboardBauds.Text = _mavlinkComm.Offboard.BaudRate.ToString();

                        }
                        break;
                    case 1:     // tcp
                        {
                            tb_Offboard_TCPIP.Text = _mavlinkComm.Offboard.TcpRemoteIp;
                            tb_Offboard_TCPPort.Text = _mavlinkComm.Offboard.TcpRemotePort.ToString();
                        }
                        break;
                    case 2:     // udp
                        {
                            tb_Offboard_UDPLocalIP.Text = _mavlinkComm.Offboard.UdpLocalIp;
                            tb_Offboard_UDPLocalPort.Text = _mavlinkComm.Offboard.UdpLocalPort.ToString();
                            tb_Offboard_UDPAimIP.Text = _mavlinkComm.Offboard.UdpRemoteIp;
                            tb_Offboard_UDPAimPort.Text = _mavlinkComm.Offboard.UdpRemotePort.ToString();
                        }
                        break;
                    default:
                        break;
                }
            }
            else
            {
                bt_OffboardConnect.FillColor = Color.FromArgb(0, 84, 140);
                bt_OffboardConnect.FillColor2 = Color.Black;
                bt_OffboardConnect.Text = "连 接";
            }
        }

        private void RTKComm_Load()
        {
            //串口初始化
            cb_RTKComType_in.SelectedIndex = 0;
            string[] ports = SerialPort.GetPortNames();
            RTK_ComPort_in.Items.AddRange(ports);
            RTK_ComPort_in.SelectedIndex = 0;
            RTK_Combaud_in.SelectedIndex = 0;
            RTK_ComPort_in.SelectedItem = _config.ConfigRd("RTKComm_Serial_in", "Port_in");
            RTK_Combaud_in.SelectedItem = _config.ConfigRd("RTKComm_Serial_in", "Baud_in");

            cb_RTKComType_out.SelectedIndex = 0;
            RTK_ComPort_out.Items.AddRange(ports);
            RTK_ComPort_out.SelectedIndex = 0;
            RTK_Combaud_out.SelectedIndex = 0;
            RTK_ComPort_out.SelectedItem = _config.ConfigRd("RTKComm_Serial_out", "Port_out");
            RTK_Combaud_out.SelectedItem = _config.ConfigRd("RTKComm_Serial_out", "Baud_out");


            decimal _tempPort;
            // TCP预初始化
            RTK_TCPIP_in.Text = _config.ConfigRd("RTK_Tcp_in", "ServerIP_in");
            if (Decimal.TryParse(_config.ConfigRd("RTK_Tcp_in", "ServerPort_in"), out _tempPort)) RTK_TCPPort_in.Text = _tempPort.ToString();

            RTK_TCPIP_out.Text = _config.ConfigRd("RTK_Tcp_out", "ServerIP");
            if (Decimal.TryParse(_config.ConfigRd("RTK_Tcp_out", "ServerPort"), out _tempPort)) RTK_TCPPort_out.Text = _tempPort.ToString();
            // UDP预初始化
            RTK_UDPLocalIP_in.Text = _config.ConfigRd("RTK_Udp_in", "LocalIP_in");
            if (Decimal.TryParse(_config.ConfigRd("RTK_Udp_in", "LocalPort_in"), out _tempPort)) RTK_UDPLocalPort_in.Text = _tempPort.ToString();
            RTK_UDPAimIP_in.Text = _config.ConfigRd("RTK_Udp_in", "RemoteIP_in");
            if (Decimal.TryParse(_config.ConfigRd("RTK_Udp_in", "RemotePort_in"), out _tempPort)) RTK_UDPAimPort_in.Text = _tempPort.ToString();

            RTK_UDPLocalIP_out.Text = _config.ConfigRd("RTK_Udp_out", "LocalIP_out");
            if (Decimal.TryParse(_config.ConfigRd("RTK_Udp_out", "LocalPort_out"), out _tempPort)) RTK_UDPLocalPort_out.Text = _tempPort.ToString();
            RTK_UDPAimIP_out.Text = _config.ConfigRd("RTK_Udp_out", "RemoteIP_out");
            if (Decimal.TryParse(_config.ConfigRd("RTK_Udp_out", "RemotePort_out"), out _tempPort)) RTK_UDPAimPort_out.Text = _tempPort.ToString();

            cb_RTKComType_in.SelectedIndex = (int)_mavlinkComm.RTKCommIn.LinkType;

            if (_mavlinkComm.RTKCommIn.ConnStatus)        //处于连接状态
            {
                cb_RTKComType_in.Enabled = false;
                bt_RTKConnect_in.Text = "连接成功";
                bt_RTKConnect_in.FillColor = Color.FromArgb(80, 160, 255);
                bt_RTKConnect_in.FillColor2 = Color.FromArgb(80, 160, 255);

                switch ((int)_mavlinkComm.RTKCommIn.LinkType)
                {
                    case 0:     // 串口
                        {
                            RTK_ComPort_in.SelectedIndex = cb_uavSerialPort.FindStringExact(_mavlinkComm.RTKCommIn.PortName);
                            RTK_Combaud_in.Text = _mavlinkComm.RTKCommIn.BaudRate.ToString();

                        }
                        break;
                    case 1:     // tcp
                        {
                            RTK_TCPIP_in.Text = _mavlinkComm.RTKCommIn.TcpRemoteIp;
                            RTK_TCPPort_in.Text = _mavlinkComm.RTKCommIn.TcpRemotePort.ToString();
                        }
                        break;
                    case 2:     // udp
                        {
                            RTK_UDPLocalIP_in.Text = _mavlinkComm.RTKCommIn.UdpLocalIp;
                            RTK_UDPLocalPort_in.Text = _mavlinkComm.RTKCommIn.UdpLocalPort.ToString();
                            RTK_UDPAimIP_in.Text = _mavlinkComm.RTKCommIn.UdpRemoteIp;
                            RTK_UDPAimPort_in.Text = _mavlinkComm.RTKCommIn.UdpRemotePort.ToString();
                        }
                        break;
                    default:
                        break;
                }
            }
            else
            {
                bt_RTKConnect_in.FillColor = Color.FromArgb(0, 84, 140);
                bt_RTKConnect_in.FillColor2 = Color.Black;
                bt_RTKConnect_in.Text = "输 入";
            }

            cb_RTKComType_out.SelectedIndex = (int)_mavlinkComm.RTKCommOut.LinkType;

            if (_mavlinkComm.RTKCommOut.ConnStatus)        //处于连接状态
            {
                cb_RTKComType_out.Enabled = false;
                bt_RTKConnect_out.Text = "连接成功";
                bt_RTKConnect_out.FillColor = Color.FromArgb(80, 160, 255);
                bt_RTKConnect_out.FillColor2 = Color.FromArgb(80, 160, 255);

                switch ((int)_mavlinkComm.RTKCommOut.LinkType)
                {
                    case 0:     // 串口
                        {
                            RTK_ComPort_out.SelectedIndex = cb_uavSerialPort.FindStringExact(_mavlinkComm.RTKCommOut.PortName);
                            RTK_Combaud_out.Text = _mavlinkComm.RTKCommOut.BaudRate.ToString();

                        }
                        break;
                    case 1:     // tcp
                        {
                            RTK_TCPIP_out.Text = _mavlinkComm.RTKCommOut.TcpRemoteIp;
                            RTK_TCPPort_out.Text = _mavlinkComm.RTKCommOut.TcpRemotePort.ToString();
                        }
                        break;
                    case 2:     // udp
                        {
                            RTK_UDPLocalIP_out.Text = _mavlinkComm.RTKCommOut.UdpLocalIp;
                            RTK_UDPLocalPort_out.Text = _mavlinkComm.RTKCommOut.UdpLocalPort.ToString();
                            RTK_UDPAimIP_out.Text = _mavlinkComm.RTKCommOut.UdpRemoteIp;
                            RTK_UDPAimPort_out.Text = _mavlinkComm.RTKCommOut.UdpRemotePort.ToString();
                        }
                        break;
                    default:
                        break;
                }
            }
            else
            {
                bt_RTKConnect_out.FillColor = Color.FromArgb(0, 84, 140);
                bt_RTKConnect_out.FillColor2 = Color.Black;
                bt_RTKConnect_out.Text = "输 出";
            }
        }

        private void RTK_Load()
        {
            //串口初始化
            cb_RTK_Type.SelectedIndex = 0;
            string[] ports = SerialPort.GetPortNames();
            cb_RTK_port.Items.AddRange(ports);
            cb_RTK_port.SelectedIndex = 0;
            cb_RTK_baud.SelectedIndex = 0;

            cb_RTK_port.SelectedItem = _config.ConfigRd("rtk_Serial", "Port");
            cb_RTK_baud.SelectedItem = _config.ConfigRd("rtk_Serial", "Baud");


            decimal _tempPort;
            // TCP预初始化
            tb_RTKTcp_Ip.Text = _config.ConfigRd("rtk_Tcp", "ServerIP");
            if (Decimal.TryParse(_config.ConfigRd("rtk_Tcp", "ServerPort"), out _tempPort)) tb_RTKTcp_Port.Text = _tempPort.ToString();
            // UDP预初始化
            tb_RTKUdp_LoadIp.Text = _config.ConfigRd("rtk_Udp", "LocalIP");
            if (Decimal.TryParse(_config.ConfigRd("rtk_Udp", "LocalPort"), out _tempPort)) tb_RTKUdp_LoadPort.Text = _tempPort.ToString();
            tb_RTKUdp_AimIp.Text = _config.ConfigRd("rtk_Udp", "RemoteIP");
            if (Decimal.TryParse(_config.ConfigRd("rtk_Udp", "RemotePort"), out _tempPort)) tb_RTKUdp_AimPort.Text = _tempPort.ToString();

            cb_RTK_Type.SelectedIndex = (int)_mavlinkComm.RTKComm.LinkType;

            if (_mavlinkComm.RTKComm.ConnStatus)        //处于连接状态
            {
                cb_RTK_Type.Enabled = false;
                bt_RTk_connect.Text = "连接成功";
                bt_RTk_connect.FillColor = Color.FromArgb(80, 160, 255);
                bt_RTk_connect.FillColor2 = Color.FromArgb(80, 160, 255);

                switch ((int)_mavlinkComm.PX4.LinkType)
                {
                    case 0:     // 串口
                        {
                            cb_RTK_port.SelectedIndex = cb_uavSerialPort.FindStringExact(_mavlinkComm.RTKComm.PortName);
                            cb_RTK_baud.Text = _mavlinkComm.RTKComm.BaudRate.ToString();

                        }
                        break;
                    case 1:     // tcp
                        {
                            tb_RTKTcp_Ip.Text = _mavlinkComm.RTKComm.TcpRemoteIp;
                            tb_RTKTcp_Port.Text = _mavlinkComm.RTKComm.TcpRemotePort.ToString();
                        }
                        break;
                    case 2:     // udp
                        {
                            tb_RTKUdp_LoadIp.Text = _mavlinkComm.RTKComm.UdpLocalIp;
                            tb_RTKUdp_LoadPort.Text = _mavlinkComm.RTKComm.UdpLocalPort.ToString();
                            tb_RTKUdp_AimIp.Text = _mavlinkComm.RTKComm.UdpRemoteIp;
                            tb_RTKUdp_AimPort.Text = _mavlinkComm.RTKComm.UdpRemotePort.ToString();
                        }
                        break;
                    default:
                        break;
                }
            }
            else
            {
                bt_RTk_connect.FillColor = Color.FromArgb(0, 84, 140);
                bt_RTk_connect.FillColor2 = Color.Black;
                bt_RTk_connect.Text = "连 接";
            }
        }

        private void AppServerComm_Load()
        {
            tb_App_URL.Text = _config.ConfigRd("AppServer_WS", "URL");

            if (_mavlinkComm.AppServerComm.ConnStatus) //处于连接状态 状态信息待定
            {
                bt_AppServerConnect.Text = "连接成功";
                bt_AppServerConnect.FillColor = Color.FromArgb(80, 160, 255);
                bt_AppServerConnect.FillColor2 = Color.FromArgb(80, 160, 255);
                //tb_App_URL.Text = _additionalCommunicationManager._webSocket.Options.//获取URL，显示在界面上，接口待寻找

            }
            else
            {
                bt_AppServerConnect.FillColor = Color.FromArgb(0, 84, 140);
                bt_AppServerConnect.FillColor2 = Color.Black;
                bt_AppServerConnect.Text = "连 接";
            }
        }
       
        private void CabinetComm_Load()
        {
            //串口初始化
            string[] ports = SerialPort.GetPortNames();
            cb_Cabinet_Port.Items.AddRange(ports);
            cb_Cabinet_Port.SelectedIndex = 0;
            cb_Cabinet_Port.SelectedIndex = 0;

            cb_Cabinet_Port.SelectedItem = _config.ConfigRd("Cabinet_Serial", "Port");
            cb_Cabinet_Bauds.SelectedItem = _config.ConfigRd("Cabinet_Serial", "Baud");


            decimal _tempPort;
            // TCP预初始化
            tb_Cabinet_TCPIP.Text = _config.ConfigRd("Cabinet_Tcp", "ServerIP");
            if (Decimal.TryParse(_config.ConfigRd("Cabinet_Tcp", "ServerPort"), out _tempPort)) tb_Cabinet_TCPPort.Text = _tempPort.ToString();
            // UDP预初始化
            tb_Cabinet_UDPLocalIP.Text = _config.ConfigRd("Cabinet_Udp", "LocalIP");
            if (Decimal.TryParse(_config.ConfigRd("Cabinet_Udp", "LocalPort"), out _tempPort)) tb_Cabinet_UDPLocalPort.Text = _tempPort.ToString();
            tb_Cabinet_UDPAimIP.Text = _config.ConfigRd("Cabinet_Udp", "RemoteIP");
            if (Decimal.TryParse(_config.ConfigRd("Cabinet_Udp", "RemotePort"), out _tempPort)) tb_Cabinet_UDPAimPort.Text = _tempPort.ToString();

            cb_LandCabinetType.SelectedIndex = (int)_mavlinkComm.CabinetComm.LinkType;

            if (_mavlinkComm.CabinetComm.ConnStatus)        //处于连接状态
            {
                cb_LandCabinetType.Enabled = false;
                bt_LandCabinetConnect.Text = "连接成功";
                bt_LandCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                bt_LandCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                switch ((int)_mavlinkComm.CabinetComm.LinkType)
                {
                    case 0:     // 串口
                        {
                            cb_Cabinet_Port.SelectedIndex = cb_uavSerialPort.FindStringExact(_mavlinkComm.CabinetComm.PortName);
                            cb_Cabinet_Bauds.Text = _mavlinkComm.CabinetComm.BaudRate.ToString();

                        }
                        break;
                    case 1:     // tcp
                        {
                            tb_Cabinet_TCPIP.Text = _mavlinkComm.CabinetComm.TcpRemoteIp;
                            tb_Cabinet_TCPPort.Text = _mavlinkComm.CabinetComm.TcpRemotePort.ToString();
                        }
                        break;
                    case 2:     // udp
                        {
                            tb_Cabinet_UDPLocalIP.Text = _mavlinkComm.CabinetComm.UdpLocalIp;
                            tb_Cabinet_UDPLocalPort.Text = _mavlinkComm.CabinetComm.UdpLocalPort.ToString();
                            tb_Cabinet_UDPAimIP.Text = _mavlinkComm.CabinetComm.UdpRemoteIp;
                            tb_Cabinet_UDPAimPort.Text = _mavlinkComm.CabinetComm.UdpRemotePort.ToString();
                        }
                        break;
                    default:
                        break;
                }
            }
            else
            {
                bt_LandCabinetConnect.FillColor = Color.FromArgb(0, 84, 140);
                bt_LandCabinetConnect.FillColor2 = Color.Black;
                bt_LandCabinetConnect.Text = "连 接";
            }

        }
        //起飞柜链接初始化
        private void TakeoffCabinetComm_Load()
        {
            //串口初始化
            string[] ports = SerialPort.GetPortNames();
            cb_TakeoffCabinet_Port.Items.AddRange(ports);
            cb_TakeoffCabinet_Port.SelectedIndex = 0;
            cb_TakeoffCabinet_Port.SelectedIndex = 0;

            cb_TakeoffCabinet_Port.SelectedItem = _config.ConfigRd("Cabinet_Serial", "Port");
            cb_TakeoffCabinet_Bauds.SelectedItem = _config.ConfigRd("Cabinet_Serial", "Baud");


            decimal _tempPort;
            // TCP预初始化
            tb_TakeoffCabinet_TCPIP.Text = _config.ConfigRd("Cabinet_Tcp", "ServerIP");
            if (Decimal.TryParse(_config.ConfigRd("Cabinet_Tcp", "ServerPort"), out _tempPort)) tb_TakeoffCabinet_TCPPort.Text = _tempPort.ToString();
            // UDP预初始化
            tb_TakeoffCabinet_UDPLocalIP.Text = _config.ConfigRd("Cabinet_Udp", "LocalIP");
            if (Decimal.TryParse(_config.ConfigRd("Cabinet_Udp", "LocalPort"), out _tempPort)) tb_TakeoffCabinet_UDPLocalPort.Text = _tempPort.ToString();
            tb_TakeoffCabinet_UDPAimIP.Text = _config.ConfigRd("Cabinet_Udp", "RemoteIP");
            if (Decimal.TryParse(_config.ConfigRd("Cabinet_Udp", "RemotePort"), out _tempPort)) tb_TakeoffCabinet_UDPAimPort.Text = _tempPort.ToString();

            cb_TakeoffCabinetType.SelectedIndex = (int)_mavlinkComm.TakeoffCabinetComm.LinkType;

            if (_mavlinkComm.TakeoffCabinetComm.ConnStatus)        //处于连接状态
            {
                cb_TakeoffCabinetType.Enabled = false;
                bt_TakeoffCabinetConnect.Text = "连接成功";
                bt_TakeoffCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                bt_TakeoffCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                switch ((int)_mavlinkComm.TakeoffCabinetComm.LinkType)
                {
                    case 0:     // 串口
                        {
                            cb_TakeoffCabinet_Port.SelectedIndex = cb_uavSerialPort.FindStringExact(_mavlinkComm.TakeoffCabinetComm.PortName);
                            cb_TakeoffCabinet_Bauds.Text = _mavlinkComm.TakeoffCabinetComm.BaudRate.ToString();

                        }
                        break;
                    case 1:     // tcp
                        {
                            tb_TakeoffCabinet_TCPIP.Text = _mavlinkComm.TakeoffCabinetComm.TcpRemoteIp;
                            tb_TakeoffCabinet_TCPPort.Text = _mavlinkComm.TakeoffCabinetComm.TcpRemotePort.ToString();
                        }
                        break;
                    case 2:     // udp
                        {
                            tb_TakeoffCabinet_UDPLocalIP.Text = _mavlinkComm.TakeoffCabinetComm.UdpLocalIp;
                            tb_TakeoffCabinet_UDPLocalPort.Text = _mavlinkComm.TakeoffCabinetComm.UdpLocalPort.ToString();
                            tb_TakeoffCabinet_UDPAimIP.Text = _mavlinkComm.TakeoffCabinetComm.UdpRemoteIp;
                            tb_TakeoffCabinet_UDPAimPort.Text = _mavlinkComm.TakeoffCabinetComm.UdpRemotePort.ToString();
                        }
                        break;
                    default:
                        break;
                }
            }
            else
            {
                bt_TakeoffCabinetConnect.FillColor = Color.FromArgb(0, 84, 140);
                bt_TakeoffCabinetConnect.FillColor2 = Color.Black;
                bt_TakeoffCabinetConnect.Text = "连 接";
            }

        }

        /****************************************通讯配置******************************/

        //飞控连接类型
        private void cb_ConnectType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cb_ConnectType.SelectedIndex)
            {
                case 0:
                    UavComm.SelectedTab = tp_uavCom;
                    break;
                case 1:
                    UavComm.SelectedTab = tp_uavTCP;
                    break;
                case 2:
                    UavComm.SelectedTab = tp_uavUDP;
                    break;
            }
        }
        //透传连接类型
        private void cb_RTKComType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cb_RTKComType_in.SelectedIndex)
            {
                case 0:
                    RTKComm_in.SelectedTab = RTK_Com;
                    break;
                case 1:
                    RTKComm_in.SelectedTab = RTK_TCP;
                    break;
                case 2:
                    RTKComm_in.SelectedTab = RTK_UDP;
                    break;
            }
        }
        private void cb_RTKComType_out_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cb_RTKComType_out.SelectedIndex)
            {
                case 0:
                    RTKComm_out.SelectedTab = RTK_Com_out;
                    break;
                case 1:
                    RTKComm_out.SelectedTab = RTK_TCP_out;
                    break;
                case 2:
                    RTKComm_out.SelectedTab = RTK_UDP_out;
                    break;
            }
        }
        //板载计算机连接类型
        private void cb_OffboardType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cb_OffboardType.SelectedIndex)
            {
                case 0:
                    tb_OffboardConnect.SelectedTab = Offboard_COM;
                    break;
                case 1:
                    tb_OffboardConnect.SelectedTab = Offboard_TCP;
                    break;
                case 2:
                    tb_OffboardConnect.SelectedTab = Offboard_UDP;
                    break;
            }
        }
        //RTK连接类型
        private void cb_RTK_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cb_RTK_Type.SelectedIndex)
            {
                case 0:
                    Tab_Rtk.SelectedTab = rtkCom;
                    break;
                case 1:
                    Tab_Rtk.SelectedTab = rtkTcp;
                    break;
                case 2:
                    Tab_Rtk.SelectedTab = rtkUdp;
                    break;
            }
        }
        //降落柜连接类型
        private void cb_LandCabinetType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cb_LandCabinetType.SelectedIndex)
            {
                case 0:
                    tb_CabinetConnect.SelectedTab = Cabinet_COM;
                    break;
                case 1:
                    tb_CabinetConnect.SelectedTab = Cabinet_TCP;
                    break;
                case 2:
                    tb_CabinetConnect.SelectedTab = Cabinet_UDP;
                    break;
                case 3:
                    tb_CabinetConnect.SelectedTab = Cabinet_TCP_SERVER;
                    break;

            }
        }

        private void cb_TakeoffCabinetType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            switch (cb_TakeoffCabinetType.SelectedIndex)
            {
                case 0:
                    tb_TakeoffCabinetConnect.SelectedTab = TakeoffCabinet_COM;
                    break;
                case 1:
                    tb_TakeoffCabinetConnect.SelectedTab = TakeoffCabinet_TCP;
                    break;
                case 2:
                    tb_TakeoffCabinetConnect.SelectedTab = TakeoffCabinet_UDP;
                    break;
            }
        }

        private void bt_PX4Connect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mavlinkComm.PX4.ConnStatus)
                {
                    cb_ConnectType.Enabled = true;
                    _mavlinkComm.PX4.Close();
                    bt_PX4Connect.FillColor = Color.FromArgb(0, 84, 140);
                    bt_PX4Connect.FillColor2 = Color.Black;
                    bt_PX4Connect.Text = "连接";
                    return;

                }
                else
                {
                    switch (cb_ConnectType.SelectedIndex)
                    {
                        case 0:
                            _mavlinkComm.PX4.Connect(cb_uavSerialPort.Text, int.Parse(cb_uavSerialBaud.Text));
                            if (_mavlinkComm.PX4.ConnStatus)
                            {
                                Form1.IsTips = true;
                                cb_ConnectType.Enabled = false;
                                bt_PX4Connect.Text = "连接成功";
                                bt_PX4Connect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_PX4Connect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("px4_Serial", "Port", cb_uavSerialPort.Text);   // 配置记录
                                _config.ConfigWr("px4_Serial", "Baud", cb_uavSerialBaud.Text);
                                PX4Decode();
                            }
                            break;
                        case 1:
                            _mavlinkComm.PX4.Connect(int.Parse(tb_uavTeleport.Text), tb_uavRemoteIP.Text);
                            if (_mavlinkComm.PX4.ConnStatus)
                            {
                                Form1.IsTips = true;
                                cb_ConnectType.Enabled = false;
                                bt_PX4Connect.Text = "连接成功";
                                bt_PX4Connect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_PX4Connect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("px4_Tcp", "ServerIP", tb_uavRemoteIP.Text);        // 配置记录
                                _config.ConfigWr("px4_Tcp", "ServerPort", tb_uavTeleport.Text.ToString());
                                PX4Decode();
                            }
                            break;
                        case 2:
                            _mavlinkComm.PX4.Connect(tb_uavAimIP.Text, int.Parse(tb_uavAimPort.Text), int.Parse(tb_uavLocalPort.Text), tb_uavLocalIP.Text);
                            if (_mavlinkComm.PX4.ConnStatus)
                            {
                                Form1.IsTips = true;
                                cb_ConnectType.Enabled = false;
                                bt_PX4Connect.Text = "连接成功";
                                bt_PX4Connect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_PX4Connect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("px4_Udp", "LocalIP", tb_uavLocalIP.Text);    // 配置记录
                                _config.ConfigWr("px4_Udp", "LocalPort", tb_uavLocalPort.Text.ToString());
                                _config.ConfigWr("px4_Udp", "RemoteIP", tb_uavAimIP.Text);
                                _config.ConfigWr("px4_Udp", "RemotePort", tb_uavAimPort.Text.ToString());
                                PX4Decode();
                            }
                            break;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //RTK连接
        private void bt_RTk_connect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mavlinkComm.RTKComm.ConnStatus)
                {
                    cb_ConnectType.Enabled = true;
                    _mavlinkComm.RTKComm.Close();
                    bt_RTk_connect.FillColor = Color.FromArgb(0, 84, 140);
                    bt_RTk_connect.FillColor2 = Color.Black;
                    bt_RTk_connect.Text = "连接";
                    return;

                }
                else
                {
                    switch (cb_RTK_Type.SelectedIndex)
                    {
                        case 0:
                            _mavlinkComm.RTKComm.Connect(cb_RTK_port.Text, int.Parse(cb_RTK_baud.Text));
                            if (_mavlinkComm.RTKComm.ConnStatus)
                            {
                                Form1.IsTips = true;
                                cb_RTK_Type.Enabled = false;
                                bt_RTk_connect.Text = "连接成功";
                                bt_RTk_connect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTk_connect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("rtk_Serial", "Port", cb_RTK_port.Text);   // 配置记录
                                _config.ConfigWr("rtk_Serial", "Baud", cb_RTK_baud.Text);
                                RTKDecode();
                            }
                            break;
                        case 1:
                            _mavlinkComm.RTKComm.Connect(int.Parse(tb_RTKTcp_Port.Text), tb_RTKTcp_Ip.Text);
                            if (_mavlinkComm.RTKComm.ConnStatus)
                            {
                                Form1.IsTips = true;
                                cb_RTK_Type.Enabled = false;
                                bt_RTk_connect.Text = "连接成功";
                                bt_RTk_connect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTk_connect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("rtk_Tcp", "ServerIP", tb_RTKTcp_Ip.Text);        // 配置记录
                                _config.ConfigWr("rtk_Tcp", "ServerPort", tb_RTKTcp_Port.Text.ToString());
                                RTKDecode();
                            }
                            break;
                        case 2:
                            _mavlinkComm.RTKComm.Connect(tb_RTKUdp_AimIp.Text, int.Parse(tb_RTKUdp_AimPort.Text), int.Parse(tb_RTKUdp_LoadPort.Text), tb_RTKUdp_LoadIp.Text);
                            if (_mavlinkComm.RTKComm.ConnStatus)
                            {
                                Form1.IsTips = true;
                                cb_RTK_Type.Enabled = false;
                                bt_RTk_connect.Text = "连接成功";
                                bt_RTk_connect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTk_connect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("rtk_Udp", "LocalIP", tb_RTKUdp_LoadIp.Text);    // 配置记录
                                _config.ConfigWr("rtk_Udp", "LocalPort", tb_RTKUdp_LoadPort.Text.ToString());
                                _config.ConfigWr("rtk_Udp", "RemoteIP", tb_RTKUdp_AimIp.Text);
                                _config.ConfigWr("rtk_Udp", "RemotePort", tb_RTKUdp_AimPort.Text.ToString());
                                RTKDecode();
                            }
                            break;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //透传转发
        private void bt_RTKConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mavlinkComm.RTKCommIn.ConnStatus)
                {
                    cb_RTKComType_in.Enabled = true;
                    _mavlinkComm.RTKCommIn.Close();
                    bt_RTKConnect_in.FillColor = Color.FromArgb(0, 84, 140);
                    bt_RTKConnect_in.FillColor2 = Color.Black;
                    bt_RTKConnect_in.Text = "输 入";
                    return;
                }
                else
                {
                    switch (cb_RTKComType_in.SelectedIndex)
                    {
                        case 0:
                            _mavlinkComm.RTKCommIn.Connect(RTK_ComPort_in.Text, int.Parse(RTK_Combaud_in.Text));
                            if (_mavlinkComm.RTKCommIn.ConnStatus)
                            {
                                cb_RTKComType_in.Enabled = false;
                                bt_RTKConnect_in.Text = "连接成功";
                                bt_RTKConnect_in.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTKConnect_in.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("RTKComm_Serial_in", "Port_in", RTK_ComPort_in.Text);   // 配置记录
                                _config.ConfigWr("RTKComm_Serial_in", "Baud_in", RTK_Combaud_in.Text);

                            }
                            break;
                        case 1:
                            _mavlinkComm.RTKCommIn.Connect(int.Parse(RTK_TCPPort_in.Text), RTK_TCPIP_in.Text);
                            if (_mavlinkComm.RTKCommIn.ConnStatus)
                            {
                                cb_RTKComType_in.Enabled = false;
                                bt_RTKConnect_in.Text = "连接成功";
                                bt_RTKConnect_in.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTKConnect_in.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("RTKComm_Tcp_in", "ServerIP_in", RTK_TCPIP_in.Text);        // 配置记录
                                _config.ConfigWr("RTKComm_Tcp_in", "ServerPort_in", RTK_TCPPort_in.Text.ToString());
                            }
                            break;
                        case 2:
                            _mavlinkComm.RTKCommIn.Connect(RTK_UDPAimIP_in.Text, int.Parse(RTK_UDPAimPort_in.Text), int.Parse(RTK_UDPLocalPort_in.Text), RTK_UDPLocalIP_in.Text);
                            if (_mavlinkComm.RTKCommIn.ConnStatus)
                            {
                                cb_RTKComType_in.Enabled = false;
                                bt_RTKConnect_in.Text = "连接成功";
                                bt_RTKConnect_in.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTKConnect_in.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("RTKComm_Udp_in", "LocalIP_in", RTK_UDPLocalIP_in.Text);    // 配置记录
                                _config.ConfigWr("RTKComm_Udp_in", "LocalPort_in", RTK_UDPLocalPort_in.Text.ToString());
                                _config.ConfigWr("RTKComm_Udp_in", "RemoteIP_in", RTK_UDPAimIP_in.Text);
                                _config.ConfigWr("RTKComm_Udp_in", "RemotePort_in", RTK_UDPAimPort_in.Text.ToString());
                            }
                            break;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bt_RTKConnect_out_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mavlinkComm.RTKCommOut.ConnStatus)
                {
                    cb_RTKComType_out.Enabled = true;
                    _mavlinkComm.RTKCommOut.Close();
                    bt_RTKConnect_out.FillColor = Color.FromArgb(0, 84, 140);
                    bt_RTKConnect_out.FillColor2 = Color.Black;
                    bt_RTKConnect_out.Text = "输 出";
                    return;
                }
                else
                {
                    switch (cb_RTKComType_out.SelectedIndex)
                    {
                        case 0:
                            _mavlinkComm.RTKCommOut.Connect(RTK_ComPort_out.Text, int.Parse(RTK_Combaud_out.Text));
                            if (_mavlinkComm.RTKCommOut.ConnStatus)
                            {
                                cb_RTKComType_out.Enabled = false;
                                bt_RTKConnect_out.Text = "连接成功";
                                bt_RTKConnect_out.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTKConnect_out.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("RTKComm_Serial_out", "Port_out", RTK_ComPort_out.Text);   // 配置记录
                                _config.ConfigWr("RTKComm_Serial_out", "Baud_out", RTK_Combaud_out.Text);

                            }
                            break;
                        case 1:
                            _mavlinkComm.RTKCommOut.Connect(int.Parse(RTK_TCPPort_out.Text), RTK_TCPIP_out.Text);
                            if (_mavlinkComm.RTKCommOut.ConnStatus)
                            {
                                cb_RTKComType_out.Enabled = false;
                                bt_RTKConnect_out.Text = "连接成功";
                                bt_RTKConnect_out.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTKConnect_out.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("RTKComm_Tcp_out", "ServerIP_out", RTK_TCPIP_out.Text);        // 配置记录
                                _config.ConfigWr("RTKComm_Tcp_out", "ServerPort_out", RTK_TCPPort_out.Text.ToString());
                            }
                            break;
                        case 2:
                            _mavlinkComm.RTKCommOut.Connect(RTK_UDPAimIP_out.Text, int.Parse(RTK_UDPAimPort_out.Text), int.Parse(RTK_UDPLocalPort_out.Text), RTK_UDPLocalIP_out.Text);
                            if (_mavlinkComm.RTKCommOut.ConnStatus)
                            {
                                cb_RTKComType_out.Enabled = false;
                                bt_RTKConnect_out.Text = "连接成功";
                                bt_RTKConnect_out.FillColor = Color.FromArgb(80, 160, 255);
                                bt_RTKConnect_out.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("RTKComm_Udp_out", "LocalIP_out", RTK_UDPLocalIP_out.Text);    // 配置记录
                                _config.ConfigWr("RTKComm_Udp_out", "LocalPort_out", RTK_UDPLocalPort_out.Text.ToString());
                                _config.ConfigWr("RTKComm_Udp_out", "RemoteIP_out", RTK_UDPAimIP_out.Text);
                                _config.ConfigWr("RTKComm_Udp_out", "RemotePort_out", RTK_UDPAimPort_out.Text.ToString());
                            }
                            break;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //板载计算机连接
        private void bt_OffboardConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mavlinkComm.Offboard.ConnStatus)
                {
                    cb_OffboardType.Enabled = true;
                    _mavlinkComm.Offboard.Close();
                    bt_OffboardConnect.FillColor = Color.FromArgb(0, 84, 140);
                    bt_OffboardConnect.FillColor2 = Color.Black;
                    bt_OffboardConnect.Text = "连接";
                    return;
                }
                else
                {
                    switch (cb_OffboardType.SelectedIndex)
                    {
                        case 0:
                            _mavlinkComm.Offboard.Connect(cb_OffboardPort.Text, int.Parse(cb_OffboardBauds.Text));
                            if (_mavlinkComm.Offboard.ConnStatus)
                            {
                                cb_OffboardType.Enabled = false;
                                bt_OffboardConnect.Text = "连接成功";
                                bt_OffboardConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_OffboardConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Offboard_Serial", "Port", cb_OffboardPort.Text);   // 配置记录
                                _config.ConfigWr("Offboard_Serial", "Baud", cb_OffboardBauds.Text);
                                OffboardDecode();
                            }
                            break;
                        case 1:
                            _mavlinkComm.Offboard.Connect(int.Parse(tb_Offboard_TCPPort.Text), tb_Offboard_TCPIP.Text);
                            if (_mavlinkComm.Offboard.ConnStatus)
                            {
                                cb_OffboardType.Enabled = false;
                                bt_OffboardConnect.Text = "连接成功";
                                bt_OffboardConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_OffboardConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Offboard_Tcp", "ServerIP", tb_Offboard_TCPIP.Text);        // 配置记录
                                _config.ConfigWr("Offboard_Tcp", "ServerPort", tb_Offboard_TCPPort.Text.ToString());
                                OffboardDecode();
                            }
                            break;
                        case 2:
                            _mavlinkComm.Offboard.Connect(tb_Offboard_UDPAimIP.Text, int.Parse(tb_Offboard_UDPAimPort.Text), int.Parse(tb_Offboard_UDPLocalPort.Text), tb_Offboard_UDPLocalIP.Text);
                            if (_mavlinkComm.Offboard.ConnStatus)
                            {
                                cb_OffboardType.Enabled = false;
                                bt_OffboardConnect.Text = "连接成功";
                                bt_OffboardConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_OffboardConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Offboard_Udp", "LocalIP", tb_Offboard_UDPLocalIP.Text);    // 配置记录
                                _config.ConfigWr("Offboard_Udp", "LocalPort", tb_Offboard_UDPLocalPort.Text.ToString());
                                _config.ConfigWr("Offboard_Udp", "RemoteIP", tb_Offboard_UDPAimIP.Text);
                                _config.ConfigWr("Offboard_Udp", "RemotePort", tb_Offboard_UDPAimPort.Text.ToString());
                                OffboardDecode();
                            }
                            break;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //连接App服务器
        private async void bt_AppServerrConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mavlinkComm.AppServerComm.ConnStatus)//若已经连接，再点击按钮则断开重连
                {
                    tb_App_URL.Enabled = true;
                    await _mavlinkComm.AppServerComm.Disconnect(); 
                    bt_AppServerConnect.FillColor = Color.FromArgb(0, 84, 140);
                    bt_AppServerConnect.FillColor2 = Color.Black;
                    bt_AppServerConnect.Text = "连接";
                    return;
                }
                else
                {
                    await _mavlinkComm.AppServerComm.Connect(tb_App_URL.Text);
                    if (_mavlinkComm.AppServerComm.ConnStatus)//状态待定，需要测试
                    {
                        tb_App_URL.Enabled = false;
                        bt_AppServerConnect.Text = "连接成功";
                        bt_AppServerConnect.FillColor = Color.FromArgb(80, 160, 255);
                        bt_AppServerConnect.FillColor2 = Color.FromArgb(80, 160, 255);
                        _config.ConfigWr("AppServer_WS", "URL", tb_App_URL.Text);   // 配置记录
                        AppServerDecode();
                    }
                           
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        //连接降落柜
        private void bt_LandCabinetConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mavlinkComm.CabinetComm.ConnStatus)
                {
                    cb_LandCabinetType.Enabled = true;
                    _mavlinkComm.CabinetComm.Close();
                    bt_LandCabinetConnect.FillColor = Color.FromArgb(0, 84, 140);
                    bt_LandCabinetConnect.FillColor2 = Color.Black;
                    bt_LandCabinetConnect.Text = "连接";
                    return;
                }
                else
                {
                    switch (cb_LandCabinetType.SelectedIndex)
                    {
                        case 0:
                            _mavlinkComm.CabinetComm.Connect(cb_Cabinet_Port.Text, int.Parse(cb_Cabinet_Bauds.Text));
                            if (_mavlinkComm.CabinetComm.ConnStatus)
                            {
                                cb_LandCabinetType.Enabled = false;
                                bt_LandCabinetConnect.Text = "连接成功";
                                bt_LandCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_LandCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Cabinet_Serial", "Port", cb_Cabinet_Port.Text);   // 配置记录
                                _config.ConfigWr("Cabinet_Serial", "Baud", cb_Cabinet_Bauds.Text);
                                CabinetDecode();
                            }
                            break;
                        case 1:
                            _mavlinkComm.CabinetComm.Connect(int.Parse(tb_Cabinet_TCPPort.Text), tb_Cabinet_TCPIP.Text);
                            if (_mavlinkComm.CabinetComm.ConnStatus)
                            {
                                cb_LandCabinetType.Enabled = false;
                                bt_LandCabinetConnect.Text = "连接成功";
                                bt_LandCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_LandCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Cabinet_Tcp", "ServerIP", tb_Cabinet_TCPIP.Text);        // 配置记录
                                _config.ConfigWr("Cabinet_Tcp", "ServerPort", tb_Cabinet_TCPPort.Text.ToString());
                                _mavlinkComm.CabinetComm._msgSendToServer.Machine = "3";
                                _mavlinkComm.CabinetComm.Send_server();
                                CabinetDecode();
                            }
                            break;
                        case 2:
                            _mavlinkComm.CabinetComm.Connect(tb_Cabinet_UDPAimIP.Text, int.Parse(tb_Cabinet_UDPAimPort.Text), int.Parse(tb_Cabinet_UDPLocalPort.Text), tb_Cabinet_UDPLocalIP.Text);
                            if (_mavlinkComm.CabinetComm.ConnStatus)
                            {
                                cb_LandCabinetType.Enabled = false;
                                bt_LandCabinetConnect.Text = "连接成功";
                                bt_LandCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_LandCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Cabinet_Udp", "LocalIP", tb_Cabinet_UDPLocalIP.Text);    // 配置记录
                                _config.ConfigWr("Cabinet_Udp", "LocalPort", tb_Cabinet_UDPLocalPort.Text.ToString());
                                _config.ConfigWr("Cabinet_Udp", "RemoteIP", tb_Cabinet_UDPAimIP.Text);
                                _config.ConfigWr("Cabinet_Udp", "RemotePort", tb_Cabinet_UDPAimPort.Text.ToString());
                                CabinetDecode();
                            }
                            break;
                        case 3:
                           

                            // 启动监听
                            server.Start(int.Parse(tb_Cabinet_TCP_s_Port.Text));
                            //if (_mavlinkComm.CabinetComm.ConnStatus)
                            //{
                                
                                cb_LandCabinetType.Enabled = false;
                                bt_LandCabinetConnect.Text = "连接成功";
                                bt_LandCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_LandCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                //_config.ConfigWr("Cabinet_Tcp", "ServerIP", tb_Cabinet_TCPIP.Text);        // 配置记录
                                //_config.ConfigWr("Cabinet_Tcp", "ServerPort", tb_Cabinet_TCPPort.Text.ToString());
                                //CabinetDecode_server();
                            //}
                            break;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        //连接起飞柜
        private void bt_TakeoffCabinetConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mavlinkComm.TakeoffCabinetComm.ConnStatus)
                {
                    cb_TakeoffCabinetType.Enabled = true;
                    _mavlinkComm.TakeoffCabinetComm.Close();
                    bt_TakeoffCabinetConnect.FillColor = Color.FromArgb(0, 84, 140);
                    bt_TakeoffCabinetConnect.FillColor2 = Color.Black;
                    bt_TakeoffCabinetConnect.Text = "连接";
                    return;
                }
                else
                {
                    switch (cb_TakeoffCabinetType.SelectedIndex)
                    {
                        case 0:
                            _mavlinkComm.TakeoffCabinetComm.Connect(cb_TakeoffCabinet_Port.Text, int.Parse(cb_TakeoffCabinet_Bauds.Text));
                            if (_mavlinkComm.TakeoffCabinetComm.ConnStatus)
                            {
                                cb_TakeoffCabinetType.Enabled = false;
                                bt_TakeoffCabinetConnect.Text = "连接成功";
                                bt_TakeoffCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_TakeoffCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Cabinet_Serial", "Port", cb_TakeoffCabinet_Port.Text);   // 配置记录
                                _config.ConfigWr("Cabinet_Serial", "Baud", cb_TakeoffCabinet_Bauds.Text);
                                TakeoffCabinetDecode();
                            }
                            break;
                        case 1:
                            _mavlinkComm.TakeoffCabinetComm.Connect(int.Parse(tb_TakeoffCabinet_TCPPort.Text), tb_TakeoffCabinet_TCPIP.Text);
                            if (_mavlinkComm.TakeoffCabinetComm.ConnStatus)
                            {
                                cb_TakeoffCabinetType.Enabled = false;
                                bt_TakeoffCabinetConnect.Text = "连接成功";
                                bt_TakeoffCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_TakeoffCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Cabinet_Tcp", "ServerIP", tb_TakeoffCabinet_TCPIP.Text);        // 配置记录
                                _config.ConfigWr("Cabinet_Tcp", "ServerPort", tb_TakeoffCabinet_TCPPort.Text.ToString());
                                TakeoffCabinetDecode();
                            }
                            break;
                        case 2:
                            _mavlinkComm.TakeoffCabinetComm.Connect(tb_TakeoffCabinet_UDPAimIP.Text, int.Parse(tb_TakeoffCabinet_UDPAimPort.Text), int.Parse(tb_TakeoffCabinet_UDPLocalPort.Text), tb_TakeoffCabinet_UDPLocalIP.Text);
                            if (_mavlinkComm.TakeoffCabinetComm.ConnStatus)
                            {
                                cb_TakeoffCabinetType.Enabled = false;
                                bt_TakeoffCabinetConnect.Text = "连接成功";
                                bt_TakeoffCabinetConnect.FillColor = Color.FromArgb(80, 160, 255);
                                bt_TakeoffCabinetConnect.FillColor2 = Color.FromArgb(80, 160, 255);

                                _config.ConfigWr("Cabinet_Udp", "LocalIP", tb_TakeoffCabinet_UDPLocalIP.Text);    // 配置记录
                                _config.ConfigWr("Cabinet_Udp", "LocalPort", tb_TakeoffCabinet_UDPLocalPort.Text.ToString());
                                _config.ConfigWr("Cabinet_Udp", "RemoteIP", tb_TakeoffCabinet_UDPAimIP.Text);
                                _config.ConfigWr("Cabinet_Udp", "RemotePort", tb_TakeoffCabinet_UDPAimPort.Text.ToString());
                                TakeoffCabinetDecode();
                            }
                            break;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /***************************************时钟刷新******************************/
        private MilliTimer _milliTimer = new MilliTimer();
        private void TimerTick(object sender, EventArgs e)                      // 时钟刷新
        {
            // 标志位自增
            _milliTimer._count++;

            //RTK转发
            if (_milliTimer._count % (500 / _milliTimer.Interval) == 0)
            {
                //if (_mavlinkComm.PX4.ConnStatus && _mavlinkComm.RTKComm.ConnStatus)
                //{
                //    bytesRead = _mavlinkComm.RTKComm.Data().Read(buffer, 0, buffer.Length);
                //    if (bytesRead > 0)
                //    {
                //        byte[] packet = SetCMD.RTCM(1, 0, buffer);
                //        _mavlinkComm.PX4.Send(packet);
                //        uint _ID = 1;
                //        Console.WriteLine($"rtk_rate: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_rate}");
                //        Console.WriteLine($"rtk_health: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_health}");
                //        Console.WriteLine($"rtk_receiver_id: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_receiver_id}");
                //        Console.WriteLine($"accuracy: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.accuracy}");
                //    }
                //    else
                //    {
                //        return;
                //    }
                //}
                //if (_mavlinkComm.RTKCommIn.ConnStatus && _mavlinkComm.RTKCommOut.ConnStatus)
                //{
                //    SendChange();
                //}
            }


            // 心跳包发送
            if (_milliTimer._count % (1000 / _milliTimer.Interval) == 0)
            {
                if (_mavlinkComm.PX4.ConnStatus)
                {
                    _mavlinkComm.PX4.Send(SetCMD.Heartbeat());
                }
                if (_mavlinkComm.Offboard.ConnStatus)
                {
                    _mavlinkComm.Offboard.Send(SetCMD.Heartbeat());
                }

            }

        }

        /******************************************解码线程***************************/
        //解码与发送线程
        private void PX4Decode()
        {
            this.Invoke(new Action(() =>
            {
                Task.Run(() =>
                {
                    while (_mavlinkComm.PX4.ConnStatus)
                    {
                        _mavlinkComm.PX4.Decode();
                        //uint _ID = 1;
                        //Console.WriteLine($"rtk_rate: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_rate}");
                        //Console.WriteLine($"rtk_health: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_health}");
                        //Console.WriteLine($"rtk_receiver_id: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_receiver_id}");
                        //Console.WriteLine($"accuracy: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.accuracy}");
                    }
                });

            })); //PX4解码

            //this.Invoke(new Action(() =>
            //{
            //    Task.Run(() =>
            //    {
            //        while (_mavlinkComm.Offboard.ConnStatus)
            //        {
            //            _mavlinkComm.Offboard.Decode();
            //        }
            //    });

            //})); //Offboard解码

            //if(_mavlinkComm.PX4.ConnStatus && _mavlinkComm.RTKComm.ConnStatus)
            //{
            //    this.Invoke(new Action(() =>
            //    {
            //        Task.Run(() =>
            //        {
            //            while (_mavlinkComm.PX4.ConnStatus && _mavlinkComm.RTKComm.ConnStatus)
            //            {
            //                bytesRead = _mavlinkComm.RTKComm.Data().Read(buffer, 0, buffer.Length);
            //                if (bytesRead > 0)
            //                {
            //                    byte[] packet = SetCMD.RTCM(1,0,buffer);
            //                    _mavlinkComm.PX4.Send(packet);
            //                }
            //                else
            //                {
            //                    return;
            //                }
            //            }
            //        });

            //    }));
            //}       //RTK发送
        }
        private void RTKDecode()
        {
          

            if (_mavlinkComm.PX4.ConnStatus && _mavlinkComm.RTKComm.ConnStatus)
            {
                this.Invoke(new Action(() =>
                {
                    Task.Run(() =>
                    {
                        while (_mavlinkComm.PX4.ConnStatus && _mavlinkComm.RTKComm.ConnStatus)
                        {
                            bytesRead = _mavlinkComm.RTKComm.Data().Read(buffer, 0, buffer.Length);
                            if (bytesRead > 0)
                            {
                                SetCMD.RTCM(255,190, buffer,_mavlinkComm);
                                //_mavlinkComm.PX4.Send(packet);
                                //uint _ID = 1;
                                //Console.WriteLine($"rtk_rate: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_rate}");
                                //Console.WriteLine($"rtk_health: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_health}");
                                //Console.WriteLine($"rtk_receiver_id: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_receiver_id}");
                                //Console.WriteLine($"accuracy: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.accuracy}");
                            }
                            else
                            {
                                return;
                            }
                        }
                    });

                }));
            }       //RTK发送
        }

        private void OffboardDecode()
        {
            

            this.Invoke(new Action(() =>
            {
                Task.Run(() =>
                {
                    while (_mavlinkComm.Offboard.ConnStatus)
                    {
                        _mavlinkComm.Offboard.Decode();
                    }
                });

            })); //Offboard解码
        }

        private void CabinetDecode()
        {

            this.Invoke(new Action(() =>
            {
                Task.Run(() =>
                {
                    while (_mavlinkComm.CabinetComm.ConnStatus)
                    {
                        _mavlinkComm.CabinetComm.Receive();
                    }
                });
            })); //降落柜柜解码
        }
 
     

        //起飞柜解码
        private void TakeoffCabinetDecode()
        {


            this.Invoke(new Action(() =>
            {
                Task.Run(() =>
                {
                    while (_mavlinkComm.TakeoffCabinetComm.ConnStatus)
                    {
                        _mavlinkComm.TakeoffCabinetComm.Receive();
                    }
                });

            })); //起飞柜解码
        }

        private void AppServerDecode()
        {

            this.Invoke(new Action(() =>
            {
                Task.Run(async () =>
                {
                    while (_mavlinkComm.AppServerComm.ConnStatus)
                    {
                       await _mavlinkComm.AppServerComm.Receive();
                       //Console.WriteLine($"从APP服务器收到: {_mavlinkComm.AppServerComm._msgReceiveFromApp.TakeOff.ToString()}");
                    }
                });

            })); //APP解码
        }
        private void SendChange()
        {
            //try
            //{
            //    bytesRead = _mavlinkComm.RTKCommIn.Data().Read(buffer, 0, buffer.Length);

            //    if (bytesRead > 0)
            //    {
            //        _mavlinkComm.RTKCommOut.Send(buffer);
            //    }
            //    else
            //    {
            //        return;
            //    }
            //}
            //catch
            //{

            //}

        }

        public class TcpServerTransceiver
        {
            public MavlinkComm _mavlinkComm;
            private TcpListener _listener;
            private List<TcpClient> _clients = new List<TcpClient>();
            private CancellationTokenSource _cts;

           

            public bool IsRunning { get; private set; } = false;
            bool FirstLink = true;

            public void Start(int port)
            {
                if (IsRunning) return;

                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
                _cts = new CancellationTokenSource();
                IsRunning = true;

                Task.Run(() => AcceptClientsAsync(_cts.Token));
            }

            private async Task AcceptClientsAsync(CancellationToken token)
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        TcpClient client = await _listener.AcceptTcpClientAsync();
                        lock (_clients) _clients.Add(client);

                        // 启动单独 Task 处理该客户端数据
                        _ = Task.Run(() => HandleClientAsync(client, token));
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                }
            }

            private async Task HandleClientAsync(TcpClient client, CancellationToken token)
            {
                _mavlinkComm = new MavlinkComm();
                var stream = client.GetStream();
                var buffer = new byte[1024];
                while (!token.IsCancellationRequested && client.Connected)
                {
                    try
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, token);
                    
                        if (bytesRead > 0)
                       { // 客户端关闭连接
                         // TODO: 处理客户端消息
                            
                            string messageJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        if (FirstLink)
                            {
                                Console.WriteLine($"忽略握手数据: {messageJson}");
                                FirstLink = false;  // 标记以后不再忽略
                                continue;
                            }
                            var message = JsonSerializer.Deserialize<MsgReceiveFromCabinet>(messageJson);
                       
                            _mavlinkComm.CabinetComm._msgReceiveFromCabinet = message;
                            Console.WriteLine($"从机柜接收数据:ReadyToFly:{_mavlinkComm.CabinetComm._msgReceiveFromCabinet.ReadyToFly}  LandAvailable:{_mavlinkComm.CabinetComm._msgReceiveFromCabinet.LandAvailable} OrderNumber:{_mavlinkComm.CabinetComm._msgReceiveFromCabinet.OrderNumber}  BoxPosition:{_mavlinkComm.CabinetComm._msgReceiveFromCabinet.BoxPosition}");
                        }
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine($"处理消息时出错: {ex.Message}");
                        break;
                    }
                }

                lock (_clients) _clients.Remove(client);
                client.Close();
            }

            private void Stop()
            {
                if (!IsRunning) return;

                _cts.Cancel();
                _listener.Stop();

                lock (_clients)
                {
                    foreach (var client in _clients) client.Close();
                    _clients.Clear();
                }

                IsRunning = false;
            }
        }



        private void groupBox8_Enter(object sender, EventArgs e)
        {

        }

        private void cb_TakeoffCabinetType_SelectedIndexChanged(object sender, EventArgs e)
        {
      
            
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

       
    }
}
