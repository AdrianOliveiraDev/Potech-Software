using MySql.Data.MySqlClient;
using PrototypePotech.Dados;
using PrototypePotech.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QuestPDF.Helpers.Colors;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.LinkLabel;

namespace PrototypePotech.Forms
{
    public partial class FrmProdutos : Form
    {
        ProdutoDAO produtoDao = new ProdutoDAO();
        private int idSelecionado = 0;

        private static readonly CultureInfo CulturaBrasil = new CultureInfo("pt-BR");
        public FrmProdutos()
        {
            InitializeComponent();
        }
        private void LimparCampos()
        {

            cbxLinha.SelectedIndex = -1;
            txb_Nome.Clear();
            txb_Tamanho.Clear();
            txb_Preco.Clear();
            txb_Cor.Clear();
            txb_Codigo.Clear();
            NudQuantidade.Value = 0;
        }
        private bool ValidarCampos()
        {
            if (
                string.IsNullOrWhiteSpace(txb_Nome.Text) ||
                string.IsNullOrWhiteSpace(txb_Tamanho.Text) ||
                string.IsNullOrWhiteSpace(txb_Preco.Text) ||
                string.IsNullOrWhiteSpace(txb_Cor.Text) ||
                string.IsNullOrWhiteSpace(txb_Codigo.Text))
            {
                MostrarAviso("Digite as informações nos campos!");
                return false;
            }
            if (cbxLinha.SelectedIndex == -1)
            {
                MostrarAviso("Escolha uma linha e cor!");
                return false;
            }
            if (NudQuantidade.Value < 0)
            {
                MostrarAviso("Adicione uma quantidade para o produto!");
                return false;
            }
            return true;
        }

