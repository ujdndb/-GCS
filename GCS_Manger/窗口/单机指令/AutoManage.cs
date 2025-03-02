using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using GCS_Mavlink_Comm;
using static GCS_Mavlink_Comm.AppServerComm;
using static GCS_Mavlink_Comm.CabinetComm;

namespace GCS_Manger
{
    public class AutoManage
    {
        private MavlinkComm _mavlinkComm;
        const int _ID = 1;
        bool _active = false;
        public AutoManage(MavlinkComm mavlinkComm)
        {
            _mavlinkComm = mavlinkComm;
        }

        private bool ConnStatus=> _mavlinkComm.AppServerComm.ConnStatus && _mavlinkComm.CabinetComm.ConnStatus;
        public bool Active => _active&& ConnStatus;
        public async Task Start()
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
            //发往餐柜
            if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq >= 2) // （餐柜）申请降落标志位判断：任务序号执行机柜上方
            {
                _mavlinkComm.CabinetComm._msgSendToCabinet.LandApply = true;
            }
            else
            {
                _mavlinkComm.CabinetComm._msgSendToCabinet.LandApply = false;
            }
            _mavlinkComm.CabinetComm.Send();
            //发往无人机
            if (_mavlinkComm.AppServerComm._msgReceiveFromApp.TakeOff && _mavlinkComm.PX4.DroneStates[_ID].VFRHUD.throttle == 0)// 起飞指令：收到APP指令且油门为0
            {
                Console.WriteLine($"From App: TakeOff {_mavlinkComm.AppServerComm._msgReceiveFromApp.TakeOff}");
                // 控制飞控起飞逻辑
                byte[] packet;
                const int CMD_ID = 0;
                //夹取餐盒
                packet = SetCMD.SetActuator(CMD_ID, 0, -1f);
                _mavlinkComm.PX4.Send(packet);
                //切换任务模式
                packet = SetCMD.FlyMode(CMD_ID, 0, "Mission");
                _mavlinkComm.PX4.Send(packet);
                //解锁
                packet = SetCMD.Arm(CMD_ID, 0);
                _mavlinkComm.PX4.Send(packet);
                Console.WriteLine("Take Off");
            }
            if (_mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq >= 3 && !_mavlinkComm.CabinetComm._msgReceiveFromCabinet.LandAvailable)// 返航指令：到达任务点且未收到机柜指令
            {
                byte[] packet;
                const int CMD_ID = 0;
                //返航
                packet = SetCMD.Return(CMD_ID, 0);
                _mavlinkComm.PX4.Send(packet);
            }
            _active = true;
        }
        public void ShutOff()
        {
            _mavlinkComm.AppServerComm._msgSendToApp.DeliverAvailable = false;
            _mavlinkComm.CabinetComm._msgSendToCabinet.LandApply = false;


            byte[] packet;
            const int CMD_ID = 0;
            //返航
            packet = SetCMD.Return(CMD_ID, 0);
            _mavlinkComm.PX4.Send(packet);
            _active = false;
        }
    }
}
