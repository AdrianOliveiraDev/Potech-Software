using MySql.Data.MySqlClient;
using PrototypePotech.Dados;
using PrototypePotech.Forms;
using PrototypePotech.Modelo;
using System.Globalization;
using System.Windows.Forms;

namespace PrototypePotech
{
    public partial class FrmClientes : Form
    {
        ClienteDAO clienteDAO = new ClienteDAO();

        private int idSelecionado = 0;


        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            Rectangle areaTrabalho = Screen.FromControl(this).WorkingArea;

            if (areaTrabalho.Width < 1920 || areaTrabalho.Height < 1080)
            {
                this.AutoScroll = true;
            }

            if (Conexao.TestarConexao(out string mensagem))
            {
                lblStatus.Text = mensagem;
                CarregarTabela();
            }
            else
            {
                lblStatus.Text = "Sem conexão com o banco de dados.";
                MessageBox.Show(
                    mensagem + "\nVerifique se o MySQL (XAMPP) está ligado " +
                    "e se o banco potechdb foi criado com o script PotechDB.sql.",
                    "Falha na conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ConfigurarColunas()
        {
            if (dgvClientes.Columns.Count == 0)
            {
                return;
            }

            DataGridViewColumn colunaIdCliente = dgvClientes.Columns["Id_Cliente"];
            colunaIdCliente.HeaderText = "Código do Cliente";
            colunaIdCliente.FillWeight = 15;
            colunaIdCliente.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewColumn colunaNome = dgvClientes.Columns["Nome"];
            colunaNome.HeaderText = "Cliente";
            colunaNome.FillWeight = 15;

            DataGridViewColumn colunaCpf = dgvClientes.Columns["Cpf"];
            colunaCpf.HeaderText = "CPF";
            colunaCpf.FillWeight = 10;

            DataGridViewColumn colunaTelefone = dgvClientes.Columns["Telefone"];
            colunaTelefone.HeaderText = "Telefone";
            colunaTelefone.FillWeight = 15;


            DataGridViewColumn colunaCep = dgvClientes.Columns["Cep"];
            colunaCep.HeaderText = "CEP";
            colunaCep.FillWeight = 15;

            DataGridViewColumn colunaRua = dgvClientes.Columns["Rua"];
            colunaRua.HeaderText = "Rua";
            colunaRua.FillWeight = 15;

            DataGridViewColumn colunaNumero = dgvClientes.Columns["Numero"];
            colunaNumero.HeaderText = "Número";
            colunaNumero.FillWeight = 10;

            DataGridViewColumn colunaComplemento = dgvClientes.Columns["Complemento"];
            colunaComplemento.HeaderText = "Complemento";
            colunaComplemento.FillWeight = 15;

            DataGridViewColumn colunaDataNascimento = dgvClientes.Columns["Data_Nascimento"];
            colunaDataNascimento.HeaderText = "Data de Nascimento";
            colunaDataNascimento.FillWeight = 10;


            DataGridViewColumn colunaBairro = dgvClientes.Columns["Bairro"];
            colunaBairro.HeaderText = "Bairro";
            colunaBairro.FillWeight = 16;

            DataGridViewColumn colunaCidade = dgvClientes.Columns["Cidade"];
            colunaCidade.HeaderText = "Cidade";
            colunaCidade.FillWeight = 15;

            DataGridViewColumn colunaEstado = dgvClientes.Columns["Estado"];
            colunaEstado.HeaderText = "Estado";
            colunaEstado.FillWeight = 10;
        }

        private void AtualizarTotal()
        {
            try
            {
                lblTotal.Text = $"Total cadastrado: {clienteDAO.ContarClientes()} Clientes(s)";
            }
            catch (MySqlException)
            {
                lblTotal.Text = "Total cadastrado: -";
            }
        }

        private void CarregarTabela()
        {
            AtualizarTotal();
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = clienteDAO.ListarTodos();
            ConfigurarColunas();
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            txbNome.Clear();
            txbCpf.Clear();
            mtxb_DataNascimento.Clear();
            mtxb_Telefone.Clear();
            txbRua.Clear();
            txbComplemento.Clear();
            txbBairro.Clear();
            txbCep.Clear();
            txbCidade.Clear();
            cbxEstado.SelectedIndex = -1;
            txbNumero.Clear();
        }

        private static void MostrarAviso(string mensagem)
        {
            MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txbNome.Text) ||
                string.IsNullOrEmpty(txbCpf.Text) ||
                string.IsNullOrEmpty(txbRua.Text) ||
                string.IsNullOrEmpty(txbNumero.Text) ||
                string.IsNullOrEmpty(txbBairro.Text) ||
                string.IsNullOrEmpty(txbCep.Text)
                )
            {
                MostrarAviso("Preencha todos os campos que são obrigatórios!");
                return false;
            }

            if (!mtxb_DataNascimento.MaskCompleted)
            {
                MostrarAviso("Digite a data de nascimento completa (dd/mm/aaaa).");
                return false;
            }

            if (!DateTime.TryParseExact(mtxb_DataNascimento.Text, "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataValida))
            {
                MostrarAviso("Data de nascimento inválida.");
                return false;
            }

            if (dataValida > DateTime.Today)
            {
                MostrarAviso("A data de nascimento não pode ser no futuro.");
                return false;
            }

            if (!mtxb_Telefone.MaskCompleted)
            {
                MostrarAviso("Digite o telefone completo com DDD.");
                return false;
            }

            if (txbCpf.Text.Length != 11)
            {
                MostrarAviso("O CPF deve ter 11 números!");
                return false;
            }

            if (txbCep.Text.Length != 8)
            {
                MostrarAviso("O CEP deve ter 8 números!");
                return false;
            }

            if (cbxEstado.SelectedIndex == -1)
            {
                MostrarAviso("Selecione um estado!");
                return false;
            }

            return true;
        }


        private Cliente MontarCliente()
        {
            Cliente cliente = new Cliente();
            cliente.Nome = txbNome.Text;
            cliente.Cpf = txbCpf.Text;
            cliente.Data_Nascimento = DateTime.ParseExact(mtxb_DataNascimento.Text, "dd/MM/yyyy",
            CultureInfo.InvariantCulture);
            cliente.Telefone = mtxb_Telefone.Text;
            cliente.Rua = txbRua.Text;
            cliente.Numero = (txbNumero.Text);
            cliente.Complemento = txbComplemento.Text;
            cliente.Bairro = txbBairro.Text;
            cliente.Cep = txbCep.Text;
            cliente.Cidade = txbCidade.Text;
            cliente.Estado = cbxEstado.Text;
            return cliente;
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvClientes.Rows[e.RowIndex];

                idSelecionado = Convert.ToInt32(linha.Cells["Id_Cliente"].Value);
                txbNome.Text = linha.Cells["Nome"].Value.ToString();
                txbCpf.Text = linha.Cells["Cpf"].Value.ToString();
                mtxb_DataNascimento.Text = Convert.ToDateTime(linha.Cells["Data_Nascimento"].Value).ToString("dd/MM/yyyy");
                mtxb_Telefone.Text = linha.Cells["Telefone"].Value.ToString();
                txbRua.Text = linha.Cells["Rua"].Value.ToString();
                txbComplemento.Text = linha.Cells["Complemento"].Value.ToString();
                txbBairro.Text = linha.Cells["Bairro"].Value.ToString();
                txbCep.Text = linha.Cells["Cep"].Value.ToString();
                txbCidade.Text = linha.Cells["Cidade"].Value.ToString();
                cbxEstado.Text = linha.Cells["Estado"].Value.ToString();
                txbNumero.Text = linha.Cells["Numero"].Value.ToString();

            }
        }


        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos() == false)
            {
                return;
            }

