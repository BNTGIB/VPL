using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using BLL;

namespace BT_LAB1
{
    public partial class Home : Form
    {
        //ShowMessage
        private void ShowInfomation(string message)
        {
            MessageBox.Show(message,"Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        //LOCK_TEXT_BOX
        private void Lock_TextBox()
        {
            TB_ID.ReadOnly = true;
            TB_Name.ReadOnly = true;
            TB_Price.ReadOnly = true;
            TB_SL.ReadOnly = true;
            comboBox_dvt.Enabled = false;
        }
        private void UnLock_TextBox()
        {
            TB_Name.ReadOnly = false;
            TB_Price.ReadOnly = false;
            TB_SL.ReadOnly = false;
            comboBox_dvt.Enabled = true;
        }

        //CLEAR_TEXT_BOX
        private void Clear_TextBox()
        {
            TB_ID.Text = "";
            TB_Name.Text = "";
            TB_Price.Text = "";
            TB_SL.Text = "";
        }
        //BUTTON
        private void LockAllButtonExcept(Button bt)
        {
            BTN_add.Enabled = false;
            BTN_Change.Enabled = false;
            BTN_delete.Enabled = false;
            BTN_find.Enabled = false;

            bt.Enabled = true;
        }
        private void UnLockAllButton()
        {
            BTN_add.Enabled = true;
            BTN_Change.Enabled = true;
            BTN_delete.Enabled = true;
            BTN_find.Enabled = true;
        }
        //
        bool isAdding = false;
        bool isEdit = false;

        public Home()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            DGB_sanpham.AutoGenerateColumns = false;
            string[] list_dvt = { "Thùng", "Hộp", "Túi", "Chai", "Cái" };
            comboBox_dvt.DataSource = list_dvt;

            loadGrid();
            Lock_TextBox();

        }
        //LOAD
        private void loadGrid()
        {
            DGB_sanpham.DataSource = null;
            DGB_sanpham.DataSource = SanPhamBLL.GetAll(out string err);
            DGB_sanpham.ClearSelection();
            if (err != "")
                ShowWarning(err);
        }
        //ADD
        private void BTN_add_Click(object sender, EventArgs e)
        {
            if (isEdit) return;
            if (!isAdding)
            {
                isAdding = true;
                ShowInfomation("Nhập thông tin sản phẩm mới!");
                LockAllButtonExcept(BTN_add);
                UnLock_TextBox();

                Clear_TextBox();
                TB_ID.Text = SanPhamBLL.NewID();
                BTN_add.BackColor = SystemColors.ActiveCaption;
            }
            else
            {
                bool success = SanPhamBLL.AddItem(TB_ID.Text, TB_Name.Text, TB_Price.Text, TB_SL.Text, comboBox_dvt.SelectedItem.ToString(), out string err);
                if (success)
                {
                    ShowInfomation(err);
                }
                else
                {
                    if (!string.IsNullOrEmpty(err))
                    {
                        ShowWarning(err);
                        return;
                    }
                }
                isAdding = false;
                Lock_TextBox();
                loadGrid();
                UnLockAllButton();
                BTN_add.BackColor = Color.White;
            }
        }
        //DELETE_CLICK
        private void BTN_delete_Click(object sender, EventArgs e)
        {
            if (DGB_sanpham.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in DGB_sanpham.SelectedRows)
                {
                    bool success = SanPhamBLL.DeleteItem(row.Cells["MaSP"].Value.ToString(), out string err);
                    if (success)
                    {
                        ShowInfomation(err);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(err))
                        {
                            ShowWarning(err);
                        }
                    }
                }
                loadGrid();
            }
        }

        //CHANGE
        private void BTN_Change_Click(object sender, EventArgs e)
        {
            if (DGB_sanpham.SelectedRows.Count == 0 || isAdding) return;

            if (!isEdit)
            {
                MessageBox.Show("Nhập thông tin muốn sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                isEdit = true;
                LockAllButtonExcept(BTN_Change);
                UnLock_TextBox();
                BTN_Change.BackColor = SystemColors.ActiveCaption;
            }
            else
            {
                bool success = SanPhamBLL.UpdateItem(TB_ID.Text, TB_Name.Text, TB_Price.Text, TB_SL.Text, comboBox_dvt.SelectedItem.ToString(), out string err);
                if (success)
                {
                    ShowInfomation(err);
                }
                else
                {
                    if (!string.IsNullOrEmpty(err))
                    {
                        ShowWarning(err);
                    }
                }
                Lock_TextBox();
                UnLockAllButton();
                isEdit = false;
                BTN_Change.BackColor = Color.White;
            }
        }
        //FIND
        private void BNT_find_Click(object sender, EventArgs e)
        {
            if (TB_find.Text != "")
            {
                DGB_sanpham.DataSource = null;
                DGB_sanpham.DataSource = SanPhamBLL.FindItem(TB_find.Text, out string err);
                DGB_sanpham.ClearSelection();
                if (err != "")
                {
                    ShowWarning(err);
                    loadGrid();
                }     
            }
        }
        private void TB_find_TextChanged(object sender, EventArgs e)
        {
            if (TB_find.Text == "")
            {
                loadGrid();
            }
        }

        private void DGB_sanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !isEdit && !isAdding)
            {
                DataGridViewRow row = DGB_sanpham.Rows[e.RowIndex];

                TB_ID.Text = row.Cells["MaSP"].Value.ToString();
                TB_Name.Text = row.Cells["TenSP"].Value.ToString();
                TB_Price.Text = row.Cells["DonGia"].Value.ToString();
                TB_SL.Text = row.Cells["SL"].Value.ToString();
                comboBox_dvt.SelectedItem = row.Cells["DVT"].Value.ToString();
            }
        }

        private void BTN_Detail_Click(object sender, EventArgs e)
        {
            if (DGB_sanpham.SelectedRows.Count > 0)
            {
                Detail detail = new Detail(DGB_sanpham.SelectedRows[0]);
                Hide();
                detail.ShowDialog();
                Show();
                loadGrid();
            }
        }
    }
}
