using LibVLCSharp.Shared;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GCS_Manger
{
    public partial class Video : UIForm
    {
        LibVLC _libVLC;
        MediaPlayer _mediaPlayer;
        private Config _config = new Config(Directory.GetCurrentDirectory() + "\\data\\Config\\", "Vedio.ini");
        public Video()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            Core.Initialize();
        }

        private void Video_Load(object sender, EventArgs e)
        {
            float dpiScaleFactor;
            using (Graphics graphics = this.CreateGraphics()) dpiScaleFactor = graphics.DpiX / 96.0f;
            this.titleHeight = (int)(this.titleHeight * dpiScaleFactor);
            tb_rtspurl.Text = _config.ConfigRd("Vediourl", "rtspurl");

            _libVLC = new LibVLC();
            _mediaPlayer = new MediaPlayer(_libVLC);
            videoView.MediaPlayer = _mediaPlayer;
            //_mediaPlayer.Play(new Media(_libVLC, "C:\\Users\\admin\\Desktop\\video\\video\\1.mp4", FromType.FromPath));
        }

        private void bt_start_Click(object sender, EventArgs e)
        {
            _config.ConfigWr("Vediourl", "rtspurl", tb_rtspurl.Text);

            string rtspUrl = tb_rtspurl.Text;
            if (!string.IsNullOrWhiteSpace(rtspUrl))
            {
                var media = new Media(_libVLC, rtspUrl, FromType.FromLocation);
                media.AddOption(":network-caching=300");
                _mediaPlayer.Play(media);
            }
            else
            {
                MessageBox.Show("请输入有效地址", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void bt_end_Click(object sender, EventArgs e)
        {
            _mediaPlayer.Stop();
        }
    }
}
