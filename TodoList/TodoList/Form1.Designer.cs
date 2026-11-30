namespace TodoList
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ToDoList_label = new Label();
            dataGridView1 = new DataGridView();
            textBox_description = new TextBox();
            label2 = new Label();
            button1 = new Button();
            label1 = new Label();
            textBox_tittle = new TextBox();
            textBox_stt = new TextBox();
            label3 = new Label();
            STT = new DataGridViewTextBoxColumn();
            Tittle = new DataGridViewTextBoxColumn();
            Description = new DataGridViewTextBoxColumn();
            Done = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // ToDoList_label
            // 
            ToDoList_label.AutoSize = true;
            ToDoList_label.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ToDoList_label.Location = new Point(357, 9);
            ToDoList_label.Name = "ToDoList_label";
            ToDoList_label.Size = new Size(205, 60);
            ToDoList_label.TabIndex = 0;
            ToDoList_label.Text = "ToDoList";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { STT, Tittle, Description, Done });
            dataGridView1.Location = new Point(12, 284);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(901, 426);
            dataGridView1.TabIndex = 1;
            // 
            // textBox_description
            // 
            textBox_description.Location = new Point(190, 156);
            textBox_description.MinimumSize = new Size(100, 100);
            textBox_description.Name = "textBox_description";
            textBox_description.Size = new Size(297, 100);
            textBox_description.TabIndex = 3;
            textBox_description.TextChanged += textBox_description_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(63, 156);
            label2.Name = "label2";
            label2.Size = new Size(126, 28);
            label2.TabIndex = 5;
            label2.Text = "Description:";
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(563, 166);
            button1.Name = "button1";
            button1.Size = new Size(208, 77);
            button1.TabIndex = 6;
            button1.Text = "Add ToDo";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(121, 100);
            label1.Name = "label1";
            label1.Size = new Size(68, 28);
            label1.TabIndex = 2;
            label1.Text = "Tittle:";
            // 
            // textBox_tittle
            // 
            textBox_tittle.Location = new Point(190, 100);
            textBox_tittle.Name = "textBox_tittle";
            textBox_tittle.Size = new Size(297, 27);
            textBox_tittle.TabIndex = 4;
            textBox_tittle.TextChanged += textBox_tittle_TextChanged;
            // 
            // textBox_stt
            // 
            textBox_stt.Enabled = false;
            textBox_stt.Location = new Point(596, 100);
            textBox_stt.Name = "textBox_stt";
            textBox_stt.Size = new Size(175, 27);
            textBox_stt.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(543, 100);
            label3.Name = "label3";
            label3.Size = new Size(52, 28);
            label3.TabIndex = 7;
            label3.Text = "STT:";
            // 
            // STT
            // 
            STT.FillWeight = 50F;
            STT.HeaderText = "STT";
            STT.MinimumWidth = 6;
            STT.Name = "STT";
            STT.ReadOnly = true;
            STT.Width = 50;
            // 
            // Tittle
            // 
            Tittle.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Tittle.HeaderText = "Tittle";
            Tittle.MinimumWidth = 6;
            Tittle.Name = "Tittle";
            Tittle.ReadOnly = true;
            Tittle.Width = 250;
            // 
            // Description
            // 
            Description.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Description.HeaderText = "Description";
            Description.MinimumWidth = 6;
            Description.Name = "Description";
            Description.ReadOnly = true;
            // 
            // Done
            // 
            Done.HeaderText = "Done";
            Done.MinimumWidth = 6;
            Done.Name = "Done";
            Done.ReadOnly = true;
            Done.Width = 80;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(925, 722);
            Controls.Add(textBox_stt);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(textBox_tittle);
            Controls.Add(textBox_description);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(ToDoList_label);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ToDoList_label;
        private DataGridView dataGridView1;
        private TextBox textBox_description;
        private Label label2;
        private Button button1;
        private Label label1;
        private TextBox textBox_tittle;
        private TextBox textBox_stt;
        private Label label3;
        private DataGridViewTextBoxColumn STT;
        private DataGridViewTextBoxColumn Tittle;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewCheckBoxColumn Done;
    }
}
