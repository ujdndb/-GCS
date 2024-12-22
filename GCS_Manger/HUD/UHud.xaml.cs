using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Globalization;
using System.Threading.Tasks;
using GCS_Mavlink_Comm;


namespace HUD
{
    public partial class HUDCtrl : UserControl
    {

        private MavlinkComm _mavlink;
        // 构造函数
        public HUDCtrl(MavlinkComm mavlink)
        {
            _mavlink = mavlink;
            // 控件初始化
            InitializeComponent();



            // 实时显示
            Task.Run(async () =>
            {
                while (true)
                {
                    // 异步等待
                    await Task.Delay(200);

                    // 安全地更新 UI
                    this.Dispatcher.Invoke(() =>
                    {
                        HudDisplay();
                    });
                }
            });
        }

        /*============================================================= */
        public void HudDisplay()                            // 水平仪展示
        {
            try
            {
                if (_mavlink.PX4.DroneStates.ContainsKey(_sysID))
                {
                    _pitch = MidVal((float)(_mavlink.PX4.DroneStates[_sysID].Attitude.pitch * (180.0f / Math.PI)), -90.0f, 90.0f);
                    _roll = MidVal((float)(_mavlink.PX4.DroneStates[_sysID].Attitude.roll * (180.0f / Math.PI)), -180.0f, 180.0f);
                    _yaw = MidVal((float)(_mavlink.PX4.DroneStates[_sysID].Attitude.yaw * (180.0f / Math.PI)), 0.0f, 360.0f);

                    _alt = _mavlink.PX4.DroneStates[_sysID].GpsRawInt.alt/1000;   // 绝对海拔
                    _airspeed = _mavlink.PX4.DroneStates[_sysID].VFRHUD.airspeed;  // 空速

                    _vs = _mavlink.PX4.DroneStates[_sysID].VFRHUD.climb;           // 升降
                    _gs = _mavlink.PX4.DroneStates[_sysID].VFRHUD.groundspeed;           // 地速

                    _dz = _mavlink.PX4.DroneStates[_sysID].Attitude.yawspeed;           // 侧偏


                    if (_vslabel != null)
                        Display();  //显示
                }

            }
            catch
            {

            }
        }
        private float MidVal(float x, float y, float z)     // 限幅
        {
            float min, max, middle;

            if (x >= y) { max = x; min = y; }
            else { max = y; min = x; }

            if (z < min) middle = min;
            else if (z > max) middle = max;
            else middle = z;

            return (middle);
        }

        /*============================================================= */

        private byte _sysID = 0;

        /// <summary>
        /// HUD显示ID
        /// </summary>
        public byte SysID
        {
            get => _sysID;
            set
            {
                _sysID = value;
            }
        }


        private double _pitch = 0;
        public double PitchAngle    // 俯仰角
        {
            get
            {
                return _pitch;
            }
            set
            {
                _pitch = value;
            }
        }

        private double _roll = 0;
        public double RollAngle     // 滚转角
        {
            get
            {
                return _roll;
            }
            set
            {
                _roll = value;
            }
        }

        private double _yaw = 0;
        public double YawAngle      // 航向角
        {
            get
            {
                return _yaw;
            }
            set
            {
                _yaw = value;
            }
        }

        private double _alt = 0;
        public double FlyHeight     // 海拔高度
        {
            get
            {
                return _alt;
            }
            set
            {
                _alt = value;
            }
        }

        private double _airspeed = 0;
        public double AirSpeed      // 空  速
        {
            get
            {
                return _airspeed;
            }
            set
            {
                _airspeed = value;
            }
        }

        private double _vs = 0;
        public double VS       // 升降速度
        {
            get
            {
                return _vs;
            }
            set
            {
                _vs = value;
            }
        }

        private double _gs = 0;
        public double GS       // 地速
        {
            get
            {
                return _gs;
            }
            set
            {
                _gs = value;
            }
        }

        private double _dz = 0;
        public double DZ       // 侧偏
        {
            get
            {
                return _dz;
            }
            set
            {
                _dz = value;
            }
        }

        //=============================================================
        protected override void OnRender(DrawingContext dc) // 初始化重写
        {
            InitialText();      // 文本初始化
            InitialAlt();       // 高度初始化
            InitialAs();        // 空速初始化
            InitialYaw();       // 航向初始化
            InitialPitch();     // 俯仰初始化
            InitialRoll();      // 滚转初始化
        }
        public void Display()                               // 全部显示
        {
            DisplayText();      // 文本显示
            DisplayAlt();       // 高度显示
            DisplayAs();        // 空速显示
            DisplayYaw();       // 航向显示
            DisplayPitch();     // 俯仰显示
            DisplayRoll();      // 滚转显示

            DisplayBackground();// 背景板显示
        }

        //=================

        private Label _vslabel = null;      // 升降速度label
        private Label _barolabel = null;    // 地速label

