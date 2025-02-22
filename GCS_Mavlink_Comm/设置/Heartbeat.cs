using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GCS_Mavlink_Comm
{
    public partial class SetCMD
    {
        /// <summary>
        /// 心跳包
        /// </summary>
        /// <returns></returns>
        public static byte[] Heartbeat()
        {
            var heartbeat = new MAVLink.mavlink_heartbeat_t()
            {
                type = (byte)MAVLink.MAV_TYPE.GCS,                //类型为地面站
                autopilot = (byte)MAVLink.MAV_AUTOPILOT.INVALID,  //驾驶仪类型设置为无效
                base_mode = 0,                                    //地面站不需要设置基础模式
                custom_mode = 0,                                  //自定义模式，地面站设置为0
                system_status = (byte)MAVLink.MAV_STATE.STANDBY,  //系统状态，地面站设置为待机状态
                mavlink_version = 3                               //mavlink协议版本  
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.HEARTBEAT, heartbeat);
            return packet;
        }
    }
}
