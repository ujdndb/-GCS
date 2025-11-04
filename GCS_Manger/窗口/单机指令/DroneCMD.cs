using GCS_Mavlink_Comm;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GCS_Mavlink_Comm.CabinetComm;

namespace GCS_Manger
{
    public partial class DroneCMD : UIForm
    {
        private Form1 _mainForm;
        private MavlinkComm _mavlinkComm;
        private AutoManage _autoManage;
        private MilliTimer _milliTimer = new MilliTimer();
        private XboxController _xboxController;
        private bool _xboxCtrol = false;
        private byte[] RCPacket;
        public DroneCMD(Form1 mainForm, MavlinkComm mavlinkComm)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            _mavlinkComm = mavlinkComm;
            _mainForm = mainForm;
            _autoManage = new AutoManage(_mavlinkComm);
        }

        private void DroneCMD_Load(object sender, EventArgs e)
        {
            float dpiScaleFactor;
            using (Graphics graphics = this.CreateGraphics()) dpiScaleFactor = graphics.DpiX / 96.0f;
            this.titleHeight = (int)(this.titleHeight * dpiScaleFactor);

            _milliTimer.OpenTimer(_milliTimer, 100, TimerTick);
            _xboxController = new XboxController(_mavlinkComm);
            cb_flyMode.SelectedIndex = 0;
            //
            //
            if (_autoManage.Active)
            {
                bt_AutoManage.Text = "正在接管";
                bt_AutoManage.FillColor = Color.FromArgb(80, 160, 255);
                bt_AutoManage.FillColor2 = Color.FromArgb(80, 160, 255);

            }

        }

        private void bt_Arm_Click(object sender, EventArgs e)
        {
            Form1.IsTips = true;
            byte[] packet = SetCMD.Arm(CMD_ID, 0);
            _mavlinkComm.PX4.Send(packet);
        }

        private void bt_Disarm_Click(object sender, EventArgs e)
        {
            Form1.IsTips = true;
            byte[] packet = SetCMD.Disarm(CMD_ID, 0);
            _mavlinkComm.PX4.Send(packet);
        }

        private void bt_Takeoff_Click(object sender, EventArgs e)
        {
            Form1.IsTips = true;
            byte[] packet = SetCMD.Takeoff(CMD_ID, 0);
            _mavlinkComm.PX4.Send(packet);
        }

        private void bt_Return_Click(object sender, EventArgs e)
        {
            Form1.IsTips = true;
            byte[] packet = SetCMD.Return(CMD_ID, 0);
            _mavlinkComm.PX4.Send(packet);
        }

        private void bt_Land_Click(object sender, EventArgs e)
        {
            Form1.IsTips = true;
            byte[] packet = SetCMD.Land(CMD_ID, 0);
            _mavlinkComm.PX4.Send(packet);
        }
        private void bt_FlyModeSet_Click(object sender, EventArgs e)
        {
            Form1.IsTips = true;
            byte[] packet = SetCMD.FlyMode(CMD_ID, 0, cb_flyMode.Text);
            _mavlinkComm.PX4.Send(packet);
        }

        private byte _CmdID = 1;

        /// <summary>
        /// 指令发送ID
        /// </summary>
        public byte CMD_ID 
        { 
            get => _CmdID;
            set
            {
                _CmdID = value;
            }
        }

