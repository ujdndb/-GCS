using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using GMap.NET;
using GMap.NET.MapProviders;
using GCS_Mavlink_Comm;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System.Collections.Concurrent;
using System.Threading;
using Sunny.UI;

namespace GCS_Manger
{
    public partial class UMap : UserControl
    {
        private MilliTimer _milliTimer = new MilliTimer();
        private MavlinkComm _mavlinkComm = null;
        private LayerDrone _layerDrone = new LayerDrone();
        private GMapRoute flightRoute;
        private GMapOverlay routeOverlay;
        private bool _lock = false;
        private bool _readRoute = false;

        public List<PointLatLng> waypoints = new List<PointLatLng>();
        public ConcurrentDictionary<int, WayPoints> PointList = new ConcurrentDictionary<int, WayPoints>();
        private ConcurrentDictionary<int, WayPoints> ReadPointList = new ConcurrentDictionary<int, WayPoints>();
        private bool isDisplayRoute = false;

        public bool IsDisplayRoute { get => isDisplayRoute; set => isDisplayRoute = value; }

        public UMap(MavlinkComm mavlinkcom)
        {
            InitializeComponent();
            _mavlinkComm = mavlinkcom;
        }

        private void UMap_Load(object sender, EventArgs e)
        {
            MainMap.Zoom = 1;
            MainMap.MaxZoom = 20;
            MainMap.Zoom = 15;
            MainMap.FillEmptyTiles = false;
            MainMap.DragButton = MouseButtons.Left;
            MainMap.ShowCenter = true;
            MainMap.MapScaleInfoEnabled = false;
            MainMap.ForceDoubleBuffer = false;
            MainMap.InvertedMouseWheelZooming = false;
            MainMap.DisableFocusOnMouseEnter = true;
            MainMap.IgnoreMarkerOnMouseWheel = true;
            MainMap.ShowTileGridLines = false;
            MainMap.CacheLocation = Path.GetDirectoryName(Application.ExecutablePath) + "/MapCache/";
            MainMap.Manager.Mode = AccessMode.ServerAndCache;
            MainMap.Position = new PointLatLng(24.5464573, 118.1375924);
            MainMap.MapProvider = GMapProviders.GoogleSatelliteMap;


            _milliTimer.OpenTimer(_milliTimer, 100, UGmapTick);

            // 地图图层
            _layerDrone.InitialDroneLayer(MainMap, "DroneLayer");

            MainMap.Overlays.Add(new GMapOverlay("markers"));
            routeOverlay = new GMapOverlay("routes");
            MainMap.Overlays.Add(routeOverlay);
        }

        public void UGmapTick(object sender, EventArgs e)
        {
            _milliTimer._count++;

            if (_milliTimer._count % (1000.0 / _milliTimer.Interval) == 0)
            {
                if (_mavlinkComm.PX4.DroneStates.Count > 0)
                {
                    _layerDrone.UpdateDisplay(_mavlinkComm.PX4.DroneStates, Properties.Resources.uav, Color.Blue, Brushes.Blue, Color.Yellow);   // 航迹颜色、航迹留存总点数
                }
            }

            //Display();

            if (_lock)
            {
                this.Invoke(new Action(() => { MainMap.Position = new PointLatLng(_mavlinkComm.PX4.DroneStates[DroneID].GpsRawInt.lat, _mavlinkComm.PX4.DroneStates[DroneID].GpsRawInt.lon); }));
            }

            if (_readRoute)
            {
                RefreshMap();
            }

        }

