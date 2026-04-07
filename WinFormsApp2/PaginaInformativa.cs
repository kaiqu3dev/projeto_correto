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
    public partial class PaginaInformativa : Form
    {
        public PaginaInformativa()
        {
            InitializeComponent();
        }

        private void btnPaginaInformativa_Agendar_Click(object sender, EventArgs e)
        {
            PaginaDeAgendamento tela = new PaginaDeAgendamento();
            this.Hide();
            tela.ShowDialog();

            this.Show();
        }

        private void btnPaginaInformativa_Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
