using GMap.NET;
using GMap.NET.WindowsForms;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Concurrent;
using GCS_Mavlink_Comm;

namespace GCS_Manger
{
    class LayerDrone
    {

        // 飞机变量定义
        private GMapOverlay _overlayDrone;
        internal ConcurrentDictionary<uint, MarkerDrone> _droneMarkers = new ConcurrentDictionary<uint, MarkerDrone>();      // 1. 飞机
        internal ConcurrentDictionary<string, GMapRoute> _dronePaths = new ConcurrentDictionary<string, GMapRoute>();            // 2. 轨迹
        private MarkerTooltipMode _showTooltip = MarkerTooltipMode.OnMouseOver;
        private object _lock = new object();


        // 飞机图标初始化
        internal void InitialDroneLayer(GMapControl map, string name)
        {       
            // 图层实例化，加入地图
            _overlayDrone = new GMapOverlay(name);
            map.Overlays.Add(_overlayDrone);
        }
        // 刷新显示所有飞机
        internal void UpdateDisplay(ConcurrentDictionary<uint, DroneState> dataDrone,
                                        Image droneIcon, Color droneColor, Brush droneBrush,
                                        Color pathColor)
        {

            //如果调用该方法的线程不是UI线程，则使用Invoke方法
            if (_overlayDrone.Control.InvokeRequired)
            {
                _overlayDrone.Control.Invoke((Action)(() => UpdateDisplay(dataDrone, droneIcon, droneColor, droneBrush, pathColor)));
                return;
            }

            //更新和添加新的飞机
            foreach (var kvp in dataDrone)
            {
                var droneData = kvp.Value;
                PointLatLng position = new PointLatLng(droneData.GlobalPositionInt.lat/1e7, droneData.GlobalPositionInt.lon / 1e7);

                if (_droneMarkers.ContainsKey(kvp.Key))
                {
                    // 1. 飞机
                    var marker = _droneMarkers[kvp.Key];
                    marker.Position = position;
                    marker._heading = (float)droneData.GlobalPositionInt.hdg / 100;
                    marker.ToolTipText = "ID:  " + kvp.Key;

                    // 2. 轨迹
                    var routeP = _dronePaths[kvp.Key + "P"];
                    routeP.Points.Add(new PointLatLng(droneData.GlobalPositionInt.lat / 1e7, droneData.GlobalPositionInt.lon / 1e7));

                }
                else
                {
                    // 1. 飞机
                    var newMarker = new MarkerDrone(position, (float)droneData.GlobalPositionInt.hdg / 100, droneIcon);
                    newMarker.ToolTipText = "ID:  " + kvp.Key;

                    newMarker.ToolTipMode = _showTooltip;
                    newMarker.ToolTip.Font = new Font("微软雅黑", 8.0F, FontStyle.Bold);
                    newMarker.ToolTip.Stroke = new Pen(droneColor, 1);
                    newMarker.ToolTip.Foreground = droneBrush;
                    newMarker.ToolTip.Fill = new SolidBrush(Color.FromArgb(160, Color.White));
                    _overlayDrone.Markers.Add(newMarker);
                    _droneMarkers.TryAdd(kvp.Key, newMarker);
                    // 2. 轨迹
                    var newRouteP = new GMapRoute(kvp.Key + "P");
                    newRouteP.Stroke = new Pen(pathColor, 2);
                    newRouteP.Stroke.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    newRouteP.Points.Add(new PointLatLng(droneData.GlobalPositionInt.lat / 1e7, droneData.GlobalPositionInt.lon / 1e7));
                    _overlayDrone.Routes.Add(newRouteP);
                    _dronePaths.TryAdd(kvp.Key + "P", newRouteP);
                }
            }
        }

    }
}
