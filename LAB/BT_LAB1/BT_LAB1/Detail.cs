using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BLL;

namespace BT_LAB1
{
    public partial class Detail : Form
    {
        string CurrentID;
        bool IsUpdate = false;
        public Detail(string id)
        {
            InitializeComponent();
            CurrentID = id;

        }
        //ShowMessage
        private void ShowInfomation(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        //LOCK_TEXT_BOX
        private void Lock_TextBox()
        {
            textBox_MaSP.ReadOnly = true;
            textBox_TenSP.ReadOnly = true;
            textBox_DonGia.ReadOnly = true;
            textBox_SL.ReadOnly = true;
            comboBox_DVT.Enabled = false;
        }
        private void UnLock_TextBox()
        {
            textBox_TenSP.ReadOnly = false;
            textBox_DonGia.ReadOnly = false;
            textBox_SL.ReadOnly = false;
            comboBox_DVT.Enabled = true;
        }

        private void Detail_Load(object sender, EventArgs e)
        {
            string[] list_dvt = { "Thùng", "Hộp", "Túi", "Chai", "Cái" };
            comboBox_DVT.DataSource = list_dvt;

            LoadItem();
            Lock_TextBox();
        }
        //LOAD
        private void LoadItem()
        {
            DataTable dt = SanPhamBLL.FindItem(CurrentID, out string err);
            if (err != "")
            {
                ShowWarning(err);
                return;
            }

            textBox_MaSP.Text = dt.Rows[0][0].ToString();
            textBox_TenSP.Text = dt.Rows[0][1].ToString();
            textBox_DonGia.Text = dt.Rows[0][2].ToString();
            textBox_SL.Text = dt.Rows[0][3].ToString();
            comboBox_DVT.SelectedItem = dt.Rows[0][4].ToString();

            label_BIGTITLE.Text = textBox_MaSP.Text + " - " + textBox_TenSP.Text;
        }
        //UPDATE
        private void BTN_Change_Click(object sender, EventArgs e)
        {
            if (!IsUpdate)
            {
                IsUpdate = true;
                ShowInfomation("Nhập thông tin muốn sửa!");
                UnLock_TextBox();
                
            }
            else
            {
                bool success = SanPhamBLL.UpdateItem(textBox_MaSP.Text, textBox_TenSP.Text, textBox_DonGia.Text, textBox_SL.Text, comboBox_DVT.SelectedItem.ToString(), out string err);

                if (success)
                {
                    ShowInfomation(err);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(err))
                    {
                        ShowWarning(err);
                        return;
                    }
                }
                IsUpdate = false;
                LoadItem();
                Lock_TextBox();
            }
        }
    }
}
