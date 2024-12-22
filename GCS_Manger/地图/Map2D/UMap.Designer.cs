namespace GCS_Manger
{
    partial class UMap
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.MainMap = new GMap.NET.WindowsForms.GMapControl();
            this.gb_routeEdit = new System.Windows.Forms.GroupBox();
            this.bt_OutEdit = new Sunny.UI.UISymbolButton();
            this.bt_RedrawRoute = new Sunny.UI.UISymbolButton();
            this.bt_RouteSave = new Sunny.UI.UISymbolButton();
            this.bt_PointDelete = new Sunny.UI.UISymbolButton();
            this.bt_PointStart = new Sunny.UI.UISymbolButton();
            this.dgv_waypoints = new Sunny.UI.UIDataGridView();
            this.Index = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Lon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Lat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Alt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Action = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bt_RouteUpload = new Sunny.UI.UISymbolButton();
            this.bt_RouteRead = new Sunny.UI.UISymbolButton();
            this.bt_route = new Sunny.UI.UISymbolButton();
            this.bt_MissionClear = new Sunny.UI.UISymbolButton();
            this.bt_DroneLock = new Sunny.UI.UISymbolButton();
            this.gb_routeEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_waypoints)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainMap
            // 
            this.MainMap.Bearing = 0F;
            this.MainMap.CanDragMap = true;
            this.MainMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainMap.EmptyTileColor = System.Drawing.Color.Navy;
            this.MainMap.GrayScaleMode = false;
            this.MainMap.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.MainMap.LevelsKeepInMemmory = 5;
            this.MainMap.Location = new System.Drawing.Point(0, 0);
            this.MainMap.MarkersEnabled = true;
            this.MainMap.MaxZoom = 2;
            this.MainMap.MinZoom = 2;
            this.MainMap.MouseWheelZoomEnabled = true;
            this.MainMap.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.MainMap.Name = "MainMap";
            this.MainMap.NegativeMode = false;
            this.MainMap.PolygonsEnabled = true;
            this.MainMap.RetryLoadTile = 0;
            this.MainMap.RoutesEnabled = true;
            this.MainMap.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.MainMap.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.MainMap.ShowTileGridLines = false;
            this.MainMap.Size = new System.Drawing.Size(645, 600);
            this.MainMap.TabIndex = 2;
            this.MainMap.Zoom = 0D;
            // 
            // gb_routeEdit
            // 
            this.gb_routeEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.gb_routeEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.gb_routeEdit.Controls.Add(this.bt_OutEdit);
            this.gb_routeEdit.Controls.Add(this.bt_RedrawRoute);
            this.gb_routeEdit.Controls.Add(this.bt_RouteSave);
            this.gb_routeEdit.Controls.Add(this.bt_PointDelete);
            this.gb_routeEdit.Controls.Add(this.bt_PointStart);
            this.gb_routeEdit.Controls.Add(this.dgv_waypoints);
            this.gb_routeEdit.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.gb_routeEdit.ForeColor = System.Drawing.Color.White;
            this.gb_routeEdit.Location = new System.Drawing.Point(-1, 325);
            this.gb_routeEdit.Name = "gb_routeEdit";
            this.gb_routeEdit.Size = new System.Drawing.Size(585, 235);
            this.gb_routeEdit.TabIndex = 4;
            this.gb_routeEdit.TabStop = false;
            this.gb_routeEdit.Text = "航线编辑";
            this.gb_routeEdit.Visible = false;
            // 
            // bt_OutEdit
            // 
            this.bt_OutEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_OutEdit.FillColor2 = System.Drawing.Color.Black;
            this.bt_OutEdit.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_OutEdit.Location = new System.Drawing.Point(478, 190);
            this.bt_OutEdit.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_OutEdit.Name = "bt_OutEdit";
            this.bt_OutEdit.Size = new System.Drawing.Size(99, 37);
            this.bt_OutEdit.Symbol = 61453;
            this.bt_OutEdit.SymbolOffset = new System.Drawing.Point(2, 2);
            this.bt_OutEdit.SymbolSize = 20;
            this.bt_OutEdit.TabIndex = 61;
            this.bt_OutEdit.Text = "退出编辑";
            this.bt_OutEdit.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_OutEdit.Click += new System.EventHandler(this.bt_OutEdit_Click);
            // 
            // bt_RedrawRoute
            // 
            this.bt_RedrawRoute.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_RedrawRoute.FillColor2 = System.Drawing.Color.Black;
            this.bt_RedrawRoute.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RedrawRoute.Location = new System.Drawing.Point(478, 67);
            this.bt_RedrawRoute.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_RedrawRoute.Name = "bt_RedrawRoute";
            this.bt_RedrawRoute.Size = new System.Drawing.Size(99, 37);
            this.bt_RedrawRoute.Symbol = 261508;
            this.bt_RedrawRoute.SymbolOffset = new System.Drawing.Point(2, 1);
            this.bt_RedrawRoute.SymbolSize = 20;
            this.bt_RedrawRoute.TabIndex = 60;
            this.bt_RedrawRoute.Text = "重绘航线";
            this.bt_RedrawRoute.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RedrawRoute.Click += new System.EventHandler(this.bt_RedrawRoute_Click);
            // 
            // bt_RouteSave
            // 
            this.bt_RouteSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_RouteSave.FillColor2 = System.Drawing.Color.Black;
            this.bt_RouteSave.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RouteSave.Location = new System.Drawing.Point(478, 149);
            this.bt_RouteSave.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_RouteSave.Name = "bt_RouteSave";
            this.bt_RouteSave.Size = new System.Drawing.Size(99, 37);
            this.bt_RouteSave.Symbol = 557697;
            this.bt_RouteSave.SymbolOffset = new System.Drawing.Point(2, 2);
            this.bt_RouteSave.SymbolSize = 20;
            this.bt_RouteSave.TabIndex = 59;
            this.bt_RouteSave.Text = "保存航线";
            this.bt_RouteSave.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RouteSave.Click += new System.EventHandler(this.bt_RouteSave_Click);
            // 
            // bt_PointDelete
            // 
            this.bt_PointDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_PointDelete.FillColor2 = System.Drawing.Color.Black;
            this.bt_PointDelete.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_PointDelete.Location = new System.Drawing.Point(478, 108);
            this.bt_PointDelete.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_PointDelete.Name = "bt_PointDelete";
            this.bt_PointDelete.Size = new System.Drawing.Size(99, 37);
            this.bt_PointDelete.Symbol = 362810;
            this.bt_PointDelete.SymbolOffset = new System.Drawing.Point(-2, 2);
            this.bt_PointDelete.SymbolSize = 20;
            this.bt_PointDelete.TabIndex = 58;
            this.bt_PointDelete.Text = "删除航点";
            this.bt_PointDelete.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_PointDelete.Click += new System.EventHandler(this.bt_PointDelete_Click);
            // 
            // bt_PointStart
            // 
            this.bt_PointStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_PointStart.FillColor2 = System.Drawing.Color.Black;
            this.bt_PointStart.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_PointStart.Location = new System.Drawing.Point(478, 26);
            this.bt_PointStart.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_PointStart.Name = "bt_PointStart";
            this.bt_PointStart.Size = new System.Drawing.Size(99, 37);
            this.bt_PointStart.Symbol = 61505;
            this.bt_PointStart.SymbolOffset = new System.Drawing.Point(2, 1);
            this.bt_PointStart.SymbolSize = 20;
            this.bt_PointStart.TabIndex = 57;
            this.bt_PointStart.Text = "开始绘制";
            this.bt_PointStart.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_PointStart.Click += new System.EventHandler(this.bt_PointStart_Click);
            // 
            // dgv_waypoints
            // 
            this.dgv_waypoints.AllowUserToAddRows = false;
            this.dgv_waypoints.AllowUserToDeleteRows = false;
            this.dgv_waypoints.AllowUserToResizeColumns = false;
            this.dgv_waypoints.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.dgv_waypoints.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_waypoints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_waypoints.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.dgv_waypoints.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_waypoints.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_waypoints.ColumnHeadersHeight = 40;
            this.dgv_waypoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_waypoints.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Index,
            this.Lon,
            this.Lat,
            this.Alt,
            this.Action});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_waypoints.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_waypoints.EnableHeadersVisualStyles = false;
            this.dgv_waypoints.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgv_waypoints.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgv_waypoints.Location = new System.Drawing.Point(6, 24);
            this.dgv_waypoints.MultiSelect = false;
            this.dgv_waypoints.Name = "dgv_waypoints";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(60)))), ((int)(((byte)(108)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_waypoints.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_waypoints.RowHeadersVisible = false;
            this.dgv_waypoints.RowHeadersWidth = 50;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("微软雅黑", 10F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_waypoints.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_waypoints.RowTemplate.Height = 23;
            this.dgv_waypoints.ScrollBarBackColor = System.Drawing.Color.White;
            this.dgv_waypoints.ScrollBarRectColor = System.Drawing.Color.White;
            this.dgv_waypoints.ScrollBarStyleInherited = false;
            this.dgv_waypoints.SelectedIndex = -1;
            this.dgv_waypoints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_waypoints.Size = new System.Drawing.Size(467, 204);
            this.dgv_waypoints.StripeEvenColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.dgv_waypoints.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.dgv_waypoints.TabIndex = 56;
            this.dgv_waypoints.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_waypoints_CellClick);
            this.dgv_waypoints.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_waypoints_CellValueChanged);
            // 
            // Index
            // 
            this.Index.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Index.FillWeight = 20F;
            this.Index.HeaderText = "航点序号";
            this.Index.MinimumWidth = 80;
            this.Index.Name = "Index";
            this.Index.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Lon
            // 
            this.Lon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Lon.FillWeight = 20F;
            this.Lon.HeaderText = "经 度";
            this.Lon.MinimumWidth = 80;
            this.Lon.Name = "Lon";
            this.Lon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Lat
            // 
            this.Lat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Lat.FillWeight = 20F;
            this.Lat.HeaderText = "纬 度";
            this.Lat.MinimumWidth = 80;
            this.Lat.Name = "Lat";
            this.Lat.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Alt
            // 
            this.Alt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Alt.FillWeight = 20F;
            this.Alt.HeaderText = "高 度(m)";
            this.Alt.MinimumWidth = 80;
            this.Alt.Name = "Alt";
            this.Alt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Action
            // 
            this.Action.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Action.FillWeight = 20F;
            this.Action.HeaderText = "航点动作";
            this.Action.Items.AddRange(new object[] {
            "飞行点",
            "起飞点",
            "降落点",
            "返航点"});
            this.Action.MinimumWidth = 80;
            this.Action.Name = "Action";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.panel1.Controls.Add(this.bt_DroneLock);
            this.panel1.Controls.Add(this.bt_RouteUpload);
            this.panel1.Controls.Add(this.bt_RouteRead);
            this.panel1.Controls.Add(this.bt_route);
            this.panel1.Controls.Add(this.bt_MissionClear);
            this.panel1.Location = new System.Drawing.Point(0, 560);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(584, 41);
            this.panel1.TabIndex = 3;
            // 
            // bt_RouteUpload
            // 
            this.bt_RouteUpload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_RouteUpload.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_RouteUpload.FillColor2 = System.Drawing.Color.Black;
            this.bt_RouteUpload.FillColorGradient = true;
            this.bt_RouteUpload.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RouteUpload.Location = new System.Drawing.Point(465, 4);
            this.bt_RouteUpload.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_RouteUpload.Name = "bt_RouteUpload";
            this.bt_RouteUpload.Size = new System.Drawing.Size(107, 35);
            this.bt_RouteUpload.Symbol = 57489;
            this.bt_RouteUpload.SymbolOffset = new System.Drawing.Point(2, 1);
            this.bt_RouteUpload.TabIndex = 55;
            this.bt_RouteUpload.Text = "航线上传";
            this.bt_RouteUpload.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RouteUpload.Click += new System.EventHandler(this.bt_RouteUpload_Click);
            // 
            // bt_RouteRead
            // 
            this.bt_RouteRead.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_RouteRead.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_RouteRead.FillColor2 = System.Drawing.Color.Black;
            this.bt_RouteRead.FillColorGradient = true;
            this.bt_RouteRead.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RouteRead.Location = new System.Drawing.Point(235, 3);
            this.bt_RouteRead.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_RouteRead.Name = "bt_RouteRead";
            this.bt_RouteRead.Size = new System.Drawing.Size(107, 35);
            this.bt_RouteRead.Symbol = 97;
            this.bt_RouteRead.SymbolOffset = new System.Drawing.Point(1, 2);
            this.bt_RouteRead.TabIndex = 57;
            this.bt_RouteRead.Text = "航线读取";
            this.bt_RouteRead.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RouteRead.Click += new System.EventHandler(this.bt_RouteRead_Click);
            // 
            // bt_route
            // 
            this.bt_route.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_route.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_route.FillColor2 = System.Drawing.Color.Black;
            this.bt_route.FillColorGradient = true;
            this.bt_route.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_route.Location = new System.Drawing.Point(350, 4);
            this.bt_route.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_route.Name = "bt_route";
            this.bt_route.Size = new System.Drawing.Size(107, 35);
            this.bt_route.Symbol = 361732;
            this.bt_route.SymbolOffset = new System.Drawing.Point(0, 3);
            this.bt_route.TabIndex = 54;
            this.bt_route.Text = "航线绘制";
            this.bt_route.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_route.Click += new System.EventHandler(this.bt_route_Click);
            // 
            // bt_MissionClear
            // 
            this.bt_MissionClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_MissionClear.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_MissionClear.FillColor2 = System.Drawing.Color.Black;
            this.bt_MissionClear.FillColorGradient = true;
            this.bt_MissionClear.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_MissionClear.Location = new System.Drawing.Point(120, 2);
            this.bt_MissionClear.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_MissionClear.Name = "bt_MissionClear";
            this.bt_MissionClear.Size = new System.Drawing.Size(107, 35);
            this.bt_MissionClear.Symbol = 559694;
            this.bt_MissionClear.SymbolOffset = new System.Drawing.Point(1, 2);
            this.bt_MissionClear.TabIndex = 56;
            this.bt_MissionClear.Text = "航线清除";
            this.bt_MissionClear.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_MissionClear.Click += new System.EventHandler(this.bt_MissionClear_Click);
            // 
            // bt_DroneLock
            // 
            this.bt_DroneLock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_DroneLock.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.bt_DroneLock.FillColor2 = System.Drawing.Color.Black;
            this.bt_DroneLock.FillColorGradient = true;
            this.bt_DroneLock.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_DroneLock.Location = new System.Drawing.Point(5, 2);
            this.bt_DroneLock.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_DroneLock.Name = "bt_DroneLock";
            this.bt_DroneLock.Size = new System.Drawing.Size(107, 35);
            this.bt_DroneLock.Symbol = 557779;
            this.bt_DroneLock.SymbolOffset = new System.Drawing.Point(1, 2);
            this.bt_DroneLock.TabIndex = 58;
            this.bt_DroneLock.Text = "飞机锁定";
            this.bt_DroneLock.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_DroneLock.Click += new System.EventHandler(this.bt_DroneLock_Click);
            // 
            // UMap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.gb_routeEdit);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.MainMap);
            this.Name = "UMap";
            this.Size = new System.Drawing.Size(645, 600);
            this.Load += new System.EventHandler(this.UMap_Load);
            this.gb_routeEdit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_waypoints)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public GMap.NET.WindowsForms.GMapControl MainMap;
        private System.Windows.Forms.GroupBox gb_routeEdit;
        private Sunny.UI.UISymbolButton bt_OutEdit;
        private Sunny.UI.UISymbolButton bt_RedrawRoute;
        private Sunny.UI.UISymbolButton bt_RouteSave;
        private Sunny.UI.UISymbolButton bt_PointDelete;
        private Sunny.UI.UISymbolButton bt_PointStart;
        private Sunny.UI.UIDataGridView dgv_waypoints;
        private System.Windows.Forms.DataGridViewTextBoxColumn Index;
        private System.Windows.Forms.DataGridViewTextBoxColumn Lon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Lat;
        private System.Windows.Forms.DataGridViewTextBoxColumn Alt;
        private System.Windows.Forms.DataGridViewComboBoxColumn Action;
        private System.Windows.Forms.Panel panel1;
        private Sunny.UI.UISymbolButton bt_RouteUpload;
        private Sunny.UI.UISymbolButton bt_RouteRead;
        private Sunny.UI.UISymbolButton bt_route;
        private Sunny.UI.UISymbolButton bt_MissionClear;
        private Sunny.UI.UISymbolButton bt_DroneLock;
    }
}
