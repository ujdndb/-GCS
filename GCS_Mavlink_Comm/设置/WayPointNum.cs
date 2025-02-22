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
        /// 航点总数
        /// </summary>
        /// <param name="systemID">系统ID</param>
        /// <param name="componentID">组件ID</param>
        /// <param name="num">航点总数</param>
        /// <returns></returns>
        public static byte[] WayPointNum(byte systemID, byte componentID,int num)
        {
            var waypointNum = new MAVLink.mavlink_mission_count_t()
            {
                target_system = systemID,
                target_component = componentID,
                count = (ushort)num
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_COUNT, waypointNum);
            return packet;
        }
    }
}