        private Label _vslabel2 = null;
        private Label _barolabel2 = null;

        private Label _dzlabel = null;      // 侧偏label
        private Label _dzlabel_value = null; // 侧偏label 值
        private double _maxDz = 100;         // 侧偏最大值 m

        private void InitialText()              // 文本初始化
        {
            // 侧偏距
            _dzlabel = new Label();
            _dzlabel.FontFamily = new System.Windows.Media.FontFamily("微软雅黑");
            _dzlabel.Foreground = Brushes.Blue;        // 属性
            _dzlabel.Background = Brushes.Blue;
            _dzlabel.FontSize = 10;
            _dzlabel.FontWeight = FontWeights.Regular;
            _dzlabel.Content = "AB";
            Canvas.SetLeft(_dzlabel, 212);               // 位置
            Canvas.SetTop(_dzlabel, 138);
            Canvas_ViewPortLeft.Children.Add(_dzlabel); // 加入左画布

            _dzlabel_value = new Label();
            _dzlabel_value.FontFamily = new System.Windows.Media.FontFamily("微软雅黑");
            _dzlabel_value.Foreground = Brushes.Yellow;        // 属性
            _dzlabel_value.FontSize = 22;
            _dzlabel_value.FontWeight = FontWeights.Regular;
            _dzlabel_value.Content = VS.ToString("0.0");
            Canvas.SetLeft(_dzlabel_value, 202);               // 位置
            Canvas.SetTop(_dzlabel_value, 100);
            Canvas_ViewPortLeft.Children.Add(_dzlabel_value); // 加入左画布

            Line left_l1 = new Line();
            left_l1.X1 = 224;
            left_l1.Y1 = 140;
            left_l1.X2 = 224;
            left_l1.Y2 = 170;
            left_l1.Stroke = Brushes.White;
            left_l1.StrokeThickness = 3;
            Canvas_ViewPortLeft.Children.Add(left_l1);

            // 升降速度
            _vslabel = new Label();
            _vslabel.FontFamily = new System.Windows.Media.FontFamily("微软雅黑");
            _vslabel.Foreground = Brushes.Yellow;        // 属性
            _vslabel.FontSize = 22;
            _vslabel.FontWeight = FontWeights.Regular;
            _vslabel.Content = "VS(m/s):    " + VS.ToString("0.0");
            Canvas.SetLeft(_vslabel, 0);               // 位置
            Canvas.SetTop(_vslabel, 65);
            Canvas_ViewPortLeft.Children.Add(_vslabel); // 加入左画布

            // 地速
            _barolabel = new Label();
            _barolabel.FontFamily = new System.Windows.Media.FontFamily("微软雅黑");
            _barolabel.Foreground = Brushes.Yellow;        // 属性
            _barolabel.FontSize = 22;
            _barolabel.FontWeight = FontWeights.Regular;
            _barolabel.Content = "GS(m/s):    " + GS.ToString("0.0");
            Canvas.SetLeft(_barolabel, 236);               // 位置
            Canvas.SetTop(_barolabel, 65);
            Canvas_ViewPortLeft.Children.Add(_barolabel); // 加入左画布

            // 真空速
            _vslabel2 = new Label();
            _vslabel2.FontFamily = new System.Windows.Media.FontFamily("微软雅黑");
            _vslabel2.Foreground = Brushes.Yellow;        // 属性
            _vslabel2.FontSize = 22;
            _vslabel2.FontWeight = FontWeights.Regular;
            _vslabel2.Content = "AS(m/s)";
            Canvas.SetLeft(_vslabel2, 0);               // 位置
            Canvas.SetTop(_vslabel2, -155);
            Canvas_ViewPortLeft.Children.Add(_vslabel2); // 加入左画布

            // 海拔高度
            _barolabel2 = new Label();
            _barolabel2.FontFamily = new System.Windows.Media.FontFamily("微软雅黑");
            _barolabel2.Foreground = Brushes.Yellow;        // 属性
            _barolabel2.FontSize = 22;
            _barolabel2.FontWeight = FontWeights.Regular;
            _barolabel2.Content = "ALT(m)";
            Canvas.SetLeft(_barolabel2, 360);               // 位置
            Canvas.SetTop(_barolabel2, -155);
            Canvas_ViewPortLeft.Children.Add(_barolabel2); // 加入左画布
        }
        private void DisplayText()              // 文本显示
        {
            if (_vslabel == null) return;

                _barolabel.Content = "GS(m/s): ";  
                _vslabel2.Content = "AS(m/s)";
         
                _barolabel2.Content = "ALT(m)";
            

            _vslabel.Content = "VS(m/s):    " + VS.ToString("0.0");
            
            _dzlabel_value.Content = DZ.ToString("0.0");    // 显示侧偏小块
            double tmp_left = 213 + 213.0 * (_dz / _maxDz) < 0 ? 0 : 213 + 213.0 * (_dz / _maxDz);
            tmp_left = tmp_left > 213 * 2 ? 213 * 2 : tmp_left; // 限幅
            Canvas.SetLeft(_dzlabel, tmp_left); 
            tmp_left = 203 + 203.0 * (_dz / _maxDz) < 0 ? 0 : 203 + 203 * (_dz / _maxDz);
            tmp_left = tmp_left > 203 * 1.9 ? 203 * 1.9 : tmp_left;
            Canvas.SetLeft(_dzlabel_value, tmp_left);
        }