        //获取XBOX的mavlink包
        private void ControlType()
        {
            if (CheckBox_USAHandle.Checked == true && CheckBox_JapanHandle.Checked == false)
            {
                _xboxController.ControlType = 0;
            }
            else if (CheckBox_USAHandle.Checked == false && CheckBox_JapanHandle.Checked == true)
            {
                _xboxController.ControlType = 1;
            }
        }
        private void CheckBox_XboxCtrol_Click(object sender, EventArgs e)
        {
            if (CheckBox_USAHandle.Checked == false && CheckBox_JapanHandle.Checked == false)
            {
                CheckBox_XboxCtrol.Checked = false;
                MessageBox.Show("请选择操作模式");
            }
            else
            {
                if (CheckBox_XboxCtrol.Checked == true)
                {
                    string mode;
                    if (CheckBox_USAHandle.Checked == true)
                    {
                        mode = CheckBox_USAHandle.Text;
                    }
                    else
                    {
                        mode = CheckBox_JapanHandle.Text;
                    }

                    DialogResult result = MessageBox.Show($"确定启用xbox控制({mode})", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        ControlType();
                        CheckBox_XboxCtrol.Checked = true;
                        CheckBox_JapanHandle.Enabled = false;
                        CheckBox_USAHandle.Enabled = false;
                        _xboxController.StartController();
                        //_xboxCtrol = true;
                    }
                    else
                    {
                        CheckBox_XboxCtrol.Checked = false;
                    }
                }
                else
                {
                    DialogResult result = MessageBox.Show($"确定取消xbox控制", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        CheckBox_XboxCtrol.Checked = false;
                        CheckBox_JapanHandle.Enabled = true;
                        CheckBox_USAHandle.Enabled = true;
                        _xboxController.StopController();
                        //_xboxCtrol = false;
                    }
                    else
                    {
                        CheckBox_XboxCtrol.Checked = true;
                    }
                }

            }
        }

