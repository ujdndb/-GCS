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
    public partial class DroneList : UIForm
    {
        private MavlinkComm _mavlinkComm;
        public DroneList(MavlinkComm mavlinkComm)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            _mavlinkComm = mavlinkComm;
        }

        private void DroneList_Load(object sender, EventArgs e)
        {
            float dpiScaleFactor;
            using (Graphics graphics = this.CreateGraphics()) dpiScaleFactor = graphics.DpiX / 96.0f;
            this.titleHeight = (int)(this.titleHeight * dpiScaleFactor);

            dgv_droneData.ClearSelection();
            dgv_droneData.CurrentCell = null;


            Task.Run(async () =>
            {
                while (true)
                {
                    // 异步等待
                    await Task.Delay(500);

                    // 安全地更新 UI
                    this.Invoke(new Action(() =>
                    {
                        DataDroneList();
                    }));
                }
            });
        }

        private void DataDroneList()
        {

            int displayIndex = dgv_droneData.FirstDisplayedScrollingRowIndex;
            var selectedRows = dgv_droneData.SelectedRows.Cast<DataGridViewRow>().Select(r => r.Cells[0].Value.ToString()).ToList();

            int rowIndex = 0; // 用于跟踪 DataGridView 的行索引
            if (_mavlinkComm.PX4.DroneStates.Count > 0)
            {
                foreach (var drone in _mavlinkComm.PX4.DroneStates)
                {
                    if (rowIndex < dgv_droneData.Rows.Count)
                    {
                        var row = dgv_droneData.Rows[rowIndex];
                        row.Cells[0].Value = drone.Key;
                        row.Cells[1].Value = Flymode(drone.Value.Heartbeat.custom_mode);
                        //row.Cells[2].Value = drone.Value.GpsRawInt.alt.ToString("F2");
                        row.Cells[2].Value = drone.Value.Altitude.altitude_relative.ToString("F2");//修复高度显示
                        row.Cells[3].Value = Locationmode(drone.Value.GpsRawInt.fix_type);
                    }
                    else
                    {
                        dgv_droneData.Rows.Add(drone.Key, Flymode(drone.Value.Heartbeat.custom_mode), drone.Value.GpsRawInt.alt.ToString("F2"), Locationmode(drone.Value.GpsRawInt.fix_type));
                    }

                    rowIndex++; // 仅当添加或更新行时才增加索引
                }
            }

            // 移除多余的行
            while (dgv_droneData.Rows.Count > rowIndex)
            {
                dgv_droneData.Rows.RemoveAt(dgv_droneData.Rows.Count - 1);
            }

            

            if (displayIndex >= 0 && displayIndex < dgv_droneData.Rows.Count)
            {
                dgv_droneData.FirstDisplayedScrollingRowIndex = displayIndex;
            }

            foreach (DataGridViewRow row in dgv_droneData.Rows)
            {
                if (selectedRows.Contains(row.Cells[0].Value.ToString()))
                {
                    row.Selected = true;
                }
            }
        }

        private string Flymode(uint custom)
        {
            if (custom == 458752) return FlyMode.Stabilized.ToString();
            else if (custom == 196608) return FlyMode.Position.ToString();
            else if (custom == 65536) return FlyMode.Manual.ToString();
            else if (custom == 131072) return FlyMode.Altitude.ToString();
            else if (custom == 67371008) return FlyMode.Mission.ToString();
            else if (custom == 393216) return FlyMode.Offboard.ToString();
            else if (custom == 327680) return FlyMode.Acro.ToString();
            else if (custom == 33816576) return FlyMode.Takeoff.ToString();
            else if (custom == 50593792) return FlyMode.Hold.ToString();
            else if (custom == 84148224) return FlyMode.Return.ToString();
            else if (custom == 151257088) return FlyMode.Land.ToString();
            else if (custom == 134479872) return FlyMode.Follow.ToString();
            else
            {
                return "ModeError";
            }
        }

        private string Locationmode(byte type)
        {
            if (type == 0) return LocationMode.No_GPS.ToString();
            else if (type == 1) return LocationMode.No_Fix.ToString();
            else if (type == 2) return LocationMode.Fix_2D.ToString();
            else if (type == 3) return LocationMode.Fix_3D.ToString();
            else if (type == 4) return LocationMode.DGPS.ToString();
            else if (type == 5) return LocationMode.RTK_Float.ToString();
            else if (type == 6) return LocationMode.RTK_Fixed.ToString();
            else return "无效定位";
        }

        private void dgv_droneData_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            float currentDpi;
            using (Graphics graphics = this.CreateGraphics())
            {
                currentDpi = graphics.DpiX;
            }

            float dpiScaleFactor = currentDpi / 96.0f;

            dgv_droneData.ColumnHeadersHeight = (int)(40 * dpiScaleFactor);

            foreach (DataGridViewRow row in dgv_droneData.Rows)
            {
                row.Height = (int)(40 * dpiScaleFactor);
            }
        }

        private void dgv_droneData_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_droneData.SelectedRows.Count == 1)
            {
                object ID = dgv_droneData.SelectedRows[0].Cells[0].Value;
                byte.TryParse(ID.ToString(), out _droneID);
            }
        }

        private byte _droneID = 0;

        /// <summary>
        /// 指令发送ID
        /// </summary>
        public byte DroneID
        {
            get => _droneID;
        }

        private void DroneList_FormClosing(object sender, FormClosingEventArgs e)
        {
            //e.Cancel = true;
            //this.Hide();
        }
    }
}