        //=================

        private Rectangle _rectalt = null;  // 高度大方框
        private Label[] _altlabel = null;   // 高度组label
        private TextBlock _altblock = null; // 实时高度text
        private void InitialAlt()               // 高度初始化
        {
            _rectalt = new Rectangle();   // (1) 方框
            _rectalt.Width = 60;  
            _rectalt.Height = 150;
            _rectalt.StrokeThickness = 3;
            _rectalt.Stroke = Brushes.White;
            Canvas.SetTop(_rectalt, -_rectalt.Height / 2 - 38); 
            Canvas.SetRight(_rectalt, 0);
            Canvas_ViewPortRight.Children.Add(_rectalt);

            Line l1 = new Line();                   // (2) 上斜线
            l1.X1 = -_rectalt.Width + 1;
            l1.Y1 = -_rectalt.Height / 2 + 1 - 38;
            l1.X2 = l1.X1 - 16;
            l1.Y2 = l1.Y1 + 16;
            l1.StrokeThickness = 3;
            l1.Stroke = Brushes.White;
            Canvas_ViewPortRight.Children.Add(l1);

            Line l2 = new Line();                   // (3) 竖线
            l2.X1 = l1.X2;
            l2.Y1 = l1.Y2 - 1;
            l2.X2 = l2.X1;
            l2.Y2 = l2.Y1 + _rectalt.Height - 32;
            l2.StrokeThickness = 3;
            l2.Stroke = Brushes.White;
            Canvas_ViewPortRight.Children.Add(l2);

            Line l3 = new Line();                   // (4) 下斜线
            l3.X1 = l2.X2;
            l3.Y1 = l2.Y2 - 1;
            l3.X2 = l1.X1;
            l3.Y2 = l1.Y1 + _rectalt.Height - 2;
            l3.StrokeThickness = 3;
            l3.Stroke = Brushes.White;
            Canvas_ViewPortRight.Children.Add(l3);

            double space1 = (_rectalt.Height - 36) / 9;    // (5) 小横线
            for (int i = 0; i < 10; i++)
            {
                Line li = new Line();
                li.X1 = l1.X2;
                li.X2 = li.X1 + 8;
                li.Y1 = l1.Y2 + 2 + space1 * i;
                li.Y2 = li.Y1;
                li.StrokeThickness = 3;
                li.Stroke = Brushes.White;
                Canvas_ViewPortRight.Children.Add(li);
            }

            double value = FlyHeight - FlyHeight % 5 + 15;   // (6) 大横线
            double space2 = (_rectalt.Height - 20) / 5;
            _altlabel = new Label[6];

            for (int i = 0; i < 6; i++)
            {
                Line li = new Line();
                li.X1 = -_rectalt.Width;
                li.Y1 = -_rectalt.Height / 2 + 10 + space2 * i - 38;
                li.X2 = li.X1 + 10;
                li.Y2 = li.Y1;
                li.StrokeThickness = 3;
                li.Stroke = Brushes.White;
                Canvas_ViewPortRight.Children.Add(li);

                _altlabel[i] = new Label();
                _altlabel[i].Width = 55;
                _altlabel[i].HorizontalContentAlignment = HorizontalAlignment.Left;
                _altlabel[i].Content = (value - i * 5).ToString("##0");
                _altlabel[i].Foreground = Brushes.White;
                _altlabel[i].FontSize = 20;
                _altlabel[i].FontWeight = FontWeights.Regular;
                Canvas.SetLeft(_altlabel[i], li.X2);
                Canvas.SetTop(_altlabel[i], li.Y1 - 15);
                Canvas_ViewPortRight.Children.Add(_altlabel[i]);
            }

            _altblock = new TextBlock();        // 显实时示
            _altblock.Width = 60;
            _altblock.Padding = new Thickness(0, 0, 2, 0);
            _altblock.TextAlignment = TextAlignment.Center;
            _altblock.Text = FlyHeight.ToString("##0");
            _altblock.Foreground = Brushes.White;
            _altblock.Background = Brushes.Orange;
            _altblock.FontFamily = new FontFamily("Microsoft YaHei UI");
            _altblock.FontSize = 18;
            _altblock.FontWeight = FontWeights.Bold;
            double offset = (value - FlyHeight) / 25 * (_rectalt.Height - 20) - _rectalt.Height / 2 + 10;
            Canvas.SetTop(_altblock, offset - 8 - 40 - 1);
            Canvas.SetRight(_altblock, 0);
            Canvas_ViewPortRight.Children.Add(_altblock);
        }
        private void DisplayAlt()               // 高度文本显示
        {
            if (_rectalt == null) return;

           
                double value = FlyHeight - FlyHeight % 5 + 15;

                for (int i = 0; i < 6; i++)     // 高度挡位
                {
                    _altlabel[i].Content = (value - i * 5).ToString("##0");
                }

                _altblock.Text = FlyHeight.ToString("##0");     // 当前高度
                double offset = (value - FlyHeight) / 25 * (_rectalt.Height - 20) - _rectalt.Height / 2 + 10;
                Canvas.SetTop(_altblock, offset - 8 - 40 - 1);  // 当前的位置
                Canvas.SetRight(_altblock, 0);
            
        }

