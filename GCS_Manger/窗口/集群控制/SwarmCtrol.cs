using GCS_Mavlink_Comm;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GCS_Manger
{
    public partial class SwarmCtrol : UIForm
    {
        private MavlinkComm _mavlinkComm;
        private MilliTimer _milliTimer = new MilliTimer();
        private byte _ID = 0;
        public SwarmCtrol(MavlinkComm mavlinkComm)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            _mavlinkComm = mavlinkComm;
        }

        private void SwarmCtrol_Load(object sender, EventArgs e)
        {
            float dpiScaleFactor;
            using (Graphics graphics = this.CreateGraphics()) dpiScaleFactor = graphics.DpiX / 96.0f;
            this.titleHeight = (int)(this.titleHeight * dpiScaleFactor);

            _milliTimer.OpenTimer(_milliTimer, 100, TimerTick);
        }

        private void bt_MissionStart_Click(object sender, EventArgs e)
        {
            byte[] ctrolpacket = SetCMD.OnboardCtrol((uint)MAVLink.UAV_COMMAND.UAV_CMD_FORM_START, _ID, 0);
            _mavlinkComm.Offboard.Send(ctrolpacket);
        }

        private void bt_MissionEnd_Click(object sender, EventArgs e)
        {
            byte[] ctrolpacket = SetCMD.OnboardCtrol((uint)MAVLink.UAV_COMMAND.UAV_CMD_FORM_STOP, _ID, 0);
            _mavlinkComm.Offboard.Send(ctrolpacket);
        }

        private void TimerTick(object sender, EventArgs e)                      // 时钟刷新
        {
            try
            {
                // 标志位自增
                _milliTimer._count++;

                if (_milliTimer._count % (500 / _milliTimer.Interval) == 0)
                {


                    this.Invoke(new Action(() =>
                    {
                        BackDisplay();
                    }));

                }
            }
            catch { }

        }

        private void BackDisplay()
        {

            object selectedItem = cb_OffboardID.SelectedItem;
            cb_OffboardID.Items.Clear();
            foreach (uint key in _mavlinkComm.PX4.DroneStates.Keys)
            {
                cb_OffboardID.Items.Add(key);
            }
            if (selectedItem != null && cb_OffboardID.Items.Contains(selectedItem))
            {
                cb_OffboardID.SelectedItem = selectedItem;
            }
            else
            {
                cb_OffboardID.SelectedIndex = 0;
            }

            _ID = Convert.ToByte(cb_OffboardID.SelectedItem.ToString());

            lb_AMCStage.Text = _mavlinkComm.Offboard.OffboardStates[_ID].UavStatus.stage.ToString();
            cb_MessageError.Text = Encoding.UTF8.GetString(_mavlinkComm.Offboard.OffboardStates[_ID].UavStatus.sta_msg);
        }
    }
}
