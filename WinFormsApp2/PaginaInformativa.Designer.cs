namespace WinFormsApp2
{
    partial class PaginaInformativa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaginaInformativa));
            richTextBox1 = new RichTextBox();
            richTextBox2 = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            btnPaginaInformativa_Agendar = new Button();
            btnPaginaInformativa_Sair = new Button();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = SystemColors.InactiveBorder;
            richTextBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(12, 29);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(330, 213);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // richTextBox2
            // 
            richTextBox2.BackColor = Color.White;
            richTextBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBox2.Location = new Point(12, 269);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(330, 248);
            richTextBox2.TabIndex = 1;
            richTextBox2.Text = resources.GetString("richTextBox2.Text");
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 8);
            label1.Name = "label1";
            label1.Size = new Size(45, 17);
            label1.TabIndex = 3;
            label1.Text = "Doula";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(13, 247);
            label2.Name = "label2";
            label2.Size = new Size(156, 17);
            label2.TabIndex = 5;
            label2.Text = "Perfuração Humanizado";
            // 
            // btnPaginaInformativa_Agendar
            // 
            btnPaginaInformativa_Agendar.BackColor = Color.Transparent;
            btnPaginaInformativa_Agendar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPaginaInformativa_Agendar.Location = new Point(267, 540);
            btnPaginaInformativa_Agendar.Name = "btnPaginaInformativa_Agendar";
            btnPaginaInformativa_Agendar.Size = new Size(75, 29);
            btnPaginaInformativa_Agendar.TabIndex = 6;
            btnPaginaInformativa_Agendar.Text = "Agendar";
            btnPaginaInformativa_Agendar.UseVisualStyleBackColor = false;
            btnPaginaInformativa_Agendar.Click += btnPaginaInformativa_Agendar_Click;
            // 
            // btnPaginaInformativa_Sair
            // 
            btnPaginaInformativa_Sair.BackColor = Color.Transparent;
            btnPaginaInformativa_Sair.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPaginaInformativa_Sair.Location = new Point(12, 540);
            btnPaginaInformativa_Sair.Name = "btnPaginaInformativa_Sair";
            btnPaginaInformativa_Sair.Size = new Size(75, 29);
            btnPaginaInformativa_Sair.TabIndex = 7;
            btnPaginaInformativa_Sair.Text = "Sair";
            btnPaginaInformativa_Sair.UseVisualStyleBackColor = false;
            btnPaginaInformativa_Sair.Click += btnPaginaInformativa_Sair_Click;
            // 
            // PaginaInformativa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(354, 595);
            Controls.Add(btnPaginaInformativa_Sair);
            Controls.Add(btnPaginaInformativa_Agendar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PaginaInformativa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pagina Informativa";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox1;
        private RichTextBox richTextBox2;
        private Label label1;
        private Label label2;
        private Button btnPaginaInformativa_Agendar;
        private Button btnPaginaInformativa_Sair;
    }
}