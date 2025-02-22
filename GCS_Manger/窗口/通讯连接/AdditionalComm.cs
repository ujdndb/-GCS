using System;
using System.IO.Ports;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using GCS_Manger.AdditionalCMD;
using GCS_Mavlink_Comm;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GCS_Manger.AdditionalComm
{
    public class AdditionalCommunicationManager
    {
        private MavlinkComm _mavlinkComm;
        public  readonly ClientWebSocket _webSocket;
        public  readonly TcpClient _tcpClient;
        private NetworkStream _networkStream;
        private readonly CancellationTokenSource _webSocketCts;
        private readonly CancellationTokenSource _tcpCts;
        private MsgSendToApp _msgSendToApp;
        private MsgReceiveFromApp _msgReceiveFromApp;
        private MsgSendToCabinet _msgSendToCabinet;
        private MsgReceiveFromCabinet _msgReceiveFromCabinet;

        //构造函数
        public AdditionalCommunicationManager(MavlinkComm mavlinkComm)
        {
            _mavlinkComm = mavlinkComm;
            _webSocket = new ClientWebSocket();
            _tcpClient = new TcpClient();
            _webSocketCts = new CancellationTokenSource();
            _tcpCts = new CancellationTokenSource();
            _msgSendToApp = new MsgSendToApp();
            _msgReceiveFromApp = new MsgReceiveFromApp();
            _msgSendToCabinet = new MsgSendToCabinet();
            _msgReceiveFromCabinet = new MsgReceiveFromCabinet();
            //_ = Task.Run(DeliverFlightControl);//启动送餐控制线程
        }
        // 启动送餐任务的方法
        public async Task DeliverStart()
        {
            try
            {
                _ = Task.Run(DeliverFlightControl);//启动送餐控制线程
                Console.WriteLine("启动送餐任务成功");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"启动送餐任务失败: {ex.Message}");
            }
        }

        // 连接 APP 的方法
        public async Task ConnectAppAsync(string webSocketUri)
        {
           
            try
            {
                if (_webSocket.State != WebSocketState.Open)
                {
                    await _webSocket.ConnectAsync(new Uri(webSocketUri), _webSocketCts.Token);
                    _ = Task.Run(ReceiveMsgFromAppAsync); // 启动接收消息线程
                    _ = Task.Run(SendMsgToAppAsync); // 启动发送消息线程
                    Console.WriteLine("成功连接到 APP。");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接 APP 失败: {ex.Message}");
            }
        }

        // 断开与 APP 的连接
        public async Task DisconnectAppAsync()
        {
            _webSocketCts.Cancel();
            if (_webSocket.State == WebSocketState.Open)
            {
                await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);

            }
            Console.WriteLine("与 APP 的连接已断开。");
        }

        // 连接机柜的方法
        public async Task ConnectCabinetAsync(string ip, int port)
        {
            try
            {
                if (!_tcpClient.Connected)
                {
                    await _tcpClient.ConnectAsync(ip, port);
                    _networkStream = _tcpClient.GetStream();
                    _ = Task.Run(ReceiveCabinetMessagesAsync);
                    Console.WriteLine("成功连接到机柜。");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接机柜失败: {ex.Message}");
            }
        }

        // 断开与机柜的连接
        public void DisconnectCabinet()
        {
            _tcpCts.Cancel();
            if (_tcpClient.Connected)
            {
                _networkStream?.Close();
                _tcpClient.Close();
            }
            Console.WriteLine("与机柜的连接已断开。");
        }

        // 发送信息到 APP
        private async Task SendMsgToAppAsync()
        {
            while (!_webSocketCts.Token.IsCancellationRequested)
            {
                try
                {

                    if (_webSocket.State == WebSocketState.Open)
                    {
                        HandleMsgSendToApp();
                        var json = System.Text.Json.JsonSerializer.Serialize(_msgSendToApp);
                        ArraySegment<byte> bytesToSend = new ArraySegment<byte>(Encoding.UTF8.GetBytes(json));
                        await _webSocket.SendAsync(bytesToSend, WebSocketMessageType.Text, true, _webSocketCts.Token);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"WebSocket error: {ex.Message}");
                }
            }
        }

        // 接收 APP 的信息
        private async Task ReceiveMsgFromAppAsync()
        {
            var buffer = new byte[1024];
            while (!_webSocketCts.Token.IsCancellationRequested)
            {
                try
                {
                    var result = await _webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), _webSocketCts.Token);
                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        var messageJson = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        // 检查是否是 JSON 格式
                        if (!messageJson.TrimStart().StartsWith("{"))
                        {
                            Console.WriteLine("Received invalid JSON format.");
                            Console.WriteLine(messageJson);
                            continue;
                        }
                        var message = System.Text.Json.JsonSerializer.Deserialize<MsgReceiveFromApp>(messageJson);
                        _msgReceiveFromApp = message;
                        HandleMsgReceiveFromApp(message);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"WebSocket error: {ex.Message}");
                }
            }
        }

        // 处理来自 APP 的消息（未使用）
        private void HandleMsgReceiveFromApp(MsgReceiveFromApp message)
        {
           
        }
        // 处理送往 APP 的消息（未使用）
        private void HandleMsgSendToApp()
        {

        }
        // 发送信息到机柜
        private async Task SendMsgToCabinetAsync()
        {
            if (_tcpClient.Connected)
            {
                try
                {
                    HandleMsgSendToCabinet();
                    var json = System.Text.Json.JsonSerializer.Serialize(_msgSendToCabinet);
                    byte[] data = Encoding.UTF8.GetBytes(json);
                    await _networkStream.WriteAsync(data, 0, data.Length);
                    Console.WriteLine($"发送到机柜: {json}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"发送数据到机柜失败: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("无法发送数据，机柜未连接！");
            }
        }

        // 接收机柜的信息
        private async Task ReceiveCabinetMessagesAsync()
        {
            byte[] buffer = new byte[1024];
            while (!_tcpCts.Token.IsCancellationRequested)
            {
                try
                {
                    int bytesRead = await _networkStream.ReadAsync(buffer, 0, buffer.Length, _tcpCts.Token);
                    if (bytesRead > 0)
                    {
                        string messageJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        var message = JsonSerializer.Deserialize<MsgReceiveFromCabinet>(messageJson);
                        HandleCabinetMessage(message);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"TCP 接收数据错误: {ex.Message}");
                    break;
                }
            }
        }
        //private void OnSerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        //{
        //    var data = _serialPort.ReadLine();
        //    var message = System.Text.Json.JsonSerializer.Deserialize<MsgReceiveFromCabinet>(data);
        //    HandleCabinetMessage(message);
        //}

        // 处理来自机柜的消息（未使用）
        private void HandleCabinetMessage(MsgReceiveFromCabinet message)
        {
            
        }

        // 处理送往机柜的消息(未使用)

        private void HandleMsgSendToCabinet()
        {
            
        }

        //送餐控制线程（在构造函数中启动）
        private async Task DeliverFlightControl()
        {
            const int _ID = 1;
            while (true)
            {
                // 发往APP
                _msgSendToApp.Lon = _mavlinkComm.PX4.DroneStates[_ID].GlobalPositionInt.lon;
                _msgSendToApp.Lat = _mavlinkComm.PX4.DroneStates[_ID].GlobalPositionInt.lat;
                _msgSendToApp.BoxState = _msgReceiveFromCabinet.BoxState;
                if (_webSocket.State == WebSocketState.Open && _tcpClient.Connected && !_msgSendToApp.Flying)//（APP）可送餐标志位判：连接状态正常，不在飞行
                {
                    _msgSendToApp.DeliverAvailable = true;
                }
                else
                {
                    _msgSendToApp.DeliverAvailable = false;
                }
                if (_mavlinkComm.PX4.DroneStates[_ID].VFRHUD.throttle != 0)//（APP）飞行状态标志位判断
                {
                    _msgSendToApp.Flying = true;
                }
                else
                {
                    _msgSendToApp.Flying = false;
                }
                //发往餐柜
                if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq >= 2) // （餐柜）申请降落标志位判断：任务序号执行机柜上方
                {
                    _msgSendToCabinet.LandApply = true;
                    await SendMsgToCabinetAsync();
                }
                else
                {
                    _msgSendToCabinet.LandApply = false;
                }
                //发往无人机
                if (_msgReceiveFromApp.TakeOff && _mavlinkComm.PX4.DroneStates[_ID].VFRHUD.throttle == 0)// 起飞指令：收到APP指令且油门为0
                {
                    Console.WriteLine($"From App: TakeOff {_msgReceiveFromApp.TakeOff}");
                    // 控制飞控起飞逻辑
                    byte[] packet;
                    const int CMD_ID = 0;
                    //夹取餐盒
                    packet = AddSetCMD.SetActuator(CMD_ID, 0, -1f);
                    _mavlinkComm.PX4.Send(packet);
                    //切换任务模式
                    packet = SetCMD.FlyMode(CMD_ID, 0, "Mission");
                    _mavlinkComm.PX4.Send(packet);
                    //解锁
                    packet = SetCMD.Arm(CMD_ID, 0);
                    _mavlinkComm.PX4.Send(packet);
                    Console.WriteLine("Take Off");
                }
                if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq >= 3 && !_msgReceiveFromCabinet.LandAvailable)// 返航指令：到达任务点且未收到机柜指令
                {
                    byte[] packet;
                    const int CMD_ID = 0;
                    //返航
                    packet = SetCMD.Return(CMD_ID, 0);
                    _mavlinkComm.PX4.Send(packet);
                }
            }
           
        }
        /***********数据结构************/

        //送往App服务器的消息
        private class MsgSendToApp
        {
            public int Lon { get; set; }//经度
            public int Lat { get; set; } //纬度
            public int BoxState { get; set; }//餐盒状态: 0-未知 1-已存储 2-已取走 
            public bool DeliverAvailable { get; set; }//可送餐
            public bool Flying { get; set; }//正在飞行
        }
        //从App服务器接收的消息
        private class MsgReceiveFromApp
        {
            public bool TakeOff { get; set; }//起飞
        }
        //送往餐柜的消息
        private class MsgSendToCabinet
        {
            public bool LandApply{ get; set; }//申请降落
            
        }
        //从餐柜接收的消息
        private class MsgReceiveFromCabinet
        {
            public bool LandAvailable { get; set; }//可降落
            public int BoxState { get; set; }//餐盒状态: 0-未知 1-已存储 2-已取走 
        }
    }

    

}
