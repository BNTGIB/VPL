namespace GUI
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        //MessageBoxShow
        private void ShowInfomation(string message)
        {
            MessageBox.Show(message,"Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void button_login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_username.Text)) return;
            if (string.IsNullOrWhiteSpace(textBox_password.Text))
            {
                ShowInfomation("Vui lòng không để trong mật khẩu");
                return;
            }
            if (textBox_username.Text != "admin")
            {
                ShowInfomation("Tên đăng nhập không chính xác");
                return;
            }
            if (textBox_password.Text != "123456")
            {
                ShowInfomation("Mật khẩu không chính xác");
                return;
            }

            Home home = new Home();
            this.Hide();
            home.ShowDialog();
            this.Show();
        }
    }
}
