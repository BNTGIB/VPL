namespace GUI
{
    partial class Home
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            textBox_tensp = new TextBox();
            textBox_masp = new TextBox();
            label_tensp = new Label();
            label_masp = new Label();
            label_HomeTittle = new Label();
            textBox_sl = new TextBox();
            textBox_dongia = new TextBox();
            label_sl = new Label();
            label_dongia = new Label();
            label_dvt = new Label();
            dataGridView_Sanpham = new DataGridView();
            MaSP = new DataGridViewTextBoxColumn();
            TenSP = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            SL = new DataGridViewTextBoxColumn();
            DVT = new DataGridViewTextBoxColumn();
            comboBox_dvt = new ComboBox();
            button_additem = new Button();
            button_update = new Button();
            button_delete = new Button();
            button_find = new Button();
            textBox_find = new TextBox();
            button_detail = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Sanpham).BeginInit();
            SuspendLayout();
            // 
            // textBox_tensp
            // 
            textBox_tensp.Location = new Point(160, 166);
            textBox_tensp.Name = "textBox_tensp";
            textBox_tensp.Size = new Size(283, 27);
            textBox_tensp.TabIndex = 12;
            // 
            // textBox_masp
            // 
            textBox_masp.Location = new Point(160, 117);
            textBox_masp.Name = "textBox_masp";
            textBox_masp.Size = new Size(283, 27);
            textBox_masp.TabIndex = 11;
            // 
            // label_tensp
            // 
            label_tensp.AutoSize = true;
            label_tensp.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_tensp.Location = new Point(27, 168);
            label_tensp.Name = "label_tensp";
            label_tensp.Size = new Size(127, 25);
            label_tensp.TabIndex = 10;
            label_tensp.Text = "Tên Sản Phẩm";
            label_tensp.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label_masp
            // 
            label_masp.AutoSize = true;
            label_masp.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_masp.Location = new Point(32, 117);
            label_masp.Name = "label_masp";
            label_masp.Size = new Size(122, 25);
            label_masp.TabIndex = 9;
            label_masp.Text = "Mã sản phẩm";
            label_masp.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label_HomeTittle
            // 
            label_HomeTittle.AutoSize = true;
            label_HomeTittle.BackColor = SystemColors.Control;
            label_HomeTittle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_HomeTittle.Location = new Point(317, 32);
            label_HomeTittle.Name = "label_HomeTittle";
            label_HomeTittle.Size = new Size(309, 46);
            label_HomeTittle.TabIndex = 8;
            label_HomeTittle.Text = "Quản lý Sản phẩm";
            // 
            // textBox_sl
            // 
            textBox_sl.Location = new Point(587, 166);
            textBox_sl.Name = "textBox_sl";
            textBox_sl.Size = new Size(274, 27);
            textBox_sl.TabIndex = 16;
            // 
            // textBox_dongia
            // 
            textBox_dongia.Location = new Point(587, 117);
            textBox_dongia.Name = "textBox_dongia";
            textBox_dongia.Size = new Size(274, 27);
            textBox_dongia.TabIndex = 15;
            // 
            // label_sl
            // 
            label_sl.AutoSize = true;
            label_sl.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_sl.Location = new Point(494, 168);
            label_sl.Name = "label_sl";
            label_sl.Size = new Size(87, 25);
            label_sl.TabIndex = 14;
            label_sl.Text = "Số lượng";
            label_sl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label_dongia
            // 
            label_dongia.AutoSize = true;
            label_dongia.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_dongia.Location = new Point(504, 119);
            label_dongia.Name = "label_dongia";
            label_dongia.Size = new Size(77, 25);
            label_dongia.TabIndex = 13;
            label_dongia.Text = "Đơn giá";
            label_dongia.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label_dvt
            // 
            label_dvt.AutoSize = true;
            label_dvt.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_dvt.Location = new Point(88, 218);
            label_dvt.Name = "label_dvt";
            label_dvt.Size = new Size(66, 25);
            label_dvt.TabIndex = 17;
            label_dvt.Text = "Đơn vị";
            label_dvt.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dataGridView_Sanpham
            // 
            dataGridView_Sanpham.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView_Sanpham.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView_Sanpham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_Sanpham.Columns.AddRange(new DataGridViewColumn[] { MaSP, TenSP, DonGia, SL, DVT });
            dataGridView_Sanpham.EnableHeadersVisualStyles = false;
            dataGridView_Sanpham.Location = new Point(12, 319);
            dataGridView_Sanpham.Name = "dataGridView_Sanpham";
            dataGridView_Sanpham.RowHeadersVisible = false;
            dataGridView_Sanpham.RowHeadersWidth = 51;
            dataGridView_Sanpham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView_Sanpham.Size = new Size(923, 380);
            dataGridView_Sanpham.TabIndex = 23;
            dataGridView_Sanpham.CellClick += dataGridView_Sanpham_CellClick;
            // 
            // MaSP
            // 
            MaSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaSP.DataPropertyName = "MaSP";
            MaSP.FillWeight = 110F;
            MaSP.HeaderText = "Mã Sản Phẩm";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            MaSP.ReadOnly = true;
            // 
            // TenSP
            // 
            TenSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TenSP.DataPropertyName = "TenSP";
            TenSP.FillWeight = 200F;
            TenSP.HeaderText = "Tên Sản Phẩm";
            TenSP.MinimumWidth = 6;
            TenSP.Name = "TenSP";
            TenSP.ReadOnly = true;
            // 
            // DonGia
            // 
            DonGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DonGia.DataPropertyName = "DonGia";
            DonGia.FillWeight = 150F;
            DonGia.HeaderText = "Đơn Giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // SL
            // 
            SL.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            SL.DataPropertyName = "SL";
            SL.HeaderText = "Số lượng";
            SL.MinimumWidth = 6;
            SL.Name = "SL";
            SL.ReadOnly = true;
            // 
            // DVT
            // 
            DVT.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DVT.DataPropertyName = "DVT";
            DVT.FillWeight = 130F;
            DVT.HeaderText = "Đơn Vị Tính";
            DVT.MinimumWidth = 6;
            DVT.Name = "DVT";
            DVT.ReadOnly = true;
            // 
            // comboBox_dvt
            // 
            comboBox_dvt.FormattingEnabled = true;
            comboBox_dvt.Location = new Point(160, 219);
            comboBox_dvt.Name = "comboBox_dvt";
            comboBox_dvt.Size = new Size(182, 28);
            comboBox_dvt.TabIndex = 24;
            // 
            // button_additem
            // 
            button_additem.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_additem.Location = new Point(12, 268);
            button_additem.Name = "button_additem";
            button_additem.Size = new Size(103, 36);
            button_additem.TabIndex = 25;
            button_additem.Text = "Thêm";
            button_additem.UseVisualStyleBackColor = true;
            button_additem.Click += button_additem_Click;
            // 
            // button_update
            // 
            button_update.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_update.Location = new Point(121, 268);
            button_update.Name = "button_update";
            button_update.Size = new Size(103, 36);
            button_update.TabIndex = 26;
            button_update.Text = "Sửa";
            button_update.UseVisualStyleBackColor = true;
            button_update.Click += button_update_Click;
            // 
            // button_delete
            // 
            button_delete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_delete.Location = new Point(239, 268);
            button_delete.Name = "button_delete";
            button_delete.Size = new Size(103, 36);
            button_delete.TabIndex = 27;
            button_delete.Text = "Xoá";
            button_delete.UseVisualStyleBackColor = true;
            button_delete.Click += button_delete_Click;
            // 
            // button_find
            // 
            button_find.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_find.Location = new Point(716, 267);
            button_find.Name = "button_find";
            button_find.Size = new Size(103, 36);
            button_find.TabIndex = 28;
            button_find.Text = "Tìm";
            button_find.UseVisualStyleBackColor = true;
            button_find.Click += button_find_Click;
            // 
            // textBox_find
            // 
            textBox_find.Location = new Point(372, 275);
            textBox_find.Name = "textBox_find";
            textBox_find.Size = new Size(335, 27);
            textBox_find.TabIndex = 29;
            textBox_find.TextChanged += textBox_find_TextChanged;
            // 
            // button_detail
            // 
            button_detail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_detail.Location = new Point(832, 267);
            button_detail.Name = "button_detail";
            button_detail.Size = new Size(103, 36);
            button_detail.TabIndex = 30;
            button_detail.Text = "Chi Tiết";
            button_detail.UseVisualStyleBackColor = true;
            button_detail.Click += button_detail_Click;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 711);
            Controls.Add(button_detail);
            Controls.Add(textBox_find);
            Controls.Add(button_find);
            Controls.Add(button_delete);
            Controls.Add(button_update);
            Controls.Add(button_additem);
            Controls.Add(comboBox_dvt);
            Controls.Add(dataGridView_Sanpham);
            Controls.Add(label_dvt);
            Controls.Add(textBox_sl);
            Controls.Add(textBox_dongia);
            Controls.Add(label_sl);
            Controls.Add(label_dongia);
            Controls.Add(textBox_tensp);
            Controls.Add(textBox_masp);
            Controls.Add(label_tensp);
            Controls.Add(label_masp);
            Controls.Add(label_HomeTittle);
            Name = "Home";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            Load += Home_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_Sanpham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox_tensp;
        private TextBox textBox_masp;
        private Label label_tensp;
        private Label label_masp;
        private Label label_HomeTittle;
        private Button button_login;
        private TextBox textBox_sl;
        private TextBox textBox_dongia;
        private Label label_sl;
        private Label label_dongia;
        private Label label_dvt;
        private Button button1;
        private DataGridView dataGridView_Sanpham;
        private ComboBox comboBox_dvt;
        private Button button_additem;
        private Button button_update;
        private Button button_delete;
        private Button button_find;
        private TextBox textBox_find;
        private Button button_detail;
        private DataGridViewTextBoxColumn MaSP;
        private DataGridViewTextBoxColumn TenSP;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn SL;
        private DataGridViewTextBoxColumn DVT;
    }
}