        //鼠标右键点击，获取航点
        private void MainMap_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Right)
            {
                PointLatLng point = MainMap.FromLocalToLatLng(e.X, e.Y);

                WayPoints waypoint = new WayPoints
                {
                    Index = dgv_waypoints.Rows.Count,
                    Lon = point.Lng,
                    Lat = point.Lat,
                    Alt = 10,
                    Action = "起飞点"
                };
                waypoints.Add(point);

                GMapMarker marker = new GMarkerGoogle(point, GMarkerGoogleType.red_dot);
                marker.ToolTipText = $"{waypoint.Index}";
                marker.ToolTipMode = MarkerTooltipMode.Always;
                MainMap.Overlays[0].Markers.Add(marker);

                dgv_waypoints.Rows.Add(waypoint.Index, waypoint.Lon.ToString("F7"), waypoint.Lat.ToString("F7"), waypoint.Alt, waypoint.Action);

                routeOverlay.Routes.Clear();
                flightRoute = new GMapRoute(waypoints, "Flight Path");
                flightRoute.Stroke = new Pen(Color.Blue, 2);
                routeOverlay.Routes.Add(flightRoute);
                MainMap.Refresh();

            }
            else if (e.Button == MouseButtons.Middle)
            {
                MainMap.MouseClick -= new MouseEventHandler(MainMap_MouseClick);
            }
        }

        private WayPoints GetWayPoints(int rowIndex)
        {
            if (rowIndex >= 0 && rowIndex < dgv_waypoints.Rows.Count)
            {
                var row = dgv_waypoints.Rows[rowIndex];
                return new WayPoints
                {
                    Index = int.Parse(row.Cells["Index"].Value.ToString()),
                    Lon = double.Parse(row.Cells["Lon"].Value.ToString()),
                    Lat = double.Parse(row.Cells["Lat"].Value.ToString()),
                    Alt = double.Parse(row.Cells["Alt"].Value?.ToString() ?? "10"),
                    Action = row.Cells["Action"].Value?.ToString() ?? "飞行点"

                };
            }
            return null;
        }

        private void dgv_waypoints_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var waypoint = GetWayPoints(e.RowIndex);
                if (waypoint != null)
                {
                    MainMap.Position = new PointLatLng(waypoint.Lat, waypoint.Lon);
                }
            }
        }

        private void dgv_waypoints_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var waypoint = GetWayPoints(e.RowIndex);
            }
        }


        private void bt_PointStart_Click(object sender, EventArgs e)
        {
            MainMap.MouseClick += new MouseEventHandler(MainMap_MouseClick);
            _readRoute = false;
        }

        private void bt_PointDelete_Click(object sender, EventArgs e)
        {
            if (dgv_waypoints.SelectedRows.Count > 0)
            {
                int selectRowIndex = dgv_waypoints.SelectedRows[0].Index;
                if (selectRowIndex >= 0 && selectRowIndex < waypoints.Count)
                {
                    waypoints.RemoveAt(selectRowIndex);
                    MainMap.Overlays[0].Markers.RemoveAt(selectRowIndex);

                    dgv_waypoints.Rows.RemoveAt(selectRowIndex);

                    UpdateWaypoints();

                    routeOverlay.Routes.Clear();

                    if (waypoints.Count > 1)
                    {
                        flightRoute = new GMapRoute(waypoints, "Flight Path");
                        flightRoute.Stroke = new Pen(Color.Blue, 2);
                        routeOverlay.Routes.Add(flightRoute);
                    }

                    MainMap.Refresh();
                }
            }
        }

        private void UpdateWaypoints()
        {
            for (int i = 0; i < dgv_waypoints.Rows.Count; i++)
            {
                dgv_waypoints.Rows[i].Cells["Index"].Value = i;

                MainMap.Overlays[0].Markers[i].ToolTipText = $"{i}";
            }
        }

        private void SaveRoute()
        {
            PointList.Clear();

            foreach (DataGridViewRow row in dgv_waypoints.Rows)
            {
                if (row.IsNewRow) continue;

                WayPoints wayPoints = new WayPoints
                {
                    Index = int.Parse(row.Cells["Index"].Value.ToString()),
                    Lon = double.Parse(row.Cells["Lon"].Value.ToString()),
                    Lat = double.Parse(row.Cells["Lat"].Value.ToString()),
                    Alt = double.Parse(row.Cells["Alt"].Value?.ToString() ?? "10"),
                    Action = row.Cells["Action"].Value?.ToString() ?? "飞行点"
                };

                PointList[wayPoints.Index] = wayPoints;
            }

            MessageBox.Show("保存成功");

        }

        private void bt_RedrawRoute_Click(object sender, EventArgs e)
        {
            MainMap.Overlays[0].Markers.Clear();
            routeOverlay.Routes.Clear();
            PointList.Clear();
            dgv_waypoints.Rows.Clear();
            MainMap.Refresh();
            waypoints.Clear();
        }
        public void RefreshRoute(ConcurrentDictionary<int, WayPoints> readPointList, bool readRoute)
        {
            MainMap.Overlays[0].Markers.Clear();
            routeOverlay.Routes.Clear();
            PointList.Clear();
            dgv_waypoints.Rows.Clear();
            MainMap.Refresh();
            waypoints.Clear();
            _readRoute = readRoute;
            ReadPointList = readPointList;

        }
        private void ReadRoute()
        {
            for (int i = 0; i < _mavlinkComm.PX4.DroneStates[DroneID].MissionCount.count; i++)
            {
                byte[] packet = SetCMD.MissionRequest(DroneID, 0, (ushort)i, (byte)MAVLink.MAV_MISSION_TYPE.MISSION);
                _mavlinkComm.PX4.Send(packet);
                Thread.Sleep(100);

                string action;
                if (_mavlinkComm.PX4.DroneStates[DroneID].MissionItem.command == (ushort)MAVLink.MAV_CMD.WAYPOINT)
                {
                    action = "飞行点";
                }
                else if (_mavlinkComm.PX4.DroneStates[DroneID].MissionItem.command == (ushort)MAVLink.MAV_CMD.TAKEOFF)
                {
                    action = "起飞点";
                }
                else if (_mavlinkComm.PX4.DroneStates[DroneID].MissionItem.command == (ushort)MAVLink.MAV_CMD.RETURN_TO_LAUNCH)
                {
                    action = "返航点";
                }
                else
                {
                    action = "降落点";
                }

                WayPoints wayPoints = new WayPoints
                {
                    Index = _mavlinkComm.PX4.DroneStates[DroneID].MissionItem.seq,
                    Lon = _mavlinkComm.PX4.DroneStates[DroneID].MissionItem.y,
                    Lat = _mavlinkComm.PX4.DroneStates[DroneID].MissionItem.x,
                    Alt = _mavlinkComm.PX4.DroneStates[DroneID].MissionItem.z,
                    Action = action
                };

                PointList[_mavlinkComm.PX4.DroneStates[DroneID].MissionItem.seq] = wayPoints;
            }


        }
        private void RefreshMap()
        {
            foreach (var point in ReadPointList)
            {
                PointLatLng Readpoint = new PointLatLng(point.Value.Lat, point.Value.Lon);
                waypoints.Add(Readpoint);

                GMapMarker marker = new GMarkerGoogle(Readpoint, GMarkerGoogleType.red_dot);
                marker.ToolTipText = $"{point.Key}";
                marker.ToolTipMode = MarkerTooltipMode.Always;
                MainMap.Overlays[0].Markers.Add(marker);

                this.Invoke(new Action(() => {
                    dgv_waypoints.Rows.Add(point.Key, point.Value.Lon.ToString("F7"), point.Value.Lat.ToString("F7"), point.Value.Alt, point.Value.Action);
                    routeOverlay.Routes.Clear();
                    flightRoute = new GMapRoute(waypoints, "Flight Path");
                    flightRoute.Stroke = new Pen(Color.Blue, 2);
                    routeOverlay.Routes.Add(flightRoute);
                    MainMap.Refresh();
                }));
            }

            _readRoute = false;
        }

        private void bt_RouteSave_Click(object sender, EventArgs e)
        {
            SaveRoute(); 
        }

        private byte _droneID = 0;

        /// <summary>
        /// 指令发送ID
        /// </summary>
        public byte DroneID
        {
            get => _droneID;
            set
            {
                _droneID = value;
            }
        }

        private void bt_RouteUpload_Click(object sender, EventArgs e)
        {
            byte[] pointNum = SetCMD.WayPointNum(DroneID, 1, PointList.Count);
            _mavlinkComm.PX4.Send(pointNum);

            int a;
            do
            {
                int _index = _mavlinkComm.PX4.DroneStates[DroneID].MissionRequest.seq;
                a = _index;
                if (PointList.ContainsKey(_index))
                {
                    sendWaypoint(PointList[_index], _index);
                    Thread.Sleep(100);
                }
            }
            while (a != PointList.Count - 1);

            
            MessageBox.Show("航线上传完成");
        }
        private void bt_MissionClear_Click(object sender, EventArgs e)
        {
            _mavlinkComm.PX4.Send(SetCMD.MissionClear(DroneID, 0));
        }

        //发送航点
        private void sendWaypoint(WayPoints wayPoints, int index)
        {
            MAVLink.MAV_CMD action = new MAVLink.MAV_CMD();

            if (wayPoints.Action == "飞行点")
            {
                action = MAVLink.MAV_CMD.WAYPOINT;
            }
            else if (wayPoints.Action == "起飞点")
            {
                action = MAVLink.MAV_CMD.TAKEOFF;
            }
            else if (wayPoints.Action == "返航点")
            {
                action = MAVLink.MAV_CMD.RETURN_TO_LAUNCH;
            }
            else if (wayPoints.Action == "降落点")
            {
                action = MAVLink.MAV_CMD.LAND;
            }


            byte[] pointPacket = SetCMD.WayPoint(DroneID, 1, index, (float)wayPoints.Lat, (float)wayPoints.Lon, (float)wayPoints.Alt, action);

            _mavlinkComm.PX4.Send(pointPacket);
        }

        private void bt_route_Click(object sender, EventArgs e)
        {
            gb_routeEdit.Visible = true;
        }

        private void bt_OutEdit_Click(object sender, EventArgs e)
        {
            gb_routeEdit.Visible = false;
        }

        private void bt_RouteRead_Click(object sender, EventArgs e)
        {
            UIMessageBox.Show(
                "暂未开放该功能，敬请期待！",
                UILocalize.InfoTitle,
                UIStyle.Blue
                );

            //byte[] missionList = SetCMD.MissionListRequest(_droneID, 1);
            //_mavlinkComm.PX4.Send(missionList);

            //ReadRoute();
            //RefreshRoute(PointList, true);
        }

        private void bt_DroneLock_Click(object sender, EventArgs e)
        {
            _lock = !_lock;
        }
    }
}