        //=================

        private Rectangle _rectas = null;   // 空速大方框
        private Label[] _aslabel = null;    // 空速组label
        private TextBlock _asblock = null;  // 实时空速text
        private void InitialAs()                // 空速初始化
        {
            _rectas = new Rectangle();          // (1) 大矩形
            _rectas.Width = 60;
            _rectas.Height = 150;
            _rectas.StrokeThickness = 3;
            _rectas.Stroke = Brushes.White;
            Canvas.SetTop(_rectas, -_rectas.Height / 2 - 38);
            Canvas.SetLeft(_rectas, 0);
            Canvas_ViewPortLeft.Children.Add(_rectas);

            double value = AirSpeed - AirSpeed % 5 + 15;        // (2) 大横线
            if (value < 25) value = 25;
            double space = (_rectas.Height - 20) / 5;
            _aslabel = new Label[6];

            for (int i = 0; i < 6; i++)
            {
                Line li = new Line();
                li.X1 = _rectas.Width;
                li.Y1 = -_rectas.Height / 2 + 10 + space * i - 38;
                li.X2 = li.X1 - 10;
                li.Y2 = li.Y1;
                li.StrokeThickness = 3;
                li.Stroke = Brushes.White;
                Canvas_ViewPortLeft.Children.Add(li);

                _aslabel[i] = new Label();
                _aslabel[i].Width = 55;
                _aslabel[i].HorizontalContentAlignment = HorizontalAlignment.Right;
                _aslabel[i].Content = (value - i * 5 - 10).ToString("##0");
                _aslabel[i].Foreground = Brushes.White;
                _aslabel[i].FontSize = 20;
                _aslabel[i].FontWeight = FontWeights.Regular;
                Canvas.SetLeft(_aslabel[i], li.X2 - _aslabel[i].Width - 4);
                Canvas.SetTop(_aslabel[i], li.Y1 - 15);
                Canvas_ViewPortLeft.Children.Add(_aslabel[i]);
            }

            _asblock = new TextBlock();
            _asblock.Width = 55;
            _asblock.Padding = new Thickness(2, 0, 0, 0);
            _asblock.TextAlignment = TextAlignment.Center;
            _asblock.Text = AirSpeed.ToString("##0.#");
            _asblock.Foreground = Brushes.White;
            _asblock.Background = Brushes.Orange;
            _asblock.FontFamily = new FontFamily("Microsoft YaHei UI");
            _asblock.FontSize = 18;
            _asblock.FontWeight = FontWeights.Bold;
            double offset = (value - AirSpeed) / 25 * (_rectas.Height - 20) - _rectas.Height / 2 + 10;
            Canvas.SetTop(_asblock, offset - 8 - 93 - 1);
            Canvas.SetLeft(_asblock, 0);
            Canvas_ViewPortLeft.Children.Add(_asblock);
        }
        private void DisplayAs()                // 空速文本显示
        {
            if (_aslabel == null) return; 
            // 用来切单位的
            double astemp = AirSpeed;
            if (true) astemp = astemp * 3.6;


            double value = astemp - astemp % 5 + 15;
            if (value < 25) value = 25;


            for (int i = 0; i < 6; i++)     // 空速挡位
            {
                _aslabel[i].Content = (value - i * 5 - 10).ToString("##0");
            }

            _asblock.Text = astemp.ToString("##0.#");
            double offset = (value - astemp) / 25 * (_rectas.Height - 20) - _rectas.Height / 2 + 10;
            Canvas.SetTop(_asblock, offset - 8 - 93 - 1);
            Canvas.SetLeft(_asblock, 0);
        }

        //=================

