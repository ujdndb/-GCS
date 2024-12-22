namespace GCS_Manger
{
    partial class SwarmCtrol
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
            this.lb_AMCStage = new Sunny.UI.UILabel();
            this.cb_MessageError = new Sunny.UI.UITextBox();
            this.uiLabel10 = new Sunny.UI.UILabel();
            this.bt_MissionEnd = new Sunny.UI.UISymbolButton();
            this.bt_MissionStart = new Sunny.UI.UISymbolButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lb_offboardID = new Sunny.UI.UILabel();
            this.cb_OffboardID = new Sunny.UI.UIComboBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_AMCStage
            // 
            this.lb_AMCStage.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_AMCStage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_AMCStage.Location = new System.Drawing.Point(110, 91);
            this.lb_AMCStage.Name = "lb_AMCStage";
            this.lb_AMCStage.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lb_AMCStage.Size = new System.Drawing.Size(123, 23);
            this.lb_AMCStage.TabIndex = 20;
            this.lb_AMCStage.Text = "-";
            this.lb_AMCStage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cb_MessageError
            // 
            this.cb_MessageError.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.cb_MessageError.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cb_MessageError.Location = new System.Drawing.Point(7, 25);
            this.cb_MessageError.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cb_MessageError.MinimumSize = new System.Drawing.Size(1, 16);
            this.cb_MessageError.Multiline = true;
            this.cb_MessageError.Name = "cb_MessageError";
            this.cb_MessageError.Padding = new System.Windows.Forms.Padding(5);
            this.cb_MessageError.ReadOnly = true;
            this.cb_MessageError.ShowText = false;
            this.cb_MessageError.Size = new System.Drawing.Size(476, 170);
            this.cb_MessageError.TabIndex = 19;
            this.cb_MessageError.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cb_MessageError.Watermark = "";
            // 
            // uiLabel10
            // 
            this.uiLabel10.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel10.Location = new System.Drawing.Point(10, 91);
            this.uiLabel10.Name = "uiLabel10";
            this.uiLabel10.Size = new System.Drawing.Size(94, 23);
            this.uiLabel10.TabIndex = 17;
            this.uiLabel10.Text = "任务状态：";
            this.uiLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bt_MissionEnd
            // 
            this.bt_MissionEnd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_MissionEnd.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_MissionEnd.FillColor2 = System.Drawing.Color.Black;
            this.bt_MissionEnd.FillColorGradient = true;
            this.bt_MissionEnd.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_MissionEnd.Location = new System.Drawing.Point(376, 41);
            this.bt_MissionEnd.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_MissionEnd.Name = "bt_MissionEnd";
            this.bt_MissionEnd.Size = new System.Drawing.Size(117, 35);
            this.bt_MissionEnd.Symbol = 61517;
            this.bt_MissionEnd.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_MissionEnd.TabIndex = 16;
            this.bt_MissionEnd.Text = "任务结束";
            this.bt_MissionEnd.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_MissionEnd.Click += new System.EventHandler(this.bt_MissionEnd_Click);
            // 
            // bt_MissionStart
            // 
            this.bt_MissionStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_MissionStart.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_MissionStart.FillColor2 = System.Drawing.Color.Black;
            this.bt_MissionStart.FillColorGradient = true;
            this.bt_MissionStart.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_MissionStart.Location = new System.Drawing.Point(234, 41);
            this.bt_MissionStart.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_MissionStart.Name = "bt_MissionStart";
            this.bt_MissionStart.Size = new System.Drawing.Size(117, 35);
            this.bt_MissionStart.Symbol = 61515;
            this.bt_MissionStart.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_MissionStart.TabIndex = 15;
            this.bt_MissionStart.Text = "任务开始";
            this.bt_MissionStart.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_MissionStart.Click += new System.EventHandler(this.bt_MissionStart_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.cb_MessageError);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(3, 131);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(490, 202);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "回报信息";
            // 
            // lb_offboardID
            // 
            this.lb_offboardID.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_offboardID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_offboardID.Location = new System.Drawing.Point(12, 49);
            this.lb_offboardID.Name = "lb_offboardID";
            this.lb_offboardID.Size = new System.Drawing.Size(100, 23);
            this.lb_offboardID.TabIndex = 22;
            this.lb_offboardID.Text = "机载编号：";
            this.lb_offboardID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cb_OffboardID
            // 
            this.cb_OffboardID.DataSource = null;
            this.cb_OffboardID.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cb_OffboardID.FillColor = System.Drawing.Color.White;
            this.cb_OffboardID.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cb_OffboardID.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cb_OffboardID.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cb_OffboardID.Location = new System.Drawing.Point(114, 46);
            this.cb_OffboardID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cb_OffboardID.MinimumSize = new System.Drawing.Size(63, 0);
            this.cb_OffboardID.Name = "cb_OffboardID";
            this.cb_OffboardID.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cb_OffboardID.Size = new System.Drawing.Size(79, 29);
            this.cb_OffboardID.SymbolSize = 24;
            this.cb_OffboardID.TabIndex = 23;
            this.cb_OffboardID.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cb_OffboardID.Watermark = "";
            // 
            // SwarmCtrol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(500, 337);
            this.Controls.Add(this.cb_OffboardID);
            this.Controls.Add(this.lb_offboardID);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lb_AMCStage);
            this.Controls.Add(this.uiLabel10);
            this.Controls.Add(this.bt_MissionEnd);
            this.Controls.Add(this.bt_MissionStart);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SwarmCtrol";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "集群控制指令";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.TitleFont = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
            this.Load += new System.EventHandler(this.SwarmCtrol_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UILabel lb_AMCStage;
        private Sunny.UI.UITextBox cb_MessageError;
        private Sunny.UI.UILabel uiLabel10;
        private Sunny.UI.UISymbolButton bt_MissionEnd;
        private Sunny.UI.UISymbolButton bt_MissionStart;
        private System.Windows.Forms.GroupBox groupBox1;
        private Sunny.UI.UILabel lb_offboardID;
        private Sunny.UI.UIComboBox cb_OffboardID;
    }
}