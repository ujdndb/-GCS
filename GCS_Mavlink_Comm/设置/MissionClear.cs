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
        /// 航线任务清除
        /// </summary>
        /// <param name="systemID">目标ID</param>
        /// <param name="componentID">目标组件ID</param>
        /// <returns></returns>
        public static byte[] MissionClear(byte systemID, byte componentID)
        {
            var missionClear = new MAVLink.mavlink_mission_clear_all_t()
            {
                target_system = systemID,
                target_component = componentID,
                mission_type = (byte)MAVLink.MAV_MISSION_TYPE.RALLY,
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_CLEAR_ALL, missionClear);
            return packet;
        }
    }
}
