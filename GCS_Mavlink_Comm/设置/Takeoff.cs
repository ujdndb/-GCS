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
        /// 一键起飞（高度5m）
        /// </summary>
        /// <param name="systemID">目标ID</param>
        /// <param name="componentID">目标组件ID</param>
        /// <returns></returns>
        public static byte[] Takeoff(byte systemID, byte componentID)
        {
            var takeoffCommand = new MAVLink.mavlink_command_long_t()
            {
                target_system = systemID,
                target_component = componentID,
                command = (ushort)MAVLink.MAV_CMD.TAKEOFF,      //本地起飞   
                confirmation = 0,                                               
                param1 = 0,                                                     
                param2 = 0,
                param3 = 0,
                param4 = float.NaN,   //目标航向角
                param5 = float.NaN,   //当前X位置
                param6 = float.NaN,   //当前Y位置
                param7 = 5           //起飞高度（m）  
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, takeoffCommand);
            return packet;
            
        }
    }
}