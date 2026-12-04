using Microsoft.Data.SqlClient;

namespace TodoList
{
    public partial class Form1 : Form
    {
        List<ToDo> TDList = new List<ToDo>();


        public void LoadData()
        {
            TDList = SqlHelper.GettAll();
            dataGridView1.DataSource = TDList;
            dataGridView1.ClearSelection();

            textBox_tittle.Text  = string.Empty;
            textBox_description.Text = string.Empty;

            button_add.BackColor = textBox_tittle.Text != "" ? SystemColors.Highlight : Color.WhiteSmoke;
            button_delete.BackColor = dataGridView1.SelectedRows.Count > 0 ? Color.Brown : Color.WhiteSmoke;
        }
        public Form1()
        {
            InitializeComponent();
            LoadData();

        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "stt" && e.RowIndex >= 0)
            {
                if (!dataGridView1.Rows[e.RowIndex].IsNewRow)
                {
                    e.Value = (e.RowIndex + 1).ToString();
                    e.FormattingApplied = true;
                }
            }
        }

        private void textBox_tittle_TextChanged(object sender, EventArgs e)
        {
            button_add.Enabled = textBox_tittle.Text != "";
            button_add.BackColor = textBox_tittle.Text != "" ? SystemColors.Highlight : Color.WhiteSmoke;
        }

        private void textBox_description_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string stringCmd = """
                    DELETE FROM TodoList
                    WHERE ID = @id;
                    """;
                int n = SqlHelper.ExcuteNonQuery(stringCmd,
                    new SqlParameter { ParameterName = "@id", Value = dataGridView1.SelectedRows[0].Cells[1].Value?.ToString() });

                if (n <= 0)
                {
                    MessageBox.Show("Không xoá được!" + dataGridView1.SelectedRows[0].Cells[1].ToString());
                }
                LoadData();
            }
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            if (textBox_tittle.Text != "")
            {
                string stringCmd = """
                    INSERT INTO TodoList (Tittle, Descrip)
                    VALUES (@tittle, @descrip);
                    """;
                int n = SqlHelper.ExcuteNonQuery(stringCmd,
                    new SqlParameter { ParameterName = "@tittle", Value = textBox_tittle.Text },
                    new SqlParameter { ParameterName = "@descrip", Value = textBox_description.Text });

                if (n <= 0)
                {
                    MessageBox.Show("Không thêm được!");
                }
                LoadData();
            }
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            button_delete.Enabled = dataGridView1.SelectedRows.Count > 0;
            button_delete.BackColor = dataGridView1.SelectedRows.Count > 0 ? Color.Brown : Color.WhiteSmoke;
        }
    }
}
