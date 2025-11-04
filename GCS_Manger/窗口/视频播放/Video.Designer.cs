namespace GCS_Manger
{
    partial class Video
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.videoView = new LibVLCSharp.WinForms.VideoView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tb_rtspurl = new Sunny.UI.UITextBox();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.bt_start = new Sunny.UI.UISymbolButton();
            this.bt_end = new Sunny.UI.UISymbolButton();
            ((System.ComponentModel.ISupportInitialize)(this.videoView)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // videoView
            // 
            this.videoView.BackColor = System.Drawing.Color.Black;
            this.videoView.Dock = System.Windows.Forms.DockStyle.Top;
            this.videoView.Location = new System.Drawing.Point(0, 35);
            this.videoView.MediaPlayer = null;
            this.videoView.Name = "videoView";
            this.videoView.Size = new System.Drawing.Size(1378, 738);
            this.videoView.TabIndex = 1;
            this.videoView.Text = "videoView1";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.panel1.Controls.Add(this.tb_rtspurl);
            this.panel1.Controls.Add(this.uiLabel6);
            this.panel1.Controls.Add(this.bt_start);
            this.panel1.Controls.Add(this.bt_end);
            this.panel1.Location = new System.Drawing.Point(3, 694);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(797, 41);
            this.panel1.TabIndex = 4;
            // 
            // tb_rtspurl
            // 
            this.tb_rtspurl.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_rtspurl.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tb_rtspurl.Location = new System.Drawing.Point(84, 7);
            this.tb_rtspurl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_rtspurl.MinimumSize = new System.Drawing.Size(1, 16);
            this.tb_rtspurl.Name = "tb_rtspurl";
            this.tb_rtspurl.Padding = new System.Windows.Forms.Padding(5);
            this.tb_rtspurl.ShowText = false;
            this.tb_rtspurl.Size = new System.Drawing.Size(370, 29);
            this.tb_rtspurl.TabIndex = 59;
            this.tb_rtspurl.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.tb_rtspurl.Watermark = "";
            // 
            // uiLabel6
            // 
            this.uiLabel6.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.White;
            this.uiLabel6.Location = new System.Drawing.Point(3, 9);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(100, 23);
            this.uiLabel6.TabIndex = 58;
            this.uiLabel6.Text = "播放地址：";
            this.uiLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bt_start
            // 
            this.bt_start.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_start.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_start.FillColor2 = System.Drawing.Color.Black;
            this.bt_start.FillColorGradient = true;
            this.bt_start.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_start.Location = new System.Drawing.Point(461, 4);
            this.bt_start.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_start.Name = "bt_start";
            this.bt_start.Size = new System.Drawing.Size(107, 35);
            this.bt_start.Symbol = 61515;
            this.bt_start.SymbolOffset = new System.Drawing.Point(1, 2);
            this.bt_start.TabIndex = 57;
            this.bt_start.Text = "播放";
            this.bt_start.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_start.Click += new System.EventHandler(this.bt_start_Click);
            // 
            // bt_end
            // 
            this.bt_end.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_end.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_end.FillColor2 = System.Drawing.Color.Black;
            this.bt_end.FillColorGradient = true;
            this.bt_end.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_end.Location = new System.Drawing.Point(574, 4);
            this.bt_end.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_end.Name = "bt_end";
            this.bt_end.Size = new System.Drawing.Size(107, 35);
            this.bt_end.Symbol = 61517;
            this.bt_end.SymbolOffset = new System.Drawing.Point(0, 3);
            this.bt_end.TabIndex = 54;
            this.bt_end.Text = "停止播放";
            this.bt_end.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_end.Click += new System.EventHandler(this.bt_end_Click);
            // 
            // Video
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.ClientSize = new System.Drawing.Size(1378, 738);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.videoView);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(0, 0);
            this.MinimizeBox = false;
            this.Name = "Video";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "视频播放";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.TitleFont = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
            this.Load += new System.EventHandler(this.Video_Load);
            ((System.ComponentModel.ISupportInitialize)(this.videoView)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private LibVLCSharp.WinForms.VideoView videoView;
        private System.Windows.Forms.Panel panel1;
        private Sunny.UI.UISymbolButton bt_start;
        private Sunny.UI.UISymbolButton bt_end;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UITextBox tb_rtspurl;
    }
}