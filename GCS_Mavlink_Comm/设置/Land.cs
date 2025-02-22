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
        /// 原地降落
        /// </summary>
        /// <param name="systemID">目标ID</param>
        /// <param name="componentID">目标组件ID</param>
        /// <returns></returns>
        public static byte[] Land(byte systemID, byte componentID)
        {
            var landCommand = new MAVLink.mavlink_command_long_t()
            {
                target_system = systemID,
                target_component = componentID,
                command = (ushort)MAVLink.MAV_CMD.LAND_LOCAL,         //原地降落
                confirmation = 0,                                               
                param1 = 0,                                                    
                param2 = float.NaN,                                   //与着陆位置的最大偏移，NAN表示不使用
                param3 = 1.0f,                                        //降落速率（m/s），1.0为默认值
                param4 = 0.0f,                                        //目标偏航角，0.0表示保持当前偏航角
                param5 = float.NaN,                                   //NAN表示当前位置
                param6 = float.NaN,                                   //NAN表示当前位置
                param7 = 0.0f                                         //地面高度。0表示着陆到地面
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, landCommand);
            return packet;
        }
    }
}