using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GCS_Mavlink_Comm;

namespace GCS_Manger.AdditionalCMD
{
    public class AddSetCMD
    {
        private static MAVLink.MavlinkParse mavlinkParse = new MAVLink.MavlinkParse();

        
        public static byte[] GripperGrab(byte systemID, byte componentID)
        {
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 211;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = 1f;
            mavlink_command_long_t.param2 = (float)MAVLink.GRIPPER_ACTIONS.GRIPPER_ACTION_GRAB;
            mavlink_command_long_t.param3 = 0f;
            mavlink_command_long_t.param4 = 0f;
            mavlink_command_long_t.param5 = 0f;
            mavlink_command_long_t.param6 = 0f;
            mavlink_command_long_t.param7 = 0f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] GripperRelease(byte systemID, byte componentID)
        {
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 211;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = 1f;
            mavlink_command_long_t.param2 = (float)MAVLink.GRIPPER_ACTIONS.GRIPPER_ACTION_RELEASE;
            mavlink_command_long_t.param3 = 0f;
            mavlink_command_long_t.param4 = 0f;
            mavlink_command_long_t.param5 = 0f;
            mavlink_command_long_t.param6 = 0f;
            mavlink_command_long_t.param7 = 0f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] SetActuator(byte systemID, byte componentID, float val)
        {
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 187;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = val;
            mavlink_command_long_t.param2 = 0f;
            mavlink_command_long_t.param3 = 0f;
            mavlink_command_long_t.param4 = 0f;
            mavlink_command_long_t.param5 = 0f;
            mavlink_command_long_t.param6 = 0f;
            mavlink_command_long_t.param7 = 0f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }
       
    }
}
