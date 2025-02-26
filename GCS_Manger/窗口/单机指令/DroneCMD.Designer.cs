namespace GCS_Manger
{
    partial class DroneCMD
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
            this.CheckBox_XboxCtrol = new Sunny.UI.UICheckBox();
            this.bt_MissionFly = new Sunny.UI.UISymbolButton();
            this.bt_FlyModeSet = new Sunny.UI.UISymbolButton();
            this.cb_flyMode = new Sunny.UI.UIComboBox();
            this.bt_Disarm = new Sunny.UI.UISymbolButton();
            this.uiLabel19 = new Sunny.UI.UILabel();
            this.CheckBox_JapanHandle = new Sunny.UI.UICheckBox();
            this.CheckBox_USAHandle = new Sunny.UI.UICheckBox();
            this.bt_Land = new Sunny.UI.UISymbolButton();
            this.uiLabel18 = new Sunny.UI.UILabel();
            this.bt_Return = new Sunny.UI.UISymbolButton();
            this.uiLabel20 = new Sunny.UI.UILabel();
            this.bt_Takeoff = new Sunny.UI.UISymbolButton();
            this.bt_Arm = new Sunny.UI.UISymbolButton();
            this.bt_Deliver = new Sunny.UI.UISymbolButton();
            this.bt_BoxRelease = new Sunny.UI.UISymbolButton();
            this.bt_BoxLock = new Sunny.UI.UISymbolButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.bt_AutoManage = new Sunny.UI.UISymbolButton();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // CheckBox_XboxCtrol
            // 
            this.CheckBox_XboxCtrol.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CheckBox_XboxCtrol.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.CheckBox_XboxCtrol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.CheckBox_XboxCtrol.Location = new System.Drawing.Point(144, 122);
            this.CheckBox_XboxCtrol.MinimumSize = new System.Drawing.Size(1, 1);
            this.CheckBox_XboxCtrol.Name = "CheckBox_XboxCtrol";
            this.CheckBox_XboxCtrol.Size = new System.Drawing.Size(20, 29);
            this.CheckBox_XboxCtrol.TabIndex = 65;
            this.CheckBox_XboxCtrol.Click += new System.EventHandler(this.CheckBox_XboxCtrol_Click);
            // 
            // bt_MissionFly
            // 
            this.bt_MissionFly.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_MissionFly.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_MissionFly.FillColor2 = System.Drawing.Color.Black;
            this.bt_MissionFly.FillColorGradient = true;
            this.bt_MissionFly.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_MissionFly.Location = new System.Drawing.Point(250, 157);
            this.bt_MissionFly.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_MissionFly.Name = "bt_MissionFly";
            this.bt_MissionFly.Size = new System.Drawing.Size(107, 35);
            this.bt_MissionFly.Symbol = 361912;
            this.bt_MissionFly.SymbolOffset = new System.Drawing.Point(0, 1);
            this.bt_MissionFly.TabIndex = 69;
            this.bt_MissionFly.Text = "任务飞行";
            this.bt_MissionFly.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // bt_FlyModeSet
            // 
            this.bt_FlyModeSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_FlyModeSet.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_FlyModeSet.FillColor2 = System.Drawing.Color.Black;
            this.bt_FlyModeSet.FillColorGradient = true;
            this.bt_FlyModeSet.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_FlyModeSet.Location = new System.Drawing.Point(241, 51);
            this.bt_FlyModeSet.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_FlyModeSet.Name = "bt_FlyModeSet";
            this.bt_FlyModeSet.Size = new System.Drawing.Size(90, 35);
            this.bt_FlyModeSet.Symbol = 61459;
            this.bt_FlyModeSet.SymbolOffset = new System.Drawing.Point(0, 3);
            this.bt_FlyModeSet.SymbolSize = 20;
            this.bt_FlyModeSet.TabIndex = 62;
            this.bt_FlyModeSet.Text = "设置";
            this.bt_FlyModeSet.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_FlyModeSet.Click += new System.EventHandler(this.bt_FlyModeSet_Click);
            // 
            // cb_flyMode
            // 
            this.cb_flyMode.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cb_flyMode.DataSource = null;
            this.cb_flyMode.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cb_flyMode.FillColor = System.Drawing.Color.White;
            this.cb_flyMode.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cb_flyMode.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cb_flyMode.Items.AddRange(new object[] {
            "Manual",
            "Position",
            "Altitude",
            "Stabilized",
            "Acro",
            "Mission",
            "Offboard"});
            this.cb_flyMode.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cb_flyMode.Location = new System.Drawing.Point(112, 54);
            this.cb_flyMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cb_flyMode.MinimumSize = new System.Drawing.Size(63, 0);
            this.cb_flyMode.Name = "cb_flyMode";
            this.cb_flyMode.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cb_flyMode.RadiusSides = Sunny.UI.UICornerRadiusSides.None;
            this.cb_flyMode.Size = new System.Drawing.Size(113, 29);
            this.cb_flyMode.SymbolSize = 24;
            this.cb_flyMode.TabIndex = 60;
            this.cb_flyMode.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cb_flyMode.Watermark = "";
            // 
            // bt_Disarm
            // 
            this.bt_Disarm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Disarm.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_Disarm.FillColor2 = System.Drawing.Color.Black;
            this.bt_Disarm.FillColorGradient = true;
            this.bt_Disarm.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Disarm.Location = new System.Drawing.Point(143, 157);
            this.bt_Disarm.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_Disarm.Name = "bt_Disarm";
            this.bt_Disarm.Size = new System.Drawing.Size(90, 35);
            this.bt_Disarm.Symbol = 61475;
            this.bt_Disarm.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_Disarm.TabIndex = 64;
            this.bt_Disarm.Text = "上 锁";
            this.bt_Disarm.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Disarm.Click += new System.EventHandler(this.bt_Disarm_Click);
            // 
            // uiLabel19
            // 
            this.uiLabel19.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel19.Location = new System.Drawing.Point(28, 54);
            this.uiLabel19.Name = "uiLabel19";
            this.uiLabel19.Size = new System.Drawing.Size(100, 23);
            this.uiLabel19.TabIndex = 59;
            this.uiLabel19.Text = "飞行模式：";
            this.uiLabel19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CheckBox_JapanHandle
            // 
            this.CheckBox_JapanHandle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CheckBox_JapanHandle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.CheckBox_JapanHandle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.CheckBox_JapanHandle.Location = new System.Drawing.Point(219, 91);
            this.CheckBox_JapanHandle.MinimumSize = new System.Drawing.Size(1, 1);
            this.CheckBox_JapanHandle.Name = "CheckBox_JapanHandle";
            this.CheckBox_JapanHandle.Size = new System.Drawing.Size(109, 29);
            this.CheckBox_JapanHandle.TabIndex = 55;
            this.CheckBox_JapanHandle.Text = "日本手";
            this.CheckBox_JapanHandle.CheckedChanged += new System.EventHandler(this.CheckBox_JapanHandle_CheckedChanged);
            // 
            // CheckBox_USAHandle
            // 
            this.CheckBox_USAHandle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CheckBox_USAHandle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.CheckBox_USAHandle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.CheckBox_USAHandle.Location = new System.Drawing.Point(122, 91);
            this.CheckBox_USAHandle.MinimumSize = new System.Drawing.Size(1, 1);
            this.CheckBox_USAHandle.Name = "CheckBox_USAHandle";
            this.CheckBox_USAHandle.Size = new System.Drawing.Size(109, 29);
            this.CheckBox_USAHandle.TabIndex = 54;
            this.CheckBox_USAHandle.Text = "美国手";
            this.CheckBox_USAHandle.CheckedChanged += new System.EventHandler(this.CheckBox_USAHandle_CheckedChanged);
            // 
            // bt_Land
            // 
            this.bt_Land.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Land.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_Land.FillColor2 = System.Drawing.Color.Black;
            this.bt_Land.FillColorGradient = true;
            this.bt_Land.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Land.Location = new System.Drawing.Point(250, 198);
            this.bt_Land.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_Land.Name = "bt_Land";
            this.bt_Land.Size = new System.Drawing.Size(107, 35);
            this.bt_Land.Symbol = 559652;
            this.bt_Land.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_Land.TabIndex = 63;
            this.bt_Land.Text = "降 落";
            this.bt_Land.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Land.Click += new System.EventHandler(this.bt_Land_Click);
            // 
            // uiLabel18
            // 
            this.uiLabel18.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel18.Location = new System.Drawing.Point(28, 93);
            this.uiLabel18.Name = "uiLabel18";
            this.uiLabel18.Size = new System.Drawing.Size(100, 23);
            this.uiLabel18.TabIndex = 57;
            this.uiLabel18.Text = "操作模式：";
            this.uiLabel18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bt_Return
            // 
            this.bt_Return.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Return.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_Return.FillColor2 = System.Drawing.Color.Black;
            this.bt_Return.FillColorGradient = true;
            this.bt_Return.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Return.Location = new System.Drawing.Point(143, 198);
            this.bt_Return.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_Return.Name = "bt_Return";
            this.bt_Return.Size = new System.Drawing.Size(90, 35);
            this.bt_Return.Symbol = 362590;
            this.bt_Return.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_Return.TabIndex = 61;
            this.bt_Return.Text = "返 航";
            this.bt_Return.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Return.Click += new System.EventHandler(this.bt_Return_Click);
            // 
            // uiLabel20
            // 
            this.uiLabel20.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel20.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel20.Location = new System.Drawing.Point(29, 125);
            this.uiLabel20.Name = "uiLabel20";
            this.uiLabel20.Size = new System.Drawing.Size(121, 23);
            this.uiLabel20.TabIndex = 66;
            this.uiLabel20.Text = "XBOX控制：";
            this.uiLabel20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bt_Takeoff
            // 
            this.bt_Takeoff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Takeoff.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_Takeoff.FillColor2 = System.Drawing.Color.Black;
            this.bt_Takeoff.FillColorGradient = true;
            this.bt_Takeoff.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Takeoff.Location = new System.Drawing.Point(32, 198);
            this.bt_Takeoff.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_Takeoff.Name = "bt_Takeoff";
            this.bt_Takeoff.Size = new System.Drawing.Size(90, 35);
            this.bt_Takeoff.Symbol = 559653;
            this.bt_Takeoff.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_Takeoff.TabIndex = 58;
            this.bt_Takeoff.Text = "起 飞";
            this.bt_Takeoff.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Takeoff.Click += new System.EventHandler(this.bt_Takeoff_Click);
            // 
            // bt_Arm
            // 
            this.bt_Arm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Arm.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_Arm.FillColor2 = System.Drawing.Color.Black;
            this.bt_Arm.FillColorGradient = true;
            this.bt_Arm.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Arm.Location = new System.Drawing.Point(32, 157);
            this.bt_Arm.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_Arm.Name = "bt_Arm";
            this.bt_Arm.Size = new System.Drawing.Size(90, 35);
            this.bt_Arm.Symbol = 61758;
            this.bt_Arm.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_Arm.TabIndex = 56;
            this.bt_Arm.Text = "解 锁";
            this.bt_Arm.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Arm.Click += new System.EventHandler(this.bt_Arm_Click);
            // 
            // bt_Deliver
            // 
            this.bt_Deliver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Deliver.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_Deliver.FillColor2 = System.Drawing.Color.Black;
            this.bt_Deliver.FillColorGradient = true;
            this.bt_Deliver.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Deliver.Location = new System.Drawing.Point(61, 87);
            this.bt_Deliver.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_Deliver.Name = "bt_Deliver";
            this.bt_Deliver.Size = new System.Drawing.Size(206, 35);
            this.bt_Deliver.Symbol = 559653;
            this.bt_Deliver.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_Deliver.TabIndex = 74;
            this.bt_Deliver.Text = "起 飞";
            this.bt_Deliver.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Deliver.Click += new System.EventHandler(this.bt_DeliverTakeOff_Click);
            // 
            // bt_BoxRelease
            // 
            this.bt_BoxRelease.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_BoxRelease.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_BoxRelease.FillColor2 = System.Drawing.Color.Black;
            this.bt_BoxRelease.FillColorGradient = true;
            this.bt_BoxRelease.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_BoxRelease.Location = new System.Drawing.Point(61, 132);
            this.bt_BoxRelease.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_BoxRelease.Name = "bt_BoxRelease";
            this.bt_BoxRelease.Size = new System.Drawing.Size(99, 35);
            this.bt_BoxRelease.Symbol = 61758;
            this.bt_BoxRelease.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_BoxRelease.TabIndex = 75;
            this.bt_BoxRelease.Text = "餐盒释放";
            this.bt_BoxRelease.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_BoxRelease.Click += new System.EventHandler(this.bt_BoxRelease_Click);
            // 
            // bt_BoxLock
            // 
            this.bt_BoxLock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_BoxLock.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_BoxLock.FillColor2 = System.Drawing.Color.Black;
            this.bt_BoxLock.FillColorGradient = true;
            this.bt_BoxLock.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_BoxLock.Location = new System.Drawing.Point(168, 132);
            this.bt_BoxLock.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_BoxLock.Name = "bt_BoxLock";
            this.bt_BoxLock.Size = new System.Drawing.Size(99, 35);
            this.bt_BoxLock.Symbol = 61475;
            this.bt_BoxLock.SymbolOffset = new System.Drawing.Point(0, 2);
            this.bt_BoxLock.TabIndex = 76;
            this.bt_BoxLock.Text = "餐盒锁紧";
            this.bt_BoxLock.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_BoxLock.Click += new System.EventHandler(this.bt_BoxLock_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.bt_AutoManage);
            this.groupBox1.Controls.Add(this.bt_BoxLock);
            this.groupBox1.Controls.Add(this.bt_BoxRelease);
            this.groupBox1.Controls.Add(this.bt_Deliver);
            this.groupBox1.Location = new System.Drawing.Point(32, 242);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(325, 191);
            this.groupBox1.TabIndex = 77;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "送餐指令";
            // 
            // bt_AutoManage
            // 
            this.bt_AutoManage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_AutoManage.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_AutoManage.FillColor2 = System.Drawing.Color.Black;
            this.bt_AutoManage.FillColorGradient = true;
            this.bt_AutoManage.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_AutoManage.Location = new System.Drawing.Point(61, 42);
            this.bt_AutoManage.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_AutoManage.Name = "bt_AutoManage";
            this.bt_AutoManage.Size = new System.Drawing.Size(206, 35);
            this.bt_AutoManage.Symbol = 361912;
            this.bt_AutoManage.SymbolOffset = new System.Drawing.Point(0, 1);
            this.bt_AutoManage.TabIndex = 77;
            this.bt_AutoManage.Text = "自动接管";
            this.bt_AutoManage.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_AutoManage.Click += new System.EventHandler(this.bt_AutoManage_Click);
            // 
            // DroneCMD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(394, 469);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.CheckBox_XboxCtrol);
            this.Controls.Add(this.bt_MissionFly);
            this.Controls.Add(this.bt_FlyModeSet);
            this.Controls.Add(this.cb_flyMode);
            this.Controls.Add(this.bt_Disarm);
            this.Controls.Add(this.uiLabel19);
            this.Controls.Add(this.CheckBox_JapanHandle);
            this.Controls.Add(this.CheckBox_USAHandle);
            this.Controls.Add(this.bt_Land);
            this.Controls.Add(this.uiLabel18);
            this.Controls.Add(this.bt_Return);
            this.Controls.Add(this.uiLabel20);
            this.Controls.Add(this.bt_Takeoff);
            this.Controls.Add(this.bt_Arm);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(0, 0);
            this.MinimizeBox = false;
            this.Name = "DroneCMD";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "单机指令";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.TitleFont = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
            this.Load += new System.EventHandler(this.DroneCMD_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Sunny.UI.UICheckBox CheckBox_XboxCtrol;
        private Sunny.UI.UISymbolButton bt_MissionFly;
        private Sunny.UI.UISymbolButton bt_FlyModeSet;
        private Sunny.UI.UIComboBox cb_flyMode;
        private Sunny.UI.UISymbolButton bt_Disarm;
        private Sunny.UI.UILabel uiLabel19;
        private Sunny.UI.UICheckBox CheckBox_JapanHandle;
        private Sunny.UI.UICheckBox CheckBox_USAHandle;
        private Sunny.UI.UISymbolButton bt_Land;
        private Sunny.UI.UILabel uiLabel18;
        private Sunny.UI.UISymbolButton bt_Return;
        private Sunny.UI.UILabel uiLabel20;
        private Sunny.UI.UISymbolButton bt_Takeoff;
        private Sunny.UI.UISymbolButton bt_Arm;
        private Sunny.UI.UISymbolButton bt_Deliver;
        private Sunny.UI.UISymbolButton bt_BoxRelease;
        private Sunny.UI.UISymbolButton bt_BoxLock;
        private System.Windows.Forms.GroupBox groupBox1;
        private Sunny.UI.UISymbolButton bt_AutoManage;
    }
}