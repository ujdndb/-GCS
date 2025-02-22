using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCS_Mavlink_Comm
{

    public class MavlinkComm
    {
        MAVLink.MavlinkParse mavlinkParser = new MAVLink.MavlinkParse();

        private int sysID;
        private int compID;
        private MAVLink.mavlink_heartbeat_t heartBeat;
        private MAVLink.mavlink_sys_status_t sysStatus;
        private MAVLink.mavlink_system_time_t sysTime;
        private MAVLink.mavlink_set_mode_t set_mode;
        private MAVLink.mavlink_link_node_status_t linkNodeStatus;
        private MAVLink.mavlink_param_request_read_t paramRequestRead;
        private MAVLink.mavlink_param_request_list_t paramRequestList;
        private MAVLink.mavlink_param_value_t paramValue;
        private MAVLink.mavlink_param_set_t paramSet;
        private MAVLink.mavlink_gps_raw_int_t gpsRawInt;
        private MAVLink.mavlink_gps_status_t gPSStatus;
        private MAVLink.mavlink_raw_imu_t rawIMU;
        private MAVLink.mavlink_scaled_imu_t scaledIMU;
        private MAVLink.mavlink_raw_pressure_t rawPressure;
        private MAVLink.mavlink_scaled_pressure_t scaledPressure;
        private MAVLink.mavlink_attitude_t attitude;
        private MAVLink.mavlink_attitude_quaternion_t attitudeQuaternion;
        private MAVLink.mavlink_local_position_ned_t localPositionNED;
        private MAVLink.mavlink_global_position_int_t globalPositionInt;
        private MAVLink.mavlink_rc_channels_scaled_t rCChannelsScaled;
        private MAVLink.mavlink_rc_channels_raw_t rCChannelsRaw;
        private MAVLink.mavlink_servo_output_raw_t servoOutputRaw;
        private MAVLink.mavlink_mission_request_partial_list_t missionRequestPartialList; // 任务部分列表请求
        private MAVLink.mavlink_mission_write_partial_list_t missionWritePartialList; // 写入任务部分列表
        private MAVLink.mavlink_mission_item_t missionItem; // 任务项目
        private MAVLink.mavlink_mission_request_t missionRequest; // 任务请求
        private MAVLink.mavlink_mission_set_current_t missionSetCurrent; // 设置当前任务
        private MAVLink.mavlink_mission_current_t missionCurrent; // 当前任务
        private MAVLink.mavlink_mission_request_list_t missionRequestList; // 任务列表请求
        private MAVLink.mavlink_mission_count_t missionCount; // 任务计数
        private MAVLink.mavlink_mission_clear_all_t missionClearAll; // 清除所有任务
        private MAVLink.mavlink_mission_item_reached_t missionItemReached; // 达到任务点
        private MAVLink.mavlink_mission_ack_t missionAck; // 任务确认
        private MAVLink.mavlink_mission_request_int_t missionRequestInt; // 任务请求（整型）
        private MAVLink.mavlink_set_gps_global_origin_t setGPSGlobalOrigin; // 设置GPS全球原点
        private MAVLink.mavlink_gps_global_origin_t gPSGlobalOrigin; // GPS全球原点
        private MAVLink.mavlink_param_map_rc_t paramMapRC; // RC通道映射到参数
        private MAVLink.mavlink_safety_set_allowed_area_t safetySetAllowedArea; // 设置允许的安全区域
        private MAVLink.mavlink_safety_allowed_area_t safetyAllowedArea; // 允许的安全区域
        private MAVLink.mavlink_attitude_quaternion_cov_t attitudeQuaternionCov; // 四元数姿态协方差
        private MAVLink.mavlink_nav_controller_output_t navControllerOutput; // 导航控制器输出
        private MAVLink.mavlink_global_position_int_cov_t globalPositionIntCov; // 全球位置协方差（整型）
        private MAVLink.mavlink_local_position_ned_cov_t localPositionNEDCov; // 本地NED坐标位置协方差
        private MAVLink.mavlink_rc_channels_t rCChannels; // RC通道数据
        private MAVLink.mavlink_request_data_stream_t requestDataStream; // 请求数据流
        private MAVLink.mavlink_data_stream_t dataStream; // 数据流
        private MAVLink.mavlink_manual_control_t manualControl; // 手动控制
        private MAVLink.mavlink_rc_channels_override_t rCChannelsOverride; // 覆盖RC通道
        private MAVLink.mavlink_mission_item_int_t missionItemInt; // 任务项目（整型）
        private MAVLink.mavlink_vfr_hud_t vFRHUD; // 视距飞行仪表
        private MAVLink.mavlink_command_int_t commandInt; // 命令（整型）
        private MAVLink.mavlink_command_long_t commandLong; // 长命令
        private MAVLink.mavlink_command_ack_t commandAck; // 命令确认
        private MAVLink.mavlink_command_cancel_t commandCancel; // 取消命令
        private MAVLink.mavlink_manual_setpoint_t manualSetpoint; // 手动设定值
        private MAVLink.mavlink_set_attitude_target_t setAttitudeTarget; // 设置姿态目标
        private MAVLink.mavlink_attitude_target_t attitudeTarget; // 姿态目标
        private MAVLink.mavlink_set_position_target_local_ned_t setPositionTargetLocalNED; // 设置本地NED坐标位置目标
        private MAVLink.mavlink_position_target_local_ned_t positionTargetLocalNED; // 本地NED坐标位置目标
        private MAVLink.mavlink_set_position_target_global_int_t setPositionTargetGlobalInt; // 设置全球位置目标（整型）
        private MAVLink.mavlink_position_target_global_int_t positionTargetGlobalInt; // 全球位置目标（整型）
        private MAVLink.mavlink_local_position_ned_system_global_offset_t localPositionNEDSystemGlobalOffset; // 本地NED坐标系统全球偏移
        private MAVLink.mavlink_hil_state_t hILState; // HIL状态
        private MAVLink.mavlink_hil_controls_t hILControls; // HIL控制
        private MAVLink.mavlink_hil_rc_inputs_raw_t hILRCInputsRaw; // HIL原始RC输入
        private MAVLink.mavlink_hil_actuator_controls_t hILActuatorControls; // HIL执行器控制
        private MAVLink.mavlink_hil_sensor_t hILSensor; // HIL传感器
        private MAVLink.mavlink_sim_state_t simState; // 模拟状态
        private MAVLink.mavlink_optical_flow_t opticalFlow; // 光流
        private MAVLink.mavlink_global_vision_position_estimate_t globalVisionPositionEstimate; // 全球视觉位置估计
        private MAVLink.mavlink_vision_position_estimate_t visionPositionEstimate; // 视觉位置估计
        private MAVLink.mavlink_vision_speed_estimate_t visionSpeedEstimate; // 视觉速度估计
        private MAVLink.mavlink_vicon_position_estimate_t vICONPositionEstimate; // VICON位置估计
        private MAVLink.mavlink_highres_imu_t highResIMU; // 高分辨率IMU数据
        private MAVLink.mavlink_optical_flow_rad_t opticalFlowRad; // 光流（带半径）
        private MAVLink.mavlink_radio_status_t radioStatus; // 无线电状态
        private MAVLink.mavlink_file_transfer_protocol_t fileTransferProtocol; // 文件传输协议
        private MAVLink.mavlink_timesync_t timeSync; // 时间同步
        private MAVLink.mavlink_camera_trigger_t cameraTrigger; // 相机触发器
        private MAVLink.mavlink_hil_gps_t hILGPS; // HIL GPS
        private MAVLink.mavlink_hil_optical_flow_t hILOpticalFlow; // HIL光流
        private MAVLink.mavlink_hil_state_quaternion_t hILStateQuaternion; // HIL状态四元数
        private MAVLink.mavlink_scaled_imu2_t scaledIMU2; // 缩放IMU2数据
        private MAVLink.mavlink_log_request_list_t logRequestList; // 日志请求列表
        private MAVLink.mavlink_log_entry_t logEntry; // 日志条目
        private MAVLink.mavlink_log_request_data_t logRequestData; // 日志数据请求
        private MAVLink.mavlink_log_data_t logData; // 日志数据
        private MAVLink.mavlink_log_erase_t logErase; // 擦除日志
        private MAVLink.mavlink_log_request_end_t logRequestEnd; // 日志请求结束
        private MAVLink.mavlink_gps_inject_data_t gPSInjectData; // GPS注入数据
        private MAVLink.mavlink_gps2_raw_t gPS2Raw; // GPS2原始数据
        private MAVLink.mavlink_power_status_t powerStatus; // 电源状态
        private MAVLink.mavlink_serial_control_t serialControl; // 串行控制
        private MAVLink.mavlink_gps_rtk_t gPSRTK; // GPS RTK数据
        private MAVLink.mavlink_gps2_rtk_t gPS2RTK; // GPS2 RTK数据
        private MAVLink.mavlink_scaled_imu3_t scaledIMU3; // 缩放IMU3数据
        private MAVLink.mavlink_data_transmission_handshake_t dataTransmissionHandshake; // 数据传输握手
        private MAVLink.mavlink_encapsulated_data_t encapsulatedData; // 封装数据
        private MAVLink.mavlink_distance_sensor_t distanceSensor; // 距离传感器
        private MAVLink.mavlink_terrain_request_t terrainRequest; // 地形请求
        private MAVLink.mavlink_terrain_data_t terrainData; // 地形数据
        private MAVLink.mavlink_terrain_check_t terrainCheck; // 地形检查
        private MAVLink.mavlink_terrain_report_t terrainReport; // 地形报告
        private MAVLink.mavlink_scaled_pressure2_t scaledPressure2; // 缩放压力2数据
        private MAVLink.mavlink_att_pos_mocap_t attPosMocap; // 姿态位置MOCAP
        private MAVLink.mavlink_set_actuator_control_target_t setActuatorControlTarget; // 设置执行器控制目标
        private MAVLink.mavlink_actuator_control_target_t actuatorControlTarget; // 执行器控制目标
        private MAVLink.mavlink_altitude_t altitude; // 高度
        private MAVLink.mavlink_resource_request_t resourceRequest; // 资源请求
        private MAVLink.mavlink_scaled_pressure3_t scaledPressure3; // 缩放压力3数据
        private MAVLink.mavlink_follow_target_t followTarget; // 跟随目标
        private MAVLink.mavlink_control_system_state_t controlSystemState; // 控制系统状态
        private MAVLink.mavlink_battery_status_t batteryStatus; // 电池状态
        private MAVLink.mavlink_autopilot_version_t autopilotVersion; // 自动驾驶仪版本
        private MAVLink.mavlink_landing_target_t landingTarget; // 着陆目标
        private MAVLink.mavlink_fence_status_t fenceStatus; // 围栏状态
        private MAVLink.mavlink_mag_cal_report_t magCalReport; // 磁场校准报告
        private MAVLink.mavlink_efi_status_t eFIStatus; // 电子燃油喷射状态
        private MAVLink.mavlink_estimator_status_t estimatorStatus; // 估计器状态
        private MAVLink.mavlink_wind_cov_t windCov; // 风协方差
        private MAVLink.mavlink_gps_input_t gPSInput; // GPS输入
        private MAVLink.mavlink_gps_rtcm_data_t gPSRTCMData; // GPS RTCM数据
        private MAVLink.mavlink_high_latency_t highLatency; // 高延迟
        private MAVLink.mavlink_high_latency2_t highLatency2; // 高延迟2
        private MAVLink.mavlink_vibration_t vibration; // 振动
        private MAVLink.mavlink_home_position_t homePosition; // 起始位置
        private MAVLink.mavlink_set_home_position_t setHomePosition; // 设置起始位置
        private MAVLink.mavlink_message_interval_t messageInterval; // 消息间隔
        private MAVLink.mavlink_extended_sys_state_t extendedSysState; // 扩展系统状态
        private MAVLink.mavlink_adsb_vehicle_t aDSBVehicle; // ADS-B 车辆
        private MAVLink.mavlink_collision_t collision; // 碰撞
        private MAVLink.mavlink_v2_extension_t v2Extension; // V2扩展
        private MAVLink.mavlink_memory_vect_t memoryVect; // 内存向量
        private MAVLink.mavlink_debug_vect_t debugVect; // 调试向量
        private MAVLink.mavlink_named_value_float_t namedValueFloat; // 浮点型命名值
        private MAVLink.mavlink_named_value_int_t namedValueInt; // 整型命名值
        private MAVLink.mavlink_statustext_t statusText; // 状态文本
        private MAVLink.mavlink_debug_t debug; // 调试
        private MAVLink.mavlink_setup_signing_t setupSigning; // 设置签名
        private MAVLink.mavlink_button_change_t buttonChange; // 按钮更改
        private MAVLink.mavlink_play_tune_t playTune; // 播放曲调
        private MAVLink.mavlink_camera_information_t cameraInformation; // 相机信息
        private MAVLink.mavlink_camera_settings_t cameraSettings; // 相机设置
        private MAVLink.mavlink_storage_information_t storageInformation; // 存储信息
        private MAVLink.mavlink_camera_capture_status_t cameraCaptureStatus; // 相机捕捉状态
        private MAVLink.mavlink_camera_image_captured_t cameraImageCaptured; // 相机拍摄图像
        private MAVLink.mavlink_flight_information_t flightInformation; // 飞行信息
        private MAVLink.mavlink_mount_orientation_t mountOrientation; // 安装方向
        private MAVLink.mavlink_logging_data_t loggingData; // 日志数据
        private MAVLink.mavlink_logging_data_acked_t loggingDataAcked; // 日志数据确认
        private MAVLink.mavlink_logging_ack_t loggingAck; // 日志确认

        public MAVLink.mavlink_heartbeat_t HeartBeat { get => heartBeat; set => heartBeat = value; }
        public MAVLink.mavlink_sys_status_t SysStatus { get => sysStatus; set => sysStatus = value; }
        public MAVLink.mavlink_system_time_t SysTime { get => sysTime; set => sysTime = value; }
        public MAVLink.mavlink_set_mode_t Set_mode { get => set_mode; set => set_mode = value; }
        public MAVLink.mavlink_link_node_status_t LinkNodeStatus { get => linkNodeStatus; set => linkNodeStatus = value; }
        public MAVLink.mavlink_param_request_read_t ParamRequestRead { get => paramRequestRead; set => paramRequestRead = value; }
        public MAVLink.mavlink_param_request_list_t ParamRequestList { get => paramRequestList; set => paramRequestList = value; }
        public MAVLink.mavlink_param_value_t ParamValue { get => paramValue; set => paramValue = value; }
        public MAVLink.mavlink_param_set_t ParamSet { get => paramSet; set => paramSet = value; }
        public MAVLink.mavlink_gps_raw_int_t GpsRawInt { get => gpsRawInt; set => gpsRawInt = value; }
        public MAVLink.mavlink_gps_status_t GPSStatus { get => gPSStatus; set => gPSStatus = value; }
        public MAVLink.mavlink_raw_imu_t RawIMU { get => rawIMU; set => rawIMU = value; }
        public MAVLink.mavlink_scaled_imu_t ScaledIMU { get => scaledIMU; set => scaledIMU = value; }
        public MAVLink.mavlink_raw_pressure_t RawPressure { get => rawPressure; set => rawPressure = value; }
        public MAVLink.mavlink_scaled_pressure_t ScaledPressure { get => scaledPressure; set => scaledPressure = value; }
        public MAVLink.mavlink_attitude_t Attitude { get => attitude; set => attitude = value; }
        public MAVLink.mavlink_attitude_quaternion_t AttitudeQuaternion { get => attitudeQuaternion; set => attitudeQuaternion = value; }
        public MAVLink.mavlink_local_position_ned_t LocalPositionNED { get => localPositionNED; set => localPositionNED = value; }
        public MAVLink.mavlink_global_position_int_t GlobalPositionInt { get => globalPositionInt; set => globalPositionInt = value; }
        public MAVLink.mavlink_rc_channels_scaled_t RCChannelsScaled { get => rCChannelsScaled; set => rCChannelsScaled = value; }
        public MAVLink.mavlink_rc_channels_raw_t RCChannelsRaw { get => rCChannelsRaw; set => rCChannelsRaw = value; }
        public MAVLink.mavlink_servo_output_raw_t ServoOutputRaw { get => servoOutputRaw; set => servoOutputRaw = value; }
        public MAVLink.mavlink_mission_request_partial_list_t MissionRequestPartialList { get => missionRequestPartialList; set => missionRequestPartialList = value; }
        public MAVLink.mavlink_mission_write_partial_list_t MissionWritePartialList { get => missionWritePartialList; set => missionWritePartialList = value; }
        public MAVLink.mavlink_mission_item_t MissionItem { get => missionItem; set => missionItem = value; }
        public MAVLink.mavlink_mission_request_t MissionRequest { get => missionRequest; set => missionRequest = value; }
        public MAVLink.mavlink_mission_set_current_t MissionSetCurrent { get => missionSetCurrent; set => missionSetCurrent = value; }
        public MAVLink.mavlink_mission_current_t MissionCurrent { get => missionCurrent; set => missionCurrent = value; }
        public MAVLink.mavlink_mission_request_list_t MissionRequestList { get => missionRequestList; set => missionRequestList = value; }
        public MAVLink.mavlink_mission_count_t MissionCount { get => missionCount; set => missionCount = value; }
        public MAVLink.mavlink_mission_clear_all_t MissionClearAll { get => missionClearAll; set => missionClearAll = value; }
        public MAVLink.mavlink_mission_item_reached_t MissionItemReached { get => missionItemReached; set => missionItemReached = value; }
        public MAVLink.mavlink_mission_ack_t MissionAck { get => missionAck; set => missionAck = value; }
        public MAVLink.mavlink_mission_request_int_t MissionRequestInt { get => missionRequestInt; set => missionRequestInt = value; }
        public MAVLink.mavlink_set_gps_global_origin_t SetGPSGlobalOrigin { get => setGPSGlobalOrigin; set => setGPSGlobalOrigin = value; }
        public MAVLink.mavlink_gps_global_origin_t GPSGlobalOrigin { get => gPSGlobalOrigin; set => gPSGlobalOrigin = value; }
        public MAVLink.mavlink_param_map_rc_t ParamMapRC { get => paramMapRC; set => paramMapRC = value; }
        public MAVLink.mavlink_safety_set_allowed_area_t SafetySetAllowedArea { get => safetySetAllowedArea; set => safetySetAllowedArea = value; }
        public MAVLink.mavlink_safety_allowed_area_t SafetyAllowedArea { get => safetyAllowedArea; set => safetyAllowedArea = value; }
        public MAVLink.mavlink_attitude_quaternion_cov_t AttitudeQuaternionCov { get => attitudeQuaternionCov; set => attitudeQuaternionCov = value; }
        public MAVLink.mavlink_nav_controller_output_t NavControllerOutput { get => navControllerOutput; set => navControllerOutput = value; }
        public MAVLink.mavlink_global_position_int_cov_t GlobalPositionIntCov { get => globalPositionIntCov; set => globalPositionIntCov = value; }
        public MAVLink.mavlink_local_position_ned_cov_t LocalPositionNEDCov { get => localPositionNEDCov; set => localPositionNEDCov = value; }
        public MAVLink.mavlink_rc_channels_t RCChannels { get => rCChannels; set => rCChannels = value; }
        public MAVLink.mavlink_request_data_stream_t RequestDataStream { get => requestDataStream; set => requestDataStream = value; }
        public MAVLink.mavlink_data_stream_t DataStream { get => dataStream; set => dataStream = value; }
        public MAVLink.mavlink_manual_control_t ManualControl { get => manualControl; set => manualControl = value; }
        public MAVLink.mavlink_rc_channels_override_t RCChannelsOverride { get => rCChannelsOverride; set => rCChannelsOverride = value; }
        public MAVLink.mavlink_mission_item_int_t MissionItemInt { get => missionItemInt; set => missionItemInt = value; }
        public MAVLink.mavlink_vfr_hud_t VFRHUD { get => vFRHUD; set => vFRHUD = value; }
        public MAVLink.mavlink_command_int_t CommandInt { get => commandInt; set => commandInt = value; }
        public MAVLink.mavlink_command_long_t CommandLong { get => commandLong; set => commandLong = value; }
        public MAVLink.mavlink_command_ack_t CommandAck { get => commandAck; set => commandAck = value; }
        public MAVLink.mavlink_command_cancel_t CommandCancel { get => commandCancel; set => commandCancel = value; }
        public MAVLink.mavlink_manual_setpoint_t ManualSetpoint { get => manualSetpoint; set => manualSetpoint = value; }
        public MAVLink.mavlink_set_attitude_target_t SetAttitudeTarget { get => setAttitudeTarget; set => setAttitudeTarget = value; }
        public MAVLink.mavlink_attitude_target_t AttitudeTarget { get => attitudeTarget; set => attitudeTarget = value; }
        public MAVLink.mavlink_set_position_target_local_ned_t SetPositionTargetLocalNED { get => setPositionTargetLocalNED; set => setPositionTargetLocalNED = value; }
        public MAVLink.mavlink_position_target_local_ned_t PositionTargetLocalNED { get => positionTargetLocalNED; set => positionTargetLocalNED = value; }
        public MAVLink.mavlink_set_position_target_global_int_t SetPositionTargetGlobalInt { get => setPositionTargetGlobalInt; set => setPositionTargetGlobalInt = value; }
        public MAVLink.mavlink_position_target_global_int_t PositionTargetGlobalInt { get => positionTargetGlobalInt; set => positionTargetGlobalInt = value; }
        public MAVLink.mavlink_local_position_ned_system_global_offset_t LocalPositionNEDSystemGlobalOffset { get => localPositionNEDSystemGlobalOffset; set => localPositionNEDSystemGlobalOffset = value; }
        public MAVLink.mavlink_hil_state_t HILState { get => hILState; set => hILState = value; }
        public MAVLink.mavlink_hil_controls_t HILControls { get => hILControls; set => hILControls = value; }
        public MAVLink.mavlink_hil_rc_inputs_raw_t HILRCInputsRaw { get => hILRCInputsRaw; set => hILRCInputsRaw = value; }
        public MAVLink.mavlink_hil_actuator_controls_t HILActuatorControls { get => hILActuatorControls; set => hILActuatorControls = value; }
        public MAVLink.mavlink_hil_sensor_t HILSensor { get => hILSensor; set => hILSensor = value; }
        public MAVLink.mavlink_sim_state_t SimState { get => simState; set => simState = value; }
        public MAVLink.mavlink_optical_flow_t OpticalFlow { get => opticalFlow; set => opticalFlow = value; }
        public MAVLink.mavlink_global_vision_position_estimate_t GlobalVisionPositionEstimate { get => globalVisionPositionEstimate; set => globalVisionPositionEstimate = value; }
        public MAVLink.mavlink_vision_position_estimate_t VisionPositionEstimate { get => visionPositionEstimate; set => visionPositionEstimate = value; }
        public MAVLink.mavlink_vision_speed_estimate_t VisionSpeedEstimate { get => visionSpeedEstimate; set => visionSpeedEstimate = value; }
        public MAVLink.mavlink_vicon_position_estimate_t VICONPositionEstimate { get => vICONPositionEstimate; set => vICONPositionEstimate = value; }
        public MAVLink.mavlink_highres_imu_t HighResIMU { get => highResIMU; set => highResIMU = value; }
        public MAVLink.mavlink_optical_flow_rad_t OpticalFlowRad { get => opticalFlowRad; set => opticalFlowRad = value; }
        public MAVLink.mavlink_radio_status_t RadioStatus { get => radioStatus; set => radioStatus = value; }
        public MAVLink.mavlink_file_transfer_protocol_t FileTransferProtocol { get => fileTransferProtocol; set => fileTransferProtocol = value; }
        public MAVLink.mavlink_timesync_t TimeSync { get => timeSync; set => timeSync = value; }
        public MAVLink.mavlink_camera_trigger_t CameraTrigger { get => cameraTrigger; set => cameraTrigger = value; }
        public MAVLink.mavlink_hil_gps_t HILGPS { get => hILGPS; set => hILGPS = value; }
        public MAVLink.mavlink_hil_optical_flow_t HILOpticalFlow { get => hILOpticalFlow; set => hILOpticalFlow = value; }
        public MAVLink.mavlink_hil_state_quaternion_t HILStateQuaternion { get => hILStateQuaternion; set => hILStateQuaternion = value; }
        public MAVLink.mavlink_scaled_imu2_t ScaledIMU2 { get => scaledIMU2; set => scaledIMU2 = value; }
        public MAVLink.mavlink_log_request_list_t LogRequestList { get => logRequestList; set => logRequestList = value; }
        public MAVLink.mavlink_log_entry_t LogEntry { get => logEntry; set => logEntry = value; }
        public MAVLink.mavlink_log_request_data_t LogRequestData { get => logRequestData; set => logRequestData = value; }
        public MAVLink.mavlink_log_data_t LogData { get => logData; set => logData = value; }
        public MAVLink.mavlink_log_erase_t LogErase { get => logErase; set => logErase = value; }
        public MAVLink.mavlink_log_request_end_t LogRequestEnd { get => logRequestEnd; set => logRequestEnd = value; }
        public MAVLink.mavlink_gps_inject_data_t GPSInjectData { get => gPSInjectData; set => gPSInjectData = value; }
        public MAVLink.mavlink_gps2_raw_t GPS2Raw { get => gPS2Raw; set => gPS2Raw = value; }
        public MAVLink.mavlink_power_status_t PowerStatus { get => powerStatus; set => powerStatus = value; }
        public MAVLink.mavlink_serial_control_t SerialControl { get => serialControl; set => serialControl = value; }
        public MAVLink.mavlink_gps_rtk_t GPSRTK { get => gPSRTK; set => gPSRTK = value; }
        public MAVLink.mavlink_gps2_rtk_t GPS2RTK { get => gPS2RTK; set => gPS2RTK = value; }
        public MAVLink.mavlink_scaled_imu3_t ScaledIMU3 { get => scaledIMU3; set => scaledIMU3 = value; }
        public MAVLink.mavlink_data_transmission_handshake_t DataTransmissionHandshake { get => dataTransmissionHandshake; set => dataTransmissionHandshake = value; }
        public MAVLink.mavlink_encapsulated_data_t EncapsulatedData { get => encapsulatedData; set => encapsulatedData = value; }
        public MAVLink.mavlink_distance_sensor_t DistanceSensor { get => distanceSensor; set => distanceSensor = value; }
        public MAVLink.mavlink_terrain_request_t TerrainRequest { get => terrainRequest; set => terrainRequest = value; }
        public MAVLink.mavlink_terrain_data_t TerrainData { get => terrainData; set => terrainData = value; }
        public MAVLink.mavlink_terrain_check_t TerrainCheck { get => terrainCheck; set => terrainCheck = value; }
        public MAVLink.mavlink_terrain_report_t TerrainReport { get => terrainReport; set => terrainReport = value; }
        public MAVLink.mavlink_scaled_pressure2_t ScaledPressure2 { get => scaledPressure2; set => scaledPressure2 = value; }
        public MAVLink.mavlink_att_pos_mocap_t AttPosMocap { get => attPosMocap; set => attPosMocap = value; }
        public MAVLink.mavlink_set_actuator_control_target_t SetActuatorControlTarget { get => setActuatorControlTarget; set => setActuatorControlTarget = value; }
        public MAVLink.mavlink_actuator_control_target_t ActuatorControlTarget { get => actuatorControlTarget; set => actuatorControlTarget = value; }
        public MAVLink.mavlink_altitude_t Altitude { get => altitude; set => altitude = value; }
        public MAVLink.mavlink_resource_request_t ResourceRequest { get => resourceRequest; set => resourceRequest = value; }
        public MAVLink.mavlink_scaled_pressure3_t ScaledPressure3 { get => scaledPressure3; set => scaledPressure3 = value; }
        public MAVLink.mavlink_follow_target_t FollowTarget { get => followTarget; set => followTarget = value; }
        public MAVLink.mavlink_control_system_state_t ControlSystemState { get => controlSystemState; set => controlSystemState = value; }
        public MAVLink.mavlink_battery_status_t BatteryStatus { get => batteryStatus; set => batteryStatus = value; }
        public MAVLink.mavlink_autopilot_version_t AutopilotVersion { get => autopilotVersion; set => autopilotVersion = value; }
        public MAVLink.mavlink_landing_target_t LandingTarget { get => landingTarget; set => landingTarget = value; }
        public MAVLink.mavlink_fence_status_t FenceStatus { get => fenceStatus; set => fenceStatus = value; }
        public MAVLink.mavlink_mag_cal_report_t MagCalReport { get => magCalReport; set => magCalReport = value; }
        public MAVLink.mavlink_efi_status_t EFIStatus { get => eFIStatus; set => eFIStatus = value; }
        public MAVLink.mavlink_estimator_status_t EstimatorStatus { get => estimatorStatus; set => estimatorStatus = value; }
        public MAVLink.mavlink_wind_cov_t WindCov { get => windCov; set => windCov = value; }
        public MAVLink.mavlink_gps_input_t GPSInput { get => gPSInput; set => gPSInput = value; }
        public MAVLink.mavlink_gps_rtcm_data_t GPSRTCMData { get => gPSRTCMData; set => gPSRTCMData = value; }
        public MAVLink.mavlink_high_latency_t HighLatency { get => highLatency; set => highLatency = value; }
        public MAVLink.mavlink_high_latency2_t HighLatency2 { get => highLatency2; set => highLatency2 = value; }
        public MAVLink.mavlink_vibration_t Vibration { get => vibration; set => vibration = value; }
        public MAVLink.mavlink_home_position_t HomePosition { get => homePosition; set => homePosition = value; }
        public MAVLink.mavlink_set_home_position_t SetHomePosition { get => setHomePosition; set => setHomePosition = value; }
        public MAVLink.mavlink_message_interval_t MessageInterval { get => messageInterval; set => messageInterval = value; }
        public MAVLink.mavlink_extended_sys_state_t ExtendedSysState { get => extendedSysState; set => extendedSysState = value; }
        public MAVLink.mavlink_adsb_vehicle_t ADSBVehicle { get => aDSBVehicle; set => aDSBVehicle = value; }
        public MAVLink.mavlink_collision_t Collision { get => collision; set => collision = value; }
        public MAVLink.mavlink_v2_extension_t V2Extension { get => v2Extension; set => v2Extension = value; }
        public MAVLink.mavlink_memory_vect_t MemoryVect { get => memoryVect; set => memoryVect = value; }
        public MAVLink.mavlink_debug_vect_t DebugVect { get => debugVect; set => debugVect = value; }
        public MAVLink.mavlink_named_value_float_t NamedValueFloat { get => namedValueFloat; set => namedValueFloat = value; }
        public MAVLink.mavlink_named_value_int_t NamedValueInt { get => namedValueInt; set => namedValueInt = value; }
        public MAVLink.mavlink_statustext_t StatusText { get => statusText; set => statusText = value; }
        public MAVLink.mavlink_debug_t Debug { get => debug; set => debug = value; }
        public MAVLink.mavlink_setup_signing_t SetupSigning { get => setupSigning; set => setupSigning = value; }
        public MAVLink.mavlink_button_change_t ButtonChange { get => buttonChange; set => buttonChange = value; }
        public MAVLink.mavlink_play_tune_t PlayTune { get => playTune; set => playTune = value; }
        public MAVLink.mavlink_camera_information_t CameraInformation { get => cameraInformation; set => cameraInformation = value; }
        public MAVLink.mavlink_camera_settings_t CameraSettings { get => cameraSettings; set => cameraSettings = value; }
        public MAVLink.mavlink_storage_information_t StorageInformation { get => storageInformation; set => storageInformation = value; }
        public MAVLink.mavlink_camera_capture_status_t CameraCaptureStatus { get => cameraCaptureStatus; set => cameraCaptureStatus = value; }
        public MAVLink.mavlink_camera_image_captured_t CameraImageCaptured { get => cameraImageCaptured; set => cameraImageCaptured = value; }
        public MAVLink.mavlink_flight_information_t FlightInformation { get => flightInformation; set => flightInformation = value; }
        public MAVLink.mavlink_mount_orientation_t MountOrientation { get => mountOrientation; set => mountOrientation = value; }
        public MAVLink.mavlink_logging_data_t LoggingData { get => loggingData; set => loggingData = value; }
        public MAVLink.mavlink_logging_data_acked_t LoggingDataAcked { get => loggingDataAcked; set => loggingDataAcked = value; }
        public MAVLink.mavlink_logging_ack_t LoggingAck { get => loggingAck; set => loggingAck = value; }
        public int SysID { get => sysID; set => sysID = value; }    //设备ID
        public int CompID { get => compID; set => compID = value; }  //子系统ID

        public void Decode(Stream packages)
        {
            if (IsValidMavlinkPaget(packages))
            {
                MAVLink.MAVLinkMessage mavlinkMessage = mavlinkParser.ReadPacket(packages);
                sysID = mavlinkMessage.sysid;
                compID = mavlinkMessage.compid;

                if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HEARTBEAT) heartBeat = mavlinkMessage.ToStructure<MAVLink.mavlink_heartbeat_t>();//心跳包
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SYS_STATUS) sysStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_sys_status_t>();//系统状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SYSTEM_TIME) sysTime = mavlinkMessage.ToStructure<MAVLink.mavlink_system_time_t>();//系统时间
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SET_MODE) set_mode = mavlinkMessage.ToStructure<MAVLink.mavlink_set_mode_t>();//设置飞行模式
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LINK_NODE_STATUS) linkNodeStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_link_node_status_t>(); //节点连接状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.PARAM_REQUEST_READ) paramRequestRead = mavlinkMessage.ToStructure<MAVLink.mavlink_param_request_read_t>();  //参数读取请求 
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.PARAM_REQUEST_LIST) paramRequestList = mavlinkMessage.ToStructure<MAVLink.mavlink_param_request_list_t>();  //参数列表请求 
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.PARAM_VALUE) paramValue = mavlinkMessage.ToStructure<MAVLink.mavlink_param_value_t>(); //参数值
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.PARAM_SET) paramSet = mavlinkMessage.ToStructure<MAVLink.mavlink_param_set_t>(); //参数设置
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS_RAW_INT) gpsRawInt = mavlinkMessage.ToStructure<MAVLink.mavlink_gps_raw_int_t>(); //GPS原始数据（整型）
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS_STATUS) gPSStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_gps_status_t>(); //GPS状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.RAW_IMU) rawIMU = mavlinkMessage.ToStructure<MAVLink.mavlink_raw_imu_t>(); //原始IMU数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SCALED_IMU) scaledIMU = mavlinkMessage.ToStructure<MAVLink.mavlink_scaled_imu_t>(); //缩放IMU数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.RAW_PRESSURE) rawPressure = mavlinkMessage.ToStructure<MAVLink.mavlink_raw_pressure_t>();//原始压力数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SCALED_PRESSURE) scaledPressure = mavlinkMessage.ToStructure<MAVLink.mavlink_scaled_pressure_t>();//缩放压力数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ATTITUDE) attitude = mavlinkMessage.ToStructure<MAVLink.mavlink_attitude_t>();//姿态信息
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ATTITUDE_QUATERNION) attitudeQuaternion = mavlinkMessage.ToStructure<MAVLink.mavlink_attitude_quaternion_t>();//四元数姿态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOCAL_POSITION_NED) localPositionNED = mavlinkMessage.ToStructure<MAVLink.mavlink_local_position_ned_t>();//本地NED坐标位置
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GLOBAL_POSITION_INT) globalPositionInt = mavlinkMessage.ToStructure<MAVLink.mavlink_global_position_int_t>();//全球位置（整型）
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.RC_CHANNELS_SCALED) rCChannelsScaled = mavlinkMessage.ToStructure<MAVLink.mavlink_rc_channels_scaled_t>();//缩放后的RC数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.RC_CHANNELS_RAW) rCChannelsRaw = mavlinkMessage.ToStructure<MAVLink.mavlink_rc_channels_raw_t>();//原始RC输出数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SERVO_OUTPUT_RAW) servoOutputRaw = mavlinkMessage.ToStructure<MAVLink.mavlink_servo_output_raw_t>();//原始舵机输出数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST_PARTIAL_LIST) missionRequestPartialList = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_request_partial_list_t>(); //任务部分列表请求
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_WRITE_PARTIAL_LIST) missionWritePartialList = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_write_partial_list_t>(); //写入任务部分列表
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_ITEM) missionItem = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_item_t>(); //任务项目
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST) missionRequest = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_request_t>();//任务请求
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_SET_CURRENT) missionSetCurrent = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_set_current_t>();//设置当前任务
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_CURRENT) missionCurrent = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_current_t>();//当前任务
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST_LIST) missionRequestList = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_request_list_t>();//任务列表请求
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_COUNT) MissionCount = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_count_t>();//任务计数
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_CLEAR_ALL) missionClearAll = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_clear_all_t>();//清除所有任务
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_ITEM_REACHED) missionItemReached = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_item_reached_t>();//达到任务点
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_ACK) missionAck = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_ack_t>();//任务确认
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST_INT) missionRequestInt = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_request_int_t>();//任务请求
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SET_GPS_GLOBAL_ORIGIN) setGPSGlobalOrigin = mavlinkMessage.ToStructure<MAVLink.mavlink_set_gps_global_origin_t>();//设置GPS全球远点
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS_GLOBAL_ORIGIN) gPSGlobalOrigin = mavlinkMessage.ToStructure<MAVLink.mavlink_gps_global_origin_t>();//GPS全球远点
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.PARAM_MAP_RC) paramMapRC = mavlinkMessage.ToStructure<MAVLink.mavlink_param_map_rc_t>();//RC通道映射到参数
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SAFETY_SET_ALLOWED_AREA) safetySetAllowedArea = mavlinkMessage.ToStructure<MAVLink.mavlink_safety_set_allowed_area_t>();//设置允许的安全区域
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SAFETY_ALLOWED_AREA) safetyAllowedArea = mavlinkMessage.ToStructure<MAVLink.mavlink_safety_allowed_area_t>();//允许的安全区域
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ATTITUDE_QUATERNION_COV) attitudeQuaternionCov = mavlinkMessage.ToStructure<MAVLink.mavlink_attitude_quaternion_cov_t>();//四元数姿态协方差
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.NAV_CONTROLLER_OUTPUT) navControllerOutput = mavlinkMessage.ToStructure<MAVLink.mavlink_nav_controller_output_t>();//导航控制器输出
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GLOBAL_POSITION_INT_COV) globalPositionIntCov = mavlinkMessage.ToStructure<MAVLink.mavlink_global_position_int_cov_t>();//全球位置协方差（整型）
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOCAL_POSITION_NED_COV) localPositionNEDCov = mavlinkMessage.ToStructure<MAVLink.mavlink_local_position_ned_cov_t>();//本地NED坐标位置协方差
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.RC_CHANNELS) rCChannels = mavlinkMessage.ToStructure<MAVLink.mavlink_rc_channels_t>();//RC通道数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.REQUEST_DATA_STREAM) requestDataStream = mavlinkMessage.ToStructure<MAVLink.mavlink_request_data_stream_t>();//请求数据流
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.DATA_STREAM) dataStream = mavlinkMessage.ToStructure<MAVLink.mavlink_data_stream_t>();//数据流
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MANUAL_CONTROL) manualControl = mavlinkMessage.ToStructure<MAVLink.mavlink_manual_control_t>();//手动控制
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.RC_CHANNELS_OVERRIDE) rCChannelsOverride = mavlinkMessage.ToStructure<MAVLink.mavlink_rc_channels_override_t>();//覆盖RC通道
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MISSION_ITEM_INT) missionItemInt = mavlinkMessage.ToStructure<MAVLink.mavlink_mission_item_int_t>();//任务项目（整型）
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.VFR_HUD) vFRHUD = mavlinkMessage.ToStructure<MAVLink.mavlink_vfr_hud_t>();//视距飞行仪表
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.COMMAND_INT) commandInt = mavlinkMessage.ToStructure<MAVLink.mavlink_command_int_t>();//命令（整型）
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.COMMAND_LONG) commandLong = mavlinkMessage.ToStructure<MAVLink.mavlink_command_long_t>();//长命令
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.COMMAND_ACK) commandAck = mavlinkMessage.ToStructure<MAVLink.mavlink_command_ack_t>();//命令确认
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.COMMAND_CANCEL) commandCancel = mavlinkMessage.ToStructure<MAVLink.mavlink_command_cancel_t>();//取消命令
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MANUAL_SETPOINT) manualSetpoint = mavlinkMessage.ToStructure<MAVLink.mavlink_manual_setpoint_t>();//手动设定值
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SET_ATTITUDE_TARGET) setAttitudeTarget = mavlinkMessage.ToStructure<MAVLink.mavlink_set_attitude_target_t>();//设置姿态目标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ATTITUDE_TARGET) attitudeTarget = mavlinkMessage.ToStructure<MAVLink.mavlink_attitude_target_t>();//姿态目标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SET_POSITION_TARGET_LOCAL_NED) setPositionTargetLocalNED = mavlinkMessage.ToStructure<MAVLink.mavlink_set_position_target_local_ned_t>();//设置本地NED坐标位置目标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.POSITION_TARGET_LOCAL_NED) positionTargetLocalNED = mavlinkMessage.ToStructure<MAVLink.mavlink_position_target_local_ned_t>();//本地NED坐标位置目标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SET_POSITION_TARGET_GLOBAL_INT) setPositionTargetGlobalInt = mavlinkMessage.ToStructure<MAVLink.mavlink_set_position_target_global_int_t>();//设置全球位置目标（整型）
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.POSITION_TARGET_GLOBAL_INT) positionTargetGlobalInt = mavlinkMessage.ToStructure<MAVLink.mavlink_position_target_global_int_t>();//全球位置坐标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOCAL_POSITION_NED_SYSTEM_GLOBAL_OFFSET) localPositionNEDSystemGlobalOffset = mavlinkMessage.ToStructure<MAVLink.mavlink_local_position_ned_system_global_offset_t>();//本地NED坐标系统全球偏移
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIL_STATE) hILState = mavlinkMessage.ToStructure<MAVLink.mavlink_hil_state_t>();//HIL状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIL_CONTROLS) hILControls = mavlinkMessage.ToStructure<MAVLink.mavlink_hil_controls_t>();//HIL控制
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIL_RC_INPUTS_RAW) hILRCInputsRaw = mavlinkMessage.ToStructure<MAVLink.mavlink_hil_rc_inputs_raw_t>();//HIL原始RC输入
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIL_ACTUATOR_CONTROLS) hILActuatorControls = mavlinkMessage.ToStructure<MAVLink.mavlink_hil_actuator_controls_t>();//HIL执行器控制
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIL_SENSOR) hILSensor = mavlinkMessage.ToStructure<MAVLink.mavlink_hil_sensor_t>();//HIL传感器
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SIM_STATE) simState = mavlinkMessage.ToStructure<MAVLink.mavlink_sim_state_t>();//模拟状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.OPTICAL_FLOW) opticalFlow = mavlinkMessage.ToStructure<MAVLink.mavlink_optical_flow_t>();//光流
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GLOBAL_VISION_POSITION_ESTIMATE) globalVisionPositionEstimate = mavlinkMessage.ToStructure<MAVLink.mavlink_global_vision_position_estimate_t>();//全局视觉位置估计
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.VISION_POSITION_ESTIMATE) visionPositionEstimate = mavlinkMessage.ToStructure<MAVLink.mavlink_vision_position_estimate_t>();//视觉位置估计
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.VISION_SPEED_ESTIMATE) visionSpeedEstimate = mavlinkMessage.ToStructure<MAVLink.mavlink_vision_speed_estimate_t>();//视觉速度估计
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.VICON_POSITION_ESTIMATE) vICONPositionEstimate = mavlinkMessage.ToStructure<MAVLink.mavlink_vicon_position_estimate_t>();//VICON位置估计
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIGHRES_IMU) highResIMU = mavlinkMessage.ToStructure<MAVLink.mavlink_highres_imu_t>();//高分辨率IMU数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.OPTICAL_FLOW_RAD) opticalFlowRad = mavlinkMessage.ToStructure<MAVLink.mavlink_optical_flow_rad_t>();//光流半径
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.RADIO_STATUS) RadioStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_radio_status_t>(); // 无线电状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.FILE_TRANSFER_PROTOCOL) fileTransferProtocol = mavlinkMessage.ToStructure<MAVLink.mavlink_file_transfer_protocol_t>(); // 文件传输协议
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.TIMESYNC) timeSync = mavlinkMessage.ToStructure<MAVLink.mavlink_timesync_t>(); // 时间同步
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.CAMERA_TRIGGER) cameraTrigger = mavlinkMessage.ToStructure<MAVLink.mavlink_camera_trigger_t>(); // 相机触发器
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIL_GPS) hILGPS = mavlinkMessage.ToStructure<MAVLink.mavlink_hil_gps_t>(); // HIL GPS
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIL_OPTICAL_FLOW) hILOpticalFlow = mavlinkMessage.ToStructure<MAVLink.mavlink_hil_optical_flow_t>(); // HIL光流
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIL_STATE_QUATERNION) hILStateQuaternion = mavlinkMessage.ToStructure<MAVLink.mavlink_hil_state_quaternion_t>(); // HIL状态四元数
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SCALED_IMU2) scaledIMU2 = mavlinkMessage.ToStructure<MAVLink.mavlink_scaled_imu2_t>(); // 缩放IMU2数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOG_REQUEST_LIST) logRequestList = mavlinkMessage.ToStructure<MAVLink.mavlink_log_request_list_t>(); // 日志请求列表
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOG_ENTRY) logEntry = mavlinkMessage.ToStructure<MAVLink.mavlink_log_entry_t>(); // 日志条目
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOG_REQUEST_DATA) logRequestData = mavlinkMessage.ToStructure<MAVLink.mavlink_log_request_data_t>(); // 日志数据请求
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOG_DATA) logData = mavlinkMessage.ToStructure<MAVLink.mavlink_log_data_t>(); // 日志数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOG_ERASE) logErase = mavlinkMessage.ToStructure<MAVLink.mavlink_log_erase_t>(); // 擦除日志
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOG_REQUEST_END) logRequestEnd = mavlinkMessage.ToStructure<MAVLink.mavlink_log_request_end_t>(); // 日志请求结束
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS_INJECT_DATA) gPSInjectData = mavlinkMessage.ToStructure<MAVLink.mavlink_gps_inject_data_t>(); // GPS注入数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS2_RAW) gPS2Raw = mavlinkMessage.ToStructure<MAVLink.mavlink_gps2_raw_t>(); // GPS2原始数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.POWER_STATUS) powerStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_power_status_t>(); // 电源状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SERIAL_CONTROL) serialControl = mavlinkMessage.ToStructure<MAVLink.mavlink_serial_control_t>(); // 串行控制
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS_RTK) gPSRTK = mavlinkMessage.ToStructure<MAVLink.mavlink_gps_rtk_t>(); // GPS RTK数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS2_RTK) gPS2RTK = mavlinkMessage.ToStructure<MAVLink.mavlink_gps2_rtk_t>(); // GPS2 RTK数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SCALED_IMU3) scaledIMU3 = mavlinkMessage.ToStructure<MAVLink.mavlink_scaled_imu3_t>(); // 缩放IMU3数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.DATA_TRANSMISSION_HANDSHAKE) dataTransmissionHandshake = mavlinkMessage.ToStructure<MAVLink.mavlink_data_transmission_handshake_t>(); // 数据传输握手
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ENCAPSULATED_DATA) encapsulatedData = mavlinkMessage.ToStructure<MAVLink.mavlink_encapsulated_data_t>(); // 封装数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.DISTANCE_SENSOR) distanceSensor = mavlinkMessage.ToStructure<MAVLink.mavlink_distance_sensor_t>(); // 距离传感器
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.TERRAIN_REQUEST) terrainRequest = mavlinkMessage.ToStructure<MAVLink.mavlink_terrain_request_t>(); // 地形请求
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.TERRAIN_DATA) terrainData = mavlinkMessage.ToStructure<MAVLink.mavlink_terrain_data_t>(); // 地形数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.TERRAIN_CHECK) terrainCheck = mavlinkMessage.ToStructure<MAVLink.mavlink_terrain_check_t>(); // 地形检查
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.TERRAIN_REPORT) terrainReport = mavlinkMessage.ToStructure<MAVLink.mavlink_terrain_report_t>(); // 地形报告
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SCALED_PRESSURE2) scaledPressure2 = mavlinkMessage.ToStructure<MAVLink.mavlink_scaled_pressure2_t>(); // 缩放压力2数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ATT_POS_MOCAP) attPosMocap = mavlinkMessage.ToStructure<MAVLink.mavlink_att_pos_mocap_t>(); // 姿态位置MOCAP
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SET_ACTUATOR_CONTROL_TARGET) setActuatorControlTarget = mavlinkMessage.ToStructure<MAVLink.mavlink_set_actuator_control_target_t>(); // 设置执行器控制目标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ACTUATOR_CONTROL_TARGET) actuatorControlTarget = mavlinkMessage.ToStructure<MAVLink.mavlink_actuator_control_target_t>(); // 执行器控制目标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ALTITUDE) altitude = mavlinkMessage.ToStructure<MAVLink.mavlink_altitude_t>(); // 高度
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.RESOURCE_REQUEST) resourceRequest = mavlinkMessage.ToStructure<MAVLink.mavlink_resource_request_t>(); // 资源请求
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SCALED_PRESSURE3) scaledPressure3 = mavlinkMessage.ToStructure<MAVLink.mavlink_scaled_pressure3_t>(); // 缩放压力3数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.FOLLOW_TARGET) followTarget = mavlinkMessage.ToStructure<MAVLink.mavlink_follow_target_t>(); // 跟随目标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.CONTROL_SYSTEM_STATE) controlSystemState = mavlinkMessage.ToStructure<MAVLink.mavlink_control_system_state_t>(); // 控制系统状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.BATTERY_STATUS) batteryStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_battery_status_t>(); // 电池状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.AUTOPILOT_VERSION) autopilotVersion = mavlinkMessage.ToStructure<MAVLink.mavlink_autopilot_version_t>(); // 自动驾驶仪版本
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LANDING_TARGET) landingTarget = mavlinkMessage.ToStructure<MAVLink.mavlink_landing_target_t>(); // 着陆目标
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.FENCE_STATUS) fenceStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_fence_status_t>(); // 围栏状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MAG_CAL_REPORT) magCalReport = mavlinkMessage.ToStructure<MAVLink.mavlink_mag_cal_report_t>(); // 磁场校准报告
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.EFI_STATUS) eFIStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_efi_status_t>(); // 电子燃油喷射状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ESTIMATOR_STATUS) estimatorStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_estimator_status_t>(); // 估计器状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.WIND_COV) windCov = mavlinkMessage.ToStructure<MAVLink.mavlink_wind_cov_t>(); // 风协方差
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS_INPUT) gPSInput = mavlinkMessage.ToStructure<MAVLink.mavlink_gps_input_t>(); // GPS输入
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.GPS_RTCM_DATA) gPSRTCMData = mavlinkMessage.ToStructure<MAVLink.mavlink_gps_rtcm_data_t>(); // GPS RTCM数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIGH_LATENCY) highLatency = mavlinkMessage.ToStructure<MAVLink.mavlink_high_latency_t>(); // 高延迟
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HIGH_LATENCY2) highLatency2 = mavlinkMessage.ToStructure<MAVLink.mavlink_high_latency2_t>(); // 高延迟2
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.VIBRATION) vibration = mavlinkMessage.ToStructure<MAVLink.mavlink_vibration_t>(); // 振动
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.HOME_POSITION) homePosition = mavlinkMessage.ToStructure<MAVLink.mavlink_home_position_t>(); // 家庭位置
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SET_HOME_POSITION) setHomePosition = mavlinkMessage.ToStructure<MAVLink.mavlink_set_home_position_t>(); // 设置家庭位置
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MESSAGE_INTERVAL) messageInterval = mavlinkMessage.ToStructure<MAVLink.mavlink_message_interval_t>(); // 消息间隔
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.EXTENDED_SYS_STATE) extendedSysState = mavlinkMessage.ToStructure<MAVLink.mavlink_extended_sys_state_t>(); // 扩展系统状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.ADSB_VEHICLE) aDSBVehicle = mavlinkMessage.ToStructure<MAVLink.mavlink_adsb_vehicle_t>(); // ADS-B 车辆
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.COLLISION) collision = mavlinkMessage.ToStructure<MAVLink.mavlink_collision_t>(); // 碰撞
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.V2_EXTENSION) v2Extension = mavlinkMessage.ToStructure<MAVLink.mavlink_v2_extension_t>(); // V2扩展
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MEMORY_VECT) memoryVect = mavlinkMessage.ToStructure<MAVLink.mavlink_memory_vect_t>(); // 内存向量
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.DEBUG_VECT) debugVect = mavlinkMessage.ToStructure<MAVLink.mavlink_debug_vect_t>(); // 调试向量
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.NAMED_VALUE_FLOAT) namedValueFloat = mavlinkMessage.ToStructure<MAVLink.mavlink_named_value_float_t>(); // 浮点型命名值
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.NAMED_VALUE_INT) namedValueInt = mavlinkMessage.ToStructure<MAVLink.mavlink_named_value_int_t>(); // 整型命名值
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.STATUSTEXT) statusText = mavlinkMessage.ToStructure<MAVLink.mavlink_statustext_t>(); // 状态文本
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.DEBUG) debug = mavlinkMessage.ToStructure<MAVLink.mavlink_debug_t>(); // 调试
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.SETUP_SIGNING) setupSigning = mavlinkMessage.ToStructure<MAVLink.mavlink_setup_signing_t>(); // 设置签名
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.BUTTON_CHANGE) buttonChange = mavlinkMessage.ToStructure<MAVLink.mavlink_button_change_t>(); // 按钮更改
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.PLAY_TUNE) playTune = mavlinkMessage.ToStructure<MAVLink.mavlink_play_tune_t>(); // 播放曲调
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.CAMERA_INFORMATION) cameraInformation = mavlinkMessage.ToStructure<MAVLink.mavlink_camera_information_t>(); // 相机信息
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.CAMERA_SETTINGS) cameraSettings = mavlinkMessage.ToStructure<MAVLink.mavlink_camera_settings_t>(); // 相机设置
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.STORAGE_INFORMATION) storageInformation = mavlinkMessage.ToStructure<MAVLink.mavlink_storage_information_t>(); // 存储信息
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.CAMERA_CAPTURE_STATUS) cameraCaptureStatus = mavlinkMessage.ToStructure<MAVLink.mavlink_camera_capture_status_t>(); // 相机捕捉状态
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.CAMERA_IMAGE_CAPTURED) cameraImageCaptured = mavlinkMessage.ToStructure<MAVLink.mavlink_camera_image_captured_t>(); // 相机拍摄图像
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.FLIGHT_INFORMATION) flightInformation = mavlinkMessage.ToStructure<MAVLink.mavlink_flight_information_t>(); // 飞行信息
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.MOUNT_ORIENTATION) mountOrientation = mavlinkMessage.ToStructure<MAVLink.mavlink_mount_orientation_t>(); // 安装方向
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOGGING_DATA) loggingData = mavlinkMessage.ToStructure<MAVLink.mavlink_logging_data_t>(); // 日志数据
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOGGING_DATA_ACKED) loggingDataAcked = mavlinkMessage.ToStructure<MAVLink.mavlink_logging_data_acked_t>(); // 日志数据确认
                else if (mavlinkMessage.msgid == (uint)MAVLink.MAVLINK_MSG_ID.LOGGING_ACK) loggingAck = mavlinkMessage.ToStructure<MAVLink.mavlink_logging_ack_t>(); // 日志确认


            }
            else
            {
                return;
            }

        }

        public bool IsValidMavlinkPaget(Stream packages)
        {
            byte[] buffer = new byte[MAVLink.MAVLINK_MAX_PACKET_LEN];

            int bytesRead = packages.Read(buffer, 0, MAVLink.MAVLINK_NUM_HEADER_BYTES);

            if (bytesRead < MAVLink.MAVLINK_CORE_HEADER_MAVLINK1_LEN + MAVLink.MAVLINK_NUM_CHECKSUM_BYTES)
            {
                return false;
            }

            bool isMavlinkV2 = buffer[0] == MAVLink.MAVLINK_STX;

            int payloadLength = buffer[1];
            int actualMessagesLength = isMavlinkV2 ? MAVLink.MAVLINK_NUM_CHECKSUM_BYTES + payloadLength + MAVLink.MAVLINK_NUM_CHECKSUM_BYTES : MAVLink.MAVLINK_CORE_HEADER_MAVLINK1_LEN + payloadLength + MAVLink.MAVLINK_NUM_CHECKSUM_BYTES;

            if (bytesRead < actualMessagesLength)
            {
                bytesRead += packages.Read(buffer, bytesRead, actualMessagesLength - bytesRead);
            }

            if (bytesRead < actualMessagesLength)
            {
                return false;
            }

            int crcIndex = actualMessagesLength - MAVLink.MAVLINK_NUM_CHECKSUM_BYTES;
            ushort receivedCrc = BitConverter.ToUInt16(buffer, crcIndex);
            ushort calculatedCrc = MAVLink.MavlinkCRC.crc_calculate(buffer, crcIndex);

            return receivedCrc == calculatedCrc;
        }
    }
}

