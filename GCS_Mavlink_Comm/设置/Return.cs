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
        /// 返航
        /// </summary>
        /// <param name="systemID">目标ID</param>
        /// <param name="componentID">目标组件ID</param>
        /// <returns></returns>
        public static byte[] Return(byte systemID, byte componentID)
        {
            var returnCommand = new MAVLink.mavlink_command_long_t()
            {
                target_system = systemID,
                target_component = componentID,
                command = (ushort)MAVLink.MAV_CMD.RETURN_TO_LAUNCH,         //返航指令
                confirmation = 0,
                param1 = 0,
                param2 = 0,                                   
                param3 = 0,                                        
                param4 = 0,                                        
                param5 = 0,                                  
                param6 = 0,                                  
                param7 = 0                                        
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, returnCommand);
            return packet;
        }
    }
}