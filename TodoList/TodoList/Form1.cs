using Microsoft.Data.SqlClient;

namespace TodoList
{
    public partial class Form1 : Form
    {
        List<ToDo> TDList = new List<ToDo>();

        
        public void Load()
        {
            TDList.Add(new ToDo(1, "fuck", "black fat", false));
            dataGridView1 = new DataGridView();
            dataGridView1.DataSource = TDList;
        }
        public Form1()
        {
            InitializeComponent();
            Load();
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
