using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;


namespace WinFormsApp2
{
    public partial class PaginaDeLogin : Form
    {
        private void ArredondarBotao()
        {
            btnLogin.Region = Region.FromHrgn(
                CreateRoundRectRgn(
                0,
                0,
                btnLogin.Width,
                btnLogin.Height,
                20,
                20));
            btnEsqueciSenha.Region = Region.FromHrgn(
                CreateRoundRectRgn(
                0,
                0,
                btnEsqueciSenha.Width,
                btnEsqueciSenha.Height,
                20,
                20));
            btnCadastrar.Region = Region.FromHrgn(
                CreateRoundRectRgn(
                0,
                0,
                btnCadastrar.Width,
                btnCadastrar.Height,
                20,
                20));
        }
        private void ArredondarTextBox()
        {
            txtLogin.Region = Region.FromHrgn(
                CreateRoundRectRgn(
                0,
                0,
                txtLogin.Width,
                txtLogin.Height,
                15,
                15));

            txtSenha.Region = Region.FromHrgn(
                CreateRoundRectRgn(
                0,
                0,
                txtSenha.Width,
                txtSenha.Height,
                15,
                15));
        }
        public PaginaDeLogin()
        {
            InitializeComponent();
            pictureBox1.Controls.Add(panelTransparente1);
            Controls.Add(pictureBox1);

            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);

            this.UpdateStyles();
            panelTransparente1.BackColor = Color.FromArgb(100, 160, 220, 190);




        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panelTransparente1.Region = System.Drawing.Region.FromHrgn(
            CreateRoundRectRgn(0, 0, panelTransparente1.Width, panelTransparente1.Height, 30, 30));

            panelTransparente1.BackColor = Color.FromArgb(100, 160, 220, 190);
            panelTransparente1.Region = Region.FromHrgn(
    CreateRoundRectRgn(0, 0, panelTransparente1.Width, panelTransparente1.Height, 30, 30));

            ArredondarBotao();
            ArredondarTextBox();


        }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            Pagina_De_Cadastro Cadastro = new Pagina_De_Cadastro();
            this.Hide();
            Cadastro.ShowDialog();

            this.Show(); ;
        }
    }
}
