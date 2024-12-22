namespace GCS_Manger
{
    partial class RouteEdit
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgv_waypoints = new Sunny.UI.UIDataGridView();
            this.Index = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Lon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Lat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Alt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Action = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.bt_RedrawRoute = new Sunny.UI.UISymbolButton();
            this.bt_RouteSave = new Sunny.UI.UISymbolButton();
            this.bt_PointDelete = new Sunny.UI.UISymbolButton();
            this.bt_PointStart = new Sunny.UI.UISymbolButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.uiSymbolButton1 = new Sunny.UI.UISymbolButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_waypoints)).BeginInit();
            this.SuspendLayout();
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
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_waypoints.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_waypoints.EnableHeadersVisualStyles = false;
            this.dgv_waypoints.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgv_waypoints.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgv_waypoints.Location = new System.Drawing.Point(3, 38);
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
            this.dgv_waypoints.TabIndex = 47;
            this.dgv_waypoints.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgv_waypoints_DataBindingComplete);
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
            // bt_RedrawRoute
            // 
            this.bt_RedrawRoute.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_RedrawRoute.FillColor2 = System.Drawing.Color.Black;
            this.bt_RedrawRoute.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RedrawRoute.Location = new System.Drawing.Point(475, 81);
            this.bt_RedrawRoute.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_RedrawRoute.Name = "bt_RedrawRoute";
            this.bt_RedrawRoute.Size = new System.Drawing.Size(99, 37);
            this.bt_RedrawRoute.Symbol = 261508;
            this.bt_RedrawRoute.SymbolOffset = new System.Drawing.Point(2, 1);
            this.bt_RedrawRoute.SymbolSize = 20;
            this.bt_RedrawRoute.TabIndex = 54;
            this.bt_RedrawRoute.Text = "重绘航线";
            this.bt_RedrawRoute.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // bt_RouteSave
            // 
            this.bt_RouteSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_RouteSave.FillColor2 = System.Drawing.Color.Black;
            this.bt_RouteSave.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_RouteSave.Location = new System.Drawing.Point(475, 163);
            this.bt_RouteSave.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_RouteSave.Name = "bt_RouteSave";
            this.bt_RouteSave.Size = new System.Drawing.Size(99, 37);
            this.bt_RouteSave.Symbol = 557697;
            this.bt_RouteSave.SymbolOffset = new System.Drawing.Point(2, 2);
            this.bt_RouteSave.SymbolSize = 20;
            this.bt_RouteSave.TabIndex = 53;
            this.bt_RouteSave.Text = "保存航线";
            this.bt_RouteSave.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // bt_PointDelete
            // 
            this.bt_PointDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_PointDelete.FillColor2 = System.Drawing.Color.Black;
            this.bt_PointDelete.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_PointDelete.Location = new System.Drawing.Point(475, 122);
            this.bt_PointDelete.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_PointDelete.Name = "bt_PointDelete";
            this.bt_PointDelete.Size = new System.Drawing.Size(99, 37);
            this.bt_PointDelete.Symbol = 362810;
            this.bt_PointDelete.SymbolOffset = new System.Drawing.Point(-2, 2);
            this.bt_PointDelete.SymbolSize = 20;
            this.bt_PointDelete.TabIndex = 52;
            this.bt_PointDelete.Text = "删除航点";
            this.bt_PointDelete.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // bt_PointStart
            // 
            this.bt_PointStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_PointStart.FillColor2 = System.Drawing.Color.Black;
            this.bt_PointStart.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt_PointStart.Location = new System.Drawing.Point(475, 40);
            this.bt_PointStart.MinimumSize = new System.Drawing.Size(1, 1);
            this.bt_PointStart.Name = "bt_PointStart";
            this.bt_PointStart.Size = new System.Drawing.Size(99, 37);
            this.bt_PointStart.Symbol = 61505;
            this.bt_PointStart.SymbolOffset = new System.Drawing.Point(2, 1);
            this.bt_PointStart.SymbolSize = 20;
            this.bt_PointStart.TabIndex = 51;
            this.bt_PointStart.Text = "开始绘制";
            this.bt_PointStart.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // uiSymbolButton1
            // 
            this.uiSymbolButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiSymbolButton1.FillColor2 = System.Drawing.Color.Black;
            this.uiSymbolButton1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiSymbolButton1.Location = new System.Drawing.Point(475, 204);
            this.uiSymbolButton1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiSymbolButton1.Name = "uiSymbolButton1";
            this.uiSymbolButton1.Size = new System.Drawing.Size(99, 37);
            this.uiSymbolButton1.Symbol = 61453;
            this.uiSymbolButton1.SymbolOffset = new System.Drawing.Point(2, 2);
            this.uiSymbolButton1.SymbolSize = 20;
            this.uiSymbolButton1.TabIndex = 55;
            this.uiSymbolButton1.Text = "退出编辑";
            this.uiSymbolButton1.TipsFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // PointsList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.ClientSize = new System.Drawing.Size(581, 248);
            this.Controls.Add(this.uiSymbolButton1);
            this.Controls.Add(this.bt_RedrawRoute);
            this.Controls.Add(this.bt_RouteSave);
            this.Controls.Add(this.bt_PointDelete);
            this.Controls.Add(this.bt_PointStart);
            this.Controls.Add(this.dgv_waypoints);
            this.Name = "PointsList";
            this.ShowIcon = false;
            this.Text = "航点编辑";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.TitleFont = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
            this.Load += new System.EventHandler(this.PointsList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_waypoints)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIDataGridView dgv_waypoints;
        private System.Windows.Forms.DataGridViewTextBoxColumn Index;
        private System.Windows.Forms.DataGridViewTextBoxColumn Lon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Lat;
        private System.Windows.Forms.DataGridViewTextBoxColumn Alt;
        private System.Windows.Forms.DataGridViewComboBoxColumn Action;
        private Sunny.UI.UISymbolButton bt_RedrawRoute;
        private Sunny.UI.UISymbolButton bt_RouteSave;
        private Sunny.UI.UISymbolButton bt_PointDelete;
        private Sunny.UI.UISymbolButton bt_PointStart;
        private System.Windows.Forms.Timer timer1;
        private Sunny.UI.UISymbolButton uiSymbolButton1;
    }
}