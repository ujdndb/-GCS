using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;

namespace GCS_Manger
{
    public partial class Video : UserControl
    {
        LibVLC _libVLC;
        MediaPlayer _mediaPlayer;
        public Video()
        {
            InitializeComponent();
            Core.Initialize();
        }

        private void Video_Load(object sender, EventArgs e)
        {
            _libVLC = new LibVLC();
            _mediaPlayer = new MediaPlayer(_libVLC);
            videoView.MediaPlayer = _mediaPlayer;
            _mediaPlayer.Play(new Media(_libVLC, "C:\\Users\\admin\\Desktop\\video\\video\\1.mp4", FromType.FromPath));
        }
    }
}
