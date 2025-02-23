using GCS_Mavlink_Comm;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HUD;
using System.Windows.Forms.Integration;


namespace GCS_Manger
{
    public partial class Form1 : UIForm
    {
        private CommConnect _commConnect;
        private DroneCMD _droneCMD;
        private SwarmCtrol _swarmCtrol;
        private DroneList _droneList ;
        private UMap _map;
        private Video _video;
        private MavlinkComm _mavlinkComm = new MavlinkComm();
        private MilliTimer _milliTimer = new MilliTimer();
        private HUDCtrl _hud = null;
        public static byte _ID = 2;
        public static bool IsTips = false;
        public Form1()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();

            _map = new UMap(_mavlinkComm);
            this.panel_Map.Controls.Add(_map);
            _map.Dock = DockStyle.Fill;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _hud = new HUDCtrl(_mavlinkComm);

            ElementHost elementHost = new ElementHost
            {
                Dock = DockStyle.Fill,
                Child = _hud
            };
            panel_HUD.Controls.Add(elementHost);

            _droneList = new DroneList(_mavlinkComm);
            bt_dronelist.PerformClick();

            _droneCMD = new DroneCMD(_mavlinkComm);

            _milliTimer.OpenTimer(_milliTimer, 100, TimerTick);

        }

        private void MainPaint(object sender, PaintEventArgs e)
        {
            // 定义缩放比例
            Panel panel = (Panel)sender;

            // 计算缩放因子
            float scalingFactor;
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                scalingFactor = (float)(g.DpiX / 96.0);
            }

            // 获取Panel的宽度和高度
            float width = panel.Width;
            float height = panel.Height;

            // 定义不规则多边形的顶点（请根据需要修改这些顶点）
            PointF[] points = new PointF[]
            {
                new PointF(width * 0.0f, height * 0.0f),
                new PointF(width * 0.0f, height * 1.0f),
                new PointF(width * 0.16f, height * 1.0f),
                new PointF(width * 0.17f, height * 0.7f),
                new PointF(width * 1.0f, height * 0.7f),
                new PointF(width * 1.0f, height * 0.0f),   // 顶点3
            };

            // 创建一个新的GraphicsPath对象
            GraphicsPath path = new GraphicsPath();

            // 添加多边形
            path.AddPolygon(points);

            // 设置Panel的Region为新的GraphicsPath
            panel.Region = new Region(path);

            //渐变色设置
            if (panel != null)
            {
                Color color1 = Color.FromArgb(0, 84, 140);
                Color color2 = Color.FromArgb(0, 0, 0);

                using (LinearGradientBrush brush = new LinearGradientBrush(panel.ClientRectangle, color1, color2, 270F))
                {
                    e.Graphics.FillRectangle(brush, panel.ClientRectangle);
                }
            }