        private static void MostrarAviso(string mensagem)
        {
            MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void MostrarErroBanco(MySqlException ex)
        {
            MessageBox.Show($"Erro no banco: {ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static decimal LerPreco(string texto)
        {
            string normalizado = texto.Trim().Replace(".", ",");
            return decimal.Parse(normalizado, NumberStyles.AllowDecimalPoint, CulturaBrasil);
        }
        private void CarregarTodos()
        {
            try
            {
                MostrarNaGrade(produtoDao.ListarTodos());
            }
            catch (MySqlException ex)
            {
                MostrarErroBanco(ex);
            }
        }

        private void MostrarNaGrade(List<Produto> produtos)
        {
            dgvProdutos.DataSource = null;
            dgvProdutos.DataSource = produtos;
            ConfigurarColunas();
            dgvProdutos.ClearSelection();
            AtualizarTotal();
        }

        private void ConfigurarColunas()
        {
            if (dgvProdutos.Columns.Count == 0)
            {
                return;
            }

            DataGridViewColumn colunaIdProduto = dgvProdutos.Columns["Id_Produto"];
            colunaIdProduto.HeaderText = "Identificação do Produto";
            colunaIdProduto.FillWeight = 15;
            colunaIdProduto.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewColumn colunaNome = dgvProdutos.Columns["Nome"];
            colunaNome.HeaderText = "Produto";
            colunaNome.FillWeight = 55;

            DataGridViewColumn colunaCodigo = dgvProdutos.Columns["Codigo"];
            colunaCodigo.HeaderText = "Código";
            colunaCodigo.FillWeight = 25;

            DataGridViewColumn colunaLinha = dgvProdutos.Columns["Linha"];
            colunaLinha.HeaderText = "Linha";
            colunaLinha.FillWeight = 45;

            DataGridViewColumn colunaCor = dgvProdutos.Columns["Cor"];
            colunaCor.HeaderText = "Cor";
            colunaCor.FillWeight = 45;


            DataGridViewColumn colunaTamanho = dgvProdutos.Columns["Tamanho"];
            colunaTamanho.HeaderText = "Tamanho";
            colunaTamanho.FillWeight = 25;

            DataGridViewColumn colunaQuantidade = dgvProdutos.Columns["Quantidade"];
            colunaQuantidade.HeaderText = "Quantidade";
            colunaQuantidade.FillWeight = 15;
            colunaQuantidade.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewColumn colunaPreco = dgvProdutos.Columns["Preco"];
            colunaPreco.HeaderText = "Preço";
            colunaPreco.FillWeight = 15;
            colunaPreco.DefaultCellStyle.Format = "C2";
            colunaPreco.DefaultCellStyle.FormatProvider = CulturaBrasil;
            colunaPreco.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void AtualizarTotal()
        {
            try
            {
                lblTotal.Text = $"Total cadastrado: {produtoDao.ContarProdutos()} produto(s)";
            }
            catch (MySqlException)
            {
                lblTotal.Text = "Total cadastrado: -";
            }
        }

        private Produto MontarProduto()
        {
            var produto = new Produto();
            
            produto.Nome = txb_Nome.Text.Trim();
            produto.Codigo = txb_Codigo.Text.Trim();
            produto.Tamanho = txb_Tamanho.Text.Trim();
            produto.Quantidade = (int)NudQuantidade.Value;
            produto.Linha = cbxLinha.Text;
            produto.Cor = txb_Cor.Text.Trim();
            produto.Preco = LerPreco(txb_Preco.Text);

            return produto;
        }
        

        private void FrmProdutos_Load(object sender, EventArgs e)
        {
            Rectangle areaTrabalho = Screen.FromControl(this).WorkingArea;

            if (areaTrabalho.Width < 1920 || areaTrabalho.Height < 1080)
            {
                this.AutoScroll = true;
            }

            if (Conexao.TestarConexao(out string mensagem))
            {
                lblStatus.Text = mensagem;
                CarregarTodos();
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

        private void btnMenuInicio_Click(object sender, EventArgs e)
        {
            FrmMenu telaMenu = new FrmMenu();

            telaMenu.Show();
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

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                Produto produto = MontarProduto();
                int novoId = produtoDao.Inserir(produto);

                MostrarAviso($"Produto salvo com o código {novoId}!");
                LimparCampos();
                CarregarTodos();
            }
            catch (FormatException)
            {
                MostrarAviso("Preço inválido. Use o formato 89,90.");
                txb_Preco.Focus();
            }
            catch (MySqlException ex)
            {
                MostrarErroBanco(ex);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MostrarAviso("Por favor, selecione um produto na tabela antes de atualizar.");
                return;
            }

            if (!ValidarCampos())
            {
                return;
            }

            try
            {
                Produto produto = MontarProduto();
                produto.Id_Produto = idSelecionado;
                bool atualizou = produtoDao.Atualizar(produto);
                if (atualizou)
                {
                    MostrarAviso("Produto Atualizado!");
                    LimparCampos();
                    CarregarTodos();
                }
            }
            catch (FormatException)
            {
                MostrarAviso("Preço inválido. Use o formato 89,90.");
                txb_Preco.Focus();
            }
            catch (MySqlException ex)
            {
                MostrarErroBanco(ex);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MostrarAviso("Por favor, selecione um produto na tabela antes de excluir.");
                return;
            }

            if (produtoDao.ContarItensDoProduto(idSelecionado) > 0)
            {
                MessageBox.Show("Este produto já foi vendido e não pode ser excluído.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult resposta = MessageBox.Show("Deseja excluir este produto?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    produtoDao.Excluir(idSelecionado);

                    MostrarAviso("Produto excluído!");
                    LimparCampos();
                    CarregarTodos();
                }
                catch (MySqlException ex)
                {
                    MostrarAviso("Não foi possível excluir o produto: " + ex.Message);
                }
            }
        }

        private void dgvProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvProdutos.Rows[e.RowIndex];

                idSelecionado = Convert.ToInt32(linha.Cells[0].Value);
                txb_Codigo.Text = linha.Cells["Codigo"].Value.ToString();
                txb_Nome.Text = linha.Cells["Nome"].Value.ToString();
                txb_Tamanho.Text = linha.Cells["Tamanho"].Value.ToString();
                txb_Preco.Text = linha.Cells["Preco"].Value.ToString();
                NudQuantidade.Value = Convert.ToDecimal(linha.Cells["Quantidade"].Value);

                cbxLinha.Text = linha.Cells["Linha"].Value.ToString();
                txb_Cor.Text = linha.Cells["Cor"].Value.ToString();
            }
        }

        private void txb_Codigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txb_Cor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
