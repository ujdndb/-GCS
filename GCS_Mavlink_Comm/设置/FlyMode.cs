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
        /// 解锁
        /// </summary>
        /// <param name="systemID">目标ID</param>
        /// <param name="componentID">目标组件ID</param>
        /// <returns></returns>
        public static byte[] FlyMode(byte systemID, byte componentID,string mode)
        {
            uint baseMode = (uint)MAVLink.MAV_MODE_FLAG.CUSTOM_MODE_ENABLED;

            FlyMode flyMode;
            Enum.TryParse(mode, out flyMode);

            var flyModeCommand = new MAVLink.mavlink_command_long_t()
            {
                target_system = systemID,
                target_component = componentID,
                command = (ushort)MAVLink.MAV_CMD.DO_SET_MODE,       //飞行模式
                confirmation = 0,                                             //确认标志
                param1 = baseMode,                                   //基础模式               
                param2 = (uint)flyMode,                                 //自定义模式
                param3 = 0,
                param4 = 0,
                param5 = 0,
                param6 = 0,
                param7 = 0
            };

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, flyModeCommand);
            return packet;
        }
    }
}
