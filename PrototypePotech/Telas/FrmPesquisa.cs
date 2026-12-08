using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using PrototypePotech.Dados;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PrototypePotech.Forms
{
    public partial class FrmPesquisa : Form
    {
        private readonly PesquisaDAO _pesquisaDAO = new PesquisaDAO();

        public FrmPesquisa()
        {
            InitializeComponent();
        }
        private void LimparCampos()
        {
            txb_Codigo.Clear();
            cbxBaixoEstoque.Checked = false;
            dgvDados.DataSource = null;

        }

        private void btnMenuInicio_Click(object sender, EventArgs e)
        {
            FrmMenu telaInicio = new FrmMenu();

            telaInicio.Show();
            this.Close();
        }

        private void btnMenuClientes_Click(object sender, EventArgs e)
        {
            FrmClientes telaClientes = new FrmClientes();

            telaClientes.Show();
            this.Close();
        }

        private void btnMenuPedidos_Click(object sender, EventArgs e)
        {
            FrmPedidos telaPedidos = new FrmPedidos();

            telaPedidos.Show();
            this.Close();
        }

        private void btnMenuProdutos_Click(object sender, EventArgs e)
        {
            FrmProdutos telaProdutos = new FrmProdutos();

            telaProdutos.Show();
            this.Close();
        }

        private void btnMenuPesquisar_Click(object sender, EventArgs e)
        {
            FrmPesquisa telaPesquisa = new FrmPesquisa();

            telaPesquisa.Show();
            this.Close();
        }

        private void btnMenuRelatorio_Click(object sender, EventArgs e)
        {
            FrmRelatorio telaRelatorio = new FrmRelatorio();

            telaRelatorio.Show();
            this.Close();
        }

        private void btnMenuSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtnLimpar_Click(object sender, EventArgs e)

        {
            LimparCampos();
        }


        private void CbxTipoTabela_SelectedIndexChanged(object sender, EventArgs e)

        {
            cbxTipoTabela.Items.Add("Clientes");   
            cbxTipoTabela.Items.Add("Produtos");
            cbxTipoTabela.Items.Add("Pedidos");

            cbxBaixoEstoque.Visible = false;

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            
            if (cbxTipoTabela.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma tabela primeiro.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                
                dgvDados.DataSource = null;

                
                switch (cbxTipoTabela.SelectedItem.ToString())
                {
                    case "Clientes":
                        dgvDados.DataSource = _pesquisaDAO.ListarClientesTodos();
                        AtualizarTotal();
                        break;

                    case "Produtos":
                        dgvDados.DataSource = _pesquisaDAO.ListarProdutosTodos();
                        AtualizarTotal();
                        break;

                    case "Pedidos":
                        dgvDados.DataSource = _pesquisaDAO.ListarPedidosTodos();
                        AtualizarTotal();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar dados: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FrmPesquisa_Load(object sender, EventArgs e)
        {
            Rectangle areaTrabalho = Screen.FromControl(this).WorkingArea;

            if (areaTrabalho.Width < 1920 || areaTrabalho.Height < 1080)
            {
                this.AutoScroll = true;
            }

            cbxTipoTabela.Items.Add("Clientes");
            cbxTipoTabela.Items.Add("Produtos");
            cbxTipoTabela.Items.Add("Pedidos");

            cbxBaixoEstoque.Visible = false;

            try
            {
                if (Conexao.TestarConexao(out string mensagem))
                {
                    lblStatus.Text = mensagem;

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
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inicializar a tela: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AtualizarTotal()
        {
            string tabela = cbxTipoTabela.Text;
            
            if (tabela == "Clientes")
            {
                try
                {
                    ClienteDAO _dao = new ClienteDAO();
                    lblTotal.Text = $"Total cadastrado: {(_dao.ContarClientes())} cliente(s)";
                }
                catch (MySqlException)
                {
                    lblTotal.Text = "Total cadastrado: -";
                }
            }
            else if (tabela == "Pedidos")
            {
                try
                {
                    PedidosDAO _dao = new PedidosDAO();
                    lblTotal.Text = $"Total cadastrado: {(_dao.ContarPedidos())} pedido(s)";
                }
                catch (MySqlException)
                {
                    lblTotal.Text = "Total cadastrado: -";
                }
            }
            else if (tabela == "Produtos")
            {
                try
                {
                    ProdutoDAO _dao = new ProdutoDAO();
                    lblTotal.Text = $"Total cadastrado: {(_dao.ContarProdutos())} produto(s)";
                }
                catch (MySqlException)
                {
                    lblTotal.Text = "Total cadastrado: -";
                }
            }
        }
        private void label6_Click(object sender, EventArgs e)
        {

        }



        private void btn_Pesquisar_Click(object sender, EventArgs e)
        {
            
            if (cbxTipoTabela.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma tabela primeiro.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            string tabela = cbxTipoTabela.Text;
            string filtro = cbxFiltro.Text;
            string valor = txb_Codigo.Text.Trim();
            bool baixoEstoque = cbxBaixoEstoque.Visible && cbxBaixoEstoque.Checked;

            
            if (valor == "" && !baixoEstoque)
            {
                MessageBox.Show("Digite um valor para pesquisar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                dgvDados.DataSource = null;

                
                if (tabela == "Clientes")
                {
                    if (filtro == "Nome")
                    {
                        dgvDados.DataSource = _pesquisaDAO.BuscarClientesPorNome(valor);
                    }
                    else if (filtro == "CPF")
                    {
                        dgvDados.DataSource = _pesquisaDAO.BuscarClientesPorCpf(valor);
                    }
                    else if (filtro == "Código")
                    {
                        int id;
                        if (!int.TryParse(valor, out id))
                        {
                            MessageBox.Show("O código deve ser numérico.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        dgvDados.DataSource = _pesquisaDAO.BuscarClientePorId(id);
                    }
                }

                else if (tabela == "Produtos")
                {
                    if (baixoEstoque && valor == "")
                    {
                        dgvDados.DataSource = _pesquisaDAO.ListarProdutosBaixoEstoque();
                    }
                    else if (filtro == "Nome")
                    {
                        dgvDados.DataSource = _pesquisaDAO.BuscarProdutosPorNome(valor);
                    }
                    else if (filtro == "Identificação do Produto")
                    {
                        int id;
                        if (!int.TryParse(valor, out id))
                        {
                            MessageBox.Show("O ID deve ser numérico.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        dgvDados.DataSource = _pesquisaDAO.BuscarProdutoPorId(id);
                    }
                    else if (filtro == "Estoque")
                    {
                        int quantidade;
                        if (!int.TryParse(valor, out quantidade))
                        {
                            MessageBox.Show("O estoque deve ser numérico.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        dgvDados.DataSource = _pesquisaDAO.BuscarProdutosPorEstoque(quantidade);
                    }
                }

                
                else if (tabela == "Pedidos")
                {
                    int numero;
                    if (!int.TryParse(valor, out numero))
                    {
                        MessageBox.Show("O valor deve ser numérico.", "Aviso",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (filtro == "Nº Pedido")
                    {
                        dgvDados.DataSource = _pesquisaDAO.BuscarPedidoPorId(numero);
                    }
                    else if (filtro == "Cód. Cliente")
                    {
                        dgvDados.DataSource = _pesquisaDAO.BuscarPedidosPorCliente(numero);
                    }
                }

                
                if (dgvDados.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum registro encontrado.", "Pesquisa",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao pesquisar: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbxTipoTabela_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            cbxFiltro.Items.Clear();
            txb_Codigo.Clear();
            cbxBaixoEstoque.Checked = false;
            cbxBaixoEstoque.Visible = false;

            if (cbxTipoTabela.Text == "Clientes")
            {
                cbxFiltro.Items.Add("Nome");
                cbxFiltro.Items.Add("CPF");
                cbxFiltro.Items.Add("Código");
            }

            if (cbxTipoTabela.Text == "Produtos")
            {
                cbxFiltro.Items.Add("Nome");
                cbxFiltro.Items.Add("Identificação do Produto");
                cbxFiltro.Items.Add("Estoque");
                cbxBaixoEstoque.Visible = true;
            }

            if (cbxTipoTabela.Text == "Pedidos")
            {
                cbxFiltro.Items.Add("Nº Pedido");
                cbxFiltro.Items.Add("Cód. Cliente");
            }

            
            if (cbxFiltro.Items.Count > 0)
                cbxFiltro.SelectedIndex = 0;
        }

        private void dgvDados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
