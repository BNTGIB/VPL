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
        List<SanPham> listSp = new List<SanPham>();
        //SELECT_ITEM
        private bool selectItem(string ID)
        {

            string queryCommand = """
                            SELECT MaSP, TenSP, SL, DonGia, DVT
                            FROM SANPHAM
                            WHERE
                                MaSP = @text OR
                                TenSP = @text
                            """;

            DataTable dt = SqlHelper.Query_Select(queryCommand, new SqlParameter { ParameterName = "@text", Value = ID.Trim() } ); 
            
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

        bool isAdding = false;
        bool isEdit = false;

        // int newest = 0;
        private string New_ID()
        {
            string query = """
        SELECT MAX(CAST(SUBSTRING(MaSP, 3, LEN(MaSP)) AS INT))
        FROM SANPHAM
        WHERE MaSP LIKE 'SP%' AND ISNUMERIC(SUBSTRING(MaSP, 3, LEN(MaSP))) = 1
        """;

            DataTable dt = SqlHelper.Query_Select(query);
            int maxNumber = 0;

            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                maxNumber = Convert.ToInt32(dt.Rows[0][0]);
            }

            int nextNumber = maxNumber + 1;
            return $"SP{nextNumber:D3}";
        }
        //  LOAD
        private void loadGrid()
        {
            string queryCommand = """
                SELECT MaSP, TenSP, SL, DonGia, DVT
                FROM SANPHAM
                """;

            DGB_sanpham.DataSource = null;
            DGB_sanpham.DataSource = SqlHelper.Query_Select(queryCommand);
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
                TB_Name.ReadOnly = false;
                TB_Price.ReadOnly = false;
                TB_SL.ReadOnly = false;
                TB_DVT.Visible = false;

                TB_ID.Text = New_ID();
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
                        string queryCommand = """
                            INSERT INTO SANPHAM (MaSP, TenSP, DonGia, SL, DVT)
                            VALUES
                                (@id, @TenSp, @DonGia, @Soluong, @dvt)
                            """;
                        int n = SqlHelper.Query_NonQuery(queryCommand,
                            new SqlParameter { ParameterName = "@id", Value = TB_ID.Text.Trim() },
                            new SqlParameter { ParameterName = "@TenSp", Value = TB_Name.Text.Trim() },
                            new SqlParameter { ParameterName = "@DonGia", Value = Convert.ToDecimal(TB_Price.Text.Trim()) },
                            new SqlParameter { ParameterName = "@Soluong", Value = Convert.ToInt64(TB_SL.Text) },
                            new SqlParameter { ParameterName = "@dvt", Value = comboBox_dvt.SelectedItem.ToString() }
                            );


                        if (n > 0)
                            MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Thêm sản phẩm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        loadGrid();
                        Lock_TextBox();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.ToString(), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                Lock_TextBox();
                isAdding = false;
                BTN_add.BackColor = SystemColors.Control;
            }
        }
        //DELETE
        private void DeleteItem(string ID)
        {
            listSp.RemoveAll(item => item.getMasp() == ID);
            string queryCommand = """
                            DELETE FROM SANPHAM
                            WHERE
                                MaSP = @id
                            """;
            int n = SqlHelper.Query_NonQuery(queryCommand,
                new SqlParameter { ParameterName = "@id", Value = ID.Trim() });
            if (n > 0)
            {
                MessageBox.Show("Xoá sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear_TextBox();
            }
            else
                MessageBox.Show("Xoá sản phẩm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        string queryCommand = """
                            UPDATE SANPHAM
                            SET
                                TenSP = @TenSp,
                                DonGia = @DonGia,
                                SL = @Soluong,
                                DVT = @dvt,
                            WHERE
                                MaSP = @id
                            """;
                        int n = SqlHelper.Query_NonQuery(queryCommand,
                            new SqlParameter { ParameterName = "@id", Value = TB_ID.Text.Trim() },
                            new SqlParameter { ParameterName = "@TenSp", Value = TB_Name.Text.Trim() },
                            new SqlParameter { ParameterName = "@DonGia", Value = Convert.ToDecimal(TB_Price.Text.Trim()) },
                            new SqlParameter { ParameterName = "@Soluong", Value = Convert.ToInt64(TB_SL.Text) },
                            new SqlParameter { ParameterName = "@dvt", Value = comboBox_dvt.SelectedItem.ToString() }
                            );


                        if (n > 0)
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
                isEdit = false;
                BTN_Change.BackColor = SystemColors.Control;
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
                LB_getID.Visible = true;
                loadGrid();
            }
            else
                LB_getID.Visible = false;
        }

        private void DGB_sanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !isEdit)
            {
                DataGridViewRow row = DGB_sanpham.Rows[e.RowIndex];

                if (!isAdding) 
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
