using GCS_Mavlink_Base;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MAVLink;

namespace GCS_Mavlink_Comm
{
    public class OffboardComm : MavlinkTransceiver
    {
        private MavlinkParse _mavlinkParser = new MavlinkParse();
        private ConcurrentDictionary<uint, OffboardState> _offboardStates = new ConcurrentDictionary<uint, OffboardState>();

        public OffboardComm()
        {

        }

        public void Send(byte[] packet)
        {
            Write(packet);
        }
        /// <summary>
        /// 解码
        /// </summary>
        public void Decode()
        {
            Stream dataStream = Data();

            OffboardDecode(dataStream);
        }
        private void OffboardDecode(Stream packages)
        {
            MAVLinkMessage mavlinkMessage = _mavlinkParser.ReadPacket(packages);
            if (mavlinkMessage != null)
            {
                uint sysid = mavlinkMessage.sysid;  // 获取系统ID（无人机ID）
                uint msgid = mavlinkMessage.msgid;  // 获取消息ID

                // 如果此sysid的字典不存在，先创建一个新状态对象
                if (!_offboardStates.ContainsKey(sysid))
                {
                    _offboardStates[sysid] = new OffboardState();
                }

                // 根据消息ID解析并更新对应无人机的状态
                UpdateOffboardState(sysid, msgid, mavlinkMessage);
            }
        }

