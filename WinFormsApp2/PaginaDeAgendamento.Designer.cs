namespace WinFormsApp2
{
    partial class PaginaDeAgendamento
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaginaDeAgendamento));
            monthCalendar1 = new MonthCalendar();
            pnl_GrupoDoula = new Panel();
            label3 = new Label();
            flpAgendamentoDoula_Horarios = new FlowLayoutPanel();
            ccbAgendaDoula_AcompanhamentoParto = new CheckBox();
            ccbAgendaDoula_Amamentacao = new CheckBox();
            ccbAgendaDoula_PosParto = new CheckBox();
            ccbAgendaDoula_ConsultaPreNatal = new CheckBox();
            pnl_GrupoFuroDeOrelha = new Panel();
            label4 = new Label();
            flpAgendamentoFuro_Horarios = new FlowLayoutPanel();
            ccbAgendaFuro_Titanio = new CheckBox();
            ccbAgendaFuro_Aco = new CheckBox();
            ccbAgendaFuro_Ouro = new CheckBox();
            ccbAgendaFuro_Prata = new CheckBox();
            btnDoula_Limpar = new Button();
            btnDoula_Voltar = new Button();
            btnAgendamento_Limpar = new Button();
            label1 = new Label();
            cbbQuantidadeFuro_Pessoas = new ComboBox();
            label2 = new Label();
            lblAgendaDoula_ValorTotal = new Label();
            pnl_GrupoDoula.SuspendLayout();
            pnl_GrupoFuroDeOrelha.SuspendLayout();
            SuspendLayout();
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(60, 14);
            monthCalendar1.MaxSelectionCount = 1;
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 0;
            monthCalendar1.DateSelected += monthCalendar1_DateSelected;
            // 
            // pnl_GrupoDoula
            // 
            pnl_GrupoDoula.BackColor = Color.Transparent;
            pnl_GrupoDoula.Controls.Add(label3);
            pnl_GrupoDoula.Controls.Add(flpAgendamentoDoula_Horarios);
            pnl_GrupoDoula.Controls.Add(ccbAgendaDoula_AcompanhamentoParto);
            pnl_GrupoDoula.Controls.Add(ccbAgendaDoula_Amamentacao);
            pnl_GrupoDoula.Controls.Add(ccbAgendaDoula_PosParto);
            pnl_GrupoDoula.Controls.Add(ccbAgendaDoula_ConsultaPreNatal);
            pnl_GrupoDoula.Location = new Point(12, 182);
            pnl_GrupoDoula.Name = "pnl_GrupoDoula";
            pnl_GrupoDoula.Size = new Size(160, 253);
            pnl_GrupoDoula.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 3);
            label3.Name = "label3";
            label3.Size = new Size(121, 15);
            label3.TabIndex = 5;
            label3.Text = "Agendamento Doula";
            // 
            // flpAgendamentoDoula_Horarios
            // 
            flpAgendamentoDoula_Horarios.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            flpAgendamentoDoula_Horarios.Location = new Point(0, 128);
            flpAgendamentoDoula_Horarios.Name = "flpAgendamentoDoula_Horarios";
            flpAgendamentoDoula_Horarios.Size = new Size(160, 125);
            flpAgendamentoDoula_Horarios.TabIndex = 4;
            // 
            // ccbAgendaDoula_AcompanhamentoParto
            // 
            ccbAgendaDoula_AcompanhamentoParto.AutoSize = true;
            ccbAgendaDoula_AcompanhamentoParto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ccbAgendaDoula_AcompanhamentoParto.Location = new Point(3, 94);
            ccbAgendaDoula_AcompanhamentoParto.Name = "ccbAgendaDoula_AcompanhamentoParto";
            ccbAgendaDoula_AcompanhamentoParto.Size = new Size(131, 34);
            ccbAgendaDoula_AcompanhamentoParto.TabIndex = 3;
            ccbAgendaDoula_AcompanhamentoParto.Text = "Acompanhamento \r\nparto  R$300\r\n";
            ccbAgendaDoula_AcompanhamentoParto.UseVisualStyleBackColor = true;
            ccbAgendaDoula_AcompanhamentoParto.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            // 
            // ccbAgendaDoula_Amamentacao
            // 
            ccbAgendaDoula_Amamentacao.AutoSize = true;
            ccbAgendaDoula_Amamentacao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ccbAgendaDoula_Amamentacao.Location = new Point(3, 73);
            ccbAgendaDoula_Amamentacao.Name = "ccbAgendaDoula_Amamentacao";
            ccbAgendaDoula_Amamentacao.Size = new Size(148, 19);
            ccbAgendaDoula_Amamentacao.TabIndex = 2;
            ccbAgendaDoula_Amamentacao.Text = "Amamentação  R$120";
            ccbAgendaDoula_Amamentacao.UseVisualStyleBackColor = true;
            ccbAgendaDoula_Amamentacao.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            // 
            // ccbAgendaDoula_PosParto
            // 
            ccbAgendaDoula_PosParto.AutoSize = true;
            ccbAgendaDoula_PosParto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ccbAgendaDoula_PosParto.Location = new Point(3, 50);
            ccbAgendaDoula_PosParto.Name = "ccbAgendaDoula_PosParto";
            ccbAgendaDoula_PosParto.Size = new Size(122, 19);
            ccbAgendaDoula_PosParto.TabIndex = 1;
            ccbAgendaDoula_PosParto.Text = "Pós-parto  R$150";
            ccbAgendaDoula_PosParto.UseVisualStyleBackColor = true;
            ccbAgendaDoula_PosParto.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            // 
            // ccbAgendaDoula_ConsultaPreNatal
            // 
            ccbAgendaDoula_ConsultaPreNatal.AutoSize = true;
            ccbAgendaDoula_ConsultaPreNatal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ccbAgendaDoula_ConsultaPreNatal.Location = new Point(3, 25);
            ccbAgendaDoula_ConsultaPreNatal.Name = "ccbAgendaDoula_ConsultaPreNatal";
            ccbAgendaDoula_ConsultaPreNatal.Size = new Size(122, 19);
            ccbAgendaDoula_ConsultaPreNatal.TabIndex = 0;
            ccbAgendaDoula_ConsultaPreNatal.Text = "Pré-natal   R$100";
            ccbAgendaDoula_ConsultaPreNatal.UseVisualStyleBackColor = true;
            ccbAgendaDoula_ConsultaPreNatal.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            // 
            // pnl_GrupoFuroDeOrelha
            // 
            pnl_GrupoFuroDeOrelha.BackColor = Color.Transparent;
            pnl_GrupoFuroDeOrelha.Controls.Add(label4);
            pnl_GrupoFuroDeOrelha.Controls.Add(flpAgendamentoFuro_Horarios);
            pnl_GrupoFuroDeOrelha.Controls.Add(ccbAgendaFuro_Titanio);
            pnl_GrupoFuroDeOrelha.Controls.Add(ccbAgendaFuro_Aco);
            pnl_GrupoFuroDeOrelha.Controls.Add(ccbAgendaFuro_Ouro);
            pnl_GrupoFuroDeOrelha.Controls.Add(ccbAgendaFuro_Prata);
            pnl_GrupoFuroDeOrelha.Location = new Point(178, 182);
            pnl_GrupoFuroDeOrelha.Name = "pnl_GrupoFuroDeOrelha";
            pnl_GrupoFuroDeOrelha.Size = new Size(160, 253);
            pnl_GrupoFuroDeOrelha.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(3, 3);
            label4.Name = "label4";
            label4.Size = new Size(89, 15);
            label4.TabIndex = 8;
            label4.Text = "Furo de Orelha";
            // 
            // flpAgendamentoFuro_Horarios
            // 
            flpAgendamentoFuro_Horarios.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            flpAgendamentoFuro_Horarios.Location = new Point(0, 128);
            flpAgendamentoFuro_Horarios.Name = "flpAgendamentoFuro_Horarios";
            flpAgendamentoFuro_Horarios.Size = new Size(160, 125);
            flpAgendamentoFuro_Horarios.TabIndex = 5;
            // 
            // ccbAgendaFuro_Titanio
            // 
            ccbAgendaFuro_Titanio.AutoSize = true;
            ccbAgendaFuro_Titanio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ccbAgendaFuro_Titanio.Location = new Point(3, 25);
            ccbAgendaFuro_Titanio.Name = "ccbAgendaFuro_Titanio";
            ccbAgendaFuro_Titanio.Size = new Size(145, 19);
            ccbAgendaFuro_Titanio.TabIndex = 4;
            ccbAgendaFuro_Titanio.Text = "Joias de Titânio  R$80";
            ccbAgendaFuro_Titanio.UseVisualStyleBackColor = true;
            ccbAgendaFuro_Titanio.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            // 
            // ccbAgendaFuro_Aco
            // 
            ccbAgendaFuro_Aco.AutoSize = true;
            ccbAgendaFuro_Aco.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ccbAgendaFuro_Aco.Location = new Point(3, 47);
            ccbAgendaFuro_Aco.Name = "ccbAgendaFuro_Aco";
            ccbAgendaFuro_Aco.Size = new Size(135, 19);
            ccbAgendaFuro_Aco.TabIndex = 5;
            ccbAgendaFuro_Aco.Text = "Aço Cirúrgico  R$60";
            ccbAgendaFuro_Aco.UseVisualStyleBackColor = true;
            ccbAgendaFuro_Aco.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            // 
            // ccbAgendaFuro_Ouro
            // 
            ccbAgendaFuro_Ouro.AutoSize = true;
            ccbAgendaFuro_Ouro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ccbAgendaFuro_Ouro.Location = new Point(3, 70);
            ccbAgendaFuro_Ouro.Name = "ccbAgendaFuro_Ouro";
            ccbAgendaFuro_Ouro.Size = new Size(142, 19);
            ccbAgendaFuro_Ouro.TabIndex = 6;
            ccbAgendaFuro_Ouro.Text = "Joias de Ouro  R$150";
            ccbAgendaFuro_Ouro.UseVisualStyleBackColor = true;
            ccbAgendaFuro_Ouro.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            // 
            // ccbAgendaFuro_Prata
            // 
            ccbAgendaFuro_Prata.AutoSize = true;
            ccbAgendaFuro_Prata.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ccbAgendaFuro_Prata.Location = new Point(3, 98);
            ccbAgendaFuro_Prata.Name = "ccbAgendaFuro_Prata";
            ccbAgendaFuro_Prata.Size = new Size(143, 19);
            ccbAgendaFuro_Prata.TabIndex = 7;
            ccbAgendaFuro_Prata.Text = "Joias de Prata  R$100";
            ccbAgendaFuro_Prata.UseVisualStyleBackColor = true;
            ccbAgendaFuro_Prata.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            // 
            // btnDoula_Limpar
            // 
            btnDoula_Limpar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDoula_Limpar.Location = new Point(136, 533);
            btnDoula_Limpar.Name = "btnDoula_Limpar";
            btnDoula_Limpar.Size = new Size(75, 23);
            btnDoula_Limpar.TabIndex = 3;
            btnDoula_Limpar.Text = "Agendar";
            btnDoula_Limpar.UseVisualStyleBackColor = true;
            btnDoula_Limpar.Click += btnDoula_Agendar_Click;
            // 
            // btnDoula_Voltar
            // 
            btnDoula_Voltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDoula_Voltar.Location = new Point(18, 533);
            btnDoula_Voltar.Name = "btnDoula_Voltar";
            btnDoula_Voltar.Size = new Size(75, 23);
            btnDoula_Voltar.TabIndex = 4;
            btnDoula_Voltar.Text = "Voltar";
            btnDoula_Voltar.UseVisualStyleBackColor = true;
            btnDoula_Voltar.Click += btnDoula_Voltar_Click;
            // 
            // btnAgendamento_Limpar
            // 
            btnAgendamento_Limpar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgendamento_Limpar.Location = new Point(253, 533);
            btnAgendamento_Limpar.Name = "btnAgendamento_Limpar";
            btnAgendamento_Limpar.Size = new Size(75, 23);
            btnAgendamento_Limpar.TabIndex = 5;
            btnAgendamento_Limpar.Text = "Limpar";
            btnAgendamento_Limpar.UseVisualStyleBackColor = true;
            btnAgendamento_Limpar.Click += btnDoula_Limpar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(7, 444);
            label1.Name = "label1";
            label1.Size = new Size(139, 15);
            label1.TabIndex = 6;
            label1.Text = "Quantidade de pessoas :";
            // 
            // cbbQuantidadeFuro_Pessoas
            // 
            cbbQuantidadeFuro_Pessoas.FormattingEnabled = true;
            cbbQuantidadeFuro_Pessoas.Items.AddRange(new object[] { "1", "2", "3" });
            cbbQuantidadeFuro_Pessoas.Location = new Point(157, 441);
            cbbQuantidadeFuro_Pessoas.Name = "cbbQuantidadeFuro_Pessoas";
            cbbQuantidadeFuro_Pessoas.Size = new Size(38, 23);
            cbbQuantidadeFuro_Pessoas.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(83, 480);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 8;
            label2.Text = "Valor Total";
            // 
            // lblAgendaDoula_ValorTotal
            // 
            lblAgendaDoula_ValorTotal.AutoSize = true;
            lblAgendaDoula_ValorTotal.BackColor = Color.Transparent;
            lblAgendaDoula_ValorTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgendaDoula_ValorTotal.Location = new Point(166, 480);
            lblAgendaDoula_ValorTotal.Name = "lblAgendaDoula_ValorTotal";
            lblAgendaDoula_ValorTotal.Size = new Size(17, 17);
            lblAgendaDoula_ValorTotal.TabIndex = 9;
            lblAgendaDoula_ValorTotal.Text = "=";
            // 
            // PaginaDeAgendamento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(346, 568);
            Controls.Add(lblAgendaDoula_ValorTotal);
            Controls.Add(label2);
            Controls.Add(cbbQuantidadeFuro_Pessoas);
            Controls.Add(label1);
            Controls.Add(btnAgendamento_Limpar);
            Controls.Add(btnDoula_Voltar);
            Controls.Add(btnDoula_Limpar);
            Controls.Add(pnl_GrupoFuroDeOrelha);
            Controls.Add(pnl_GrupoDoula);
            Controls.Add(monthCalendar1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PaginaDeAgendamento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PaginaDeAgendamento";
            Load += PaginaAgendamentoDoula_Load;
            pnl_GrupoDoula.ResumeLayout(false);
            pnl_GrupoDoula.PerformLayout();
            pnl_GrupoFuroDeOrelha.ResumeLayout(false);
            pnl_GrupoFuroDeOrelha.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MonthCalendar monthCalendar1;
        private Panel pnl_GrupoDoula;
        private FlowLayoutPanel flpAgendamentoDoula_Horarios;
        private CheckBox ccbAgendaDoula_AcompanhamentoParto;
        private CheckBox ccbAgendaDoula_Amamentacao;
        private CheckBox ccbAgendaDoula_PosParto;
        private CheckBox ccbAgendaDoula_ConsultaPreNatal;
        private Panel pnl_GrupoFuroDeOrelha;
        private FlowLayoutPanel flpAgendamentoFuro_Horarios;
        private CheckBox ccbAgendaFuro_Titanio;
        private CheckBox ccbAgendaFuro_Aco;
        private CheckBox ccbAgendaFuro_Ouro;
        private CheckBox ccbAgendaFuro_Prata;
        private Button btnDoula_Limpar;
        private Button btnDoula_Voltar;
        private Button btnAgendamento_Limpar;
        private Label label1;
        private ComboBox cbbQuantidadeFuro_Pessoas;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblAgendaDoula_ValorTotal;
    }
}