        private Label[] _Llabel = null;     // 航向左label
        private Label[] _Rlabel = null;     // 航向右label
        private void InitialYaw()               // 航向初始化
        {
            DrawYawTicks(Canvas_YawStaff_Left, false);
            DrawYawTicks(Canvas_YawStaff_Right, true);
        }
        private void DrawYawTicks(Canvas canva, bool isright)
        {
            canva.Children.Clear();

            double wl = canva.ActualWidth;  // 横白线长度
            Line left_l1 = new Line();
            left_l1.X1 = 0;
            left_l1.Y1 = 30;
            left_l1.X2 = wl;
            left_l1.Y2 = 30;
            left_l1.Stroke = Brushes.White;
            left_l1.StrokeThickness = 3;
            canva.Children.Add(left_l1);

            int tickcount = 9;      // 竖白线数
            if (isright)
            {
                _Rlabel = new Label[4];
            }
            else
            {
                _Llabel = new Label[4];
            }

            for (int d = 1; d < 90 / tickcount - 1; d++)
            {
                Line left_tl = new Line();
                left_tl.X1 = d * wl / tickcount;
                left_tl.Y1 = 20;
                left_tl.X2 = left_tl.X1;
                left_tl.Y2 = 30;
                left_tl.Stroke = Brushes.White;
                left_tl.StrokeThickness = 3;
                canva.Children.Add(left_tl);

                if ((isright && d % 2 == 1) || (!isright && d % 2 == 0)) continue; // 跳显

                if(isright) // 2468
                {
                    _Rlabel[d / 2 - 1] = new Label();
                    _Rlabel[d / 2 - 1].FontWeight = FontWeights.Regular;
                    _Rlabel[d / 2 - 1].FontSize = 19;

                    double yaw = YawAngle % 360;
                    if (yaw > 180) yaw = yaw - 360;
                    if (yaw < -180) yaw = yaw + 360;

                    if (yaw > 90 || yaw < -90) // 南极
                    {
                        _Rlabel[d / 2 - 1].Content = (180 + d * 90 / tickcount).ToString();
                    }
                    else    // 北极
                    {
                        _Rlabel[d / 2 - 1].Content = (d * 90 / tickcount).ToString();
                    }

                    _Rlabel[d / 2 - 1].Foreground = Brushes.White;
                    Canvas.SetTop(_Rlabel[d / 2 - 1], - 5);
                    Canvas.SetLeft(_Rlabel[d / 2 - 1], left_tl.X1 - 18);
                    canva.Children.Add(_Rlabel[d / 2 - 1]);
                }
                else // 1357
                {
                    _Llabel[d / 2] = new Label();
                    _Llabel[d / 2].FontWeight = FontWeights.Regular;
                    _Llabel[d / 2].FontSize = 19;

                    double yaw = YawAngle % 360;
                    if (yaw > 180) yaw = yaw - 360;
                    if (yaw < -180) yaw = yaw + 360;

                    if (yaw > 90 || yaw < -90)  // 南极
                    {
                        _Llabel[d / 2].Content = (90 + d * 90 / tickcount).ToString();
                    }
                    else    // 北极
                    {
                        _Llabel[d / 2].Content = (270 + d * 90 / tickcount).ToString();
                    }

                    _Llabel[d / 2].Foreground = Brushes.White;
                    Canvas.SetTop(_Llabel[d / 2], - 5);
                    Canvas.SetLeft(_Llabel[d / 2], left_tl.X1 - 18);
                    canva.Children.Add(_Llabel[d / 2]);
                }
            }
        }
        private void DisplayYaw()               // 航向文本显示
        {
            if (_Llabel == null) return;

            double yaw = YawAngle % 360;

            if (yaw > 180) yaw = yaw - 360;
            if (yaw < -180) yaw = yaw + 360;

            double left = Grid_YawStaff.ActualWidth / 2 - 15;

            if (yaw > 90 || yaw < -90)
            {
                TextBlock_YawStaff_Left.Text = "E";
                TextBlock_YawStaff_Middle.Text = "S";
                TextBlock_YawStaff_Right.Text = "W";

                for (int i = 0; i < _Llabel.Length; i++)    // 文本
                {
                    _Llabel[i].Content = 100 + i * 20;
                    _Rlabel[i].Content = 200 + i * 20;
                }

                if (yaw != 180 && yaw != -180)
                {
                    if (yaw > 0) left = Grid_YawStaff.ActualWidth / 2 - 30 - (180 - yaw) / 90 * Canvas_YawStaff_Right.ActualWidth;
                    else if (yaw < 0) left = Grid_YawStaff.ActualWidth / 2 + (180 + yaw) / 90 * Canvas_YawStaff_Right.ActualWidth;
                }
            }
            else
            {
                TextBlock_YawStaff_Left.Text = "W";
                TextBlock_YawStaff_Middle.Text = "N";
                TextBlock_YawStaff_Right.Text = "E";

                for (int i = 0; i < _Llabel.Length; i++)    // 文本
                {
                    _Llabel[i].Content = 280 + i * 20;
                    _Rlabel[i].Content = 20 + i * 20;
                }

                if (yaw == 90) left = Grid_YawStaff.ActualWidth - 30;
                else if (yaw == -90) left = 0;
                else if (yaw > 0) left = Grid_YawStaff.ActualWidth / 2 + yaw / 90 * Canvas_YawStaff_Right.ActualWidth;
                else if (yaw < 0) left = Grid_YawStaff.ActualWidth / 2 - 30 + yaw / 90 * Canvas_YawStaff_Right.ActualWidth;
            }

            Canvas_YawStaff_Value.Margin = new Thickness(left, 0, 0, 0);
            Text_YawStaff_Value.Text = YawAngle.ToString("F1");
        }

