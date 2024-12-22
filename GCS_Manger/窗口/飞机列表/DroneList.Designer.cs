namespace GCS_Manger
{
    partial class DroneList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgv_droneData = new Sunny.UI.UIDataGridView();
            this.DroneCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DroneState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DroneAlt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_droneData)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_droneData
            // 
            this.dgv_droneData.AllowUserToAddRows = false;
            this.dgv_droneData.AllowUserToDeleteRows = false;
            this.dgv_droneData.AllowUserToResizeColumns = false;
            this.dgv_droneData.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.dgv_droneData.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_droneData.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgv_droneData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_droneData.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.dgv_droneData.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_droneData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_droneData.ColumnHeadersHeight = 40;
            this.dgv_droneData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_droneData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DroneCode,
            this.DroneState,
            this.DroneAlt,
            this.Column1});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_droneData.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_droneData.EnableHeadersVisualStyles = false;
            this.dgv_droneData.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgv_droneData.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgv_droneData.Location = new System.Drawing.Point(1, 37);
            this.dgv_droneData.MultiSelect = false;
            this.dgv_droneData.Name = "dgv_droneData";
            this.dgv_droneData.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(60)))), ((int)(((byte)(108)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_droneData.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_droneData.RowHeadersVisible = false;
            this.dgv_droneData.RowHeadersWidth = 50;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("微软雅黑", 10F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_droneData.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_droneData.RowTemplate.Height = 23;
            this.dgv_droneData.ScrollBarBackColor = System.Drawing.Color.White;
            this.dgv_droneData.ScrollBarRectColor = System.Drawing.Color.White;
            this.dgv_droneData.ScrollBarStyleInherited = false;
            this.dgv_droneData.SelectedIndex = -1;
            this.dgv_droneData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_droneData.Size = new System.Drawing.Size(335, 629);
            this.dgv_droneData.StripeEvenColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.dgv_droneData.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.dgv_droneData.TabIndex = 46;
            this.dgv_droneData.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgv_droneData_RowsAdded);
            this.dgv_droneData.SelectionChanged += new System.EventHandler(this.dgv_droneData_SelectionChanged);
            // 
            // DroneCode
            // 
            this.DroneCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DroneCode.FillWeight = 25F;
            this.DroneCode.HeaderText = "ID";
            this.DroneCode.MinimumWidth = 80;
            this.DroneCode.Name = "DroneCode";
            this.DroneCode.ReadOnly = true;
            this.DroneCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // DroneState
            // 
            this.DroneState.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DroneState.FillWeight = 25F;
            this.DroneState.HeaderText = "飞行模式";
            this.DroneState.MinimumWidth = 80;
            this.DroneState.Name = "DroneState";
            this.DroneState.ReadOnly = true;
            this.DroneState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // DroneAlt
            // 
            this.DroneAlt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DroneAlt.FillWeight = 25F;
            this.DroneAlt.HeaderText = "高 度";
            this.DroneAlt.MinimumWidth = 80;
            this.DroneAlt.Name = "DroneAlt";
            this.DroneAlt.ReadOnly = true;
            this.DroneAlt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.FillWeight = 25F;
            this.Column1.HeaderText = "定位模式";
            this.Column1.MinimumWidth = 80;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // DroneList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.ClientSize = new System.Drawing.Size(338, 668);
            this.Controls.Add(this.dgv_droneData);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(0, 0);
            this.MinimizeBox = false;
            this.Name = "DroneList";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "飞机列表";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(140)))));
            this.TitleFont = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DroneList_FormClosing);
            this.Load += new System.EventHandler(this.DroneList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_droneData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIDataGridView dgv_droneData;
        private System.Windows.Forms.DataGridViewTextBoxColumn DroneCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn DroneState;
        private System.Windows.Forms.DataGridViewTextBoxColumn DroneAlt;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
    }
}