            try
            {
                Cliente cliente = MontarCliente();
                clienteDAO.Inserir(cliente);

                MostrarAviso("Cliente cadastrado!");
                LimparCampos();
                CarregarTabela();
            }
            catch (Exception ex)
            {
                MostrarAviso("Erro: " + ex.Message);
            }
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Clique em um cliente na tabela primeiro!");
                return;
            }

            if (ValidarCampos() == false)
            {
                return;
            }

            try
            {
                Cliente cliente = MontarCliente();
                cliente.Id_Cliente = idSelecionado;

                clienteDAO.Atualizar(cliente);

                MostrarAviso("Cliente atualizado!");
                LimparCampos();
                CarregarTabela();
            }
            catch (Exception ex)
            {
                MostrarAviso("Erro: " + ex.Message);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MostrarAviso("Clique em um cliente na tabela primeiro!");
                return;
            }

            if (clienteDAO.ContarPedidosDoCliente(idSelecionado) > 0)
            {
                MessageBox.Show("Este cliente possui pedidos cadastrados e não pode ser excluído.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resposta = MessageBox.Show("Deseja excluir este cliente?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    clienteDAO.Excluir(idSelecionado);

                    MostrarAviso("Cliente excluído!");
                    LimparCampos();
                    CarregarTabela();
                }
                catch (MySqlException ex)
                {
                    MostrarAviso("Não foi possível excluir o cliente: " + ex.Message);
                }
            }
        }

        private void btnMenuInicio_Click(object sender, EventArgs e)
        {
            FrmMenu tela = new FrmMenu();
            tela.Show();
            this.Close();
        }

        private void btnMenuClientes_Click(object sender, EventArgs e)
        {
            FrmClientes tela = new FrmClientes();
            tela.Show();
            this.Close();
        }

        private void btnMenuPedidos_Click(object sender, EventArgs e)
        {
            FrmPedidos tela = new FrmPedidos();
            tela.Show();
            this.Close();
        }

        private void btnMenuProdutos_Click(object sender, EventArgs e)
        {
            FrmProdutos tela = new FrmProdutos();
            tela.Show();
            this.Close();
        }

        private void btnMenuPesquisar_Click(object sender, EventArgs e)
        {
            FrmPesquisa tela = new FrmPesquisa();
            tela.Show();
            this.Close();
        }

        private void btnMenuRelatorio_Click(object sender, EventArgs e)
        {
            FrmRelatorio tela = new FrmRelatorio();
            tela.Show();
            this.Close();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void txbEstado_TextChanged(object sender, EventArgs e)
        {
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txb_Nome_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnMenuSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void mtxb_DataNascimento_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void FrmClientes_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void SomenteDigitos_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txbCpf_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txbCep_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}

