using System;
using System.IO.Ports;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GCS_Mavlink_Comm;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GCS_Manger.AdditionalComm
{
    public class AdditionalCommunicationManager
    {
        private MavlinkComm _mavlinkComm;
        private readonly ClientWebSocket _webSocket;
        private readonly SerialPort _serialPort;
        private readonly CancellationTokenSource _webSocketCts;
        private readonly CancellationTokenSource _serialPortCts;
        private MsgSendToApp _msgSendToApp;
        private MsgReceiveFromApp _msgReceiveFromApp;
        private MsgSendToCabinet _msgSendToCabinet;
        private MsgReceiveFromCabinet _msgReceiveFromCabinet;


        public AdditionalCommunicationManager(MavlinkComm mavlinkComm)
        {
            _mavlinkComm = mavlinkComm;
            _webSocket = new ClientWebSocket();
            _serialPort = new SerialPort();
            _webSocketCts = new CancellationTokenSource();
            _serialPortCts = new CancellationTokenSource();
            _msgSendToApp = new MsgSendToApp();
            _msgReceiveFromApp = new MsgReceiveFromApp();
            _msgSendToCabinet = new MsgSendToCabinet();
            _msgReceiveFromCabinet = new MsgReceiveFromCabinet();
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
                    _ = Task.Run(SendMsgToAppAsync); // 启动接收消息线程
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
        public void ConnectCabinet(string serialPortName, int baudRate)
        {
            try
            {
                if (!_serialPort.IsOpen)
                {
                    _serialPort.PortName = serialPortName;
                    _serialPort.BaudRate = baudRate;
                    _serialPort.DataReceived += OnSerialDataReceived;
                    _serialPort.Open();
                    _ = Task.Run(SendMsgToCabinetAsync);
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
            _serialPortCts.Cancel();
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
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
                            continue;
                        }
                        var message = System.Text.Json.JsonSerializer.Deserialize<MsgReceiveFromApp>(messageJson);
                        HandleMsgReceiveFromApp(message);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"WebSocket error: {ex.Message}");
                }
            }
        }

        // 处理来自 APP 的消息
        private void HandleMsgReceiveFromApp(MsgReceiveFromApp message)
        {
            _msgReceiveFromApp = message;
            if (message.TakeOff)
            {
                Console.WriteLine(message.TakeOff);
                // 控制飞控起飞逻辑
            }
        }
        // 处理送往 APP 的消息
        private void HandleMsgSendToApp()
        {

            _msgSendToApp.Lat = _mavlinkComm.PX4.DroneStates[1].GpsRawInt.lat;  


        }
        // 发送信息到机柜
        private async Task SendMsgToCabinetAsync()
        {
            while (!_serialPortCts.Token.IsCancellationRequested)
            {
                try
                {
                    if (_serialPort.IsOpen)
                    {
                        HandleMsgSendTocCabinet();
                        var json = System.Text.Json.JsonSerializer.Serialize(_msgSendToCabinet);
                        _serialPort.WriteLine(json);
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SeralPort error: {ex.Message}");

                }
               

            }
            
        }

        // 接收机柜的信息
        private void OnSerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            var data = _serialPort.ReadLine();
            var message = System.Text.Json.JsonSerializer.Deserialize<MsgReceiveFromCabinet>(data);
            HandleCabinetMessage(message);
        }

        // 处理来自机柜的消息
        private void HandleCabinetMessage(MsgReceiveFromCabinet message)
        {
            Console.WriteLine(message.LandAvailable);

            if (message.LandAvailable)
            {
                // 控制飞控降落逻辑
            }
        }

        // 处理送往机柜的消息

        private void HandleMsgSendTocCabinet()
        {

        }
        // 数据结构
        private class MsgSendToApp
        {
            public int Lat { get; set; }
            public int Lon { get; set; }
            public bool Delivered { get; set; }
            public bool DeliverAvailable { get; set; }
            public bool Flying { get; set; }
        }

        private class MsgReceiveFromApp
        {
            public bool TakeOff { get; set; }
        }

        private class MsgSendToCabinet
        {
            public bool Delivered { get; set; }
        }

        private class MsgReceiveFromCabinet
        {
            public bool LandAvailable { get; set; }
        }
    }

    

}
