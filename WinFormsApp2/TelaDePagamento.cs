using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class TelaDePagamento : Form
    {
        public bool PagamentoConfirmado = false;
        public TelaDePagamento()
        {
            InitializeComponent();
        }
        DateTime data;
        string horarios;
        string servicos;
        decimal total;
        int quantidade;
        int id;

        // 🔥 DADOS DA DOULA
        string companheiro;
        string bebe;
        string local;
        DateTime dpp;
        string equipe;

        public TelaDePagamento(
            DateTime dataSel,
            string horariosSel,
            string servicosSel,
            decimal valor,
            int qtd,
            int agId,
            string nomeComp,
            string nomeBebe,
            string localP,
            DateTime dppData,
            string equipeMed
        )
        {
            InitializeComponent();

            data = dataSel;
            horarios = horariosSel;
            servicos = servicosSel;
            total = valor;
            quantidade = qtd;
            id = agId;

            companheiro = nomeComp;
            bebe = nomeBebe;
            local = localP;
            dpp = dppData;
            equipe = equipeMed;
        }
        private void TelaDePagamento_Load(object sender, EventArgs e)
        {
            lblPagemento_Data.Text = data.ToShortDateString();
            lblPagemento_Horario.Text = horarios;
            lblPagamento_Servico.Text = servicos;
            lblPagamento_Pessoas.Text = $"{quantidade}Pessoas ";
            lblTelaPagamento_ValoraPagar.Text = "R$ " + total;

            // DADOS DA DOULA
            lblPagemento_Companheiro.Text = companheiro;
            lblPagemento_Bebe.Text = bebe;
            lblPagemento_Local.Text = local;
            lblPagemento_DPP.Text = dpp.ToShortDateString();
            lblPagemento_Equipe.Text = equipe;

            cbbPagamento_FormasdePagamento.Items.Add("Pix");
            cbbPagamento_FormasdePagamento.Items.Add("Cartão");
            cbbPagamento_FormasdePagamento.Items.Add("Dinheiro");
        }

        private void btnPagamento_ConfirmarPagamento_Click(object sender, EventArgs e)
        {
            if (cbbPagamento_FormasdePagamento.SelectedIndex == -1)
            {
                MessageBox.Show("Escolha a forma de pagamento!");
                return;
            }

            PagamentoConfirmado = true; // ESSENCIAL

            MessageBox.Show("Pagamento realizado com sucesso! 💳");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnPagamento_Cancelar_Click(object sender, EventArgs e)
        {
            var op = MessageBox.Show("Deseja cancelar?", "Cancelar", MessageBoxButtons.YesNo);

            if (op == DialogResult.Yes)
            {
                PagamentoConfirmado = false;

                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }

        }
    }
}