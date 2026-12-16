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
    public partial class Home : Form
    {
        bool isAding = false;
        bool isUpdating = false;
        Color defaultcolor = SystemColors.Control;
        Color activecolor = SystemColors.ActiveCaption;
        public Home()
        {
            InitializeComponent();
            UnlockAllButton();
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
        //BUTTON
        private void lockAllButton()
        {
            button_additem.Enabled = false;
            button_update.Enabled = false;
            button_delete.Enabled = false;
            button_find.Enabled = false;
            button_detail.Enabled = false;
        }
        private void UnlockAllButton()
        {
            button_additem.Enabled = true;
            button_update.Enabled = true;
            button_delete.Enabled = true;
            button_find.Enabled = true;
            button_detail.Enabled = true;
        }
        //TEXTBOX
        private void clearTextbox()
        {
            textBox_tensp.Text = "";
            textBox_dongia.Text = "";
            textBox_sl.Text = "";
        }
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

        private void Home_Load(object sender, EventArgs e)
        {
            string[] dvt = { "Cái", "Túi", "Thùng", "Chai", "Hộp" };
            comboBox_dvt.DataSource = null;
            comboBox_dvt.DataSource = dvt;

            loadGrid();
        }
        //Load
        private void loadGrid()
        {
            DataTable dt = QuanLyBLL.GetALl(out string err);
            if (err != "")
            {
                ShowWarning(err);
            }
            else
            {
                dataGridView_Sanpham.DataSource = dt;
                dataGridView_Sanpham.ClearSelection();
            }
        }
        private void button_additem_Click(object sender, EventArgs e)
        {
            if (!isAding)
            {
                ShowInfomation("Nhập thông tin sản phẩm mới!");
                lockAllButton();
                UnlockAllTextBox();
                button_additem.Enabled = true;
                button_additem.BackColor = activecolor;
                textBox_masp.Text = QuanLyBLL.NewID();
                clearTextbox();
                isAding = true;
            }
            else
            {
                bool ok = QuanLyBLL.AddItem(textBox_masp.Text, textBox_tensp.Text, textBox_dongia.Text, textBox_sl.Text, comboBox_dvt.SelectedItem.ToString(), out string err);
                if (ok)
                {
                    ShowInfomation(err);
                }
                else
                {
                    ShowWarning(err);
                }
                UnlockAllButton();
                lockAllTextBox();
                button_additem.BackColor = defaultcolor;
                isAding = false;
                loadGrid();
            }
        }

        private void button_update_Click(object sender, EventArgs e)
        {
            if (dataGridView_Sanpham.SelectedRows.Count <= 0) return;

            if (!isUpdating)
            {
                ShowInfomation("Nhập thông tin muốn thay đổi!");
                lockAllButton();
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
                UnlockAllButton();
                lockAllTextBox();
                button_update.BackColor = defaultcolor;
                isUpdating = false;
                loadGrid();
            }
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView_Sanpham.SelectedRows.Count > 0)
            {
                bool ok = QuanLyBLL.DeleteItem(textBox_masp.Text, out string err);
                if (ok)
                {
                    ShowInfomation(err);
                }
                else
                {
                    ShowWarning(err);
                }
                loadGrid();
            }
        }

        private void button_find_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox_find.Text))
            {
                DataTable dt = QuanLyBLL.FindItem(textBox_find.Text, out string err);
                if (err != "")
                    ShowWarning(err);
                else
                {
                    dataGridView_Sanpham.DataSource = dt;
                    dataGridView_Sanpham.ClearSelection();
                }
            }
        }

        private void button_detail_Click(object sender, EventArgs e)
        {
            if (dataGridView_Sanpham.SelectedRows.Count > 0)
            {
                Detail detail = new(textBox_masp.Text);
                detail.ShowDialog();
                loadGrid();
            }
        }
        private void textBox_find_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_find.Text))
            {
                loadGrid();
            }
        }

        private void dataGridView_Sanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView_Sanpham.SelectedRows.Count > 0 && !isAding && !isUpdating)
            {
                DataGridViewRow row = dataGridView_Sanpham.SelectedRows[0];
                textBox_masp.Text = row.Cells[0].Value.ToString();
                textBox_tensp.Text = row.Cells[1].Value.ToString();
                textBox_dongia.Text = row.Cells[2].Value.ToString();
                textBox_sl.Text = row.Cells[3].Value.ToString();
                comboBox_dvt.SelectedItem = row.Cells[4].Value.ToString();
            }
        }

        
    }
}
