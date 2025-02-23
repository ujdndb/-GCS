namespace GCS_Manger
{
    partial class Form1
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.bt_Video = new Sunny.UI.UISymbolButton();
            this.uiLine1 = new Sunny.UI.UILine();
            this.bt_dronelist = new Sunny.UI.UISymbolButton();
            this.bt_swarmCtrol = new Sunny.UI.UISymbolButton();
            this.bt_droneControl = new Sunny.UI.UISymbolButton();
            this.btn_states = new Sunny.UI.UISymbolButton();
            this.pic_logo = new System.Windows.Forms.PictureBox();
            this.btn_Com = new Sunny.UI.UISymbolButton();
            this.uiLine4 = new Sunny.UI.UILine();
            this.lb_date = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lb_timeNow = new System.Windows.Forms.Label();
            this.panel_Map = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.gp_DroneStates = new System.Windows.Forms.GroupBox();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.lb_test = new Sunny.UI.UILabel();
            this.lb_DroneId = new Sunny.UI.UILabel();
            this.lb_GpsStar = new Sunny.UI.UILabel();
            this.uiLabel13 = new Sunny.UI.UILabel();
            this.lb_vet = new Sunny.UI.UILabel();
            this.uiLabel15 = new Sunny.UI.UILabel();
            this.lb_alt = new Sunny.UI.UILabel();
            this.uiLabel17 = new Sunny.UI.UILabel();
            this.lb_roll = new Sunny.UI.UILabel();
            this.uiLabel11 = new Sunny.UI.UILabel();
            this.lb_pitch = new Sunny.UI.UILabel();
            this.uiLabel9 = new Sunny.UI.UILabel();
            this.lb_yaw = new Sunny.UI.UILabel();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.lb_locationMode = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.lb_lockStates = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.lb_flyMode = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.panel_HUD = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).BeginInit();
            this.panel_Map.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gp_DroneStates.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Blue;
            this.panel1.Controls.Add(this.bt_Video);
            this.panel1.Controls.Add(this.uiLine1);
            this.panel1.Controls.Add(this.bt_dronelist);
            this.panel1.Controls.Add(this.bt_swarmCtrol);
            this.panel1.Controls.Add(this.bt_droneControl);
            this.panel1.Controls.Add(this.btn_states);
            this.panel1.Controls.Add(this.pic_logo);
            this.panel1.Controls.Add(this.btn_Com);
            this.panel1.Controls.Add(this.uiLine4);
            this.panel1.Controls.Add(this.lb_date);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lb_timeNow);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(2160, 70);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.MainPaint);
            // 
            // bt_Video
            // 
            this.bt_Video.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bt_Video.BackColor = System.Drawing.Color.Transparent;
            this.bt_Video.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_Video.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_Video.FillColor2 = System.Drawing.Color.Black;
            this.bt_Video.FillColorGradient = true;
            this.bt_Video.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Video.Location = new System.Drawing.Point(1201, 9);
            this.bt_Video.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_Video.Name = "bt_Video";
            this.bt_Video.Size = new System.Drawing.Size(105, 35);
            this.bt_Video.Symbol = 560021;
            this.bt_Video.TabIndex = 48;
            this.bt_Video.Text = "图像数据";
            this.bt_Video.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_Video.Click += new System.EventHandler(this.bt_Video_Click);
            // 
            // uiLine1
            // 
            this.uiLine1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.uiLine1.BackColor = System.Drawing.Color.Transparent;
            this.uiLine1.Direction = Sunny.UI.UILine.LineDirection.Vertical;
            this.uiLine1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLine1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLine1.Location = new System.Drawing.Point(1181, 14);
            this.uiLine1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiLine1.Name = "uiLine1";
            this.uiLine1.Size = new System.Drawing.Size(14, 24);
            this.uiLine1.TabIndex = 47;
            // 
            // bt_dronelist
            // 
            this.bt_dronelist.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bt_dronelist.BackColor = System.Drawing.Color.Transparent;
            this.bt_dronelist.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_dronelist.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_dronelist.FillColor2 = System.Drawing.Color.Black;
            this.bt_dronelist.FillColorGradient = true;
            this.bt_dronelist.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_dronelist.Location = new System.Drawing.Point(848, 8);
            this.bt_dronelist.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_dronelist.Name = "bt_dronelist";
            this.bt_dronelist.Size = new System.Drawing.Size(105, 35);
            this.bt_dronelist.Symbol = 61643;
            this.bt_dronelist.SymbolOffset = new System.Drawing.Point(0, 1);
            this.bt_dronelist.TabIndex = 46;
            this.bt_dronelist.Text = "飞机列表";
            this.bt_dronelist.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_dronelist.Click += new System.EventHandler(this.bt_dronelist_Click);
            // 
            // bt_swarmCtrol
            // 
            this.bt_swarmCtrol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bt_swarmCtrol.BackColor = System.Drawing.Color.Transparent;
            this.bt_swarmCtrol.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_swarmCtrol.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_swarmCtrol.FillColor2 = System.Drawing.Color.Black;
            this.bt_swarmCtrol.FillColorGradient = true;
            this.bt_swarmCtrol.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_swarmCtrol.Location = new System.Drawing.Point(1070, 8);
            this.bt_swarmCtrol.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_swarmCtrol.Name = "bt_swarmCtrol";
            this.bt_swarmCtrol.Size = new System.Drawing.Size(105, 35);
            this.bt_swarmCtrol.Symbol = 61642;
            this.bt_swarmCtrol.TabIndex = 44;
            this.bt_swarmCtrol.Text = "集群指令";
            this.bt_swarmCtrol.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_swarmCtrol.Click += new System.EventHandler(this.bt_swarmCtrol_Click);
            // 
            // bt_droneControl
            // 
            this.bt_droneControl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bt_droneControl.BackColor = System.Drawing.Color.Transparent;
            this.bt_droneControl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_droneControl.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_droneControl.FillColor2 = System.Drawing.Color.Black;
            this.bt_droneControl.FillColorGradient = true;
            this.bt_droneControl.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_droneControl.Location = new System.Drawing.Point(959, 8);
            this.bt_droneControl.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_droneControl.Name = "bt_droneControl";
            this.bt_droneControl.Size = new System.Drawing.Size(105, 35);
            this.bt_droneControl.Symbol = 61554;
            this.bt_droneControl.SymbolOffset = new System.Drawing.Point(2, 2);
            this.bt_droneControl.TabIndex = 45;
            this.bt_droneControl.Text = "单机指令";
            this.bt_droneControl.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_droneControl.Click += new System.EventHandler(this.bt_droneControl_Click);
            // 
            // btn_states
            // 
            this.btn_states.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_states.BackColor = System.Drawing.Color.Transparent;
            this.btn_states.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_states.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.btn_states.FillColor2 = System.Drawing.Color.Black;
            this.btn_states.FillColorGradient = true;
            this.btn_states.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_states.Location = new System.Drawing.Point(717, 7);
            this.btn_states.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_states.Name = "btn_states";
            this.btn_states.Size = new System.Drawing.Size(105, 35);
            this.btn_states.Symbol = 61888;
            this.btn_states.TabIndex = 42;
            this.btn_states.Text = "状态信息";
            this.btn_states.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_states.Click += new System.EventHandler(this.btn_states_Click);
            // 
            // pic_logo
            // 
            this.pic_logo.BackColor = System.Drawing.Color.Transparent;
            this.pic_logo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_logo.BackgroundImage")));
            this.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_logo.Location = new System.Drawing.Point(2, 8);
            this.pic_logo.Margin = new System.Windows.Forms.Padding(2);
            this.pic_logo.Name = "pic_logo";
            this.pic_logo.Size = new System.Drawing.Size(61, 52);
            this.pic_logo.TabIndex = 4;
            this.pic_logo.TabStop = false;
            this.pic_logo.Click += new System.EventHandler(this.pic_logo_Click);
            // 
            // btn_Com
            // 
            this.btn_Com.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Com.BackColor = System.Drawing.Color.Transparent;
            this.btn_Com.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Com.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.btn_Com.FillColor2 = System.Drawing.Color.Black;
            this.btn_Com.FillColorGradient = true;
            this.btn_Com.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Com.Location = new System.Drawing.Point(606, 7);
            this.btn_Com.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Com.Name = "btn_Com";
            this.btn_Com.Size = new System.Drawing.Size(105, 35);
            this.btn_Com.Symbol = 61573;
            this.btn_Com.SymbolOffset = new System.Drawing.Point(0, 1);
            this.btn_Com.TabIndex = 43;
            this.btn_Com.Text = "通讯连接";
            this.btn_Com.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Com.Click += new System.EventHandler(this.btn_Com_Click);
            // 
            // uiLine4
            // 
            this.uiLine4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.uiLine4.BackColor = System.Drawing.Color.Transparent;
            this.uiLine4.Direction = Sunny.UI.UILine.LineDirection.Vertical;
            this.uiLine4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLine4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLine4.Location = new System.Drawing.Point(828, 13);
            this.uiLine4.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiLine4.Name = "uiLine4";
            this.uiLine4.Size = new System.Drawing.Size(14, 24);
            this.uiLine4.TabIndex = 41;
            // 
            // lb_date
            // 
            this.lb_date.AutoSize = true;
            this.lb_date.BackColor = System.Drawing.Color.Transparent;
            this.lb_date.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_date.ForeColor = System.Drawing.Color.White;
            this.lb_date.Location = new System.Drawing.Point(217, 43);
            this.lb_date.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lb_date.Name = "lb_date";
            this.lb_date.Size = new System.Drawing.Size(44, 17);
            this.lb_date.TabIndex = 5;
            this.lb_date.Text = "星期五";
            this.lb_date.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(49, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(268, 44);
            this.label1.TabIndex = 3;
            this.label1.Text = "飞行器低空监管系统";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_timeNow
            // 
            this.lb_timeNow.AutoSize = true;
            this.lb_timeNow.BackColor = System.Drawing.Color.Transparent;
            this.lb_timeNow.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_timeNow.ForeColor = System.Drawing.Color.White;
            this.lb_timeNow.Location = new System.Drawing.Point(82, 43);
            this.lb_timeNow.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lb_timeNow.Name = "lb_timeNow";
            this.lb_timeNow.Size = new System.Drawing.Size(126, 17);
            this.lb_timeNow.TabIndex = 4;
            this.lb_timeNow.Text = "2024-05-20 14:20:30";
            this.lb_timeNow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel_Map
            // 
            this.panel_Map.Controls.Add(this.groupBox1);
            this.panel_Map.Controls.Add(this.gp_DroneStates);
            this.panel_Map.Controls.Add(this.panel_HUD);
            this.panel_Map.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Map.Location = new System.Drawing.Point(0, 0);
            this.panel_Map.Name = "panel_Map";
            this.panel_Map.Size = new System.Drawing.Size(1920, 800);
            this.panel_Map.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtOutput);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(1557, 636);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(359, 401);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "系统信息";
            // 
            // txtOutput
            // 
            this.txtOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.txtOutput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOutput.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.txtOutput.Location = new System.Drawing.Point(6, 25);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(347, 367);
            this.txtOutput.TabIndex = 1;
            // 
            // gp_DroneStates
            // 
            this.gp_DroneStates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gp_DroneStates.Controls.Add(this.uiLabel2);
            this.gp_DroneStates.Controls.Add(this.lb_test);
            this.gp_DroneStates.Controls.Add(this.lb_DroneId);
            this.gp_DroneStates.Controls.Add(this.lb_GpsStar);
            this.gp_DroneStates.Controls.Add(this.uiLabel13);
            this.gp_DroneStates.Controls.Add(this.lb_vet);
            this.gp_DroneStates.Controls.Add(this.uiLabel15);
            this.gp_DroneStates.Controls.Add(this.lb_alt);
            this.gp_DroneStates.Controls.Add(this.uiLabel17);
            this.gp_DroneStates.Controls.Add(this.lb_roll);
            this.gp_DroneStates.Controls.Add(this.uiLabel11);
            this.gp_DroneStates.Controls.Add(this.lb_pitch);
            this.gp_DroneStates.Controls.Add(this.uiLabel9);
            this.gp_DroneStates.Controls.Add(this.lb_yaw);
            this.gp_DroneStates.Controls.Add(this.uiLabel4);
            this.gp_DroneStates.Controls.Add(this.uiLabel6);
            this.gp_DroneStates.Controls.Add(this.lb_locationMode);
            this.gp_DroneStates.Controls.Add(this.uiLabel5);
            this.gp_DroneStates.Controls.Add(this.lb_lockStates);
            this.gp_DroneStates.Controls.Add(this.uiLabel3);
            this.gp_DroneStates.Controls.Add(this.lb_flyMode);
            this.gp_DroneStates.Controls.Add(this.uiLabel1);
            this.gp_DroneStates.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gp_DroneStates.Location = new System.Drawing.Point(1557, 374);
            this.gp_DroneStates.Name = "gp_DroneStates";
            this.gp_DroneStates.Size = new System.Drawing.Size(360, 256);
            this.gp_DroneStates.TabIndex = 16;
            this.gp_DroneStates.TabStop = false;
            this.gp_DroneStates.Text = "飞行器状态";
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(6, 80);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(100, 23);
            this.uiLabel2.TabIndex = 21;
            this.uiLabel2.Text = "任务编号：";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_test
            // 
            this.lb_test.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_test.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_test.Location = new System.Drawing.Point(88, 84);
            this.lb_test.Name = "lb_test";
            this.lb_test.Size = new System.Drawing.Size(86, 23);
            this.lb_test.TabIndex = 18;
            this.lb_test.Text = "-";
            this.lb_test.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_DroneId
            // 
            this.lb_DroneId.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_DroneId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_DroneId.Location = new System.Drawing.Point(88, 25);
            this.lb_DroneId.Name = "lb_DroneId";
            this.lb_DroneId.Size = new System.Drawing.Size(86, 23);
            this.lb_DroneId.TabIndex = 20;
            this.lb_DroneId.Text = "-";
            this.lb_DroneId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_GpsStar
            // 
            this.lb_GpsStar.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_GpsStar.ForeColor = System.Drawing.Color.Lime;
            this.lb_GpsStar.Location = new System.Drawing.Point(238, 210);
            this.lb_GpsStar.Name = "lb_GpsStar";
            this.lb_GpsStar.Size = new System.Drawing.Size(80, 23);
            this.lb_GpsStar.TabIndex = 19;
            this.lb_GpsStar.Text = "0";
            this.lb_GpsStar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel13
            // 
            this.uiLabel13.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel13.Location = new System.Drawing.Point(228, 178);
            this.uiLabel13.Name = "uiLabel13";
            this.uiLabel13.Size = new System.Drawing.Size(100, 23);
            this.uiLabel13.TabIndex = 18;
            this.uiLabel13.Text = "GPS状态";
            this.uiLabel13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_vet
            // 
            this.lb_vet.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_vet.ForeColor = System.Drawing.Color.Lime;
            this.lb_vet.Location = new System.Drawing.Point(132, 210);
            this.lb_vet.Name = "lb_vet";
            this.lb_vet.Size = new System.Drawing.Size(80, 23);
            this.lb_vet.TabIndex = 17;
            this.lb_vet.Text = "0.00";
            this.lb_vet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel15
            // 
            this.uiLabel15.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel15.Location = new System.Drawing.Point(122, 178);
            this.uiLabel15.Name = "uiLabel15";
            this.uiLabel15.Size = new System.Drawing.Size(100, 23);
            this.uiLabel15.TabIndex = 16;
            this.uiLabel15.Text = "地速(m/s)";
            this.uiLabel15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_alt
            // 
            this.lb_alt.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_alt.ForeColor = System.Drawing.Color.Lime;
            this.lb_alt.Location = new System.Drawing.Point(26, 210);
            this.lb_alt.Name = "lb_alt";
            this.lb_alt.Size = new System.Drawing.Size(80, 23);
            this.lb_alt.TabIndex = 15;
            this.lb_alt.Text = "0.00";
            this.lb_alt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel17
            // 
            this.uiLabel17.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel17.Location = new System.Drawing.Point(16, 178);
            this.uiLabel17.Name = "uiLabel17";
            this.uiLabel17.Size = new System.Drawing.Size(100, 23);
            this.uiLabel17.TabIndex = 14;
            this.uiLabel17.Text = "高度(m)";
            this.uiLabel17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_roll
            // 
            this.lb_roll.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_roll.ForeColor = System.Drawing.Color.Lime;
            this.lb_roll.Location = new System.Drawing.Point(238, 139);
            this.lb_roll.Name = "lb_roll";
            this.lb_roll.Size = new System.Drawing.Size(80, 23);
            this.lb_roll.TabIndex = 13;
            this.lb_roll.Text = "0.00";
            this.lb_roll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel11
            // 
            this.uiLabel11.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel11.Location = new System.Drawing.Point(228, 107);
            this.uiLabel11.Name = "uiLabel11";
            this.uiLabel11.Size = new System.Drawing.Size(100, 23);
            this.uiLabel11.TabIndex = 12;
            this.uiLabel11.Text = "滚转(deg)";
            this.uiLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_pitch
            // 
            this.lb_pitch.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_pitch.ForeColor = System.Drawing.Color.Lime;
            this.lb_pitch.Location = new System.Drawing.Point(132, 139);
            this.lb_pitch.Name = "lb_pitch";
            this.lb_pitch.Size = new System.Drawing.Size(80, 23);
            this.lb_pitch.TabIndex = 11;
            this.lb_pitch.Text = "0.00";
            this.lb_pitch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel9
            // 
            this.uiLabel9.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel9.Location = new System.Drawing.Point(122, 107);
            this.uiLabel9.Name = "uiLabel9";
            this.uiLabel9.Size = new System.Drawing.Size(100, 23);
            this.uiLabel9.TabIndex = 10;
            this.uiLabel9.Text = "俯仰(deg)";
            this.uiLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_yaw
            // 
            this.lb_yaw.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_yaw.ForeColor = System.Drawing.Color.Lime;
            this.lb_yaw.Location = new System.Drawing.Point(26, 139);
            this.lb_yaw.Name = "lb_yaw";
            this.lb_yaw.Size = new System.Drawing.Size(80, 23);
            this.lb_yaw.TabIndex = 9;
            this.lb_yaw.Text = "0.00";
            this.lb_yaw.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(16, 107);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(100, 23);
            this.uiLabel4.TabIndex = 8;
            this.uiLabel4.Text = "偏航(deg)";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel6
            // 
            this.uiLabel6.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel6.Location = new System.Drawing.Point(6, 25);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(100, 23);
            this.uiLabel6.TabIndex = 6;
            this.uiLabel6.Text = "飞机编号：";
            this.uiLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_locationMode
            // 
            this.lb_locationMode.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_locationMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_locationMode.Location = new System.Drawing.Point(260, 25);
            this.lb_locationMode.Name = "lb_locationMode";
            this.lb_locationMode.Size = new System.Drawing.Size(99, 23);
            this.lb_locationMode.TabIndex = 5;
            this.lb_locationMode.Text = "-";
            this.lb_locationMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(178, 25);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(100, 23);
            this.uiLabel5.TabIndex = 4;
            this.uiLabel5.Text = "定位模式：";
            this.uiLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_lockStates
            // 
            this.lb_lockStates.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_lockStates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_lockStates.Location = new System.Drawing.Point(88, 52);
            this.lb_lockStates.Name = "lb_lockStates";
            this.lb_lockStates.Size = new System.Drawing.Size(86, 23);
            this.lb_lockStates.TabIndex = 3;
            this.lb_lockStates.Text = "-";
            this.lb_lockStates.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(6, 52);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(100, 23);
            this.uiLabel3.TabIndex = 2;
            this.uiLabel3.Text = "解锁状态：";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_flyMode
            // 
            this.lb_flyMode.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_flyMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lb_flyMode.Location = new System.Drawing.Point(256, 52);
            this.lb_flyMode.Name = "lb_flyMode";
            this.lb_flyMode.Size = new System.Drawing.Size(103, 23);
            this.lb_flyMode.TabIndex = 1;
            this.lb_flyMode.Text = "-";
            this.lb_flyMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(178, 52);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(100, 23);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "飞行模式：";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel_HUD
            // 
            this.panel_HUD.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_HUD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_HUD.Location = new System.Drawing.Point(1557, 50);
            this.panel_HUD.Name = "panel_HUD";
            this.panel_HUD.Size = new System.Drawing.Size(361, 318);
            this.panel_HUD.TabIndex = 15;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AllowShowTitle = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1920, 800);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel_Map);
            this.EscClose = true;
            this.MaximumSize = new System.Drawing.Size(0, 0);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowIcon = false;
            this.ShowTitle = false;
            this.Text = "Form1";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).EndInit();
            this.panel_Map.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gp_DroneStates.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pic_logo;
        private System.Windows.Forms.Label lb_date;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lb_timeNow;
        private Sunny.UI.UISymbolButton btn_states;
        private Sunny.UI.UISymbolButton btn_Com;
        private Sunny.UI.UILine uiLine4;
        private System.Windows.Forms.Panel panel_Map;
        private Sunny.UI.UISymbolButton bt_swarmCtrol;
        private Sunny.UI.UISymbolButton bt_droneControl;
        private Sunny.UI.UISymbolButton bt_dronelist;
        private Sunny.UI.UISymbolButton bt_Video;
        private Sunny.UI.UILine uiLine1;
        private System.Windows.Forms.Panel panel_HUD;
        private System.Windows.Forms.GroupBox gp_DroneStates;
        private Sunny.UI.UILabel lb_GpsStar;
        private Sunny.UI.UILabel uiLabel13;
        private Sunny.UI.UILabel lb_vet;
        private Sunny.UI.UILabel uiLabel15;
        private Sunny.UI.UILabel lb_alt;
        private Sunny.UI.UILabel uiLabel17;
        private Sunny.UI.UILabel lb_roll;
        private Sunny.UI.UILabel uiLabel11;
        private Sunny.UI.UILabel lb_pitch;
        private Sunny.UI.UILabel uiLabel9;
        private Sunny.UI.UILabel lb_yaw;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel lb_locationMode;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel lb_lockStates;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel lb_flyMode;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel lb_DroneId;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtOutput;
        private Sunny.UI.UILabel lb_test;
        private Sunny.UI.UILabel uiLabel2;
    }
}

