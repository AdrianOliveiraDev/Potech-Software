using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PrototypePotech.Dados;
using PrototypePotech.Modelo;
using PrototypePotech.Servicos;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace PrototypePotech.Forms
{
    public partial class FrmRelatorio : Form
    {
        private static readonly CultureInfo CulturaBrasil = new CultureInfo("pt-BR");
        private RelatorioDAO relatorioDAO = new RelatorioDAO();
        private RelatorioPDFservico pdfservico = new RelatorioPDFservico();
        private DataTable dadosRelatorio;
        RelatorioDAO _dao = new RelatorioDAO();
        public FrmRelatorio()
        {
            InitializeComponent();
            QuestPDF.Settings.License = LicenseType.Community;

            Cbx_relatorio.Items.Add("Clientes");
            Cbx_relatorio.Items.Add("Pedidos");
            Cbx_relatorio.Items.Add("Produtos");

        }

        private void ConfigurarColunas(string tabela)
        {
            if (dgvRelatorios.Columns.Count == 0)
            {
                return;
            }

            dgvRelatorios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            switch (tabela)
            {
                case "Clientes":
                    ConfigurarColuna("id_cliente", "Código", 8, DataGridViewContentAlignment.MiddleCenter);
                    ConfigurarColuna("nome", "Cliente", 25);
                    ConfigurarColuna("cpf", "CPF", 12);
                    ConfigurarColuna("data_nascimento", "Nascimento", 12, DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy");
                    ConfigurarColuna("telefone", "Telefone", 12);
                    ConfigurarColuna("cep", "CEP", 10);
                    ConfigurarColuna("rua", "Rua", 20);
                    ConfigurarColuna("numero", "Nº", 7, DataGridViewContentAlignment.MiddleCenter);
                    ConfigurarColuna("complemento", "Complemento", 12);
                    ConfigurarColuna("bairro", "Bairro", 15);
                    ConfigurarColuna("cidade", "Cidade", 15);
                    ConfigurarColuna("estado", "Estado", 15);
                    break;

                case "Pedidos":
                    ConfigurarColuna("id_pedido", "Pedido", 10, DataGridViewContentAlignment.MiddleCenter);
                    ConfigurarColuna("id_cliente", "Cód. Cliente", 12, DataGridViewContentAlignment.MiddleCenter);
                    ConfigurarColuna("id_vendedor", "Cód. Vendedor", 12, DataGridViewContentAlignment.MiddleCenter);
                    ConfigurarColuna("data_pedido", "Data do Pedido", 20, DataGridViewContentAlignment.MiddleLeft, "dd/MM/yyyy HH:mm");
                    ConfigurarColuna("status_pedido", "Status", 20);
                    ConfigurarColuna("valor_total", "Valor Total", 15, DataGridViewContentAlignment.MiddleCenter, "C2");
                    ConfigurarColuna("forma_pagamento", "Forma de Pagamento", 20, DataGridViewContentAlignment.MiddleLeft);
                    break;

                case "Produtos":
                    ConfigurarColuna("id_produto", "Código do Produto", 12, DataGridViewContentAlignment.MiddleCenter);
                    ConfigurarColuna("nome", "Produto", 30);
                    ConfigurarColuna("codigo", "Código", 12);
                    ConfigurarColuna("linha", "Linha", 15);
                    ConfigurarColuna("cor", "Cor", 12);
                    ConfigurarColuna("quantidade", "Quantidade", 12, DataGridViewContentAlignment.MiddleCenter);
                    ConfigurarColuna("tamanho", "Tamanho", 15);
                    ConfigurarColuna("preco", "Preço", 12, DataGridViewContentAlignment.MiddleRight, "C2");
                    break;
            }
        }

        private void ConfigurarColuna(string nomeColuna, string titulo, int peso,
            DataGridViewContentAlignment alinhamento = DataGridViewContentAlignment.MiddleLeft,
            string formato = null)
        {
            DataGridViewColumn coluna = dgvRelatorios.Columns[nomeColuna];

            if (coluna == null)
            {
                return;
            }

            coluna.HeaderText = titulo;
            coluna.FillWeight = peso;
            coluna.DefaultCellStyle.Alignment = alinhamento;

            if (formato != null)
            {
                coluna.DefaultCellStyle.Format = formato;
                coluna.DefaultCellStyle.FormatProvider = CulturaBrasil;
            }
        }

        private void MostrarNaGrade(DataTable dados, string tabela)
        {
            dgvRelatorios.DataSource = null;
            dgvRelatorios.DataSource = dados;

            ConfigurarColunas(tabela);

            dgvRelatorios.ClearSelection();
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

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (Cbx_relatorio.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione uma tabela");
                return;
            }
            try
            {
                string tabela = Cbx_relatorio.SelectedItem.ToString();
                dadosRelatorio = relatorioDAO.BuscarDados(tabela);
                
                MostrarNaGrade(dadosRelatorio, tabela);

                MostrarAviso("Dados Carregados.");
                AtualizarTotal();
            }
            catch (Exception ex)
            {
                MostrarAviso("Erro: " + ex.Message);
            }
        }

        private void btnGerarPdf_Click(object sender, EventArgs e)
        {
            if (dadosRelatorio == null || dadosRelatorio.Rows.Count == 0)
            {
                MostrarAviso("Consulte os dados primeiro!");
                return;
            }
            string tipo = Cbx_relatorio.SelectedItem?.ToString() ?? "Geral";

            SaveFileDialog salvar = new SaveFileDialog();
            salvar.Filter = "PDF (*.pdf)|*.pdf";
            salvar.FileName = $"Relatório POTECH-{tipo}.pdf";

            if (salvar.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string titulo = "RELATÓRIO DE " + Cbx_relatorio.SelectedItem.ToString().ToUpper();

                    pdfservico.GerarRelatorio(dadosRelatorio, salvar.FileName, titulo);
                    MostrarAviso("PDF gerado com sucesso");
                }
                catch (Exception ex)
                {
                    MostrarAviso("Erro ao gerar PDF: " + ex.Message);
                }
            }

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            dgvRelatorios.DataSource = null;
            dadosRelatorio = null;
            Cbx_relatorio.SelectedIndex = -1;
        }

        private void AtualizarTotal()
        {
            string tabela = Cbx_relatorio.Text;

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
        private void Cbx_relatorio_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FrmRelatorio_Load(object sender, EventArgs e)
        {
            Rectangle areaTrabalho = Screen.FromControl(this).WorkingArea;

            if (areaTrabalho.Width < 1920 || areaTrabalho.Height < 1080)
            {
                this.AutoScroll = true;
            }

            if (Conexao.TestarConexao(out string mensagem))
            {
                lblStatus.Text = mensagem;

            }
            else
            {
                lblStatus.Text = "Sem conexão com o banco de dados.";
                MessageBox.Show(
                    mensagem + "\n\nVerifique se o MySQL (XAMPP) está ligado " +
                    "e se o banco potechdb foi criado com o script PotechDB.sql.",
                    "Falha na conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        
        private void MostrarNaGrade(DataTable dados)
        {
            dgvRelatorios.DataSource = null;
            dgvRelatorios.DataSource = dados;

            dgvRelatorios.ClearSelection();
        }
        private static void MostrarErroBanco(MySqlException ex)
        {
            MessageBox.Show($"Erro no banco: {ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private static void MostrarAviso(string mensagem)
        {
            MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
