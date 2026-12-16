using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GUI
{
    public partial class Detail : Form
    {
        string currentId;
        bool isUpdating = false;
        Color defaultcolor = SystemColors.Control;
        Color activecolor = SystemColors.ActiveCaption;

        public Detail(string id)
        {
            InitializeComponent();
            currentId = id;
            lockAllTextBox();
        }
        //MessageBoxShow
        private void ShowInfomation(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        //TEXTBOX
        private void lockAllTextBox()
        {
            textBox_masp.ReadOnly = true;
            textBox_tensp.ReadOnly = true;
            textBox_dongia.ReadOnly = true;
            textBox_sl.ReadOnly = true;
            comboBox_dvt.Enabled = false;
        }
        private void UnlockAllTextBox()
        {
            textBox_tensp.ReadOnly = false;
            textBox_dongia.ReadOnly = false;
            textBox_sl.ReadOnly = false;
            comboBox_dvt.Enabled = true;
        }
        private void Detail_Load(object sender, EventArgs e)
        {
            string[] dvt = { "Cái", "Túi", "Thùng", "Chai", "Hộp" };
            comboBox_dvt.DataSource = null;
            comboBox_dvt.DataSource = dvt;

            LoadItem();
            
            
        }
        //LoadItem
        private void LoadItem()
        {
            DataTable dt = QuanLyBLL.FindItem(currentId, out string err);
            if (err != "")
            {
                ShowWarning(err);
            }
            else
            {
                label_HomeTittle.Text = dt.Rows[0][0].ToString() + " - " + dt.Rows[0][1].ToString();

                textBox_masp.Text = dt.Rows[0][0].ToString();
                textBox_tensp.Text = dt.Rows[0][1].ToString();
                textBox_dongia.Text = dt.Rows[0][2].ToString();
                textBox_sl.Text = dt.Rows[0][3].ToString();
                comboBox_dvt.SelectedItem = dt.Rows[0][4].ToString();
            }
        }
        private void button_update_Click(object sender, EventArgs e)
        {

            if (!isUpdating)
            {
                ShowInfomation("Nhập thông tin muốn thay đổi!");
                UnlockAllTextBox();
                button_update.Enabled = true;
                button_update.BackColor = activecolor;
                isUpdating = true;
            }
            else
            {
                bool ok = QuanLyBLL.UpdateItem(textBox_masp.Text, textBox_tensp.Text, textBox_dongia.Text, textBox_sl.Text, comboBox_dvt.SelectedItem.ToString(), out string err);
                if (ok)
                {
                    if (err != "")
                        ShowInfomation(err);
                }
                else
                {
                    ShowWarning(err);
                }
                lockAllTextBox();
                button_update.BackColor = defaultcolor;
                isUpdating = false;
                LoadItem();
            }
        }
    }
}
