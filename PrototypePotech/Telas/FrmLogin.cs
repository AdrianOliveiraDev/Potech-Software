namespace PrototypePotech
{
    public partial class FrmLogin : Form
    {
        const string nomeUsuario = "adm";
        const string senhaUsuario = "adm";

        public FrmLogin()
        {
            InitializeComponent();
        }

        private static void MostrarAviso(string mensagem)
        {
            MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txbUsuario.Text) ||
                string.IsNullOrEmpty(txbSenha.Text))
            {
                MostrarAviso("Digite o nome do usuário e senha!");
                return false;
            }

            if (txbUsuario.Text != nomeUsuario ||
                txbSenha.Text != senhaUsuario)
            {
                MostrarAviso("Nome de usuário ou senha inválidos!");
                return false;
            }

            return true;
        }


        private void btnMenuEntrar_Click(object sender, EventArgs e)
        {

            
            if (ValidarCampos() == false)
            {
                return;
            }

            FrmMenu telaMenu = new FrmMenu();
            telaMenu.Show();
            this.Hide();
        }

        private void btnMenuSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            Rectangle areaTrabalho = Screen.FromControl(this).WorkingArea;

            if (areaTrabalho.Width < 1920 || areaTrabalho.Height < 1080)
            {
                this.AutoScroll = true;
            }
        }
    }
}
