namespace GUI
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button_login = new Button();
            label_LoginTittle = new Label();
            label_username = new Label();
            label_password = new Label();
            textBox_username = new TextBox();
            textBox_password = new TextBox();
            SuspendLayout();
            // 
            // button_login
            // 
            button_login.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_login.Location = new Point(174, 274);
            button_login.Name = "button_login";
            button_login.Size = new Size(129, 45);
            button_login.TabIndex = 0;
            button_login.Text = "Đăng Nhập";
            button_login.UseVisualStyleBackColor = true;
            button_login.Click += button_login_Click;
            // 
            // label_LoginTittle
            // 
            label_LoginTittle.AutoSize = true;
            label_LoginTittle.BackColor = SystemColors.Control;
            label_LoginTittle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_LoginTittle.Location = new Point(156, 41);
            label_LoginTittle.Name = "label_LoginTittle";
            label_LoginTittle.Size = new Size(166, 38);
            label_LoginTittle.TabIndex = 1;
            label_LoginTittle.Text = "Đăng Nhập";
            // 
            // label_username
            // 
            label_username.AutoSize = true;
            label_username.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_username.Location = new Point(4, 126);
            label_username.Name = "label_username";
            label_username.Size = new Size(139, 25);
            label_username.TabIndex = 2;
            label_username.Text = " Tên đăng nhập";
            // 
            // label_password
            // 
            label_password.AutoSize = true;
            label_password.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_password.Location = new Point(52, 201);
            label_password.Name = "label_password";
            label_password.Size = new Size(91, 25);
            label_password.TabIndex = 4;
            label_password.Text = "Mật Khẩu";
            // 
            // textBox_username
            // 
            textBox_username.Location = new Point(149, 127);
            textBox_username.Name = "textBox_username";
            textBox_username.Size = new Size(255, 27);
            textBox_username.TabIndex = 5;
            // 
            // textBox_password
            // 
            textBox_password.Location = new Point(149, 199);
            textBox_password.Name = "textBox_password";
            textBox_password.Size = new Size(255, 27);
            textBox_password.TabIndex = 6;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(476, 372);
            Controls.Add(textBox_password);
            Controls.Add(textBox_username);
            Controls.Add(label_password);
            Controls.Add(label_username);
            Controls.Add(label_LoginTittle);
            Controls.Add(button_login);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_login;
        private Label label_LoginTittle;
        private Label label_username;
        private Label label_password;
        private TextBox textBox_username;
        private TextBox textBox_password;
    }
}
