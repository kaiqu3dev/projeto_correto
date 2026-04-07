namespace WinFormsApp2
{
    partial class PaginaDeLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaginaDeLogin));
            label2 = new Label();
            btnEsqueciSenha = new Button();
            btnCadastrar = new Button();
            lblEsqueciSenha = new Label();
            label3 = new Label();
            txtSenha = new TextBox();
            panelTransparente1 = new teste_de_designe.PanelTransparente();
            btnLogin = new Button();
            txtLogin = new TextBox();
            pictureBox1 = new PictureBox();
            panelTransparente1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(11, 65);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 6;
            label2.Text = "Senha";
            // 
            // btnEsqueciSenha
            // 
            btnEsqueciSenha.ForeColor = Color.Black;
            btnEsqueciSenha.Location = new Point(36, 156);
            btnEsqueciSenha.Name = "btnEsqueciSenha";
            btnEsqueciSenha.Size = new Size(143, 23);
            btnEsqueciSenha.TabIndex = 2;
            btnEsqueciSenha.Text = "Esqueci minha senha";
            btnEsqueciSenha.UseVisualStyleBackColor = true;
            // 
            // btnCadastrar
            // 
            btnCadastrar.ForeColor = Color.Black;
            btnCadastrar.Location = new Point(136, 192);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // lblEsqueciSenha
            // 
            lblEsqueciSenha.AutoSize = true;
            lblEsqueciSenha.ForeColor = Color.Black;
            lblEsqueciSenha.Location = new Point(11, 196);
            lblEsqueciSenha.Name = "lblEsqueciSenha";
            lblEsqueciSenha.Size = new Size(121, 15);
            lblEsqueciSenha.TabIndex = 5;
            lblEsqueciSenha.Text = "Não tem uma conta ?";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(11, 13);
            label3.Name = "label3";
            label3.Size = new Size(37, 15);
            label3.TabIndex = 7;
            label3.Text = "Login";
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(11, 83);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(166, 23);
            txtSenha.TabIndex = 1;
            // 
            // panelTransparente1
            // 
            panelTransparente1.BackColor = Color.FromArgb(80, 180, 230, 200);
            panelTransparente1.Controls.Add(btnLogin);
            panelTransparente1.Controls.Add(txtLogin);
            panelTransparente1.Controls.Add(btnEsqueciSenha);
            panelTransparente1.Controls.Add(label3);
            panelTransparente1.Controls.Add(lblEsqueciSenha);
            panelTransparente1.Controls.Add(btnCadastrar);
            panelTransparente1.Controls.Add(label2);
            panelTransparente1.Controls.Add(txtSenha);
            panelTransparente1.Location = new Point(73, 307);
            panelTransparente1.Name = "panelTransparente1";
            panelTransparente1.Size = new Size(214, 224);
            panelTransparente1.TabIndex = 8;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(70, 112);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(11, 31);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(166, 23);
            txtLogin.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(363, 595);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // PaginaDeLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(363, 595);
            Controls.Add(panelTransparente1);
            Controls.Add(pictureBox1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PaginaDeLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panelTransparente1.ResumeLayout(false);
            panelTransparente1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label2;
        private Label label3;
        private TextBox txtSenha;
        private Button btnEsqueciSenha;
        private Button btnCadastrar;
        private Label lblEsqueciSenha;
        private teste_de_designe.PanelTransparente panelTransparente1;
        private Button btnLogin;
        private TextBox txtLogin;
        private PictureBox pictureBox1;
    }
}