            // 绘制多边形的边框
            using (Pen pen = new Pen(Color.DodgerBlue, 2 * scalingFactor)) // 设置边框颜色和宽度
            {
                e.Graphics.DrawPolygon(pen, points);
            }
        }

        private void DisplayStatas()
        {
            lb_timeNow.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            lb_date.Text = DateTime.Now.ToString("dddd", new System.Globalization.CultureInfo("zh-CN"));

            if (_mavlinkComm.PX4.DroneStates.Count > 0 && _mavlinkComm.PX4.DroneStates.ContainsKey(_droneList.DroneID))
            {
                _ID = _droneList.DroneID;
                _hud.SysID = _ID;
                _droneCMD.CMD_ID = _ID;
                _map.DroneID = _ID;

                lb_DroneId.Text = _droneList.DroneID.ToString();

                //仪表数据显示
                lb_yaw.Text = (_mavlinkComm.PX4.DroneStates[_ID].Attitude.yaw * (180.0f / Math.PI)).ToString("F2");
                lb_pitch.Text = (_mavlinkComm.PX4.DroneStates[_ID].Attitude.pitch * (180.0f / Math.PI)).ToString("F2");
                lb_roll.Text = (_mavlinkComm.PX4.DroneStates[_ID].Attitude.roll * (180.0f / Math.PI)).ToString("F2");
                lb_alt.Text = _mavlinkComm.PX4.DroneStates[_ID].Altitude.altitude_relative.ToString("F2");//修复高度显示
                lb_vet.Text = _mavlinkComm.PX4.DroneStates[_ID].VFRHUD.groundspeed.ToString("F2");
                lb_GpsStar.Text = _mavlinkComm.PX4.DroneStates[_ID].GpsRawInt.satellites_visible.ToString();

                //飞行模式显示
                if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 458752) lb_flyMode.Text = FlyMode.Stabilized.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 196608) lb_flyMode.Text = FlyMode.Position.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 65536) lb_flyMode.Text = FlyMode.Manual.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 131072) lb_flyMode.Text = FlyMode.Altitude.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 67371008) lb_flyMode.Text = FlyMode.Mission.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 393216) lb_flyMode.Text = FlyMode.Offboard.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 327680) lb_flyMode.Text = FlyMode.Acro.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 33816576) lb_flyMode.Text = FlyMode.Takeoff.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 50593792) lb_flyMode.Text = FlyMode.Hold.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 84148224) lb_flyMode.Text = FlyMode.Return.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 151257088) lb_flyMode.Text = FlyMode.Land.ToString();
                else if (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.custom_mode == 134479872) lb_flyMode.Text = FlyMode.Follow.ToString();
                else
                {
                    lb_flyMode.Text = "ModeError";
                }

                //解锁状态
                int isArmed = (_mavlinkComm.PX4.DroneStates[_ID].Heartbeat.base_mode & (byte)MAVLink.MAV_MODE_FLAG.SAFETY_ARMED)-127; //按位与溢出 -127

                //for test
                lb_test.Text = _mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq.ToString(); //任务序号
                //lb_test.Text = _mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_rate.ToString();
                //Console.WriteLine(_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_rate);
                //Console.WriteLine(_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_rate);
                //Console.WriteLine($"rtk_rate: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_rate}");
                //Console.WriteLine($"rtk_health: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_health}");
                //Console.WriteLine($"rtk_receiver_id: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.rtk_receiver_id}");
                //Console.WriteLine($"accuracy: {_mavlinkComm.PX4.DroneStates[_ID].GPSRTK.accuracy}");
                //MessageAppSend.A = _mavlinkComm.PX4.DroneStates[_ID].MissionCurrent.seq;

                if (isArmed == 1)
                {
                    lb_lockStates.Text = "已解锁";
                }
                else
                {
                    lb_lockStates.Text = "未解锁";
                }

                //定位模式

                if (_mavlinkComm.PX4.DroneStates[_ID].GpsRawInt.fix_type == 0) lb_locationMode.Text = "No GPS";
                else if (_mavlinkComm.PX4.DroneStates[_ID].GpsRawInt.fix_type == 1) lb_locationMode.Text = "No Fix";
                else if (_mavlinkComm.PX4.DroneStates[_ID].GpsRawInt.fix_type == 2) lb_locationMode.Text = "2D Fix";
                else if (_mavlinkComm.PX4.DroneStates[_ID].GpsRawInt.fix_type == 3) lb_locationMode.Text = "3D Fix";
                else if (_mavlinkComm.PX4.DroneStates[_ID].GpsRawInt.fix_type == 4) lb_locationMode.Text = "DGPS";
                else if (_mavlinkComm.PX4.DroneStates[_ID].GpsRawInt.fix_type == 5) lb_locationMode.Text = "RTK Float";
                else if (_mavlinkComm.PX4.DroneStates[_ID].GpsRawInt.fix_type == 6) lb_locationMode.Text = "RTK Fixed";

                
            }

        }

        private void TimerTick(object sender, EventArgs e)                      // 时钟刷新
        {
            try
            {
                // 标志位自增
                _milliTimer._count++;

                if (_milliTimer._count % (1000 / _milliTimer.Interval) == 0)
                {

                    this.Invoke(new Action(() =>
                    {
                        DisplayStatas();
                        BackMessage();
                    }));

                }
            }
            catch { }


        }
        //通信窗口
        private void btn_Com_Click(object sender, EventArgs e)
        {
            panel1.Focus();

            FormOpen.CommonShowForm(ref _commConnect, this, () => new CommConnect(_mavlinkComm), 1);
        }
        //单机指令窗口
        private void bt_droneControl_Click(object sender, EventArgs e)
        {
            panel1.Focus();

            FormOpen.CommonShowForm(ref _droneCMD, this, () => new DroneCMD(_mavlinkComm), 2);
        }
        //集群控制窗口
        private void bt_swarmCtrol_Click(object sender, EventArgs e)
        {
            panel1.Focus();
            if (_mavlinkComm.Offboard.ConnStatus)
            {
                FormOpen.CommonShowForm(ref _swarmCtrol, this, () => new SwarmCtrol(_mavlinkComm), 3);
            }
            else
            {
                MessageBox.Show("未连接板载计算机");
            }
           
        }

        private void bt_dronelist_Click(object sender, EventArgs e)
        {
            panel1.Focus();

            FormOpen.CommonShowForm(ref _droneList, this, () => new DroneList(_mavlinkComm), 1);
            
        }

        private void pic_logo_Click(object sender, EventArgs e)
        {
            if (this.ShowAskDialog("是否退出软件？"))
            {
                this.Close();
            }
        }

        private void btn_states_Click(object sender, EventArgs e)
        {
            gp_DroneStates.Visible = !gp_DroneStates.Visible;
        }

        private void bt_Video_Click(object sender, EventArgs e)
        {
            panel1.Focus();

            FormOpen.CommonShowForm(ref _video, this, () => new Video(), 1);
        }

        private void BackMessage()
        {
            if (IsTips)
            {
                string errorType;
                if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.severity == 0) errorType = "EMERGENCY";
                else if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.severity == 1) errorType = "ALERT";
                else if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.severity == 2) errorType = "CRITICAL";
                else if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.severity == 3) errorType = "ERROR";
                else if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.severity == 4) errorType = "WARNING";
                else if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.severity == 5) errorType = "NOTICE";
                else if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.severity == 6) errorType = "INFO";
                else if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.severity == 7) errorType = "DEBUG";
                else errorType = "UNKNOWN";

                if (_mavlinkComm.PX4.DroneStates[_ID].StatusText.text != null)
                {
                    string a = Encoding.ASCII.GetString(_mavlinkComm.PX4.DroneStates[_ID].StatusText.text).TrimEnd('\0');
                    txtOutput.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "：" + errorType + ":" + a + Environment.NewLine);
                    IsTips = false;
                    _mavlinkComm.PX4.DroneStates[_ID].StatusText = default;
                }
            }
        }
    }
}
