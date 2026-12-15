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
    }
}
