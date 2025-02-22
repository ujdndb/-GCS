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
        /// 差分数据发送
        /// </summary>
        /// <param name="systemID">系统ID</param>
        /// <param name="componentID">组件ID</param>
        /// <param name="rtcmData">差分数据</param>
        /// <returns></returns>
        public static byte[] RTCM(byte systemID, byte componentID,byte[] rtcmData)
        {
            var rtcmMessage = new MAVLink.mavlink_gps_rtcm_data_t()
            {
                len = (byte)Math.Min(rtcmData.Length,180),
                flags=0,
                data = new byte[180]
            };

            Array.Copy(rtcmData, rtcmMessage.data, rtcmMessage.len);

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.GPS_RTCM_DATA,rtcmMessage,false,systemID,componentID);
            return packet;
        }
    }
}