using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GCS_Mavlink_Comm;
using GCS_Mavlink;
using GMap.NET;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System.Collections.Concurrent;

namespace GCS_Manger
{
    public partial class FormMap : UserControl
    {
        private MavlinkComm _mavlinkComm;
        private UMap _map = null;

        public FormMap(MavlinkComm mavlinkComm)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            _mavlinkComm = mavlinkComm;
        }

        private void FormMap_Load(object sender, EventArgs e)
        {
            _map = new UMap(_mavlinkComm);   // 三维地图
            this.Controls.Add(_map);
            _map.Dock = DockStyle.Fill;
        }


    }  
}
