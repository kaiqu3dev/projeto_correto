namespace WinFormsApp2
{
    partial class Pagina_De_Cadastro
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pagina_De_Cadastro));
            lblCadastro_Nome = new Label();
            btncadastro_Cadastrar = new Button();
            txtCadastro_Nome = new TextBox();
            cbbCadastro_Sexualidade = new ComboBox();
            lblCadastro_Sexo = new Label();
            lblCadastro_Idade = new Label();
            lblCadastro_Telefone = new Label();
            lblCadastro_CPF = new Label();
            lblCadastro_Naturalidade = new Label();
            lblCadastro_eCivil = new Label();
            lblCadastro_Email = new Label();
            lblCadastro_Endereco = new Label();
            lblCadastro_CEP = new Label();
            lblCadastro_Senha = new Label();
            lblCadastro_ConfirmarSenha = new Label();
            txtCadastro_Endereco = new TextBox();
            txtCadastro_Senha = new TextBox();
            txtCadastro_Email = new TextBox();
            txtCadastro_Idade = new TextBox();
            txtCadastro_ConfirmarSenha = new TextBox();
            cbbCadastro_eCivil = new ComboBox();
            mskCadastro_Telefone = new MaskedTextBox();
            mskCadastro_CPF = new MaskedTextBox();
            btnCadastro_Sair = new Button();
            btnCadastro_LimparTudo = new Button();
            cbbCadastro_Naturalidade = new ComboBox();
            mskCadastro_CEP = new MaskedTextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblCadastro_Nome
            // 
            lblCadastro_Nome.AutoSize = true;
            lblCadastro_Nome.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro_Nome.Location = new Point(12, 21);
            lblCadastro_Nome.Name = "lblCadastro_Nome";
            lblCadastro_Nome.Size = new Size(45, 17);
            lblCadastro_Nome.TabIndex = 0;
            lblCadastro_Nome.Text = "Nome";
            // 
            // btncadastro_Cadastrar
            // 
            btncadastro_Cadastrar.Font = new Font("Arial", 9.75F, FontStyle.Bold);
            btncadastro_Cadastrar.Location = new Point(149, 462);
            btncadastro_Cadastrar.Name = "btncadastro_Cadastrar";
            btncadastro_Cadastrar.Size = new Size(87, 24);
            btncadastro_Cadastrar.TabIndex = 1;
            btncadastro_Cadastrar.Text = "Cadastrar";
            btncadastro_Cadastrar.UseVisualStyleBackColor = true;
            btncadastro_Cadastrar.Click += btnCadastro_Cadastrar_Click;
            // 
            // txtCadastro_Nome
            // 
            txtCadastro_Nome.Location = new Point(11, 41);
            txtCadastro_Nome.Name = "txtCadastro_Nome";
            txtCadastro_Nome.Size = new Size(287, 23);
            txtCadastro_Nome.TabIndex = 2;
            txtCadastro_Nome.Validating += txtCadastro_Nome_Validating;
            // 
            // cbbCadastro_Sexualidade
            // 
            cbbCadastro_Sexualidade.FormattingEnabled = true;
            cbbCadastro_Sexualidade.Items.AddRange(new object[] { "Masculino", "Feminino", "Bissexual", "Assexual", "Transgenero", "Panssexual" });
            cbbCadastro_Sexualidade.Location = new Point(11, 106);
            cbbCadastro_Sexualidade.Name = "cbbCadastro_Sexualidade";
            cbbCadastro_Sexualidade.Size = new Size(119, 23);
            cbbCadastro_Sexualidade.TabIndex = 3;
            cbbCadastro_Sexualidade.Validating += cbbCadastro_Sexualidade_Validating;
            // 
            // lblCadastro_Sexo
            // 
            lblCadastro_Sexo.AutoSize = true;
            lblCadastro_Sexo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCadastro_Sexo.Location = new Point(14, 86);
            lblCadastro_Sexo.Name = "lblCadastro_Sexo";
            lblCadastro_Sexo.Size = new Size(80, 17);
            lblCadastro_Sexo.TabIndex = 4;
            lblCadastro_Sexo.Text = "Sexualidade";
            // 
            // lblCadastro_Idade
            // 
            lblCadastro_Idade.AutoSize = true;
            lblCadastro_Idade.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro_Idade.Location = new Point(309, 21);
            lblCadastro_Idade.Name = "lblCadastro_Idade";
            lblCadastro_Idade.Size = new Size(42, 17);
            lblCadastro_Idade.TabIndex = 5;
            lblCadastro_Idade.Text = "Idade";
            // 
            // lblCadastro_Telefone
            // 
            lblCadastro_Telefone.AutoSize = true;
            lblCadastro_Telefone.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCadastro_Telefone.Location = new Point(252, 86);
            lblCadastro_Telefone.Name = "lblCadastro_Telefone";
            lblCadastro_Telefone.Size = new Size(58, 17);
            lblCadastro_Telefone.TabIndex = 6;
            lblCadastro_Telefone.Text = "Telefone";
            // 
            // lblCadastro_CPF
            // 
            lblCadastro_CPF.AutoSize = true;
            lblCadastro_CPF.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCadastro_CPF.Location = new Point(140, 86);
            lblCadastro_CPF.Name = "lblCadastro_CPF";
            lblCadastro_CPF.Size = new Size(31, 17);
            lblCadastro_CPF.TabIndex = 7;
            lblCadastro_CPF.Text = "CPF";
            // 
            // lblCadastro_Naturalidade
            // 
            lblCadastro_Naturalidade.AutoSize = true;
            lblCadastro_Naturalidade.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCadastro_Naturalidade.Location = new Point(185, 150);
            lblCadastro_Naturalidade.Name = "lblCadastro_Naturalidade";
            lblCadastro_Naturalidade.Size = new Size(93, 17);
            lblCadastro_Naturalidade.TabIndex = 8;
            lblCadastro_Naturalidade.Text = "Nacionalidade";
            // 
            // lblCadastro_eCivil
            // 
            lblCadastro_eCivil.AutoSize = true;
            lblCadastro_eCivil.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCadastro_eCivil.Location = new Point(12, 150);
            lblCadastro_eCivil.Name = "lblCadastro_eCivil";
            lblCadastro_eCivil.Size = new Size(77, 17);
            lblCadastro_eCivil.TabIndex = 9;
            lblCadastro_eCivil.Text = "Estado Civil";
            // 
            // lblCadastro_Email
            // 
            lblCadastro_Email.AutoSize = true;
            lblCadastro_Email.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro_Email.Location = new Point(17, 275);
            lblCadastro_Email.Name = "lblCadastro_Email";
            lblCadastro_Email.Size = new Size(40, 17);
            lblCadastro_Email.TabIndex = 10;
            lblCadastro_Email.Text = "Email";
            // 
            // lblCadastro_Endereco
            // 
            lblCadastro_Endereco.AutoSize = true;
            lblCadastro_Endereco.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCadastro_Endereco.Location = new Point(15, 212);
            lblCadastro_Endereco.Name = "lblCadastro_Endereco";
            lblCadastro_Endereco.Size = new Size(64, 17);
            lblCadastro_Endereco.TabIndex = 11;
            lblCadastro_Endereco.Text = "Endereço";
            // 
            // lblCadastro_CEP
            // 
            lblCadastro_CEP.AutoSize = true;
            lblCadastro_CEP.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCadastro_CEP.Location = new Point(246, 212);
            lblCadastro_CEP.Name = "lblCadastro_CEP";
            lblCadastro_CEP.Size = new Size(31, 17);
            lblCadastro_CEP.TabIndex = 12;
            lblCadastro_CEP.Text = "CEP";
            // 
            // lblCadastro_Senha
            // 
            lblCadastro_Senha.AutoSize = true;
            lblCadastro_Senha.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro_Senha.Location = new Point(15, 338);
            lblCadastro_Senha.Name = "lblCadastro_Senha";
            lblCadastro_Senha.Size = new Size(45, 17);
            lblCadastro_Senha.TabIndex = 13;
            lblCadastro_Senha.Text = "Senha";
            // 
            // lblCadastro_ConfirmarSenha
            // 
            lblCadastro_ConfirmarSenha.AutoSize = true;
            lblCadastro_ConfirmarSenha.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro_ConfirmarSenha.Location = new Point(15, 401);
            lblCadastro_ConfirmarSenha.Name = "lblCadastro_ConfirmarSenha";
            lblCadastro_ConfirmarSenha.Size = new Size(104, 17);
            lblCadastro_ConfirmarSenha.TabIndex = 14;
            lblCadastro_ConfirmarSenha.Text = "Confirma Senha";
            // 
            // txtCadastro_Endereco
            // 
            txtCadastro_Endereco.Location = new Point(11, 232);
            txtCadastro_Endereco.Name = "txtCadastro_Endereco";
            txtCadastro_Endereco.Size = new Size(220, 23);
            txtCadastro_Endereco.TabIndex = 15;
            txtCadastro_Endereco.Validating += txtCadastro_Endereco_Validating;
            // 
            // txtCadastro_Senha
            // 
            txtCadastro_Senha.Location = new Point(12, 358);
            txtCadastro_Senha.Name = "txtCadastro_Senha";
            txtCadastro_Senha.Size = new Size(339, 23);
            txtCadastro_Senha.TabIndex = 16;
            txtCadastro_Senha.Validating += txtCadastro_Senha_Validating;
            // 
            // txtCadastro_Email
            // 
            txtCadastro_Email.Location = new Point(12, 295);
            txtCadastro_Email.Name = "txtCadastro_Email";
            txtCadastro_Email.Size = new Size(339, 23);
            txtCadastro_Email.TabIndex = 17;
            txtCadastro_Email.Validating += txtCadastro_Email_Validating;
            // 
            // txtCadastro_Idade
            // 
            txtCadastro_Idade.Location = new Point(309, 41);
            txtCadastro_Idade.Name = "txtCadastro_Idade";
            txtCadastro_Idade.Size = new Size(52, 23);
            txtCadastro_Idade.TabIndex = 19;
            txtCadastro_Idade.Validating += txtCadastro_Idade_Validating;
            // 
            // txtCadastro_ConfirmarSenha
            // 
            txtCadastro_ConfirmarSenha.Location = new Point(11, 421);
            txtCadastro_ConfirmarSenha.Name = "txtCadastro_ConfirmarSenha";
            txtCadastro_ConfirmarSenha.Size = new Size(340, 23);
            txtCadastro_ConfirmarSenha.TabIndex = 20;
            txtCadastro_ConfirmarSenha.Validating += txtCadastro_ConfirmarSenha_Validating;
            // 
            // cbbCadastro_eCivil
            // 
            cbbCadastro_eCivil.FormattingEnabled = true;
            cbbCadastro_eCivil.Items.AddRange(new object[] { "Solteiro", "Noivado", "Casado", "Viuvo", "Divorciado" });
            cbbCadastro_eCivil.Location = new Point(11, 170);
            cbbCadastro_eCivil.Name = "cbbCadastro_eCivil";
            cbbCadastro_eCivil.Size = new Size(156, 23);
            cbbCadastro_eCivil.TabIndex = 21;
            cbbCadastro_eCivil.Validating += cbbCadastro_eCivil_Validating;
            // 
            // mskCadastro_Telefone
            // 
            mskCadastro_Telefone.Location = new Point(255, 106);
            mskCadastro_Telefone.Name = "mskCadastro_Telefone";
            mskCadastro_Telefone.Size = new Size(110, 23);
            mskCadastro_Telefone.TabIndex = 23;
            mskCadastro_Telefone.Validating += mskCadastro_Telefone_Validating;
            // 
            // mskCadastro_CPF
            // 
            mskCadastro_CPF.Location = new Point(140, 106);
            mskCadastro_CPF.Name = "mskCadastro_CPF";
            mskCadastro_CPF.Size = new Size(109, 23);
            mskCadastro_CPF.TabIndex = 24;
            mskCadastro_CPF.Validating += mskCadastro_CPF_Validating;
            // 
            // btnCadastro_Sair
            // 
            btnCadastro_Sair.Font = new Font("Arial", 9.75F, FontStyle.Bold);
            btnCadastro_Sair.Location = new Point(4, 547);
            btnCadastro_Sair.Name = "btnCadastro_Sair";
            btnCadastro_Sair.Size = new Size(75, 23);
            btnCadastro_Sair.TabIndex = 25;
            btnCadastro_Sair.Text = "Voltar";
            btnCadastro_Sair.UseVisualStyleBackColor = true;
            btnCadastro_Sair.Click += btnCadastro_Sair_Click;
            // 
            // btnCadastro_LimparTudo
            // 
            btnCadastro_LimparTudo.Font = new Font("Arial", 9.75F, FontStyle.Bold);
            btnCadastro_LimparTudo.Location = new Point(141, 508);
            btnCadastro_LimparTudo.Name = "btnCadastro_LimparTudo";
            btnCadastro_LimparTudo.Size = new Size(103, 26);
            btnCadastro_LimparTudo.TabIndex = 26;
            btnCadastro_LimparTudo.Text = "Limpar Tudo";
            btnCadastro_LimparTudo.UseVisualStyleBackColor = true;
            btnCadastro_LimparTudo.Click += btnCadastro_LimparTudo_Click;
            // 
            // cbbCadastro_Naturalidade
            // 
            cbbCadastro_Naturalidade.FormattingEnabled = true;
            cbbCadastro_Naturalidade.Items.AddRange(new object[] { "Brasil", "Jamaica", "Gana", "Africa do sul", "Cuba", "Estados unicos", "Mexico" });
            cbbCadastro_Naturalidade.Location = new Point(185, 170);
            cbbCadastro_Naturalidade.Name = "cbbCadastro_Naturalidade";
            cbbCadastro_Naturalidade.Size = new Size(180, 23);
            cbbCadastro_Naturalidade.TabIndex = 27;
            cbbCadastro_Naturalidade.Validating += cbbCadastro_Naturalidade_Validating;
            // 
            // mskCadastro_CEP
            // 
            mskCadastro_CEP.Location = new Point(244, 232);
            mskCadastro_CEP.Name = "mskCadastro_CEP";
            mskCadastro_CEP.Size = new Size(113, 23);
            mskCadastro_CEP.TabIndex = 28;
            mskCadastro_CEP.Validating += mskCadastro_CEP_Validating;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Pagina_De_Cadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(384, 582);
            Controls.Add(mskCadastro_CEP);
            Controls.Add(cbbCadastro_Naturalidade);
            Controls.Add(btnCadastro_LimparTudo);
            Controls.Add(btnCadastro_Sair);
            Controls.Add(mskCadastro_CPF);
            Controls.Add(mskCadastro_Telefone);
            Controls.Add(cbbCadastro_eCivil);
            Controls.Add(txtCadastro_ConfirmarSenha);
            Controls.Add(txtCadastro_Idade);
            Controls.Add(txtCadastro_Email);
            Controls.Add(txtCadastro_Senha);
            Controls.Add(txtCadastro_Endereco);
            Controls.Add(lblCadastro_ConfirmarSenha);
            Controls.Add(lblCadastro_Senha);
            Controls.Add(lblCadastro_CEP);
            Controls.Add(lblCadastro_Endereco);
            Controls.Add(lblCadastro_Email);
            Controls.Add(lblCadastro_eCivil);
            Controls.Add(lblCadastro_Naturalidade);
            Controls.Add(lblCadastro_CPF);
            Controls.Add(lblCadastro_Telefone);
            Controls.Add(lblCadastro_Idade);
            Controls.Add(lblCadastro_Sexo);
            Controls.Add(cbbCadastro_Sexualidade);
            Controls.Add(txtCadastro_Nome);
            Controls.Add(btncadastro_Cadastrar);
            Controls.Add(lblCadastro_Nome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Pagina_De_Cadastro";
            Text = "Pagina_De_Cadastro";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCadastro_Nome;
        private Button btncadastro_Cadastrar;
        private TextBox txtCadastro_Nome;
        private ComboBox cbbCadastro_Sexualidade;
        private Label lblCadastro_Sexo;
        private Label lblCadastro_Idade;
        private Label lblCadastro_Telefone;
        private Label lblCadastro_CPF;
        private Label lblCadastro_Naturalidade;
        private Label lblCadastro_eCivil;
        private Label lblCadastro_Email;
        private Label lblCadastro_Endereco;
        private Label lblCadastro_CEP;
        private Label lblCadastro_Senha;
        private Label lblCadastro_ConfirmarSenha;
        private TextBox txtCadastro_Endereco;
        private TextBox txtCadastro_Senha;
        private TextBox txtCadastro_Email;
        private TextBox txtCadastro_Idade;
        private TextBox txtCadastro_ConfirmarSenha;
        private ComboBox cbbCadastro_eCivil;
        private MaskedTextBox mskCadastro_Telefone;
        private MaskedTextBox mskCadastro_CPF;
        private Button btnCadastro_Sair;
        private Button btnCadastro_LimparTudo;
        private ComboBox cbbCadastro_Naturalidade;
        private MaskedTextBox mskCadastro_CEP;
        private ErrorProvider errorProvider1;
    }
}