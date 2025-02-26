using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GCS_Mavlink_Base;

namespace GCS_Mavlink_Comm
{

    public class AppServerComm
    {
        private ClientWebSocket _webSocket;
        private CancellationTokenSource _webSocketCts;
        public MsgSendToApp _msgSendToApp;
        public MsgReceiveFromApp _msgReceiveFromApp;
        private bool _isConnect = false;

        public AppServerComm()
        {
            //_webSocket = new ClientWebSocket();
            //_webSocketCts = new CancellationTokenSource();
            _msgSendToApp = new MsgSendToApp();
            _msgReceiveFromApp = new MsgReceiveFromApp();
        }
        public bool ConnStatus => _isConnect;



        public async Task Connect(string webSocketUri)
        {
            try
            {
                _webSocket = new ClientWebSocket();
                _webSocketCts = new CancellationTokenSource();
                _msgReceiveFromApp = new MsgReceiveFromApp();
                if (_webSocket.State != WebSocketState.Open)
                {
                    await _webSocket.ConnectAsync(new Uri(webSocketUri), _webSocketCts.Token);
                    _isConnect = true;
                    Console.WriteLine("成功连接到 APP服务器");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接 APP服务器失败: {ex.Message}");
            }
        }
       
        public async Task Disconnect()
        {
            try 
            {
                if (_webSocket.State == WebSocketState.Open)
                {
                    await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
                    _webSocketCts.Cancel();
                    _webSocket.Dispose();
                    _webSocket = null;
                    _webSocketCts.Dispose();
                    _webSocketCts = null;
                    _isConnect = false;
                }
                Console.WriteLine("与 APP服务器的连接已断开。");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"断开 APP服务器连接失败: {ex.Message}");
            }


        }
           
        

        public async Task Send()
        {
            try
            {
                if (_webSocket.State == WebSocketState.Open)
                {
                    var json = JsonSerializer.Serialize(_msgSendToApp);
                    ArraySegment<byte> bytesToSend = new ArraySegment<byte>(Encoding.UTF8.GetBytes(json));
                    await _webSocket.SendAsync(bytesToSend, WebSocketMessageType.Text, true, _webSocketCts.Token);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发送数据到机柜失败: {ex.Message}");
            }


        }
        public async Task Receive()
        {
            try
            {
                byte[] buffer = new byte[1024];
                var result = await _webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), _webSocketCts.Token);
                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var messageJson = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    var message = JsonSerializer.Deserialize<MsgReceiveFromApp>(messageJson);
                    _msgReceiveFromApp = message;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"从APP服务器接收数据错误: {ex.Message}");

            }
        }
        /***********消息数据结构************/

        //送往App服务器的消息
        public class MsgSendToApp
        {
            public int Lon { get; set; }//经度
            public int Lat { get; set; } //纬度
            public int BoxState { get; set; }//餐盒状态: 0-未知 1-已存储 2-已取走 
            public bool DeliverAvailable { get; set; }//可送餐
            public bool Flying { get; set; }//正在飞行
        }
        //从App服务器接收的消息
        public class MsgReceiveFromApp
        {
            public bool TakeOff { get; set; }//起飞
        }

    }
}