        private void CheckBox_USAHandle_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox_JapanHandle.Checked = !CheckBox_USAHandle.Checked;
        }

        private void CheckBox_JapanHandle_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox_USAHandle.Checked = !CheckBox_JapanHandle.Checked;
        }

        private void TimerTick(object sender, EventArgs e)                      // 时钟刷新
        {
            // 标志位自增
            //_milliTimer._count++;

            //// xbox控制发送
            //if (_milliTimer._count % (500 / _milliTimer.Interval) == 0)
            //{
            //    if (_mavlinkComm.PX4.ConnStatus)
            //    {
            //        if (_xboxCtrol)
            //        {
            //            _xboxController.SysID = CMD_ID;
            //            _mavlinkComm.PX4.Send(RCPacket);
            //        }
            //    }

            //}

        }

  

 
        //餐盒释放
        private void bt_BoxRelease_Click(object sender, EventArgs e)
        {
            Form1.IsTips = true;
            byte[] packet = SetCMD.SetActuator(CMD_ID, 0, 1f);
            _mavlinkComm.PX4.Send(packet);

        }
        //餐盒夹取
        private void bt_BoxLock_Click(object sender, EventArgs e)
        {
            Form1.IsTips = true;
            byte[] packet = SetCMD.SetActuator(CMD_ID, 0, -1f);
            _mavlinkComm.PX4.Send(packet);
        }
   
        

        private void bt_AutoManage_Click(object sender, EventArgs e)
        {
            try
            {

                if (_autoManage.Active)
                {
                    //bt_AutoManage.Enabled = true;
                    _autoManage.ShutOff();
                    bt_AutoManage.FillColor = Color.FromArgb(0, 84, 140);
                    bt_AutoManage.FillColor2 = Color.Black;
                    bt_AutoManage.Text = "自动接管";
                    return;
                }
                else
                {
                    //自动接管点击起飞
                    //Form1.IsTips = true;
                    //byte[] packet;
                    //夹取餐盒
                    //packet = SetCMD.SetActuator(CMD_ID, 0, 1f);
                    //_mavlinkComm.PX4.Send(packet);
                    //切换任务模式
                    //packet = SetCMD.FlyMode(CMD_ID, 0, "Mission");
                    //_mavlinkComm.PX4.Send(packet);
                    //解锁
                    //packet = SetCMD.Arm(CMD_ID, 0);
                    //_mavlinkComm.PX4.Send(packet);
                    
                    _autoManage.Start();
                    if (_autoManage.Active)
                    {
                        //bt_AutoManage.Enabled = false;
                        bt_AutoManage.Text = "正在接管";
                        bt_AutoManage.FillColor = Color.FromArgb(80, 160, 255);
                        bt_AutoManage.FillColor2 = Color.FromArgb(80, 160, 255);
                        //_mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "003";
                        //_mavlinkComm.CabinetComm._msgSendToCabinet.Order_Number = "00001";
                        //_mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
                        //_mavlinkComm.CabinetComm._msgSendToCabinet.Box_Num = "00001";

                        //_mavlinkComm.CabinetComm._msgSendToCabinet.From_Name = "张三";
                        //_mavlinkComm.CabinetComm._msgSendToCabinet.From_Tel_Number = "1111111111";

                        //_mavlinkComm.CabinetComm._msgSendToCabinet.To_Name = "李四";
                        //_mavlinkComm.CabinetComm._msgSendToCabinet.To_Tel_Number = "12345678912";
                        //_mavlinkComm.CabinetComm._msgSendToCabinet.To_Location = " xx号xx层";

                        //_mavlinkComm.CabinetComm.Send();

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            this.Invoke(new Action(() =>
            {
                Task.Run(async () =>
                {
                    while (false)
                    {
                        await _mavlinkComm.AppServerComm.Receive();
                        Console.WriteLine($"从APP服务器收到: {_mavlinkComm.AppServerComm._msgReceiveFromApp.TakeOff.ToString()}");
                    }
                });

            })); //机柜解码
        }

        //降落柜打开
        private void btn_CabinetOpen_Click(object sender, EventArgs e)
        {

            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Land";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "00c";
            _mavlinkComm.CabinetComm.Send();
        }
        //降落柜关闭（矫正）
        private void btn_CabinetClose_Click(object sender, EventArgs e)
        {
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Land";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "00d";
            _mavlinkComm.CabinetComm.Send();
        }
        //起飞柜打开
        private void btn_TakeoffCabinetOpen_Click(object sender, EventArgs e)
        {
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "00a";
            _mavlinkComm.CabinetComm.Send();
         
        }
        //起飞柜关闭
        private void btn_TakeoffCabinetClose_Click(object sender, EventArgs e)
        {
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "00b";
            _mavlinkComm.CabinetComm.Send();
        }
        //餐盒出仓
        private void bt_ExWarehouse_Click(object sender, EventArgs e)
        {
            switch (cb_outways.SelectedIndex)
            {
                case 0:
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
            _mavlinkComm.CabinetComm._msgSendToCabinet.To_Tel_Number = To_Tel_Number.Text;
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "006";
            _mavlinkComm.CabinetComm.Send();
                break;

                case 1:
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.To_Tel_Number = To_Tel_Number.Text;
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "004";
                    _mavlinkComm.CabinetComm.Send();
                    break;

                case 2:

            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
            _mavlinkComm.CabinetComm._msgSendToCabinet.To_Tel_Number = To_Tel_Number.Text;
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "005";
            _mavlinkComm.CabinetComm.Send();
                break;

                case 3:
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
                    _mavlinkComm.CabinetComm._msgSendToCabinet.To_Tel_Number = To_Tel_Number.Text;
                    _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "005+";
                    _mavlinkComm.CabinetComm.Send();
                    break;

            }

        }
        private void bt_ExTakeoffWarehouse_Click(object sender, EventArgs e)
        {
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "001";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
            _mavlinkComm.CabinetComm.Send();
        }


       

        private void cb_WarehouseNum_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void To_Tel_Number_TextChanged(object sender, EventArgs e)
        {

        }

        private void bt_InWarehouse_Click(object sender, EventArgs e)
        {
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "003";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Order_Number = "00001";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Box_Num = "00001";

            _mavlinkComm.CabinetComm._msgSendToCabinet.From_Name = "张三";
            _mavlinkComm.CabinetComm._msgSendToCabinet.From_Tel_Number = "1111111111";

            _mavlinkComm.CabinetComm._msgSendToCabinet.To_Name = "李四";
            _mavlinkComm.CabinetComm._msgSendToCabinet.To_Tel_Number = To_Tel_Number.Text;
            _mavlinkComm.CabinetComm._msgSendToCabinet.To_Location = " xx号xx层";

            _mavlinkComm.CabinetComm.Send();
        }

        private void uiSymbolButton1_Click(object sender, EventArgs e)
        {
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_dir = "GCS_to_Takeoff";
            _mavlinkComm.CabinetComm._msgSendToCabinet.Message_ID = "00e";
            _mavlinkComm.CabinetComm.Send();
        }
    }
    
}
