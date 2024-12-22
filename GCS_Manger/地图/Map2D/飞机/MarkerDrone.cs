using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.WindowsForms;

namespace GCS_Manger
{
    internal class MarkerDrone : GMapMarker
    {

        private Image _picture = null;      // 飞机图标
        internal float _heading = 0;        // 飞机真航向

        public MarkerDrone(PointLatLng pos, float heading, Image icon): base(pos)
        {
            _heading = heading;
            _picture = icon;

            // 初始化位置
            float dpiFactorX = Graphics.FromHwnd(IntPtr.Zero).DpiX / 96.0f;
            float dpiFactorY = Graphics.FromHwnd(IntPtr.Zero).DpiY / 96.0f;
            this.Size = new Size((int)(this._picture.Width * dpiFactorX), (int)(this._picture.Height * dpiFactorY));
            this.Offset = new Point(-this.Size.Width / 2, -this.Size.Height / 2);
        }
        public override void OnRender(Graphics g)
        {
            Matrix temp = g.Transform;
            g.TranslateTransform(LocalPosition.X + this.Size.Width / 2, LocalPosition.Y + this.Size.Height / 2);

            g.RotateTransform(_heading);        // 按角旋转
            g.DrawImageUnscaled(_picture, (int)((double)_picture.Width / -2 * g.DpiX / 96), (int)((double)_picture.Height / -2 * g.DpiY / 96));// 显示图标
            g.Transform = temp;
        }
    }
}
