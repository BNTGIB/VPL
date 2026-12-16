namespace GUI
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
            label_HomeTittle = new Label();
            comboBox_dvt = new ComboBox();
            label_dvt = new Label();
            textBox_sl = new TextBox();
            textBox_dongia = new TextBox();
            label_sl = new Label();
            label_dongia = new Label();
            textBox_tensp = new TextBox();
            textBox_masp = new TextBox();
            label_tensp = new Label();
            label_masp = new Label();
            button_update = new Button();
            SuspendLayout();
            // 
            // label_HomeTittle
            // 
            label_HomeTittle.AutoSize = true;
            label_HomeTittle.BackColor = SystemColors.Control;
            label_HomeTittle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_HomeTittle.Location = new Point(174, 41);
            label_HomeTittle.Name = "label_HomeTittle";
            label_HomeTittle.Size = new Size(414, 46);
            label_HomeTittle.TabIndex = 9;
            label_HomeTittle.Text = "SPXXX - TEN SAN PHAM";
            // 
            // comboBox_dvt
            // 
            comboBox_dvt.FormattingEnabled = true;
            comboBox_dvt.Location = new Point(174, 397);
            comboBox_dvt.Name = "comboBox_dvt";
            comboBox_dvt.Size = new Size(182, 28);
            comboBox_dvt.TabIndex = 34;
            // 
            // label_dvt
            // 
            label_dvt.AutoSize = true;
            label_dvt.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label_dvt.Location = new Point(88, 393);
            label_dvt.Name = "label_dvt";
            label_dvt.Size = new Size(71, 28);
            label_dvt.TabIndex = 33;
            label_dvt.Text = "Đơn vị";
            label_dvt.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBox_sl
            // 
            textBox_sl.Location = new Point(174, 334);
            textBox_sl.Name = "textBox_sl";
            textBox_sl.Size = new Size(481, 27);
            textBox_sl.TabIndex = 32;
            // 
            // textBox_dongia
            // 
            textBox_dongia.Location = new Point(174, 269);
            textBox_dongia.Name = "textBox_dongia";
            textBox_dongia.Size = new Size(481, 27);
            textBox_dongia.TabIndex = 31;
            // 
            // label_sl
            // 
            label_sl.AutoSize = true;
            label_sl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label_sl.Location = new Point(67, 330);
            label_sl.Name = "label_sl";
            label_sl.Size = new Size(94, 28);
            label_sl.TabIndex = 30;
            label_sl.Text = "Số lượng";
            label_sl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label_dongia
            // 
            label_dongia.AutoSize = true;
            label_dongia.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label_dongia.Location = new Point(77, 265);
            label_dongia.Name = "label_dongia";
            label_dongia.Size = new Size(83, 28);
            label_dongia.TabIndex = 29;
            label_dongia.Text = "Đơn giá";
            label_dongia.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBox_tensp
            // 
            textBox_tensp.Location = new Point(174, 207);
            textBox_tensp.Name = "textBox_tensp";
            textBox_tensp.Size = new Size(481, 27);
            textBox_tensp.TabIndex = 28;
            // 
            // textBox_masp
            // 
            textBox_masp.Location = new Point(174, 144);
            textBox_masp.Name = "textBox_masp";
            textBox_masp.Size = new Size(481, 27);
            textBox_masp.TabIndex = 27;
            // 
            // label_tensp
            // 
            label_tensp.AutoSize = true;
            label_tensp.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label_tensp.Location = new Point(27, 203);
            label_tensp.Name = "label_tensp";
            label_tensp.Size = new Size(141, 28);
            label_tensp.TabIndex = 26;
            label_tensp.Text = "Tên Sản Phẩm";
            label_tensp.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label_masp
            // 
            label_masp.AutoSize = true;
            label_masp.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label_masp.Location = new Point(32, 142);
            label_masp.Name = "label_masp";
            label_masp.Size = new Size(135, 28);
            label_masp.TabIndex = 25;
            label_masp.Text = "Mã sản phẩm";
            label_masp.TextAlign = ContentAlignment.MiddleRight;
            // 
            // button_update
            // 
            button_update.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            button_update.Location = new Point(282, 457);
            button_update.Name = "button_update";
            button_update.Size = new Size(164, 59);
            button_update.TabIndex = 35;
            button_update.Text = "Cập Nhật";
            button_update.UseVisualStyleBackColor = true;
            button_update.Click += button_update_Click;
            // 
            // Detail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(741, 548);
            Controls.Add(button_update);
            Controls.Add(comboBox_dvt);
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
            Name = "Detail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Detail";
            Load += Detail_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_HomeTittle;
        private ComboBox comboBox_dvt;
        private Label label_dvt;
        private TextBox textBox_sl;
        private TextBox textBox_dongia;
        private Label label_sl;
        private Label label_dongia;
        private TextBox textBox_tensp;
        private TextBox textBox_masp;
        private Label label_tensp;
        private Label label_masp;
        private Button button_update;
    }
}