using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GCS_Mavlink_Base;

namespace GCS_Mavlink_Comm
{
    
    public class CabinetComm : MavlinkTransceiver
    {
        public MsgSendToCabinet _msgSendToCabinet;
        public MsgReceiveFromCabinet _msgReceiveFromCabinet;
        public CabinetComm()
        {
            _msgSendToCabinet = new MsgSendToCabinet();
            _msgReceiveFromCabinet = new MsgReceiveFromCabinet();
        }

        public void Send()
        {
            try
            {
                var json = JsonSerializer.Serialize(_msgSendToCabinet);
                byte[] data = Encoding.UTF8.GetBytes(json);
                Write(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发送数据到机柜失败: {ex.Message}");
            }


        }
        public void Receive()
        {
            try
            {
                byte[] buffer = new byte[1024];
                Stream dataStream = Data();
                int bytesRead = dataStream.Read(buffer, 0, buffer.Length);
                if (bytesRead > 0)
                {
                    string messageJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    var message = JsonSerializer.Deserialize<MsgReceiveFromCabinet>(messageJson);
                    _msgReceiveFromCabinet = message;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"从机柜接收数据错误: {ex.Message}");

            }
        }
        /***********消息数据结构************/

        //送往餐柜的消息
        public class MsgSendToCabinet
        {
            public bool LandApply { get; set; }//申请降落

        }
        //从餐柜接收的消息
        public class MsgReceiveFromCabinet
        {
            public bool LandAvailable { get; set; }//可降落
            public int BoxState { get; set; }//餐盒状态: 0-未知 1-已存储 2-已取走 
        }

    }
}
