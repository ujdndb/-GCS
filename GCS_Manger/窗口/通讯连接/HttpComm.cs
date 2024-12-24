using System;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.IO;
using System.Net;
using GCS_Mavlink_Comm;

namespace GCS_Manger.HttpComm
{
    public static class MessageAppSend
    {
        public static int A { get; set; }
        public static int B { get; set; }


    }

    public class AppCommunicationManager
    {


        private class MessageAppSend_Template
        {
            public int A { get; set; }
            public int B { get; set; }


        }

        private class MessageAppReceive
        {
            public int C { get; set; }
            public int D { get; set; }
        }
        //public AppCommunicationManager()
        //{
        //    //MessageAppSend MessageAppSend  = new MessageAppSend();
        //}

        private CancellationTokenSource cancellationTokenSource;

        //public event Action<MessageAppReceive> OnMessageReceived;

        public void Start()
        {
            cancellationTokenSource = new CancellationTokenSource();

            // 启动发送线程
            Task.Run(() => SendThread(cancellationTokenSource.Token));

            // 启动接收线程
            Task.Run(() => StartHttpServer(cancellationTokenSource.Token));
        }

        public void Stop()
        {
            cancellationTokenSource?.Cancel();
        }

       

        private async Task SendThread(CancellationToken token)
        {
            var httpClient = new HttpClient(); // 定义 HttpClient
            var serverUrl = "http://192.168.1.106/APPserver.php"; // 在线程内定义 URL
            var messageAppSend = new MessageAppSend_Template();
            
            
            while (!token.IsCancellationRequested)
            {
                try
                {
                    //var message = new MessageAppSend();
                    //message.A = a;
                    //message.B = b;
                    
                    messageAppSend.A = MessageAppSend.A;
                    var jsonContent = new StringContent(
                        JsonSerializer.Serialize(messageAppSend),
                        System.Text.Encoding.UTF8,
                        "application/json"
                    );


                    //var data = new
                    //{
                    //    A = 10,
                    //    B = 20
                    //};

                    //var json = JsonSerializer.Serialize(data);

                    //// 创建 HttpContent 对象
                    //var content = new StringContent(json, Encoding.UTF8, "application/json");

                    //// 向 PHP 服务器发送 POST 请求
                    //var response_ = await httpClient.PostAsync(serverUrl, content);

                    //// 读取服务器响应
                    //var responseContent = await response_.Content.ReadAsStringAsync();

                    //// 输出响应内容
                    //Console.WriteLine(responseContent);
                


                    Console.WriteLine($"Sending data: a={messageAppSend.A}, b={messageAppSend.B}");

                    var response = await httpClient.PostAsync(serverUrl, jsonContent, token);
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Data sent successfully.");
                        Console.WriteLine(response.Content.ReadAsStringAsync());

                    }
                    else
                    {
                        Console.WriteLine($"Failed to send data: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Send error: {ex.Message}");
                }

                await Task.Delay(1000, token);
            }
        }

        private async Task StartHttpServer(CancellationToken token)
        {
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:5000/");
            listener.Start();
            Console.WriteLine("HTTP Server started on http://localhost:5000/");

            while (!token.IsCancellationRequested)
            {
                try
                {
                    var context = await listener.GetContextAsync();
                    var request = context.Request;

                    using (var reader = new StreamReader(request.InputStream))
                    {
                        var requestData = await reader.ReadToEndAsync();
                        Console.WriteLine($"Received data: {requestData}");

                        var serverMessage = JsonSerializer.Deserialize<MessageAppReceive>(requestData);


                        if (serverMessage != null)
                        {
                            //OnMessageReceived?.Invoke(serverMessage);
                        }
                    }

                    var response = context.Response;
                    var responseString = "Message received successfully";
                    byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
                    response.ContentLength64 = buffer.Length;
                    await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    response.OutputStream.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"HTTP Server error: {ex.Message}");
                }
            }

            listener.Stop();
            Console.WriteLine("HTTP Server stopped.");
        }
    }
}