        private void UpdateOffboardState(uint sysid, uint msgid, MAVLinkMessage mavlinkMessage)
        {
            switch (msgid)
            {
                case (uint)MAVLINK_MSG_ID.HEARTBEAT:
                    var heartbeat = mavlinkMessage.ToStructure<mavlink_heartbeat_t>();
                    _offboardStates[sysid].Heartbeat = heartbeat;
                    break;

                case (uint)MAVLINK_MSG_ID.SYS_STATUS:
                    var sysStatus = mavlinkMessage.ToStructure<mavlink_sys_status_t>();
                    _offboardStates[sysid].SysStatus = sysStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.SYSTEM_TIME:
                    var sysTime = mavlinkMessage.ToStructure<mavlink_system_time_t>();
                    _offboardStates[sysid].SysTime = sysTime;
                    break;

                case (uint)MAVLINK_MSG_ID.SET_MODE:
                    var setMode = mavlinkMessage.ToStructure<mavlink_set_mode_t>();
                    _offboardStates[sysid].SetMode = setMode;
                    break;

                case (uint)MAVLINK_MSG_ID.LINK_NODE_STATUS:
                    var linkNodeStatus = mavlinkMessage.ToStructure<mavlink_link_node_status_t>();
                    _offboardStates[sysid].LinkNodeStatus = linkNodeStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.PARAM_REQUEST_READ:
                    var paramRequestRead = mavlinkMessage.ToStructure<mavlink_param_request_read_t>();
                    _offboardStates[sysid].ParamRequestRead = paramRequestRead;
                    break;

                case (uint)MAVLINK_MSG_ID.PARAM_REQUEST_LIST:
                    var paramRequestList = mavlinkMessage.ToStructure<mavlink_param_request_list_t>();
                    _offboardStates[sysid].ParamRequestList = paramRequestList;
                    break;

                case (uint)MAVLINK_MSG_ID.PARAM_VALUE:
                    var paramValue = mavlinkMessage.ToStructure<mavlink_param_value_t>();
                    _offboardStates[sysid].ParamValue = paramValue;
                    break;

                case (uint)MAVLINK_MSG_ID.PARAM_SET:
                    var paramSet = mavlinkMessage.ToStructure<mavlink_param_set_t>();
                    _offboardStates[sysid].ParamSet = paramSet;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS_RAW_INT:
                    var gpsRawInt = mavlinkMessage.ToStructure<mavlink_gps_raw_int_t>();
                    _offboardStates[sysid].GpsRawInt = gpsRawInt;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS_STATUS:
                    var gpsStatus = mavlinkMessage.ToStructure<mavlink_gps_status_t>();
                    _offboardStates[sysid].GpsStatus = gpsStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.RAW_IMU:
                    var rawImu = mavlinkMessage.ToStructure<mavlink_raw_imu_t>();
                    _offboardStates[sysid].RawIMU = rawImu;
                    break;

                case (uint)MAVLINK_MSG_ID.SCALED_IMU:
                    var scaledImu = mavlinkMessage.ToStructure<mavlink_scaled_imu_t>();
                    _offboardStates[sysid].ScaledIMU = scaledImu;
                    break;

                case (uint)MAVLINK_MSG_ID.RAW_PRESSURE:
                    var rawPressure = mavlinkMessage.ToStructure<mavlink_raw_pressure_t>();
                    _offboardStates[sysid].RawPressure = rawPressure;
                    break;

                case (uint)MAVLINK_MSG_ID.SCALED_PRESSURE:
                    var scaledPressure = mavlinkMessage.ToStructure<mavlink_scaled_pressure_t>();
                    _offboardStates[sysid].ScaledPressure = scaledPressure;
                    break;

                case (uint)MAVLINK_MSG_ID.ATTITUDE:
                    var attitude = mavlinkMessage.ToStructure<mavlink_attitude_t>();
                    _offboardStates[sysid].Attitude = attitude;
                    break;

                case (uint)MAVLINK_MSG_ID.ATTITUDE_QUATERNION:
                    var attitudeQuaternion = mavlinkMessage.ToStructure<mavlink_attitude_quaternion_t>();
                    _offboardStates[sysid].AttitudeQuaternion = attitudeQuaternion;
                    break;

                case (uint)MAVLINK_MSG_ID.LOCAL_POSITION_NED:
                    var localPositionNED = mavlinkMessage.ToStructure<mavlink_local_position_ned_t>();
                    _offboardStates[sysid].LocalPositionNED = localPositionNED;
                    break;

                case (uint)MAVLINK_MSG_ID.GLOBAL_POSITION_INT:
                    var globalPositionInt = mavlinkMessage.ToStructure<mavlink_global_position_int_t>();
                    _offboardStates[sysid].GlobalPositionInt = globalPositionInt;
                    break;

                case (uint)MAVLINK_MSG_ID.RC_CHANNELS_SCALED:
                    var rcChannelsScaled = mavlinkMessage.ToStructure<mavlink_rc_channels_scaled_t>();
                    _offboardStates[sysid].RCChannelsScaled = rcChannelsScaled;
                    break;

                case (uint)MAVLINK_MSG_ID.RC_CHANNELS_RAW:
                    var rcChannelsRaw = mavlinkMessage.ToStructure<mavlink_rc_channels_raw_t>();
                    _offboardStates[sysid].RCChannelsRaw = rcChannelsRaw;
                    break;

                case (uint)MAVLINK_MSG_ID.SERVO_OUTPUT_RAW:
                    var servoOutputRaw = mavlinkMessage.ToStructure<mavlink_servo_output_raw_t>();
                    _offboardStates[sysid].ServoOutputRaw = servoOutputRaw;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_REQUEST_PARTIAL_LIST:
                    var missionRequestPartialList = mavlinkMessage.ToStructure<mavlink_mission_request_partial_list_t>();
                    _offboardStates[sysid].MissionRequestPartialList = missionRequestPartialList;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_WRITE_PARTIAL_LIST:
                    var missionWritePartialList = mavlinkMessage.ToStructure<mavlink_mission_write_partial_list_t>();
                    _offboardStates[sysid].MissionWritePartialList = missionWritePartialList;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_ITEM:
                    var missionItem = mavlinkMessage.ToStructure<mavlink_mission_item_t>();
                    _offboardStates[sysid].MissionItem = missionItem;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_REQUEST:
                    var missionRequest = mavlinkMessage.ToStructure<mavlink_mission_request_t>();
                    _offboardStates[sysid].MissionRequest = missionRequest;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_SET_CURRENT:
                    var missionSetCurrent = mavlinkMessage.ToStructure<mavlink_mission_set_current_t>();
                    _offboardStates[sysid].MissionSetCurrent = missionSetCurrent;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_CURRENT:
                    var missionCurrent = mavlinkMessage.ToStructure<mavlink_mission_current_t>();
                    _offboardStates[sysid].MissionCurrent = missionCurrent;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_REQUEST_LIST:
                    var missionRequestList = mavlinkMessage.ToStructure<mavlink_mission_request_list_t>();
                    _offboardStates[sysid].MissionRequestList = missionRequestList;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_COUNT:
                    var missionCount = mavlinkMessage.ToStructure<mavlink_mission_count_t>();
                    _offboardStates[sysid].MissionCount = missionCount;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_CLEAR_ALL:
                    var missionClearAll = mavlinkMessage.ToStructure<mavlink_mission_clear_all_t>();
                    _offboardStates[sysid].MissionClearAll = missionClearAll;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_ITEM_REACHED:
                    var missionItemReached = mavlinkMessage.ToStructure<mavlink_mission_item_reached_t>();
                    _offboardStates[sysid].MissionItemReached = missionItemReached;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_ACK:
                    var missionAck = mavlinkMessage.ToStructure<mavlink_mission_ack_t>();
                    _offboardStates[sysid].MissionAck = missionAck;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_REQUEST_INT:
                    var missionRequestInt = mavlinkMessage.ToStructure<mavlink_mission_request_int_t>();
                    _offboardStates[sysid].MissionRequestInt = missionRequestInt;
                    break;

                case (uint)MAVLINK_MSG_ID.SET_GPS_GLOBAL_ORIGIN:
                    var setGpsGlobalOrigin = mavlinkMessage.ToStructure<mavlink_set_gps_global_origin_t>();
                    _offboardStates[sysid].SetGPSGlobalOrigin = setGpsGlobalOrigin;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS_GLOBAL_ORIGIN:
                    var gpsGlobalOrigin = mavlinkMessage.ToStructure<mavlink_gps_global_origin_t>();
                    _offboardStates[sysid].GPSGlobalOrigin = gpsGlobalOrigin;
                    break;

                case (uint)MAVLINK_MSG_ID.PARAM_MAP_RC:
                    var paramMapRC = mavlinkMessage.ToStructure<mavlink_param_map_rc_t>();
                    _offboardStates[sysid].ParamMapRC = paramMapRC;
                    break;

                case (uint)MAVLINK_MSG_ID.SAFETY_SET_ALLOWED_AREA:
                    var safetySetAllowedArea = mavlinkMessage.ToStructure<mavlink_safety_set_allowed_area_t>();
                    _offboardStates[sysid].SafetySetAllowedArea = safetySetAllowedArea;
                    break;

                case (uint)MAVLINK_MSG_ID.SAFETY_ALLOWED_AREA:
                    var safetyAllowedArea = mavlinkMessage.ToStructure<mavlink_safety_allowed_area_t>();
                    _offboardStates[sysid].SafetyAllowedArea = safetyAllowedArea;
                    break;

                case (uint)MAVLINK_MSG_ID.ATTITUDE_QUATERNION_COV:
                    var attitudeQuaternionCov = mavlinkMessage.ToStructure<mavlink_attitude_quaternion_cov_t>();
                    _offboardStates[sysid].AttitudeQuaternionCov = attitudeQuaternionCov;
                    break;

                case (uint)MAVLINK_MSG_ID.NAV_CONTROLLER_OUTPUT:
                    var navControllerOutput = mavlinkMessage.ToStructure<mavlink_nav_controller_output_t>();
                    _offboardStates[sysid].NavControllerOutput = navControllerOutput;
                    break;

                case (uint)MAVLINK_MSG_ID.GLOBAL_POSITION_INT_COV:
                    var globalPositionIntCov = mavlinkMessage.ToStructure<mavlink_global_position_int_cov_t>();
                    _offboardStates[sysid].GlobalPositionIntCov = globalPositionIntCov;
                    break;

                case (uint)MAVLINK_MSG_ID.LOCAL_POSITION_NED_COV:
                    var localPositionNEDCov = mavlinkMessage.ToStructure<mavlink_local_position_ned_cov_t>();
                    _offboardStates[sysid].LocalPositionNEDCov = localPositionNEDCov;
                    break;

                case (uint)MAVLINK_MSG_ID.RC_CHANNELS:
                    var rcChannels = mavlinkMessage.ToStructure<mavlink_rc_channels_t>();
                    _offboardStates[sysid].RCChannels = rcChannels;
                    break;

                case (uint)MAVLINK_MSG_ID.REQUEST_DATA_STREAM:
                    var requestDataStream = mavlinkMessage.ToStructure<mavlink_request_data_stream_t>();
                    _offboardStates[sysid].RequestDataStream = requestDataStream;
                    break;

                case (uint)MAVLINK_MSG_ID.DATA_STREAM:
                    var dataStream = mavlinkMessage.ToStructure<mavlink_data_stream_t>();
                    _offboardStates[sysid].DataStream = dataStream;
                    break;

                case (uint)MAVLINK_MSG_ID.MANUAL_CONTROL:
                    var manualControl = mavlinkMessage.ToStructure<mavlink_manual_control_t>();
                    _offboardStates[sysid].ManualControl = manualControl;
                    break;

                case (uint)MAVLINK_MSG_ID.RC_CHANNELS_OVERRIDE:
                    var rcChannelsOverride = mavlinkMessage.ToStructure<mavlink_rc_channels_override_t>();
                    _offboardStates[sysid].RCChannelsOverride = rcChannelsOverride;
                    break;

                case (uint)MAVLINK_MSG_ID.MISSION_ITEM_INT:
                    var missionItemInt = mavlinkMessage.ToStructure<mavlink_mission_item_int_t>();
                    _offboardStates[sysid].MissionItemInt = missionItemInt;
                    break;

                case (uint)MAVLINK_MSG_ID.VFR_HUD:
                    var vfrHud = mavlinkMessage.ToStructure<mavlink_vfr_hud_t>();
                    _offboardStates[sysid].VFRHUD = vfrHud;
                    break;

                case (uint)MAVLINK_MSG_ID.COMMAND_INT:
                    var commandInt = mavlinkMessage.ToStructure<mavlink_command_int_t>();
                    _offboardStates[sysid].CommandInt = commandInt;
                    break;

                case (uint)MAVLINK_MSG_ID.COMMAND_LONG:
                    var commandLong = mavlinkMessage.ToStructure<mavlink_command_long_t>();
                    _offboardStates[sysid].CommandLong = commandLong;
                    break;

                case (uint)MAVLINK_MSG_ID.COMMAND_ACK:
                    var commandAck = mavlinkMessage.ToStructure<mavlink_command_ack_t>();
                    _offboardStates[sysid].CommandAck = commandAck;
                    break;

                case (uint)MAVLINK_MSG_ID.COMMAND_CANCEL:
                    var commandCancel = mavlinkMessage.ToStructure<mavlink_command_cancel_t>();
                    _offboardStates[sysid].CommandCancel = commandCancel;
                    break;

                case (uint)MAVLINK_MSG_ID.MANUAL_SETPOINT:
                    var manualSetpoint = mavlinkMessage.ToStructure<mavlink_manual_setpoint_t>();
                    _offboardStates[sysid].ManualSetpoint = manualSetpoint;
                    break;

                case (uint)MAVLINK_MSG_ID.SET_ATTITUDE_TARGET:
                    var setAttitudeTarget = mavlinkMessage.ToStructure<mavlink_set_attitude_target_t>();
                    _offboardStates[sysid].SetAttitudeTarget = setAttitudeTarget;
                    break;

                case (uint)MAVLINK_MSG_ID.ATTITUDE_TARGET:
                    var attitudeTarget = mavlinkMessage.ToStructure<mavlink_attitude_target_t>();
                    _offboardStates[sysid].AttitudeTarget = attitudeTarget;
                    break;

                case (uint)MAVLINK_MSG_ID.SET_POSITION_TARGET_LOCAL_NED:
                    var setPositionTargetLocalNED = mavlinkMessage.ToStructure<mavlink_set_position_target_local_ned_t>();
                    _offboardStates[sysid].SetPositionTargetLocalNED = setPositionTargetLocalNED;
                    break;

                case (uint)MAVLINK_MSG_ID.POSITION_TARGET_LOCAL_NED:
                    var positionTargetLocalNED = mavlinkMessage.ToStructure<mavlink_position_target_local_ned_t>();
                    _offboardStates[sysid].PositionTargetLocalNED = positionTargetLocalNED;
                    break;

                case (uint)MAVLINK_MSG_ID.SET_POSITION_TARGET_GLOBAL_INT:
                    var setPositionTargetGlobalInt = mavlinkMessage.ToStructure<mavlink_set_position_target_global_int_t>();
                    _offboardStates[sysid].SetPositionTargetGlobalInt = setPositionTargetGlobalInt;
                    break;

                case (uint)MAVLINK_MSG_ID.POSITION_TARGET_GLOBAL_INT:
                    var positionTargetGlobalInt = mavlinkMessage.ToStructure<mavlink_position_target_global_int_t>();
                    _offboardStates[sysid].PositionTargetGlobalInt = positionTargetGlobalInt;
                    break;

                case (uint)MAVLINK_MSG_ID.LOCAL_POSITION_NED_SYSTEM_GLOBAL_OFFSET:
                    var localPositionNEDSystemGlobalOffset = mavlinkMessage.ToStructure<mavlink_local_position_ned_system_global_offset_t>();
                    _offboardStates[sysid].LocalPositionNEDSystemGlobalOffset = localPositionNEDSystemGlobalOffset;
                    break;

                case (uint)MAVLINK_MSG_ID.HIL_STATE:
                    var hilState = mavlinkMessage.ToStructure<mavlink_hil_state_t>();
                    _offboardStates[sysid].HILState = hilState;
                    break;

                case (uint)MAVLINK_MSG_ID.HIL_CONTROLS:
                    var hilControls = mavlinkMessage.ToStructure<mavlink_hil_controls_t>();
                    _offboardStates[sysid].HILControls = hilControls;
                    break;

                case (uint)MAVLINK_MSG_ID.HIL_RC_INPUTS_RAW:
                    var hilRCInputsRaw = mavlinkMessage.ToStructure<mavlink_hil_rc_inputs_raw_t>();
                    _offboardStates[sysid].HILRCInputsRaw = hilRCInputsRaw;
                    break;

                case (uint)MAVLINK_MSG_ID.HIL_ACTUATOR_CONTROLS:
                    var hilActuatorControls = mavlinkMessage.ToStructure<mavlink_hil_actuator_controls_t>();
                    _offboardStates[sysid].HILActuatorControls = hilActuatorControls;
                    break;

                case (uint)MAVLINK_MSG_ID.HIL_SENSOR:
                    var hilSensor = mavlinkMessage.ToStructure<mavlink_hil_sensor_t>();
                    _offboardStates[sysid].HILSensor = hilSensor;
                    break;

                case (uint)MAVLINK_MSG_ID.SIM_STATE:
                    var simState = mavlinkMessage.ToStructure<mavlink_sim_state_t>();
                    _offboardStates[sysid].SimState = simState;
                    break;

                case (uint)MAVLINK_MSG_ID.OPTICAL_FLOW:
                    var opticalFlow = mavlinkMessage.ToStructure<mavlink_optical_flow_t>();
                    _offboardStates[sysid].OpticalFlow = opticalFlow;
                    break;

                case (uint)MAVLINK_MSG_ID.GLOBAL_VISION_POSITION_ESTIMATE:
                    var globalVisionPositionEstimate = mavlinkMessage.ToStructure<mavlink_global_vision_position_estimate_t>();
                    _offboardStates[sysid].GlobalVisionPositionEstimate = globalVisionPositionEstimate;
                    break;

                case (uint)MAVLINK_MSG_ID.VISION_POSITION_ESTIMATE:
                    var visionPositionEstimate = mavlinkMessage.ToStructure<mavlink_vision_position_estimate_t>();
                    _offboardStates[sysid].VisionPositionEstimate = visionPositionEstimate;
                    break;

                case (uint)MAVLINK_MSG_ID.VISION_SPEED_ESTIMATE:
                    var visionSpeedEstimate = mavlinkMessage.ToStructure<mavlink_vision_speed_estimate_t>();
                    _offboardStates[sysid].VisionSpeedEstimate = visionSpeedEstimate;
                    break;

                case (uint)MAVLINK_MSG_ID.VICON_POSITION_ESTIMATE:
                    var viconPositionEstimate = mavlinkMessage.ToStructure<mavlink_vicon_position_estimate_t>();
                    _offboardStates[sysid].VICONPositionEstimate = viconPositionEstimate;
                    break;

                case (uint)MAVLINK_MSG_ID.HIGHRES_IMU:
                    var highResIMU = mavlinkMessage.ToStructure<mavlink_highres_imu_t>();
                    _offboardStates[sysid].HighResIMU = highResIMU;
                    break;

                case (uint)MAVLINK_MSG_ID.OPTICAL_FLOW_RAD:
                    var opticalFlowRad = mavlinkMessage.ToStructure<mavlink_optical_flow_rad_t>();
                    _offboardStates[sysid].OpticalFlowRad = opticalFlowRad;
                    break;

                case (uint)MAVLINK_MSG_ID.RADIO_STATUS:
                    var radioStatus = mavlinkMessage.ToStructure<mavlink_radio_status_t>();
                    _offboardStates[sysid].RadioStatus = radioStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.FILE_TRANSFER_PROTOCOL:
                    var fileTransferProtocol = mavlinkMessage.ToStructure<mavlink_file_transfer_protocol_t>();
                    _offboardStates[sysid].FileTransferProtocol = fileTransferProtocol;
                    break;

                case (uint)MAVLINK_MSG_ID.TIMESYNC:
                    var timeSync = mavlinkMessage.ToStructure<mavlink_timesync_t>();
                    _offboardStates[sysid].TimeSync = timeSync;
                    break;

                case (uint)MAVLINK_MSG_ID.CAMERA_TRIGGER:
                    var cameraTrigger = mavlinkMessage.ToStructure<mavlink_camera_trigger_t>();
                    _offboardStates[sysid].CameraTrigger = cameraTrigger;
                    break;

                case (uint)MAVLINK_MSG_ID.HIL_GPS:
                    var hilGps = mavlinkMessage.ToStructure<mavlink_hil_gps_t>();
                    _offboardStates[sysid].HILGPS = hilGps;
                    break;

                case (uint)MAVLINK_MSG_ID.HIL_OPTICAL_FLOW:
                    var hilOpticalFlow = mavlinkMessage.ToStructure<mavlink_hil_optical_flow_t>();
                    _offboardStates[sysid].HILOpticalFlow = hilOpticalFlow;
                    break;

                case (uint)MAVLINK_MSG_ID.HIL_STATE_QUATERNION:
                    var hilStateQuaternion = mavlinkMessage.ToStructure<mavlink_hil_state_quaternion_t>();
                    _offboardStates[sysid].HILStateQuaternion = hilStateQuaternion;
                    break;

                case (uint)MAVLINK_MSG_ID.SCALED_IMU2:
                    var scaledImu2 = mavlinkMessage.ToStructure<mavlink_scaled_imu2_t>();
                    _offboardStates[sysid].ScaledIMU2 = scaledImu2;
                    break;

                case (uint)MAVLINK_MSG_ID.LOG_REQUEST_LIST:
                    var logRequestList = mavlinkMessage.ToStructure<mavlink_log_request_list_t>();
                    _offboardStates[sysid].LogRequestList = logRequestList;
                    break;

                case (uint)MAVLINK_MSG_ID.LOG_ENTRY:
                    var logEntry = mavlinkMessage.ToStructure<mavlink_log_entry_t>();
                    _offboardStates[sysid].LogEntry = logEntry;
                    break;

                case (uint)MAVLINK_MSG_ID.LOG_REQUEST_DATA:
                    var logRequestData = mavlinkMessage.ToStructure<mavlink_log_request_data_t>();
                    _offboardStates[sysid].LogRequestData = logRequestData;
                    break;

                case (uint)MAVLINK_MSG_ID.LOG_DATA:
                    var logData = mavlinkMessage.ToStructure<mavlink_log_data_t>();
                    _offboardStates[sysid].LogData = logData;
                    break;

                case (uint)MAVLINK_MSG_ID.LOG_ERASE:
                    var logErase = mavlinkMessage.ToStructure<mavlink_log_erase_t>();
                    _offboardStates[sysid].LogErase = logErase;
                    break;

                case (uint)MAVLINK_MSG_ID.LOG_REQUEST_END:
                    var logRequestEnd = mavlinkMessage.ToStructure<mavlink_log_request_end_t>();
                    _offboardStates[sysid].LogRequestEnd = logRequestEnd;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS_INJECT_DATA:
                    var gpsInjectData = mavlinkMessage.ToStructure<mavlink_gps_inject_data_t>();
                    _offboardStates[sysid].GPSInjectData = gpsInjectData;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS2_RAW:
                    var gps2Raw = mavlinkMessage.ToStructure<mavlink_gps2_raw_t>();
                    _offboardStates[sysid].GPS2Raw = gps2Raw;
                    break;

                case (uint)MAVLINK_MSG_ID.POWER_STATUS:
                    var powerStatus = mavlinkMessage.ToStructure<mavlink_power_status_t>();
                    _offboardStates[sysid].PowerStatus = powerStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.SERIAL_CONTROL:
                    var serialControl = mavlinkMessage.ToStructure<mavlink_serial_control_t>();
                    _offboardStates[sysid].SerialControl = serialControl;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS_RTK:
                    var gpsRtk = mavlinkMessage.ToStructure<mavlink_gps_rtk_t>();
                    _offboardStates[sysid].GPSRTK = gpsRtk;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS2_RTK:
                    var gps2Rtk = mavlinkMessage.ToStructure<mavlink_gps2_rtk_t>();
                    _offboardStates[sysid].GPS2RTK = gps2Rtk;
                    break;

                case (uint)MAVLINK_MSG_ID.SCALED_IMU3:
                    var scaledImu3 = mavlinkMessage.ToStructure<mavlink_scaled_imu3_t>();
                    _offboardStates[sysid].ScaledIMU3 = scaledImu3;
                    break;

                case (uint)MAVLINK_MSG_ID.DATA_TRANSMISSION_HANDSHAKE:
                    var dataTransmissionHandshake = mavlinkMessage.ToStructure<mavlink_data_transmission_handshake_t>();
                    _offboardStates[sysid].DataTransmissionHandshake = dataTransmissionHandshake;
                    break;

                case (uint)MAVLINK_MSG_ID.ENCAPSULATED_DATA:
                    var encapsulatedData = mavlinkMessage.ToStructure<mavlink_encapsulated_data_t>();
                    _offboardStates[sysid].EncapsulatedData = encapsulatedData;
                    break;

                case (uint)MAVLINK_MSG_ID.DISTANCE_SENSOR:
                    var distanceSensor = mavlinkMessage.ToStructure<mavlink_distance_sensor_t>();
                    _offboardStates[sysid].DistanceSensor = distanceSensor;
                    break;

                case (uint)MAVLINK_MSG_ID.TERRAIN_REQUEST:
                    var terrainRequest = mavlinkMessage.ToStructure<mavlink_terrain_request_t>();
                    _offboardStates[sysid].TerrainRequest = terrainRequest;
                    break;

                case (uint)MAVLINK_MSG_ID.TERRAIN_DATA:
                    var terrainData = mavlinkMessage.ToStructure<mavlink_terrain_data_t>();
                    _offboardStates[sysid].TerrainData = terrainData;
                    break;

                case (uint)MAVLINK_MSG_ID.TERRAIN_CHECK:
                    var terrainCheck = mavlinkMessage.ToStructure<mavlink_terrain_check_t>();
                    _offboardStates[sysid].TerrainCheck = terrainCheck;
                    break;

                case (uint)MAVLINK_MSG_ID.TERRAIN_REPORT:
                    var terrainReport = mavlinkMessage.ToStructure<mavlink_terrain_report_t>();
                    _offboardStates[sysid].TerrainReport = terrainReport;
                    break;

                case (uint)MAVLINK_MSG_ID.SCALED_PRESSURE2:
                    var scaledPressure2 = mavlinkMessage.ToStructure<mavlink_scaled_pressure2_t>();
                    _offboardStates[sysid].ScaledPressure2 = scaledPressure2;
                    break;

                case (uint)MAVLINK_MSG_ID.ATT_POS_MOCAP:
                    var attPosMocap = mavlinkMessage.ToStructure<mavlink_att_pos_mocap_t>();
                    _offboardStates[sysid].AttPosMocap = attPosMocap;
                    break;

                case (uint)MAVLINK_MSG_ID.SET_ACTUATOR_CONTROL_TARGET:
                    var setActuatorControlTarget = mavlinkMessage.ToStructure<mavlink_set_actuator_control_target_t>();
                    _offboardStates[sysid].SetActuatorControlTarget = setActuatorControlTarget;
                    break;

                case (uint)MAVLINK_MSG_ID.ACTUATOR_CONTROL_TARGET:
                    var actuatorControlTarget = mavlinkMessage.ToStructure<mavlink_actuator_control_target_t>();
                    _offboardStates[sysid].ActuatorControlTarget = actuatorControlTarget;
                    break;

                case (uint)MAVLINK_MSG_ID.ALTITUDE:
                    var altitude = mavlinkMessage.ToStructure<mavlink_altitude_t>();
                    _offboardStates[sysid].Altitude = altitude;
                    break;

                case (uint)MAVLINK_MSG_ID.RESOURCE_REQUEST:
                    var resourceRequest = mavlinkMessage.ToStructure<mavlink_resource_request_t>();
                    _offboardStates[sysid].ResourceRequest = resourceRequest;
                    break;

                case (uint)MAVLINK_MSG_ID.SCALED_PRESSURE3:
                    var scaledPressure3 = mavlinkMessage.ToStructure<mavlink_scaled_pressure3_t>();
                    _offboardStates[sysid].ScaledPressure3 = scaledPressure3;
                    break;

                case (uint)MAVLINK_MSG_ID.FOLLOW_TARGET:
                    var followTarget = mavlinkMessage.ToStructure<mavlink_follow_target_t>();
                    _offboardStates[sysid].FollowTarget = followTarget;
                    break;

                case (uint)MAVLINK_MSG_ID.CONTROL_SYSTEM_STATE:
                    var controlSystemState = mavlinkMessage.ToStructure<mavlink_control_system_state_t>();
                    _offboardStates[sysid].ControlSystemState = controlSystemState;
                    break;

                case (uint)MAVLINK_MSG_ID.BATTERY_STATUS:
                    var batteryStatus = mavlinkMessage.ToStructure<mavlink_battery_status_t>();
                    _offboardStates[sysid].BatteryStatus = batteryStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.AUTOPILOT_VERSION:
                    var autopilotVersion = mavlinkMessage.ToStructure<mavlink_autopilot_version_t>();
                    _offboardStates[sysid].AutopilotVersion = autopilotVersion;
                    break;

                case (uint)MAVLINK_MSG_ID.LANDING_TARGET:
                    var landingTarget = mavlinkMessage.ToStructure<mavlink_landing_target_t>();
                    _offboardStates[sysid].LandingTarget = landingTarget;
                    break;

                case (uint)MAVLINK_MSG_ID.FENCE_STATUS:
                    var fenceStatus = mavlinkMessage.ToStructure<mavlink_fence_status_t>();
                    _offboardStates[sysid].FenceStatus = fenceStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.MAG_CAL_REPORT:
                    var magCalReport = mavlinkMessage.ToStructure<mavlink_mag_cal_report_t>();
                    _offboardStates[sysid].MagCalReport = magCalReport;
                    break;

                case (uint)MAVLINK_MSG_ID.EFI_STATUS:
                    var efiStatus = mavlinkMessage.ToStructure<mavlink_efi_status_t>();
                    _offboardStates[sysid].EFIStatus = efiStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.ESTIMATOR_STATUS:
                    var estimatorStatus = mavlinkMessage.ToStructure<mavlink_estimator_status_t>();
                    _offboardStates[sysid].EstimatorStatus = estimatorStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.WIND_COV:
                    var windCov = mavlinkMessage.ToStructure<mavlink_wind_cov_t>();
                    _offboardStates[sysid].WindCov = windCov;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS_INPUT:
                    var gpsInput = mavlinkMessage.ToStructure<mavlink_gps_input_t>();
                    _offboardStates[sysid].GPSInput = gpsInput;
                    break;

                case (uint)MAVLINK_MSG_ID.GPS_RTCM_DATA:
                    var gpsRTCMData = mavlinkMessage.ToStructure<mavlink_gps_rtcm_data_t>();
                    _offboardStates[sysid].GPSRTCMData = gpsRTCMData;
                    break;

                case (uint)MAVLINK_MSG_ID.HIGH_LATENCY:
                    var highLatency = mavlinkMessage.ToStructure<mavlink_high_latency_t>();
                    _offboardStates[sysid].HighLatency = highLatency;
                    break;

                case (uint)MAVLINK_MSG_ID.HIGH_LATENCY2:
                    var highLatency2 = mavlinkMessage.ToStructure<mavlink_high_latency2_t>();
                    _offboardStates[sysid].HighLatency2 = highLatency2;
                    break;

                case (uint)MAVLINK_MSG_ID.VIBRATION:
                    var vibration = mavlinkMessage.ToStructure<mavlink_vibration_t>();
                    _offboardStates[sysid].Vibration = vibration;
                    break;

                case (uint)MAVLINK_MSG_ID.HOME_POSITION:
                    var homePosition = mavlinkMessage.ToStructure<mavlink_home_position_t>();
                    _offboardStates[sysid].HomePosition = homePosition;
                    break;

                case (uint)MAVLINK_MSG_ID.SET_HOME_POSITION:
                    var setHomePosition = mavlinkMessage.ToStructure<mavlink_set_home_position_t>();
                    _offboardStates[sysid].SetHomePosition = setHomePosition;
                    break;

                case (uint)MAVLINK_MSG_ID.MESSAGE_INTERVAL:
                    var messageInterval = mavlinkMessage.ToStructure<mavlink_message_interval_t>();
                    _offboardStates[sysid].MessageInterval = messageInterval;
                    break;

                case (uint)MAVLINK_MSG_ID.EXTENDED_SYS_STATE:
                    var extendedSysState = mavlinkMessage.ToStructure<mavlink_extended_sys_state_t>();
                    _offboardStates[sysid].ExtendedSysState = extendedSysState;
                    break;

                case (uint)MAVLINK_MSG_ID.ADSB_VEHICLE:
                    var adsbVehicle = mavlinkMessage.ToStructure<mavlink_adsb_vehicle_t>();
                    _offboardStates[sysid].ADSBVehicle = adsbVehicle;
                    break;

                case (uint)MAVLINK_MSG_ID.COLLISION:
                    var collision = mavlinkMessage.ToStructure<mavlink_collision_t>();
                    _offboardStates[sysid].Collision = collision;
                    break;

                case (uint)MAVLINK_MSG_ID.V2_EXTENSION:
                    var v2Extension = mavlinkMessage.ToStructure<mavlink_v2_extension_t>();
                    _offboardStates[sysid].V2Extension = v2Extension;
                    break;

                case (uint)MAVLINK_MSG_ID.MEMORY_VECT:
                    var memoryVect = mavlinkMessage.ToStructure<mavlink_memory_vect_t>();
                    _offboardStates[sysid].MemoryVect = memoryVect;
                    break;

                case (uint)MAVLINK_MSG_ID.DEBUG_VECT:
                    var debugVect = mavlinkMessage.ToStructure<mavlink_debug_vect_t>();
                    _offboardStates[sysid].DebugVect = debugVect;
                    break;

                case (uint)MAVLINK_MSG_ID.NAMED_VALUE_FLOAT:
                    var namedValueFloat = mavlinkMessage.ToStructure<mavlink_named_value_float_t>();
                    _offboardStates[sysid].NamedValueFloat = namedValueFloat;
                    break;

                case (uint)MAVLINK_MSG_ID.NAMED_VALUE_INT:
                    var namedValueInt = mavlinkMessage.ToStructure<mavlink_named_value_int_t>();
                    _offboardStates[sysid].NamedValueInt = namedValueInt;
                    break;

                case (uint)MAVLINK_MSG_ID.STATUSTEXT:
                    var statusText = mavlinkMessage.ToStructure<mavlink_statustext_t>();
                    _offboardStates[sysid].StatusText = statusText;
                    break;

                case (uint)MAVLINK_MSG_ID.DEBUG:
                    var debug = mavlinkMessage.ToStructure<mavlink_debug_t>();
                    _offboardStates[sysid].Debug = debug;
                    break;

                case (uint)MAVLINK_MSG_ID.SETUP_SIGNING:
                    var setupSigning = mavlinkMessage.ToStructure<mavlink_setup_signing_t>();
                    _offboardStates[sysid].SetupSigning = setupSigning;
                    break;

                case (uint)MAVLINK_MSG_ID.BUTTON_CHANGE:
                    var buttonChange = mavlinkMessage.ToStructure<mavlink_button_change_t>();
                    _offboardStates[sysid].ButtonChange = buttonChange;
                    break;

                case (uint)MAVLINK_MSG_ID.PLAY_TUNE:
                    var playTune = mavlinkMessage.ToStructure<mavlink_play_tune_t>();
                    _offboardStates[sysid].PlayTune = playTune;
                    break;

                case (uint)MAVLINK_MSG_ID.CAMERA_INFORMATION:
                    var cameraInformation = mavlinkMessage.ToStructure<mavlink_camera_information_t>();
                    _offboardStates[sysid].CameraInformation = cameraInformation;
                    break;

                case (uint)MAVLINK_MSG_ID.CAMERA_SETTINGS:
                    var cameraSettings = mavlinkMessage.ToStructure<mavlink_camera_settings_t>();
                    _offboardStates[sysid].CameraSettings = cameraSettings;
                    break;

                case (uint)MAVLINK_MSG_ID.STORAGE_INFORMATION:
                    var storageInformation = mavlinkMessage.ToStructure<mavlink_storage_information_t>();
                    _offboardStates[sysid].StorageInformation = storageInformation;
                    break;

                case (uint)MAVLINK_MSG_ID.CAMERA_CAPTURE_STATUS:
                    var cameraCaptureStatus = mavlinkMessage.ToStructure<mavlink_camera_capture_status_t>();
                    _offboardStates[sysid].CameraCaptureStatus = cameraCaptureStatus;
                    break;

                case (uint)MAVLINK_MSG_ID.CAMERA_IMAGE_CAPTURED:
                    var cameraImageCaptured = mavlinkMessage.ToStructure<mavlink_camera_image_captured_t>();
                    _offboardStates[sysid].CameraImageCaptured = cameraImageCaptured;
                    break;

                case (uint)MAVLINK_MSG_ID.FLIGHT_INFORMATION:
                    var flightInformation = mavlinkMessage.ToStructure<mavlink_flight_information_t>();
                    _offboardStates[sysid].FlightInformation = flightInformation;
                    break;

                case (uint)MAVLINK_MSG_ID.MOUNT_ORIENTATION:
                    var mountOrientation = mavlinkMessage.ToStructure<mavlink_mount_orientation_t>();
                    _offboardStates[sysid].MountOrientation = mountOrientation;
                    break;

                case (uint)MAVLINK_MSG_ID.LOGGING_DATA:
                    var loggingData = mavlinkMessage.ToStructure<mavlink_logging_data_t>();
                    _offboardStates[sysid].LoggingData = loggingData;
                    break;

                case (uint)MAVLINK_MSG_ID.LOGGING_DATA_ACKED:
                    var loggingDataAcked = mavlinkMessage.ToStructure<mavlink_logging_data_acked_t>();
                    _offboardStates[sysid].LoggingDataAcked = loggingDataAcked;
                    break;

                case (uint)MAVLINK_MSG_ID.LOGGING_ACK:
                    var loggingAck = mavlinkMessage.ToStructure<mavlink_logging_ack_t>();
                    _offboardStates[sysid].LoggingAck = loggingAck;
                    break;
                case (uint)MAVLINK_MSG_ID.UAV_STATUS:
                    var uavStatus = mavlinkMessage.ToStructure<mavlink_uav_status_t>();
                    _offboardStates[sysid].UavStatus = uavStatus;
                    break;
                default:
                    // 未处理的消息
                    break;
            }
        }








        //板载计算机字典
        public ConcurrentDictionary<uint, OffboardState> OffboardStates { get => _offboardStates; }
    }
}
