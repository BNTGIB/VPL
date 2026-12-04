using Microsoft.Data.SqlClient;

namespace TodoList
{
    public partial class Form1 : Form
    {
        List<ToDo> TDList = new List<ToDo>();

        
        public void Load()
        {
            TDList = SqlHelper.GettAll();
            dataGridView1.DataSource = TDList;
        }
        public Form1()
        {
            InitializeComponent();
            Load();

        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Kiểm tra đúng cột STT (thay "STT" bằng Name thực tế của cột trong Designer)
            if (dataGridView1.Columns[e.ColumnIndex].Name == "stt" && e.RowIndex >= 0)
            {
                // Không đánh số cho dòng trống dùng để nhập mới ở cuối bảng (nếu có)
                if (!dataGridView1.Rows[e.RowIndex].IsNewRow)
                {
                    e.Value = (e.RowIndex + 1).ToString();
                    e.FormattingApplied = true;
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textBox_tittle_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_description_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