        //=================

        private Label[] _pitchlabel = null; // 俯仰组label
        private Line _pitchline = null;     //俯仰line
        private TextBlock _pitchblock = null; // 实时俯仰text
        private void InitialPitch()             // 俯仰初始化
        {
            //double cycleR = Grid_Virwport.ActualWidth / 2;
            double cycleR = 140;    // 固定值

            int pitch = (((int)PitchAngle) / 10) * 10;

            _pitchlabel = new Label[5];     // 值显示label
            int _count = 0;

            int pitchcount = 3; //长线密度
            int pitchspace = 5; //短线密度

            DrawPitchLong(pitch, 0, ref _pitchlabel[_count++]);  // 画中心长线

            for (int i = 1; i < pitchcount; i++)
            {
                DrawPitchLong(pitch + i * pitchspace * 2, -(cycleR - 25) * i / pitchcount, ref _pitchlabel[_count++]);

                for (int j = 1; j < pitchspace; j++)
                {
                    DrawPitchShort(pitch + (i - 1) * pitchspace + j, -(cycleR - 25) * ((i - 1) + (float)j / pitchspace) / pitchcount);
                }
                DrawPitchLong(pitch - i * pitchspace * 2, (cycleR - 25) * i / pitchcount, ref _pitchlabel[_count++]);
                
                for (int j = 1; j < pitchspace; j++)
                {
                    DrawPitchShort(pitch + (i - 1) * pitchspace + j, (cycleR - 25) * ((i - 1) + (float)j / pitchspace) / pitchcount);
                }
            }

            DrawPitchValue(PitchAngle, (-(PitchAngle - pitch) * (cycleR - 25) / (pitchspace * pitchcount)) / 2);

        }
        private void DrawPitchLong(double pitch, double offset, ref Label lb)
        {
            Line line = new Line();
            line.X1 = 0;
            line.X2 = 40;
            line.Y1 = 0;
            line.Y2 = 0;
            line.Stroke = Brushes.White;
            line.StrokeThickness = 3;
            Canvas.SetLeft(line, -20);
            Canvas.SetTop(line, offset - 25);
            Canvas_ViewPortMiddle.Children.Add(line);

            lb = new Label();
            lb.Width = 45;
            lb.HorizontalContentAlignment = HorizontalAlignment.Right;
            lb.Content = pitch.ToString("##0");
            lb.Foreground = Brushes.White;
            lb.FontSize = 20;
            lb.FontWeight = FontWeights.Regular;
            Canvas.SetTop(lb, offset - 42);
            Canvas.SetLeft(lb, -lb.Width - 26);
            Canvas_ViewPortMiddle.Children.Add(lb);
        }
        private void DrawPitchShort(double pitch, double offset)
        {
            Line line = new Line();
            line.X1 = 0;
            line.X2 = 20;
            line.Y1 = 0;
            line.Y2 = 0;
            line.Stroke = Brushes.White;
            line.StrokeThickness = 2;
            Canvas.SetLeft(line, -10);
            Canvas.SetTop(line, offset - 25);
            Canvas_ViewPortMiddle.Children.Add(line);
        }
        private void DrawPitchValue(double pitch, double offset)
        {
            _pitchline = new Line();
            _pitchline.X1 = 0;
            _pitchline.X2 = 26;
            _pitchline.Y1 = 0;
            _pitchline.Y2 = 0;
            _pitchline.Stroke = Brushes.Orange;
            _pitchline.StrokeThickness = 3;
            Canvas.SetTop(_pitchline, offset - 25);
            Canvas_ViewPortMiddle.Children.Add(_pitchline);

            _pitchblock = new TextBlock();
            _pitchblock.Width = 55;
            _pitchblock.FontFamily = new FontFamily("Microsoft YaHei UI");
            _pitchblock.TextAlignment = TextAlignment.Center;
            _pitchblock.Text = pitch.ToString("##0.#");
            _pitchblock.Foreground = Brushes.White;
            _pitchblock.Background = Brushes.Orange;
            _pitchblock.FontSize = 18;
            _pitchblock.FontWeight = FontWeights.Bold;
            Canvas.SetTop(_pitchblock, offset - 8 - 27 - 3);
            Canvas.SetLeft(_pitchblock, 26);
            Canvas_ViewPortMiddle.Children.Add(_pitchblock);
        }
        private void DisplayPitch()             // 俯仰显示
        {
            double cycleR = 140;    // 固定值
            int pitch = (((int)PitchAngle) / 10) * 10;
            int pitchcount = 3; //长线密度
            int pitchspace = 5; //短线密度

            double offset = (-(PitchAngle - pitch) * (cycleR - 25) / (pitchspace * pitchcount)) / 2;

            int _count = 0;                                 // 标尺显示
            _pitchlabel[_count++].Content = pitch.ToString("##0");
            for (int i = 1; i < pitchcount; i++)
            {
                _pitchlabel[_count++].Content = (pitch + i * pitchspace * 2).ToString("##0");

                _pitchlabel[_count++].Content = (pitch - i * pitchspace * 2).ToString("##0");
            }

            Canvas.SetTop(_pitchline, offset - 25);         // 数值显示
            _pitchblock.Text = PitchAngle.ToString("##0.#");
            Canvas.SetTop(_pitchblock, offset - 8 - 27 - 3);
            Canvas.SetLeft(_pitchblock, 26);
               
        }

