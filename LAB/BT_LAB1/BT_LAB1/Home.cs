using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace BT_LAB1
{
    public partial class Home : Form
    {
        //SELECT_ITEM
        private bool selectItem(string text)
        {
            try
            {
                DataTable dt = QuanlySanpham.SelectItem(text);
                if (dt.Rows.Count > 0)
                {
                    DGB_sanpham.DataSource = dt;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.ToString(), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
        //LOCK_TEXT_BOX
        private void Lock_TextBox()
        {
            TB_ID.ReadOnly = true;
            TB_Name.ReadOnly = true;
            TB_Price.ReadOnly = true;
            TB_SL.ReadOnly = true;
            TB_DVT.ReadOnly = true;
            TB_DVT.Visible = true;
        }
        //CLEAR_TEXT_BOX
        private void Clear_TextBox()
        {
            TB_ID.Text = "";
            TB_Name.Text = "";
            TB_Price.Text = "";
            TB_SL.Text = "";
            TB_DVT.Text = "";
            TB_DVT.Text = "";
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

        //  LOAD
        private void loadGrid()
        {
            try
            {
                DGB_sanpham.DataSource = null;
                DGB_sanpham.DataSource = QuanlySanpham.GetAll();
                DGB_sanpham.ClearSelection();
            }
            
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.ToString(), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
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
        //ADD
        private void BTN_add_Click(object sender, EventArgs e)
        {
            if (isEdit) return;
            if (!isAdding)
            {
                MessageBox.Show("Nhập thông tin sản phẩm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                isAdding = true;
                LockAllButtonExcept(BTN_add);
                TB_Name.ReadOnly = false;
                TB_Price.ReadOnly = false;
                TB_SL.ReadOnly = false;
                TB_DVT.Visible = false;

                TB_ID.Text = QuanlySanpham.NewID();
                TB_Name.Text = TB_Price.Text = TB_SL.Text = "";
                BTN_add.BackColor = SystemColors.ActiveCaption;
            }
            else
            {
                TB_DVT.Text = comboBox_dvt.SelectedItem.ToString();
                int cout_Null = 0;
                if (TB_Name.Text == "") cout_Null++;
                if (TB_Price.Text == "") cout_Null++;
                if (TB_SL.Text == "") cout_Null++;

                if (cout_Null < 3 && cout_Null > 0)
                {
                    MessageBox.Show("Vui lòng nhập đủ thông tin!", "Thông báo!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (cout_Null <= 0)
                {
                    try
                    {
                        bool executeSuccess = QuanlySanpham.AddItem(new SanPham
                        {
                            MaSP = TB_ID.Text.Trim(),
                            TenSP = TB_Name.Text,
                            DonGia = TB_Price.Text,
                            SL = Convert.ToInt32(TB_SL.Text.Trim()),
                            DVT = comboBox_dvt.SelectedItem.ToString()
                        });

                        if (executeSuccess)
                            MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Thêm sản phẩm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        loadGrid();
                        Lock_TextBox();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.ToString(), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                Lock_TextBox();
                isAdding = false;
                UnLockAllButton();
                BTN_add.BackColor = Color.White;
            }
        }
        //DELETE
        private void DeleteItem(string ID)
        {
            try
            {
                bool executeSuccess = QuanlySanpham.DeleteItem(ID);
                if (executeSuccess)
                {
                    MessageBox.Show("Xoá sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clear_TextBox();
                }
                else
                    MessageBox.Show("Xoá sản phẩm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.ToString(), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        //DELETE_CLICK
        private void BTN_delete_Click(object sender, EventArgs e)
        {
            if (DGB_sanpham.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in DGB_sanpham.SelectedRows)
                {
                    DeleteItem(row.Cells[0].Value.ToString());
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
                MessageBox.Show("Nhập thông tin muốn thay đổi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                isEdit = true;
                LockAllButtonExcept(BTN_Change);
                TB_Name.ReadOnly = false;
                TB_Price.ReadOnly = false;
                TB_SL.ReadOnly = false;
                TB_DVT.Visible = false;
                BTN_Change.BackColor = SystemColors.ActiveCaption;
            }
            else
            {
                TB_DVT.Text = comboBox_dvt.SelectedItem!.ToString();
                int cout_Null = 0;
                if (TB_Name.Text == "") cout_Null++;
                if (TB_Price.Text == "") cout_Null++;
                if (TB_SL.Text == "") cout_Null++;

                if (cout_Null > 0)
                {
                    MessageBox.Show("Vui lòng không để trống thông tin!", "Thông báo!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    try
                    {
                        bool executeSuccess = QuanlySanpham.UpdateItem(new SanPham
                        {
                            MaSP = TB_ID.Text.Trim(),
                            TenSP = TB_Name.Text,
                            DonGia = TB_Price.Text,
                            SL = Convert.ToInt32(TB_SL.Text.Trim()),
                            DVT = comboBox_dvt.SelectedItem.ToString()
                        });
                        if (executeSuccess)
                            MessageBox.Show("Sửa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Sửa sản phẩm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadGrid();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.ToString(), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                if (selectItem(TB_find.Text))
                {
                    MessageBox.Show("Đã tìm thấy sản phẩm " + TB_find.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm: " + TB_find.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                TB_DVT.Text = row.Cells["DVT"].Value.ToString();
                comboBox_dvt.SelectedItem = row.Cells["DVT"].Value.ToString();
            }
        }
    }
}
