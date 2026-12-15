using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BT_LAB1
{
    public partial class Detail : Form
    {
        SanPham SP;
        bool IsUpdate = false;
        public Detail(DataGridViewRow row)
        {
            InitializeComponent();
            SP = new SanPham()
            {
                MaSP = row.Cells[0].Value.ToString(),
                TenSP = row.Cells[1].Value.ToString(),
                DonGia = row.Cells[2].Value.ToString(),
                SL = Convert.ToInt32(row.Cells[3].Value.ToString()),
                DVT = row.Cells[4].Value.ToString()
            };

        }
        //LoadItem
        private void LoadItem()
        {
            DataTable dt = QuanlySanpham.SelectItem(SP.MaSP);

            textBox_MaSP.Text = dt.Rows[0][0].ToString();
            textBox_TenSP.Text = dt.Rows[0][1].ToString();
            textBox_DonGia.Text = dt.Rows[0][2].ToString();
            textBox_SL.Text = dt.Rows[0][3].ToString();
            comboBox_DVT.SelectedItem = dt.Rows[0][4].ToString();

            label_BIGTITLE.Text = textBox_MaSP.Text + " - " + textBox_TenSP.Text;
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

        private void BTN_Change_Click(object sender, EventArgs e)
        {
            if (IsUpdate)
            {
                int cout_Null = 0;
                if (textBox_TenSP.Text == "") cout_Null++;
                if (textBox_DonGia.Text == "") cout_Null++;
                if (textBox_SL.Text == "") cout_Null++;

                if (cout_Null > 0)
                {
                    MessageBox.Show("Vui lòng không để trống thông tin!", "Thông báo!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    try
                    {
                        SP = new SanPham
                        {
                            MaSP = textBox_MaSP.Text,
                            TenSP = textBox_TenSP.Text.Trim(),
                            DonGia = textBox_DonGia.Text.Trim(),
                            SL = Convert.ToInt32(textBox_SL.Text.Trim()),
                            DVT = comboBox_DVT.SelectedItem.ToString()
                        };
                        bool executeSuccess = QuanlySanpham.UpdateItem(SP);
                        if (executeSuccess)
                            MessageBox.Show("Sửa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Sửa sản phẩm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadItem();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.ToString(), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                Lock_TextBox();
                IsUpdate = false;
            }
            else
            {
                MessageBox.Show("Nhập thông tin muốn sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                IsUpdate = true;
                UnLock_TextBox();
            }
        }
    }
}
