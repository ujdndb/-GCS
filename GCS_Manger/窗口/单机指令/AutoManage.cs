using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using GCS_Mavlink_Comm;
using GMap.NET.MapProviders;
using Sunny.UI;
using static GCS_Mavlink_Comm.AppServerComm;
using static GCS_Mavlink_Comm.CabinetComm;

namespace GCS_Manger
{
    public class AutoManage
    {
        private MavlinkComm _mavlinkComm;
        private CommConnect _commconnect;
        const int _ID = 1;
        bool _active = false;
        public AutoManage(MavlinkComm mavlinkComm)
        {
            _mavlinkComm = mavlinkComm;
        }

        private bool ConnStatus=> _mavlinkComm.AppServerComm.ConnStatus && _mavlinkComm.CabinetComm.ConnStatus;
        public bool Active => _active; //&& ConnStatus;

        public bool True { get; private set; }
       

        public async Task Start()
        {
            
            _active = true;
            var msgCabinet = new MsgSendToCabinet();
            int ExWarehouse = -1;
            bool Send_Finnish = false;
         


            while (Active)
            {
                // 发往APP
                
                _mavlinkComm.AppServerComm._msgSendToApp.Lon = _mavlinkComm.PX4.DroneStates[_ID].GlobalPositionInt.lon;
                _mavlinkComm.AppServerComm._msgSendToApp.Lat = _mavlinkComm.PX4.DroneStates[_ID].GlobalPositionInt.lat;
                _mavlinkComm.AppServerComm._msgSendToApp.BoxState = _mavlinkComm.CabinetComm._msgReceiveFromCabinet.BoxState;
                if (!_mavlinkComm.AppServerComm._msgSendToApp.Flying)//（APP）可送餐标志位判：连接状态正常，不在飞行
                {
                    _mavlinkComm.AppServerComm._msgSendToApp.DeliverAvailable = true;
                }
                else
                {
                    _mavlinkComm.AppServerComm._msgSendToApp.DeliverAvailable = false;
                }
                await _mavlinkComm.AppServerComm.Send();
                if (_mavlinkComm.PX4.DroneStates[_ID].VFRHUD.throttle != 0)//（APP）飞行状态标志位判断
                {
                    _mavlinkComm.AppServerComm._msgSendToApp.Flying = true;
                }
                else
                {
                    _mavlinkComm.AppServerComm._msgSendToApp.Flying = false;
                }
                
                //发往机柜
                if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq == 3  && !_mavlinkComm.CabinetComm._msgSendToCabinet.LandApply) // （餐柜）申请降落标志位判断：任务序号执行机柜上方
                {
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Land";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "011";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Window = 1;
                    _mavlinkComm.CabinetComm._msgSendToCabinet.LandApply = true;
                    _mavlinkComm.CabinetComm.Send();
                    Console.WriteLine($" 向机柜发送信息：无人机{_ID} 请求降落");
                    Console.WriteLine($"{_mavlinkComm.CabinetComm._msgReceiveFromCabinet.LandAvailable} ");
                }
                else if ( _mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq >= 7 || _mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq < 2) // （餐柜）申请降落标志位判断：无人机与机柜顶起飞
                {
                    if(_mavlinkComm.CabinetComm._msgSendToCabinet.LandApply && _mavlinkComm.CabinetComm._msgReceiveFromCabinet.LandAvailable)
                    {
                        _mavlinkComm.CabinetComm._msgSendToCabinet.LandApply = false;
                        _mavlinkComm.CabinetComm.Send();
                        _mavlinkComm.CabinetComm._msgReceiveFromCabinet.LandAvailable = false;
                        Console.WriteLine($" 向机柜发送信息：无人机{_ID} 已返航");
                    }  
                }
                //if (!Send_Finnish)//发送手机后四位给机柜，进行无人机取餐
                //{
                //    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
                //    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "006";
                //    _mavlinkComm.CabinetComm._msgSendToCabinet.To_Tel_Number = "8912";
                //    _mavlinkComm.CabinetComm.Send();
                //    Send_Finnish = true;
                //    Console.WriteLine(Send_Finnish);
                //}
                //else
                //{
                //     _mavlinkComm.CabinetComm._msgSendToCabinet.LandApply = false;
                //     _mavlinkComm.CabinetComm._msgReceiveFromCabinet.LandAvailable = false;
                //
                // }


                //自动取餐
                if (_mavlinkComm.CabinetComm._msgReceiveFromCabinet.BoxPosition != 0)
                {
                    ExWarehouse = _mavlinkComm.CabinetComm._msgReceiveFromCabinet.BoxPosition -1;
                }
                if(_mavlinkComm.CabinetComm._msgReceiveFromCabinet.OrderNumber != 0)
                {
                    _mavlinkComm.CabinetComm._msgExWarehouse.WarehouseNum = ExWarehouse;
                    _mavlinkComm.CabinetComm.SendWarehouseNum();
                    Console.WriteLine($"餐盒出库，库位号：{ExWarehouse}");
                    _mavlinkComm.CabinetComm._msgReceiveFromCabinet.OrderNumber = 0;
                }
                if(_mavlinkComm.CabinetComm._msgReceiveFromCabinet.Message_ID =="007" && !_mavlinkComm.CabinetComm._msgSendToCabinet.GrabFinnish)//堆垛机移到顶部，夹取餐盒，并返回机柜夹取完成
                {

                    //Form1.IsTips = true;
                    Console.WriteLine("sssssssssssss");
                    const int CMD_ID = 1;
                    byte[] packet = SetCMD.SetActuator(CMD_ID, 0, 1f);
                    _mavlinkComm.PX4.Send(packet);
                     _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "008";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.GrabFinnish = true;
                   _mavlinkComm.CabinetComm.Send();
                }

                //发往无人机
                if (_mavlinkComm.PX4.DroneStates[_ID].VFRHUD.throttle == 0&& _mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq == 0 && _mavlinkComm.CabinetComm._msgReceiveFromCabinet.ReadyToFly)// 起飞指令：收到APP指令且油门为0  && _mavlinkComm.AppServerComm._msgReceiveFromApp.TakeOff
                {
                    //Console.WriteLine($"From App: TakeOff {_mavlinkComm.AppServerComm._msgReceiveFromApp.TakeOff}");
                    // 控制飞控起飞逻辑
                    Form1.IsTips = true;
                    byte[] packet;
                    const int CMD_ID = 1;
                    //夹取餐盒
                    //packet = SetCMD.SetActuator(CMD_ID, 0, -1f);
                    //_mavlinkComm.PX4.Send(packet);
                    //切换任务模式
                    packet = SetCMD.FlyMode(CMD_ID, 0, "Mission");
                    _mavlinkComm.PX4.Send(packet);
                    //解锁
                    packet = SetCMD.Arm(CMD_ID, 0);
                    _mavlinkComm.PX4.Send(packet);
                    Console.WriteLine("Take Off");
                    await Task.Delay(5000);
                    _mavlinkComm.AppServerComm._msgReceiveFromApp.TakeOff = false;
                    _mavlinkComm.TakeoffCabinetComm._msgReceiveFromTakeoffCabinet.ReadyToFly = false;
                }
                
                if(_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq == 2&&! _mavlinkComm.CabinetComm._msgSendToCabinet.FlySuccess)//无人机成功起飞，起飞柜复位
                {
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "010";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.FlySuccess = true;
                    _mavlinkComm.CabinetComm.Send();
                }

                //if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq == 3 && !_mavlinkComm.CabinetComm._msgReceiveFromCabinet.LandAvailable)// 返航指令：到达任务点且未收到机柜指令
                //{
                //    await Task.Delay(10000);   //10秒内没收到机柜消息
                //    if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq == 3 && !_mavlinkComm.CabinetComm._msgReceiveFromCabinet.LandAvailable)// 返航指令：到达任务点且未收到机柜指令
                //    {
                //        Console.WriteLine(" 情况不对，赶快撤退");
                //        byte[] packet;
                //        const int CMD_ID = 1;
                //        //返航
                //        packet = SetCMD.Return(CMD_ID, 0);
                //        _mavlinkComm.PX4.Send(packet);
                //        _active = false;
                //    }
                //}


                //----------------------------------------------------------------------------------------------------
                //if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq == 5&& !_mavlinkComm.CabinetComm._msgSendToCabinet.Land)//飞机降落
                //{
                //    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "013";
                //    _mavlinkComm.CabinetComm._msgSendToCabinet.Window = 1;
                //    _mavlinkComm.CabinetComm._msgSendToCabinet.Land = true;
                //    _mavlinkComm.CabinetComm.Send();
                //}

                //if (_mavlinkComm.CabinetComm._msgReceiveFromCabinet.Message_ID == "014"&&!_mavlinkComm.CabinetComm._msgSendToCabinet.ReleaseFinnish)
                //{
                //    Form1.IsTips = true;
                //    byte[] packet;
                //    const int CMD_ID = 1;
                //    packet = SetCMD.SetActuator(CMD_ID, 0, -1f);
                //    _mavlinkComm.PX4.Send(packet);
                //    _mavlinkComm.CabinetComm._msgSendToCabinet.ReleaseFinnish = true;
                //    _mavlinkComm.CabinetComm._msgReceiveFromCabinet.Message_ID = "015";
                //    _mavlinkComm.CabinetComm.Send();
                //}

                //if(_mavlinkComm.CabinetComm._msgReceiveFromCabinet.Message_ID == "016"&&!_mavlinkComm.CabinetComm._msgReceiveFromCabinet.ReadyToFly2)
                //{
                //    _mavlinkComm.CabinetComm._msgReceiveFromCabinet.ReadyToFly2 = true;
                //    _mavlinkComm.CabinetComm.Send();
                //}
//----------------------------------------------------------------------------------------------------------------------------------------------

                if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq == 7 && !_mavlinkComm.CabinetComm._msgSendToCabinet.FlySuccess2)

                {
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Land";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "017";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.FlySuccess2 = true;
                    _mavlinkComm.CabinetComm.Send();

                }

                if(_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq == 8&& !_mavlinkComm.CabinetComm._msgSendToCabinet.LandApply2)
                {
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "019";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.LandApply2 = true;
                    _mavlinkComm.CabinetComm.Send();
                }

                if(_mavlinkComm.PX4.DroneStates[_ID].VFRHUD.throttle == 0&& !_mavlinkComm.CabinetComm._msgSendToCabinet.Land2 && _mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq > 8)
                {
                    
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "021";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Land2= true;
                    _mavlinkComm.CabinetComm.Send();
                    Console.WriteLine("sssssssssssssssssssssssss");
                }
                await Task.Delay(100); // 调整间隔时间（毫秒）
            }
                
        }
        public void ShutOff()
        {
            _mavlinkComm.AppServerComm._msgSendToApp.DeliverAvailable = false;
            _mavlinkComm.CabinetComm._msgSendToCabinet.LandApply = false;


            byte[] packet;
            const int CMD_ID = 1;
            //返航
            packet = SetCMD.Return(CMD_ID, 0);
            _mavlinkComm.PX4.Send(packet);
            _active = false;
        }

    }
}
