namespace BT_LAB1
{
    partial class Detail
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
            label_Masp = new Label();
            label_TenSP = new Label();
            label_Dongia = new Label();
            label_SL = new Label();
            label_dvt = new Label();
            textBox_MaSP = new TextBox();
            textBox_TenSP = new TextBox();
            textBox_DonGia = new TextBox();
            textBox_SL = new TextBox();
            comboBox_DVT = new ComboBox();
            label_BIGTITLE = new Label();
            BTN_Change = new Button();
            LB_VND = new Label();
            SuspendLayout();
            // 
            // label_Masp
            // 
            label_Masp.AutoSize = true;
            label_Masp.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_Masp.Location = new Point(46, 120);
            label_Masp.Name = "label_Masp";
            label_Masp.Size = new Size(124, 25);
            label_Masp.TabIndex = 0;
            label_Masp.Text = "Mã Sản Phẩm";
            // 
            // label_TenSP
            // 
            label_TenSP.AutoSize = true;
            label_TenSP.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_TenSP.Location = new Point(46, 190);
            label_TenSP.Name = "label_TenSP";
            label_TenSP.Size = new Size(127, 25);
            label_TenSP.TabIndex = 1;
            label_TenSP.Text = "Tên Sản Phẩm";
            // 
            // label_Dongia
            // 
            label_Dongia.AutoSize = true;
            label_Dongia.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_Dongia.Location = new Point(46, 260);
            label_Dongia.Name = "label_Dongia";
            label_Dongia.Size = new Size(165, 25);
            label_Dongia.TabIndex = 2;
            label_Dongia.Text = "Đơn Giá Sản Phẩm";
            // 
            // label_SL
            // 
            label_SL.AutoSize = true;
            label_SL.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_SL.Location = new Point(46, 330);
            label_SL.Name = "label_SL";
            label_SL.Size = new Size(87, 25);
            label_SL.TabIndex = 3;
            label_SL.Text = "Số lượng";
            // 
            // label_dvt
            // 
            label_dvt.AutoSize = true;
            label_dvt.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_dvt.Location = new Point(46, 400);
            label_dvt.Name = "label_dvt";
            label_dvt.Size = new Size(104, 25);
            label_dvt.TabIndex = 4;
            label_dvt.Text = "Đơn vị tính";
            // 
            // textBox_MaSP
            // 
            textBox_MaSP.Location = new Point(223, 118);
            textBox_MaSP.Name = "textBox_MaSP";
            textBox_MaSP.Size = new Size(487, 27);
            textBox_MaSP.TabIndex = 5;
            // 
            // textBox_TenSP
            // 
            textBox_TenSP.Location = new Point(223, 191);
            textBox_TenSP.Name = "textBox_TenSP";
            textBox_TenSP.Size = new Size(487, 27);
            textBox_TenSP.TabIndex = 6;
            // 
            // textBox_DonGia
            // 
            textBox_DonGia.Location = new Point(223, 260);
            textBox_DonGia.Name = "textBox_DonGia";
            textBox_DonGia.Size = new Size(487, 27);
            textBox_DonGia.TabIndex = 7;
            // 
            // textBox_SL
            // 
            textBox_SL.Location = new Point(223, 328);
            textBox_SL.Name = "textBox_SL";
            textBox_SL.Size = new Size(487, 27);
            textBox_SL.TabIndex = 8;
            // 
            // comboBox_DVT
            // 
            comboBox_DVT.FormattingEnabled = true;
            comboBox_DVT.Location = new Point(223, 401);
            comboBox_DVT.Name = "comboBox_DVT";
            comboBox_DVT.Size = new Size(224, 28);
            comboBox_DVT.TabIndex = 9;
            // 
            // label_BIGTITLE
            // 
            label_BIGTITLE.Dock = DockStyle.Top;
            label_BIGTITLE.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_BIGTITLE.Location = new Point(0, 0);
            label_BIGTITLE.Name = "label_BIGTITLE";
            label_BIGTITLE.Size = new Size(754, 92);
            label_BIGTITLE.TabIndex = 10;
            label_BIGTITLE.Text = "SPXXX - NAMEofSP";
            label_BIGTITLE.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BTN_Change
            // 
            BTN_Change.BackColor = Color.White;
            BTN_Change.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            BTN_Change.Location = new Point(300, 470);
            BTN_Change.Margin = new Padding(0);
            BTN_Change.Name = "BTN_Change";
            BTN_Change.Size = new Size(154, 48);
            BTN_Change.TabIndex = 12;
            BTN_Change.Text = "Cập nhật";
            BTN_Change.UseVisualStyleBackColor = false;
            BTN_Change.Click += BTN_Change_Click;
            // 
            // LB_VND
            // 
            LB_VND.AutoSize = true;
            LB_VND.BackColor = Color.Transparent;
            LB_VND.Font = new Font("Segoe UI", 7.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            LB_VND.ForeColor = SystemColors.ControlText;
            LB_VND.Location = new Point(675, 266);
            LB_VND.Name = "LB_VND";
            LB_VND.Size = new Size(35, 17);
            LB_VND.TabIndex = 22;
            LB_VND.Text = "VND";
            // 
            // Detail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(754, 547);
            Controls.Add(LB_VND);
            Controls.Add(BTN_Change);
            Controls.Add(label_BIGTITLE);
            Controls.Add(comboBox_DVT);
            Controls.Add(textBox_SL);
            Controls.Add(textBox_DonGia);
            Controls.Add(textBox_TenSP);
            Controls.Add(textBox_MaSP);
            Controls.Add(label_dvt);
            Controls.Add(label_SL);
            Controls.Add(label_Dongia);
            Controls.Add(label_TenSP);
            Controls.Add(label_Masp);
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "Detail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chi Tiết Sản Phẩm";
            Load += Detail_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_Masp;
        private Label label_TenSP;
        private Label label_Dongia;
        private Label label_SL;
        private Label label_dvt;
        private TextBox textBox_MaSP;
        private TextBox textBox_TenSP;
        private TextBox textBox_DonGia;
        private TextBox textBox_SL;
        private ComboBox comboBox_DVT;
        private Label label_BIGTITLE;
        private Button BTN_Change;
        private Label LB_VND;
    }
}