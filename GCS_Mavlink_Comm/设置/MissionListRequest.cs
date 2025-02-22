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
        /// 获取航点任务
        /// </summary>
        /// <param name="systemID">目标ID</param>
        /// <param name="componentID">目标组件ID</param>
        /// <returns></returns>
        public static byte[] MissionListRequest(byte systemID, byte componentID)
        {
            var missionListRequest = new MAVLink.mavlink_mission_request_list_t()
            {
                target_system = systemID,
                target_component = componentID,
                mission_type = (byte)MAVLink.MAV_MISSION_TYPE.MISSION

            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST_LIST, missionListRequest);
            return packet;
        }
    }
}