        //=================

        private Label[] _rolllabel = null; // 滚转组label
        private void InitialRoll()              // 滚转初始化
        {
            double MaxRollAngle = 50;       // 滚转最大值
            double cycleR = 140;            // 固定值

            bool isLargeArc = MaxRollAngle > 90;
            Point startPoint = new Point(-cycleR * Math.Sin(MaxRollAngle * Math.PI / 180), -cycleR * Math.Cos(MaxRollAngle * Math.PI / 180) + 8);  // 弧线起点终点
            Point endPoint = new Point(cycleR * Math.Sin(MaxRollAngle * Math.PI / 180), -cycleR * Math.Cos(MaxRollAngle * Math.PI / 180) + 8);
            if (MaxRollAngle == 180)
            {
                startPoint = new Point(-0.1, cycleR + 8);
                endPoint = new Point(0.1, cycleR + 8);
            }
            ArcSegment arcpath = new ArcSegment(endPoint, new Size(cycleR, cycleR), 0, isLargeArc, SweepDirection.Clockwise, true);
            PathGeometry geometry = new PathGeometry(new PathFigure[] { new PathFigure(startPoint, new PathSegment[] { arcpath }, false) });
            Path cyclepath = new Path();
            cyclepath.Data = geometry;
            cyclepath.Stroke = Brushes.White;
            cyclepath.StrokeThickness = 3;

            int tickangle = 10;     // 滚转数字间隔
            _rolllabel = new Label[11];
            int _count = 0;

            DrawRoll(cycleR, 0, ref _rolllabel[_count++]);      // 绘制数值

            for (int angle = tickangle; angle <= MaxRollAngle; angle += tickangle)
            {
                if (angle == 180) break;
                DrawRoll(cycleR, angle, ref _rolllabel[_count++]);
                DrawRoll(cycleR, -angle, ref _rolllabel[_count++]);
            }
            if (MaxRollAngle == 180)
            {
                DrawRoll(cycleR, MaxRollAngle, ref _rolllabel[_count++]);
            }

            Canvas_ViewPortMiddle.Children.Add(cyclepath);  // 绘制曲线

            Canvas.SetTop(Canvas_RollCursor, -cycleR - Canvas_RollCursor.Height + 40);  // 绘制数值
            Canvas.SetLeft(Canvas_RollCursor, -Canvas_RollCursor.Width / 2);
            Text_RollStaff_Value.Text = RollAngle.ToString("0.##");
        }
        private void DrawRoll(double cycleR, double angle, ref Label lb)
        {
            Line line = new Line();
            line.X1 = 0;
            line.X2 = 0;
            line.Y1 = 6;
            line.Y2 = 0;
            line.Stroke = Brushes.White;
            line.StrokeThickness = 3;
            Canvas.SetTop(line, -cycleR + 8);
            line.RenderTransform = new RotateTransform(angle, 0, cycleR);
            Canvas_ViewPortMiddle.Children.Add(line);

            lb = new Label();
            lb.Width = 40;
            lb.HorizontalContentAlignment = HorizontalAlignment.Center;
            lb.Content = Math.Abs(angle).ToString("##0");
            lb.Foreground = Brushes.White;
            lb.FontSize = 20;
            lb.FontWeight = FontWeights.Regular;
            Canvas.SetTop(lb, -cycleR - 20);
            Canvas.SetLeft(lb, -lb.Width / 2);
            lb.RenderTransform = new RotateTransform(angle, lb.Width / 2, cycleR + 20);
            Canvas_ViewPortMiddle.Children.Add(lb);
        }         
        private void DisplayRoll()              // 滚转显示
        {
            Text_RollStaff_Value.Text = RollAngle.ToString("0.##");

            Canvas_ViewPortMiddle.RenderTransform = new RotateTransform(RollAngle);  // -RollAngle，无人机视角（1/2） ***
        }

