namespace RebecaRodriguesDoulaeFuroHumanizado
{
    partial class Admin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            textBox1 = new TextBox();
            Nome = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            Telefone = new DataGridViewTextBoxColumn();
            CPF = new DataGridViewTextBoxColumn();
            Doula = new DataGridViewTextBoxColumn();
            Furo = new DataGridViewTextBoxColumn();
            Forma_de_Pagamento = new DataGridViewTextBoxColumn();
            Data_Agendamento = new DataGridViewTextBoxColumn();
            Valor_total = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Nome, Email, Telefone, CPF, Doula, Furo, Forma_de_Pagamento, Data_Agendamento, Valor_total, Status });
            dataGridView1.Location = new Point(22, 113);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1098, 433);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(486, 84);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(832, 583);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 2;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(455, 570);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 3;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(72, 570);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 4;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(291, 38);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(497, 23);
            textBox1.TabIndex = 5;
            // 
            // Nome
            // 
            Nome.HeaderText = "Nome";
            Nome.Name = "Nome";
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.Name = "Email";
            // 
            // Telefone
            // 
            Telefone.HeaderText = "Telefone";
            Telefone.Name = "Telefone";
            // 
            // CPF
            // 
            CPF.HeaderText = "CPF";
            CPF.Name = "CPF";
            // 
            // Doula
            // 
            Doula.HeaderText = "Doula";
            Doula.Name = "Doula";
            // 
            // Furo
            // 
            Furo.HeaderText = "Furo";
            Furo.Name = "Furo";
            // 
            // Forma_de_Pagamento
            // 
            Forma_de_Pagamento.HeaderText = "Forma_de_Pagamento";
            Forma_de_Pagamento.Name = "Forma_de_Pagamento";
            // 
            // Data_Agendamento
            // 
            Data_Agendamento.HeaderText = "Data_Agendamento";
            Data_Agendamento.Name = "Data_Agendamento";
            // 
            // Valor_total
            // 
            Valor_total.HeaderText = "Valor_total";
            Valor_total.Name = "Valor_total";
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.Name = "Status";
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1119, 618);
            Controls.Add(textBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "Admin";
            Text = "Admin";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private DataGridViewTextBoxColumn Nome;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn Telefone;
        private DataGridViewTextBoxColumn CPF;
        private DataGridViewTextBoxColumn Doula;
        private DataGridViewTextBoxColumn Furo;
        private DataGridViewTextBoxColumn Forma_de_Pagamento;
        private DataGridViewTextBoxColumn Data_Agendamento;
        private DataGridViewTextBoxColumn Valor_total;
        private DataGridViewTextBoxColumn Status;
        private TextBox textBox1;
    }
}