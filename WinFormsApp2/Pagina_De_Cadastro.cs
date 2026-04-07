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
    public partial class Pagina_De_Cadastro : Form
    {
        public Pagina_De_Cadastro()
        {
            InitializeComponent();
            btnCadastro_Sair.CausesValidation = false;
        }

        private void txtCadastro_Nome_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCadastro_Nome.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Nome, "Nome é obrigatório! ");
            }
            else
            {
                errorProvider1.SetError(txtCadastro_Nome, "");
            }
        }

        private void txtCadastro_Idade_Validating(object sender, CancelEventArgs e)
        {
            if (!int.TryParse(txtCadastro_Idade.Text, out int idade))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Idade, "Idade inválida");
                return;
            }
            if (idade < 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Idade, "Idade não pode ser negativa.");
                return;
            }
            if (idade < 18)
            {
                errorProvider1.SetError(txtCadastro_Idade, "Você é menor de idade, faça tudo sempre com autorização dos responsaveis.");

            }
            else
            {
                errorProvider1.SetError(txtCadastro_Idade, "aproveite nosso app.");
            }
        }

        private void cbbCadastro_Sexualidade_Validating(object sender, CancelEventArgs e)
        {
            if (cbbCadastro_Sexualidade.SelectedIndex == -1)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbbCadastro_Sexualidade, "Selecione uma opção");
            }
            else
            {
                errorProvider1.SetError(cbbCadastro_Sexualidade, "");
            }
        }

        private void mskCadastro_CPF_Validating(object sender, CancelEventArgs e)
        {
            if (!mskCadastro_CPF.MaskFull)
            {
                e.Cancel = true;
                errorProvider1.SetError(mskCadastro_CPF, "CPF incompleto!");
            }
            else
            {
                errorProvider1.SetError(mskCadastro_CPF, "");
            }
        }

        private void mskCadastro_Telefone_Validating(object sender, CancelEventArgs e)
        {
            if (!mskCadastro_Telefone.MaskFull)
            {
                e.Cancel = true;
                errorProvider1.SetError(mskCadastro_Telefone, "Telefone incompleto! ");
            }
            else
            {
                errorProvider1.SetError(mskCadastro_Telefone, "");
            }
        }

        private void cbbCadastro_Naturalidade_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbbCadastro_Naturalidade.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(cbbCadastro_Naturalidade, "Campo obrigatório");
            }
            else
            {
                errorProvider1.SetError(cbbCadastro_Naturalidade, "");
            }
        }

        private void cbbCadastro_eCivil_Validating(object sender, CancelEventArgs e)
        {
            if (cbbCadastro_eCivil.SelectedIndex == -1)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbbCadastro_eCivil, "Selecione o estado civil. ");
            }
            else
            {
                errorProvider1.SetError(cbbCadastro_eCivil, "");
            }
        }

        private void txtCadastro_Endereco_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCadastro_Endereco.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Endereco, "Endereço é obrigatório. ");
            }
            else
            {
                errorProvider1.SetError(txtCadastro_Endereco, "");
            }
        }

        private void mskCadastro_CEP_Validating(object sender, CancelEventArgs e)
        {
            if (!mskCadastro_CEP.MaskFull)
            {
                e.Cancel = true;
                errorProvider1.SetError(mskCadastro_CEP, "CEP incompleto!");
            }
            else
            {
                errorProvider1.SetError(mskCadastro_CEP, "");
            }
        }

        private void txtCadastro_Email_Validating(object sender, CancelEventArgs e)
        {
            string email = txtCadastro_Email.Text;
            if (string.IsNullOrWhiteSpace(email))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Email, "Email obrigatório.");
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Email, "Digite o email corretamente");

            }
            else
            {
                errorProvider1.SetError(txtCadastro_Email, "");
            }
        }

        private void txtCadastro_Senha_Validating(object sender, CancelEventArgs e)
        {
            string senha = txtCadastro_Senha.Text;

            if (string.IsNullOrWhiteSpace(senha))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Senha, "senha é obrigatória! ");
                return;
            }
            if (senha.Length < 6)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Senha, "Senha deve ter no mínimo 6 caracteres.");
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(senha, @"^(?=.*[A-Za-z])(?=.*\d).+$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_Senha, "Senha deve conter letras e números.");
            }
            else
            {
                errorProvider1.SetError(txtCadastro_Senha, "");
            }
        }

        private void txtCadastro_ConfirmarSenha_Validating(object sender, CancelEventArgs e)
        {
            if (txtCadastro_ConfirmarSenha.Text != txtCadastro_Senha.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCadastro_ConfirmarSenha, "Senhas não coincidem");
            }
            else
            {
                errorProvider1.SetError(txtCadastro_ConfirmarSenha, "");
            }
        }

        private void btnCadastro_Cadastrar_Click(object sender, EventArgs e)
        {
            if (ValidateChildren())
            {
                string cpf = mskCadastro_CPF.Text.Replace(".", "").Replace("-", "");

                string cpfMascarado = "CPF inválido";

                if (cpf.Length == 11)
                {
                    cpfMascarado = $"***.***.***-{cpf.Substring(cpf.Length - 2)}";
                }

                string mensagem = $@"
                 DADOS CADASTRADOS:
 
                 Nome: {txtCadastro_Nome.Text}
                 Idade: {txtCadastro_Idade.Text}
                 Sexualidade: {cbbCadastro_Sexualidade.Text}
                 CPF: {cpfMascarado}
                 Telefone: {mskCadastro_Telefone.Text}
                 Naturalidade: {cbbCadastro_Naturalidade.Text}
                 Estado Civil: {cbbCadastro_eCivil.Text}
                 Endereço: {txtCadastro_Endereco.Text}
                 CEP: {mskCadastro_CEP.Text}
                 Email: {txtCadastro_Email.Text}
                 Senha: ********
                 ";

                MessageBox.Show(mensagem,
                    "Cadastrado com Sucesso!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Corrija os campos inválidos!",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCadastro_LimparTudo_Click(object sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
        "Deseja apagar TODOS os cadastros?",
        "Limpar lista",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
    );

            if (confirmar != DialogResult.Yes)
                return;

            LimparCampos(); // limpa a lista

            MessageBox.Show("Lista de cadastros apagada! 🗑️");
        }
        private void LimparCampos()
        {
            txtCadastro_Nome.Clear();
            txtCadastro_Idade.Clear();
            mskCadastro_CPF.Clear();
            mskCadastro_Telefone.Clear();
            txtCadastro_Endereco.Clear();
            mskCadastro_CEP.Clear();
            txtCadastro_Email.Clear();
            txtCadastro_Senha.Clear();
            txtCadastro_ConfirmarSenha.Clear();

            cbbCadastro_Sexualidade.SelectedIndex = -1;
            cbbCadastro_Naturalidade.SelectedIndex = -1;
            cbbCadastro_eCivil.SelectedIndex = -1;

            errorProvider1.Clear();
            txtCadastro_Nome.Focus();

        }

        private void btnCadastro_Sair_Click(object sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
        "Deseja sair da pagina de cadastro?",
        "Tela de cadastro",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
    );

            if (confirmar != DialogResult.Yes)
                return;

            this.Close();
        }
    }
}