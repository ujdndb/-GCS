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
    public partial class RouteEdit : UIForm
    {
        private UMap _umap;
        public RouteEdit(UMap uGmap)
        {
            _umap = uGmap;
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void PointsList_Load(object sender, EventArgs e)
        {
            float dpiScaleFactor;
            using (Graphics graphics = this.CreateGraphics()) dpiScaleFactor = graphics.DpiX / 96.0f;
            this.titleHeight = (int)(this.titleHeight * dpiScaleFactor);

            timer1.Enabled = true;
        }

        private void dgv_waypoints_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            float currentDpi;
            using (Graphics graphics = this.CreateGraphics())
            {
                currentDpi = graphics.DpiX;
            }

            float dpiScaleFactor = currentDpi / 96.0f;

            dgv_waypoints.ColumnHeadersHeight = (int)(30 * dpiScaleFactor);

            foreach (DataGridViewRow row in dgv_waypoints.Rows)
            {
                row.Height = (int)(30 * dpiScaleFactor);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            for(int i = 0; i < _umap.PointList.Count; i++)
            {
                dgv_waypoints.Rows.Add(_umap.PointList[i].Index, _umap.PointList[i].Lon.ToString("F7"), _umap.PointList[i].Lat.ToString("F7"), _umap.PointList[i].Alt, _umap.PointList[i].Action);

            }
        }
    }
}
