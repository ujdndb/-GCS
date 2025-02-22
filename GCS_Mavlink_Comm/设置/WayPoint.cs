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
        /// 航点发送
        /// </summary>
        /// <param name="systemID">系统ID</param>
        /// <param name="componentID">组件ID</param>
        /// <param name="waypointnum">航点序号</param>
        /// <param name="lat">纬度</param>
        /// <param name="lng">经度</param>
        /// <param name="alt">高度</param>
        /// <param name="command">航点命令</param>
        /// <returns></returns>
        public static byte[] WayPoint(byte systemID, byte componentID,int waypointnum,float lat,float lng,float alt, MAVLink.MAV_CMD command)
        {
            var missionItem = new MAVLink.mavlink_mission_item_t
            {
                target_system = systemID,
                target_component = componentID,
                seq = (ushort)waypointnum,
                command = (ushort)command,
                x = lat,
                y = lng,
                z = alt,
                frame = (byte)MAVLink.MAV_FRAME.GLOBAL_RELATIVE_ALT,
                autocontinue = 1,
                current = (byte)(waypointnum == 0 ? 1 : 0)
            };


            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_ITEM, missionItem);
            return packet;
        }

    }
}