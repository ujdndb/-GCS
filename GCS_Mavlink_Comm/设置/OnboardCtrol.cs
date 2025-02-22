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
        public static byte[] OnboardCtrol(uint ctrol, byte systemID, byte componentID)
        {
            var OnboardCtrol = new MAVLink.mavlink_uav_command_t()
            {
                timestamp = 0,
                command = ctrol,
                param1 = 0,
                param2 = 0,
                param3 = 0
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.UAV_COMMAND, OnboardCtrol, false, systemID, componentID);
            return packet;
        }
    }
}