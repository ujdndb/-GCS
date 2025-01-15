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

        public static byte[] Arm(byte systemID, byte componentID)
        {
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 400;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = 1f;
            mavlink_command_long_t.param2 = 0f;
            mavlink_command_long_t.param3 = 0f;
            mavlink_command_long_t.param4 = 0f;
            mavlink_command_long_t.param5 = 0f;
            mavlink_command_long_t.param6 = 0f;
            mavlink_command_long_t.param7 = 0f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] Disarm(byte systemID, byte componentID)
        {
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 400;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = 0f;
            mavlink_command_long_t.param2 = 0f;
            mavlink_command_long_t.param3 = 0f;
            mavlink_command_long_t.param4 = 0f;
            mavlink_command_long_t.param5 = 0f;
            mavlink_command_long_t.param6 = 0f;
            mavlink_command_long_t.param7 = 0f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }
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
        public static byte[] FlyMode(byte systemID, byte componentID, string mode)
        {
            uint num = 1u;
            Enum.TryParse<FlyMode>(mode, out var result);
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 176;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = num;
            mavlink_command_long_t.param2 = (uint)result;
            mavlink_command_long_t.param3 = 0f;
            mavlink_command_long_t.param4 = 0f;
            mavlink_command_long_t.param5 = 0f;
            mavlink_command_long_t.param6 = 0f;
            mavlink_command_long_t.param7 = 0f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] Heartbeat()
        {
            MAVLink.mavlink_heartbeat_t mavlink_heartbeat_t = default(MAVLink.mavlink_heartbeat_t);
            mavlink_heartbeat_t.type = 6;
            mavlink_heartbeat_t.autopilot = 8;
            mavlink_heartbeat_t.base_mode = 0;
            mavlink_heartbeat_t.custom_mode = 0u;
            mavlink_heartbeat_t.system_status = 3;
            mavlink_heartbeat_t.mavlink_version = 3;
            MAVLink.mavlink_heartbeat_t mavlink_heartbeat_t2 = mavlink_heartbeat_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.HEARTBEAT, mavlink_heartbeat_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] Land(byte systemID, byte componentID)
        {
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 23;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = 0f;
            mavlink_command_long_t.param2 = float.NaN;
            mavlink_command_long_t.param3 = 1f;
            mavlink_command_long_t.param4 = 0f;
            mavlink_command_long_t.param5 = float.NaN;
            mavlink_command_long_t.param6 = float.NaN;
            mavlink_command_long_t.param7 = 0f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] MissionClear(byte systemID, byte componentID)
        {
            MAVLink.mavlink_mission_clear_all_t mavlink_mission_clear_all_t = default(MAVLink.mavlink_mission_clear_all_t);
            mavlink_mission_clear_all_t.target_system = systemID;
            mavlink_mission_clear_all_t.target_component = componentID;
            mavlink_mission_clear_all_t.mission_type = 2;
            MAVLink.mavlink_mission_clear_all_t mavlink_mission_clear_all_t2 = mavlink_mission_clear_all_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_CLEAR_ALL, mavlink_mission_clear_all_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] MissionListRequest(byte systemID, byte componentID)
        {
            MAVLink.mavlink_mission_request_list_t mavlink_mission_request_list_t = default(MAVLink.mavlink_mission_request_list_t);
            mavlink_mission_request_list_t.target_system = systemID;
            mavlink_mission_request_list_t.target_component = componentID;
            mavlink_mission_request_list_t.mission_type = 0;
            MAVLink.mavlink_mission_request_list_t mavlink_mission_request_list_t2 = mavlink_mission_request_list_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST_LIST, mavlink_mission_request_list_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] MissionRequest(byte systemID, byte componentID, ushort index, byte type)
        {
            MAVLink.mavlink_mission_request_t mavlink_mission_request_t = default(MAVLink.mavlink_mission_request_t);
            mavlink_mission_request_t.target_system = systemID;
            mavlink_mission_request_t.target_component = componentID;
            mavlink_mission_request_t.seq = index;
            mavlink_mission_request_t.mission_type = type;
            MAVLink.mavlink_mission_request_t mavlink_mission_request_t2 = mavlink_mission_request_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST, mavlink_mission_request_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] OnboardCtrol(uint ctrol, byte systemID, byte componentID)
        {
            MAVLink.mavlink_uav_command_t mavlink_uav_command_t = default(MAVLink.mavlink_uav_command_t);
            mavlink_uav_command_t.timestamp = 0uL;
            mavlink_uav_command_t.command = ctrol;
            mavlink_uav_command_t.param1 = 0f;
            mavlink_uav_command_t.param2 = 0.0;
            mavlink_uav_command_t.param3 = 0.0;
            MAVLink.mavlink_uav_command_t mavlink_uav_command_t2 = mavlink_uav_command_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.UAV_COMMAND, mavlink_uav_command_t2, sign: false, systemID, componentID);
        }

        public static byte[] Return(byte systemID, byte componentID)
        {
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 20;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = 0f;
            mavlink_command_long_t.param2 = 0f;
            mavlink_command_long_t.param3 = 0f;
            mavlink_command_long_t.param4 = 0f;
            mavlink_command_long_t.param5 = 0f;
            mavlink_command_long_t.param6 = 0f;
            mavlink_command_long_t.param7 = 0f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] RTCM(byte systemID, byte componentID, byte[] rtcmData)
        {
            MAVLink.mavlink_gps_rtcm_data_t mavlink_gps_rtcm_data_t = default(MAVLink.mavlink_gps_rtcm_data_t);
            mavlink_gps_rtcm_data_t.len = (byte)Math.Min(rtcmData.Length, 180);
            mavlink_gps_rtcm_data_t.flags = 0;
            mavlink_gps_rtcm_data_t.data = new byte[180];
            MAVLink.mavlink_gps_rtcm_data_t mavlink_gps_rtcm_data_t2 = mavlink_gps_rtcm_data_t;
            Array.Copy(rtcmData, mavlink_gps_rtcm_data_t2.data, mavlink_gps_rtcm_data_t2.len);
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.GPS_RTCM_DATA, mavlink_gps_rtcm_data_t2, sign: false, systemID, componentID);
        }

        public static byte[] Takeoff(byte systemID, byte componentID)
        {
            MAVLink.mavlink_command_long_t mavlink_command_long_t = default(MAVLink.mavlink_command_long_t);
            mavlink_command_long_t.target_system = systemID;
            mavlink_command_long_t.target_component = componentID;
            mavlink_command_long_t.command = 22;
            mavlink_command_long_t.confirmation = 0;
            mavlink_command_long_t.param1 = 0f;
            mavlink_command_long_t.param2 = 0f;
            mavlink_command_long_t.param3 = 0f;
            mavlink_command_long_t.param4 = float.NaN;
            mavlink_command_long_t.param5 = float.NaN;
            mavlink_command_long_t.param6 = float.NaN;
            mavlink_command_long_t.param7 = 5f;
            MAVLink.mavlink_command_long_t mavlink_command_long_t2 = mavlink_command_long_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.COMMAND_LONG, mavlink_command_long_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] WayPoint(byte systemID, byte componentID, int waypointnum, float lat, float lng, float alt, MAVLink.MAV_CMD command)
        {
            MAVLink.mavlink_mission_item_t mavlink_mission_item_t = default(MAVLink.mavlink_mission_item_t);
            mavlink_mission_item_t.target_system = systemID;
            mavlink_mission_item_t.target_component = componentID;
            mavlink_mission_item_t.seq = (ushort)waypointnum;
            mavlink_mission_item_t.command = (ushort)command;
            mavlink_mission_item_t.x = lat;
            mavlink_mission_item_t.y = lng;
            mavlink_mission_item_t.z = alt;
            mavlink_mission_item_t.frame = 3;
            mavlink_mission_item_t.autocontinue = 1;
            mavlink_mission_item_t.current = (byte)((waypointnum == 0) ? 1u : 0u);
            MAVLink.mavlink_mission_item_t mavlink_mission_item_t2 = mavlink_mission_item_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_ITEM, mavlink_mission_item_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] WayPointNum(byte systemID, byte componentID, int num)
        {
            MAVLink.mavlink_mission_count_t mavlink_mission_count_t = default(MAVLink.mavlink_mission_count_t);
            mavlink_mission_count_t.target_system = systemID;
            mavlink_mission_count_t.target_component = componentID;
            mavlink_mission_count_t.count = (ushort)num;
            MAVLink.mavlink_mission_count_t mavlink_mission_count_t2 = mavlink_mission_count_t;
            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.MISSION_COUNT, mavlink_mission_count_t2, sign: false, byte.MaxValue, 190);
        }

        public static byte[] XboxCtrols(double leftX, double leftY, double rightX, double rightY, bool[] buttons, byte sysID)
        {
            MAVLink.mavlink_rc_channels_override_t mavlink_rc_channels_override_t = default(MAVLink.mavlink_rc_channels_override_t);
            mavlink_rc_channels_override_t.chan1_raw = (ushort)(leftX * 500.0 + 1000.0);
            mavlink_rc_channels_override_t.chan2_raw = (ushort)(leftY * 500.0 + 1000.0);
            mavlink_rc_channels_override_t.chan3_raw = (ushort)(rightX * 500.0 + 1000.0);
            mavlink_rc_channels_override_t.chan4_raw = (ushort)(rightY * 500.0 + 1000.0);
            mavlink_rc_channels_override_t.target_system = sysID;
            mavlink_rc_channels_override_t.target_component = 1;
            MAVLink.mavlink_rc_channels_override_t mavlink_rc_channels_override_t2 = mavlink_rc_channels_override_t;
            if (buttons.Length >= 6)
            {
                mavlink_rc_channels_override_t2.chan5_raw = (ushort)(buttons[0] ? 2000u : 1000u);
                mavlink_rc_channels_override_t2.chan6_raw = (ushort)(buttons[1] ? 2000u : 1000u);
                mavlink_rc_channels_override_t2.chan7_raw = (ushort)(buttons[2] ? 2000u : 1000u);
                mavlink_rc_channels_override_t2.chan8_raw = (ushort)(buttons[3] ? 2000u : 1000u);
                mavlink_rc_channels_override_t2.chan9_raw = (ushort)(buttons[4] ? 2000u : 1000u);
                mavlink_rc_channels_override_t2.chan10_raw = (ushort)(buttons[5] ? 2000u : 1000u);
            }

            return mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.RC_CHANNELS_OVERRIDE, mavlink_rc_channels_override_t2, sign: false, byte.MaxValue, 190);
        }
    }
}
