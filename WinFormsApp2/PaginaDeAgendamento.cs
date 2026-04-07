using System;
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
    public partial class PaginaDeAgendamento : Form
    {
        public PaginaDeAgendamento()
        {
            InitializeComponent();
            monthCalendar1.MinDate = DateTime.Today;
        }
        DateTime dataSelecionada;

        List<string> horariosSelecionadosDoula = new List<string>();
        Dictionary<string, int> quantidadeFuroPorHorario = new Dictionary<string, int>();

        List<Agendamento> lista = new List<Agendamento>();

        int capacidadeMaximaFuro = 3;

        ToolTip toolTip = new ToolTip();

        List<string> horariosDoula = new List<string>
        {
            "08:00","09:00","10:00","11:00","12:00","18:00"
        };

        List<string> horariosFuro = new List<string>
        {
            "14:00","15:00","16:00","17:00"
        };

        private void PaginaAgendamentoDoula_Load(object sender, EventArgs e)
        {
            monthCalendar1.MinDate = DateTime.Today;

            cbbQuantidadeFuro_Pessoas.Items.Clear();
            cbbQuantidadeFuro_Pessoas.Items.AddRange(new object[] { "1", "2", "3" });
            cbbQuantidadeFuro_Pessoas.SelectedIndex = 0;

            cbbQuantidadeFuro_Pessoas.SelectedIndexChanged += (s, ev) =>
            {

                int novaQuantidade = int.Parse(cbbQuantidadeFuro_Pessoas.SelectedItem.ToString());

                // ATUALIZA TODOS OS HORÁRIOS DE FURO SELECIONADOS
                var horariosSelecionados = quantidadeFuroPorHorario.Keys.ToList();

                foreach (var h in horariosSelecionados)
                {
                    quantidadeFuroPorHorario[h] = novaQuantidade;
                }

                AtualizarValorTotal();
            };

            lblAgendaDoula_ValorTotal.ForeColor = Color.DarkGreen;
            lblAgendaDoula_ValorTotal.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            flpAgendamentoDoula_Horarios.WrapContents = true;
            flpAgendamentoDoula_Horarios.AutoScroll = true;

            flpAgendamentoFuro_Horarios.WrapContents = true;
            flpAgendamentoFuro_Horarios.AutoScroll = true;

            // Eventos checkbox
            ccbAgendaDoula_ConsultaPreNatal.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            ccbAgendaDoula_AcompanhamentoParto.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            ccbAgendaDoula_PosParto.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            ccbAgendaDoula_Amamentacao.CheckedChanged += ccbAgendaDoula_CheckedChanged;

            ccbAgendaFuro_Titanio.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            ccbAgendaFuro_Aco.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            ccbAgendaFuro_Ouro.CheckedChanged += ccbAgendaDoula_CheckedChanged;
            ccbAgendaFuro_Prata.CheckedChanged += ccbAgendaDoula_CheckedChanged;

            AtualizarValorTotal();
        }

        private void ccbAgendaDoula_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarValorTotal();
        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            // BLOQUEIA DATAS PASSADAS
            if (e.Start.Date < DateTime.Today)
            {
                MessageBox.Show("Não é possível escolher datas passadas!");
                monthCalendar1.SetDate(DateTime.Today);
                return;
            }

            // BLOQUEIA DOMINGO
            if (e.Start.DayOfWeek == DayOfWeek.Sunday)
            {
                MessageBox.Show("Não atendemos aos domingos!");
                monthCalendar1.SetDate(DateTime.Today);
                return;
            }

            dataSelecionada = e.Start;

            horariosSelecionadosDoula.Clear();
            quantidadeFuroPorHorario.Clear();

            CarregarHorarios();
            AtualizarValorTotal();
        }

        private void CarregarHorarios()
        {
            flpAgendamentoDoula_Horarios.Controls.Clear();
            flpAgendamentoFuro_Horarios.Controls.Clear();

            foreach (var hora in horariosDoula)
                flpAgendamentoDoula_Horarios.Controls.Add(CriarBotaoHorario(hora, true));

            foreach (var hora in horariosFuro)
                flpAgendamentoFuro_Horarios.Controls.Add(CriarBotaoHorario(hora, false));
        }

        private Button CriarBotaoHorario(string hora, bool isDoula)
        {
            Button btn = new Button();

            btn.Width = 45;
            btn.Height = 30;
            btn.Margin = new Padding(2);
            btn.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;

            int jaAgendado = lista
                .Where(x => x.Data.Date == dataSelecionada.Date && x.Horarios.Contains(hora))
                .Sum(x => x.QuantidadePessoas);

            int disponivel = capacidadeMaximaFuro - jaAgendado;

            btn.Text = hora;

            toolTip.SetToolTip(btn, $"Vagas: {jaAgendado}/{capacidadeMaximaFuro}");

            // BLOQUEAR HORÁRIOS PASSADOS
            DateTime horaBotao = DateTime.Parse(hora);
            DateTime dataHoraBotao = dataSelecionada.Date
                .AddHours(horaBotao.Hour)
                .AddMinutes(horaBotao.Minute);

            if (dataSelecionada.Date == DateTime.Today && dataHoraBotao <= DateTime.Now)
            {
                btn.Enabled = false;
                btn.BackColor = Color.LightGray;
                return btn;
            }

            if (isDoula)
            {
                // DEFINE TOOLTIP SEMPRE (antes do bloqueio)
                toolTip.SetToolTip(btn, jaAgendado >= 1
                    ? "Horário ocupado"
                    : "Disponível (1 vaga)");

                // BLOQUEIO (1 vaga por horário)
                if (jaAgendado >= 1)
                {
                    btn.Enabled = false;
                    btn.BackColor = Color.LightGray;
                    return btn;
                }

                // CLICK NORMAL
                btn.Click += (s, e) =>
                {
                    if (!horariosSelecionadosDoula.Contains(hora))
                    {
                        horariosSelecionadosDoula.Add(hora);
                        btn.BackColor = Color.LightPink;
                    }
                    else
                    {
                        horariosSelecionadosDoula.Remove(hora);
                        btn.BackColor = SystemColors.Control;
                    }

                    AtualizarValorTotal();
                };
            }
            else
            {
                if (disponivel <= 0)
                {
                    btn.Enabled = false;
                    btn.BackColor = Color.LightGray;
                    return btn;
                }

                btn.Click += (s, e) =>
                {
                    int quantidade = int.Parse(cbbQuantidadeFuro_Pessoas.SelectedItem.ToString());

                    if (quantidade > disponivel)
                    {
                        MessageBox.Show($"Só restam {disponivel} vagas!");
                        return;
                    }

                    if (!quantidadeFuroPorHorario.ContainsKey(hora))
                    {
                        quantidadeFuroPorHorario[hora] = quantidade;
                        btn.BackColor = Color.Green;
                    }
                    else
                    {
                        quantidadeFuroPorHorario.Remove(hora);
                        btn.BackColor = SystemColors.Control;
                    }

                    AtualizarValorTotal();
                };
            }

            return btn;
        }

        private decimal CalcularValorServicos()
        {
            decimal totalDoula = 0;
            decimal totalFuro = 0;

            if (ccbAgendaDoula_ConsultaPreNatal.Checked) totalDoula += 100;
            if (ccbAgendaDoula_AcompanhamentoParto.Checked) totalDoula += 300;
            if (ccbAgendaDoula_PosParto.Checked) totalDoula += 150;
            if (ccbAgendaDoula_Amamentacao.Checked) totalDoula += 120;

            if (ccbAgendaFuro_Titanio.Checked) totalFuro += 80;
            if (ccbAgendaFuro_Aco.Checked) totalFuro += 60;
            if (ccbAgendaFuro_Ouro.Checked) totalFuro += 150;
            if (ccbAgendaFuro_Prata.Checked) totalFuro += 100;

            return
                (totalDoula * horariosSelecionadosDoula.Count) +
                (totalFuro * quantidadeFuroPorHorario.Values.Sum());
        }

        private void AtualizarValorTotal()
        {
            decimal total = CalcularValorServicos();
            lblAgendaDoula_ValorTotal.Text = $"Total: R$ {total}";
        }
        private bool MostrarResumoConfirmacao(
     List<string> servicos,
     string nomeCompanheiro,
     string nomeBebe,
     string localParto,
     DateTime dpp,
     string equipeMedica)
        {
            string resumo = "";

            resumo += $"Data: {dataSelecionada:dd/MM/yyyy}\n\n";

            // Horários Doula
            if (horariosSelecionadosDoula.Count > 0)
            {
                resumo += "Horários Doula:\n";
                foreach (var h in horariosSelecionadosDoula)
                    resumo += $"- {h}(1 Pessoa)\n";
                resumo += "\n";
            }

            // Furo
            if (quantidadeFuroPorHorario.Count > 0)
            {
                resumo += "Furo:\n";
                foreach (var h in quantidadeFuroPorHorario)
                    resumo += $"- {h.Key} ({h.Value} pessoa(s))\n";
                resumo += "\n";
            }

            // Serviços
            resumo += "Serviços:\n";
            foreach (var s in servicos)
                resumo += $"- {s}\n";

            // INFORMAÇÕES EXTRAS DA DOULA
            if (horariosSelecionadosDoula.Count > 0)
            {
                resumo += "\nInformações adicionais:\n";
                resumo += $"- Companheiro: {nomeCompanheiro}\n";
                resumo += $"- Bebê: {nomeBebe}\n";
                resumo += $"- Local do parto: {localParto}\n";
                resumo += $"- DPP: {dpp:dd/MM/yyyy}\n";
                resumo += $"- Equipe médica: {equipeMedica}\n";
            }

            resumo += $"\n💰 Total: R$ {CalcularValorServicos()}";

            var resultado = MessageBox.Show(
                resumo + "\n\nDeseja confirmar?",
                "Resumo do Agendamento",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );

            return resultado == DialogResult.Yes;
        }

        private void btnDoula_Agendar_Click(object sender, EventArgs e)
        {
            if (dataSelecionada == DateTime.MinValue)
            {
                MessageBox.Show("Escolha uma data!");
                return;
            }

            if (horariosSelecionadosDoula.Count == 0 && quantidadeFuroPorHorario.Count == 0)
            {
                MessageBox.Show("Escolha pelo menos um horário!");
                return;
            }

            List<string> servicos = new List<string>();

            if (ccbAgendaDoula_ConsultaPreNatal.Checked) servicos.Add("Consulta pré-natal");
            if (ccbAgendaDoula_AcompanhamentoParto.Checked) servicos.Add("Acompanhamento parto");
            if (ccbAgendaDoula_PosParto.Checked) servicos.Add("Pós-parto");
            if (ccbAgendaDoula_Amamentacao.Checked) servicos.Add("Amamentação");

            if (ccbAgendaFuro_Titanio.Checked) servicos.Add("Titânio");
            if (ccbAgendaFuro_Aco.Checked) servicos.Add("Aço");
            if (ccbAgendaFuro_Ouro.Checked) servicos.Add("Ouro");
            if (ccbAgendaFuro_Prata.Checked) servicos.Add("Prata");

            // OBRIGA ESCOLHER SERVIÇO DA DOULA
            if (horariosSelecionadosDoula.Count > 0 &&
                !ccbAgendaDoula_ConsultaPreNatal.Checked &&
                !ccbAgendaDoula_AcompanhamentoParto.Checked &&
                !ccbAgendaDoula_PosParto.Checked &&
                !ccbAgendaDoula_Amamentacao.Checked)
            {
                MessageBox.Show("Selecione pelo menos um serviço da doula!");
                return;
            }

            // OBRIGA ESCOLHER TIPO DE FURO
            if (quantidadeFuroPorHorario.Count > 0 &&
                !ccbAgendaFuro_Titanio.Checked &&
                !ccbAgendaFuro_Aco.Checked &&
                !ccbAgendaFuro_Ouro.Checked &&
                !ccbAgendaFuro_Prata.Checked)
            {
                MessageBox.Show("Selecione pelo menos um tipo de furo!");
                return;
            }

            string nomeCompanheiro = "";
            string nomeBebe = "";
            string localParto = "";
            DateTime dpp = DateTime.MinValue;
            string equipeMedica = "";

            // PRIMEIRO COLETA OS DADOS
            if (horariosSelecionadosDoula.Count > 0)
            {
                MessageBox.Show("A doula oferece suporte emocional, físico e informativo, mas não realiza procedimentos médicos.");

                nomeCompanheiro = PerguntaObrigatoria("Nome do companheiro:");
                if (nomeCompanheiro == null) return;

                nomeBebe = PerguntaObrigatoria("Nome do bebê:");
                if (nomeBebe == null) return;

                localParto = PerguntaObrigatoria("Local do parto:");
                if (localParto == null) return;

                while (true)
                {
                    string input = Prompt("Data provável do parto (dd/mm/aaaa):");

                    // 🔥 CANCELAR
                    if (input == "")
                    {
                        var sair = MessageBox.Show(
                            "Deseja cancelar o preenchimento?",
                            "Cancelar",
                            MessageBoxButtons.YesNo
                        );

                        if (sair == DialogResult.Yes)
                            return;

                        continue;
                    }

                    if (DateTime.TryParse(input, out dpp) && dpp >= DateTime.Today)
                        break;

                    MessageBox.Show("Digite uma data válida e futura!");
                }

                equipeMedica = PerguntaObrigatoriaLivre("Equipe médica / obstetra:");
                if (equipeMedica == null) return; ;
            }

            // DEPOIS MOSTRA TUDO JUNTO
            if (!MostrarResumoConfirmacao(
                servicos,
                nomeCompanheiro,
                nomeBebe,
                localParto,
                dpp,
                equipeMedica))
            {
                return;
            }

            decimal total = CalcularValorServicos();

            // 🔥 CRIA O AGENDAMENTO
            Agendamento novoAgendamento = new Agendamento
            {
                Id = lista.Count + 1,

                Data = dataSelecionada,
                Horarios = horariosSelecionadosDoula.Concat(quantidadeFuroPorHorario.Keys).ToList(),
                Servicos = servicos,
                ValorTotal = total,
                QuantidadePessoas =
                    quantidadeFuroPorHorario.Values.Sum() +
                    horariosSelecionadosDoula.Count,

                NomeCompanheiro = nomeCompanheiro,
                NomeBebe = nomeBebe,
                LocalParto = localParto,
                DPP = dpp,
                EquipeMedica = equipeMedica
            };

            // ABRE TELA DE PAGAMENTO COM DADOS
            TelaDePagamento telaPagamento = new TelaDePagamento(
    dataSelecionada,
    string.Join(",", horariosSelecionadosDoula.Concat(quantidadeFuroPorHorario.Keys)),
    string.Join(",", servicos),
    total,
    quantidadeFuroPorHorario.Values.Sum(),
    lista.Count + 1,

    // 🔥 DADOS DA DOULA
    nomeCompanheiro,
    nomeBebe,
    localParto,
    dpp,
    equipeMedica
);

            this.Hide();
            telaPagamento.ShowDialog();
            this.Show();

            if (telaPagamento.PagamentoConfirmado)
            {
                lista.Add(new Agendamento
                {
                    Id = lista.Count + 1,
                    Data = dataSelecionada,
                    Horarios = horariosSelecionadosDoula.Concat(quantidadeFuroPorHorario.Keys).ToList(),
                    Servicos = servicos,
                    ValorTotal = total,
                    QuantidadePessoas =
                        quantidadeFuroPorHorario.Values.Sum() +
                        horariosSelecionadosDoula.Count,

                    NomeCompanheiro = nomeCompanheiro,
                    NomeBebe = nomeBebe,
                    LocalParto = localParto,
                    DPP = dpp,
                    EquipeMedica = equipeMedica
                });

                MessageBox.Show("Agendamento realizado! ✅");

                LimparFormulario();
            }
            else
            {
                MessageBox.Show("Agendamento cancelado ❌");
            }
        }

        private void LimparFormulario()
        {
            horariosSelecionadosDoula.Clear();
            quantidadeFuroPorHorario.Clear();

            ccbAgendaDoula_ConsultaPreNatal.Checked = false;
            ccbAgendaDoula_AcompanhamentoParto.Checked = false;
            ccbAgendaDoula_PosParto.Checked = false;
            ccbAgendaDoula_Amamentacao.Checked = false;

            ccbAgendaFuro_Titanio.Checked = false;
            ccbAgendaFuro_Aco.Checked = false;
            ccbAgendaFuro_Ouro.Checked = false;
            ccbAgendaFuro_Prata.Checked = false;

            cbbQuantidadeFuro_Pessoas.SelectedIndex = 0;

            dataSelecionada = DateTime.MinValue;
            monthCalendar1.SetDate(DateTime.Today);

            lblAgendaDoula_ValorTotal.Text = "Total: R$ 0";

            CarregarHorarios();
        }

        private string Prompt(string texto)
        {
            return Microsoft.VisualBasic.Interaction.InputBox(texto, "Informação", "");
        }

        private string PerguntaObrigatoria(string pergunta)
        {
            while (true)
            {
                string resposta = Prompt(pergunta);

                // 🔥 USUÁRIO CLICOU CANCELAR OU OK VAZIO
                if (string.IsNullOrWhiteSpace(resposta))
                {
                    var opcao = MessageBox.Show(
                        "O campo está vazio.\n\nDeseja cancelar o preenchimento?",
                        "Campo obrigatório",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (opcao == DialogResult.Yes)
                        return null; // cancela tudo

                    continue; // volta e pergunta de novo
                }

                // 🔥 BLOQUEIA NÚMEROS
                if (resposta.Any(char.IsDigit))
                {
                    MessageBox.Show("Não é permitido usar números!");
                    continue;
                }

                return resposta;
            }
        }

        private string PerguntaObrigatoriaLivre(string pergunta)
        {
            while (true)
            {
                string resposta = Prompt(pergunta);

                if (string.IsNullOrWhiteSpace(resposta))
                {
                    var opcao = MessageBox.Show(
                        "O campo está vazio.\n\nDeseja cancelar o preenchimento?",
                        "Campo obrigatório",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (opcao == DialogResult.Yes)
                        return null;

                    continue;
                }

                return resposta;
            }
        }

        private void btnDoula_Limpar_Click(object sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
        "Deseja realmente limpar todo o agendamento?",
        "Limpar",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
         );

            if (confirmar != DialogResult.Yes)
                return;

            LimparFormulario();
        }

        private void btnDoula_Voltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    public class Agendamento
    {
        public int Id { get; set; }

        public DateTime Data { get; set; }
        public List<string> Horarios { get; set; }
        public List<string> Servicos { get; set; }
        public decimal ValorTotal { get; set; }
        public int QuantidadePessoas { get; set; }

        //Campos da Doula
        public string NomeCompanheiro { get; set; }
        public string NomeBebe { get; set; }
        public string LocalParto { get; set; }
        public DateTime DPP { get; set; }
        public string EquipeMedica { get; set; }
    

    }
}
