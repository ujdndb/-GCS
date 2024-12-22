namespace GCS_Manger
{
    partial class Video
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.videoView = new LibVLCSharp.WinForms.VideoView();
            this.bt_OffboardConnect = new Sunny.UI.UISymbolButton();
            this.uiSymbolButton1 = new Sunny.UI.UISymbolButton();
            this.uiSymbolButton2 = new Sunny.UI.UISymbolButton();
            ((System.ComponentModel.ISupportInitialize)(this.videoView)).BeginInit();
            this.SuspendLayout();
            // 
            // videoView
            // 
            this.videoView.BackColor = System.Drawing.Color.Black;
            this.videoView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.videoView.Location = new System.Drawing.Point(0, 0);
            this.videoView.MediaPlayer = null;
            this.videoView.Name = "videoView";
            this.videoView.Size = new System.Drawing.Size(549, 415);
            this.videoView.TabIndex = 0;
            this.videoView.Text = "videoView1";
            // 
            // bt_OffboardConnect
            // 
            this.bt_OffboardConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_OffboardConnect.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_OffboardConnect.FillColor2 = System.Drawing.Color.Black;
            this.bt_OffboardConnect.FillColorGradient = true;
            this.bt_OffboardConnect.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_OffboardConnect.Location = new System.Drawing.Point(3, 377);
            this.bt_OffboardConnect.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_OffboardConnect.Name = "bt_OffboardConnect";
            this.bt_OffboardConnect.Size = new System.Drawing.Size(90, 35);
            this.bt_OffboardConnect.Symbol = 361633;
            this.bt_OffboardConnect.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_OffboardConnect.SymbolSize = 20;
            this.bt_OffboardConnect.TabIndex = 69;
            this.bt_OffboardConnect.Text = "连 接";
            this.bt_OffboardConnect.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // uiSymbolButton1
            // 
            this.uiSymbolButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiSymbolButton1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.uiSymbolButton1.FillColor2 = System.Drawing.Color.Black;
            this.uiSymbolButton1.FillColorGradient = true;
            this.uiSymbolButton1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiSymbolButton1.Location = new System.Drawing.Point(99, 377);
            this.uiSymbolButton1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiSymbolButton1.Name = "uiSymbolButton1";
            this.uiSymbolButton1.Size = new System.Drawing.Size(90, 35);
            this.uiSymbolButton1.Symbol = 361633;
            this.uiSymbolButton1.SymbolOffset = new System.Drawing.Point(0, 2);
            this.uiSymbolButton1.SymbolSize = 20;
            this.uiSymbolButton1.TabIndex = 70;
            this.uiSymbolButton1.Text = "连 接";
            this.uiSymbolButton1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // uiSymbolButton2
            // 
            this.uiSymbolButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiSymbolButton2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.uiSymbolButton2.FillColor2 = System.Drawing.Color.Black;
            this.uiSymbolButton2.FillColorGradient = true;
            this.uiSymbolButton2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiSymbolButton2.Location = new System.Drawing.Point(195, 377);
            this.uiSymbolButton2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiSymbolButton2.Name = "uiSymbolButton2";
            this.uiSymbolButton2.Size = new System.Drawing.Size(90, 35);
            this.uiSymbolButton2.Symbol = 361633;
            this.uiSymbolButton2.SymbolOffset = new System.Drawing.Point(0, 2);
            this.uiSymbolButton2.SymbolSize = 20;
            this.uiSymbolButton2.TabIndex = 71;
            this.uiSymbolButton2.Text = "连 接";
            this.uiSymbolButton2.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // Video
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.uiSymbolButton2);
            this.Controls.Add(this.uiSymbolButton1);
            this.Controls.Add(this.bt_OffboardConnect);
            this.Controls.Add(this.videoView);
            this.Name = "Video";
            this.Size = new System.Drawing.Size(549, 415);
            this.Load += new System.EventHandler(this.Video_Load);
            ((System.ComponentModel.ISupportInitialize)(this.videoView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private LibVLCSharp.WinForms.VideoView videoView;
        private Sunny.UI.UISymbolButton bt_OffboardConnect;
        private Sunny.UI.UISymbolButton uiSymbolButton1;
        private Sunny.UI.UISymbolButton uiSymbolButton2;
    }
}