        //=================

        private void DisplayBackground()        // 背景板刷新
        {
            if (Grid_Virwport.ActualHeight == 0 || Grid_Virwport.ActualWidth == 0) return;

            var bkbrush = (LinearGradientBrush)Grid_Virwport.Background;         // 第一色
            double roll = (RollAngle % 360) * Math.PI / 180;

            roll = -roll;   // 无人机视角（2 /2） ***

            if (roll > Math.PI) roll = Math.PI * 2 - roll;
            if (roll < -Math.PI) roll = Math.PI * 2 + roll;
            double oppositeangle = Math.Atan(Grid_Virwport.ActualWidth / Grid_Virwport.ActualHeight);
            double startx = 0, starty = 0;
            if (roll >= -oppositeangle && roll <= oppositeangle)
            {
                startx = 0.5 * Grid_Virwport.ActualWidth - 0.5 * Grid_Virwport.ActualHeight * Math.Tan(roll);
                starty = 0;
            }
            else if (roll >= Math.PI - oppositeangle || roll <= -Math.PI + oppositeangle)
            {
                if (roll > 0)
                    startx = 0.5 * Grid_Virwport.ActualWidth - 0.5 * Grid_Virwport.ActualHeight * Math.Tan(Math.PI - roll);
                else
                    startx = 0.5 * Grid_Virwport.ActualWidth + 0.5 * Grid_Virwport.ActualHeight * Math.Tan(Math.PI + roll);
                starty = Grid_Virwport.ActualHeight;
            }
            else if (roll > oppositeangle && roll < Math.PI - oppositeangle)
            {
                startx = 0;
                starty = 0.5 * Grid_Virwport.ActualHeight - 0.5 * Grid_Virwport.ActualWidth / Math.Tan(roll);
            }
            else if (roll > -Math.PI + oppositeangle && roll < -oppositeangle)
            {
                startx = Grid_Virwport.ActualWidth;
                starty = 0.5 * Grid_Virwport.ActualHeight + 0.5 * Grid_Virwport.ActualWidth / Math.Tan(roll);
            }
            bkbrush.StartPoint = new Point(startx, starty);
            bkbrush.EndPoint = new Point(Grid_Virwport.ActualWidth - startx, Grid_Virwport.ActualHeight - starty);



            bkbrush = (LinearGradientBrush)Grid_Virwport.Background;        // 第二色
            double offset = 0.5;
            double pitch = PitchAngle * Math.PI / 180;
            if (pitch > Math.PI / 3) pitch = Math.PI / 3;//设置俯仰视觉为120度
            if (pitch < -Math.PI / 3) pitch = -Math.PI / 3;
            offset = 0.5 * (1 + Math.Tan(pitch) / Math.Tan(Math.PI / 3));
            bkbrush.GradientStops[1].Offset = offset;
            bkbrush.GradientStops[2].Offset = offset;
        }

        //=================

    }
    public class BorderTextLabel : System.Windows.Controls.Label
    {
        private static void Redraw(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((BorderTextLabel)d).InvalidateVisual();
        }
        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }
        public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(BorderTextLabel), new FrameworkPropertyMetadata(string.Empty, Redraw));

        public Brush Stroke
        {
            get { return (Brush)GetValue(StrokeProperty); }
            set { SetValue(StrokeProperty, value); }
        }
        public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(BorderTextLabel), new FrameworkPropertyMetadata(Brushes.Black, Redraw));

        public double StrokeThickness
        {
            get { return (double)GetValue(StrokeThicknessProperty); }
            set { SetValue(StrokeThicknessProperty, value); }
        }
        public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(BorderTextLabel), new FrameworkPropertyMetadata((double)1, Redraw));

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            FormattedText formattedText = new FormattedText(this.Text, CultureInfo.CurrentCulture, FlowDirection, new Typeface(FontFamily, FontStyle, FontWeight, FontStretch), FontSize, this.Foreground);
            if (double.IsNaN(this.Width))
                this.Width = formattedText.Width;
            if (double.IsNaN(this.Height))
                this.Height = formattedText.Height;
            Point startp = new Point(0, 0);
            if (this.HorizontalContentAlignment == HorizontalAlignment.Right) startp.X = this.Width - formattedText.Width;
            if (this.HorizontalContentAlignment == HorizontalAlignment.Center) startp.X = (this.Width - formattedText.Width) / 2;
            if (this.VerticalContentAlignment == VerticalAlignment.Bottom) startp.X = this.Height - formattedText.Height;
            if (this.VerticalContentAlignment == VerticalAlignment.Center) startp.X = (this.Height - formattedText.Height) / 2;
            var textgeometry = formattedText.BuildGeometry(startp);
            drawingContext.DrawGeometry(this.Foreground, new Pen(Stroke, StrokeThickness), textgeometry);
        }

    }
}
