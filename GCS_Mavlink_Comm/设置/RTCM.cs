using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GCS_Mavlink_Comm
{
    public partial class SetCMD
    {
        private static uint _sequenceId = 0;
        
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
                len = (byte)Math.Min(rtcmData.Length, 180),
                flags = 0,
                data = new byte[180]
            };

            Array.Copy(rtcmData, rtcmMessage.data, rtcmMessage.len);

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.GPS_RTCM_DATA, rtcmMessage, false, systemID, componentID);
            return packet;

        }
        /// <summary>
        /// 差分数据发送
        /// </summary>
        /// <param name="systemID">系统ID</param>
        /// <param name="componentID">组件ID</param>
        /// <param name="rtcmData">差分数据</param>
        /// <param name="mavlinkComm">mavlink句柄</param>
        /// <returns></returns>
        public static void RTCM(byte systemID, byte componentID, byte[] rtcmData, MavlinkComm mavlinkComm)
        {
            const int maxMessageLength = 180;
            var rtcmMessage = new MAVLink.mavlink_gps_rtcm_data_t()
            {
                len = 0,
                flags = 0,
                data = new byte[180]
            };
            if (rtcmData.Length < maxMessageLength)
            {
                rtcmMessage.len = (byte)rtcmData.Length;
                rtcmMessage.flags = (byte)((_sequenceId & 0x1F) << 3);
                Array.Copy(rtcmData, rtcmMessage.data, rtcmMessage.len);
                byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.GPS_RTCM_DATA, rtcmMessage, false, systemID, componentID);
                mavlinkComm.PX4.Send(packet);
                //memcpy(&mavlinkRtcmData.data, message.data(), message.size());
                //sendMessageToVehicle(mavlinkRtcmData);
            }
            else
            {
                // We need to fragment

                uint fragmentId = 0;         // Fragment id indicates the fragment within a set
                int start = 0;
                while (start < rtcmData.Length)
                {
                    int length = Math.Min(rtcmData.Length - start, maxMessageLength);
                    rtcmMessage.flags = 1;                      // LSB set indicates message is fragmented
                    rtcmMessage.flags |= (byte)(fragmentId++ << 1);     // Next 2 bits are fragment id
                    rtcmMessage.flags |= (byte)((_sequenceId & 0x1F) << 3);     // Next 5 bits are sequence id
                    rtcmMessage.len = (byte)length;
                    Array.Copy(rtcmData, start, rtcmMessage.data, 0, rtcmMessage.len);
                    byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.GPS_RTCM_DATA, rtcmMessage, false, systemID, componentID);
                    mavlinkComm.PX4.Send(packet);
                    //memcpy(&mavlinkRtcmData.data, message.data() + start, length);
                    //sendMessageToVehicle(mavlinkRtcmData);
                    start += length;
                }
            }
            ++_sequenceId;

            
        }
    }

}