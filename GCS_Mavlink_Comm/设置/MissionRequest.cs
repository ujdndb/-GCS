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
        /// 上锁
        /// </summary>
        /// <param name="systemID">目标ID</param>
        /// <param name="componentID">目标组件ID</param>
        /// <returns></returns>
        public static byte[] MissionRequest(byte systemID, byte componentID,ushort index, byte type)
        {
            var missionRequest = new MAVLink.mavlink_mission_request_t()
            {
                target_system = systemID,
                target_component = componentID,
                seq = index,
                mission_type=type,
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST, missionRequest);
            return packet;
        }
    }
}