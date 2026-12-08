using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PrototypePotech.Dados;
using PrototypePotech.Forms;
using PrototypePotech.Modelo;
using System.Globalization;

namespace PrototypePotech
{
    public partial class FrmPedidos : Form
    {
        private const int IdVendedorPadrao = 1;
        PedidosDAO _dao = new PedidosDAO();
        ProdutoDAO _produtoDao = new ProdutoDAO();
        ClienteDAO _clienteDao = new ClienteDAO();
        private Label lblValorTotal;
        public FrmPedidos()
        {
            InitializeComponent();
        }
        

        private void FrmPedidos_Load(object sender, EventArgs e)
        {
            Rectangle areaTrabalho = Screen.FromControl(this).WorkingArea;

            if (areaTrabalho.Width < 1920 || areaTrabalho.Height < 1080)
            {
                this.AutoScroll = true;
            }

            try
            {
                if (Conexao.TestarConexao(out string mensagem))
                {
                    lblStatus.Text = mensagem;
                    AtualizarTotalPedidos();
                    ConfigurarTela();
                    CarregarProdutos();
                    CarregarClientes();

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

        #region Configuração e carga de dados

        private void ConfigurarTela()
        {
            foreach (var dgv in new[] { dgv_produtos, dgv_pedidos })
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.MultiSelect = false;
                dgv.ReadOnly = true;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.RowHeadersVisible = false;
            }

            cbx_nome_cliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cbx_forma_pagamento.DropDownStyle = ComboBoxStyle.DropDownList;

            txb_Cpf.ReadOnly = true;   
            txb_data.ReadOnly = true;
            txb_data.Text = DateTime.Now.ToString("dd/MM/yyyy");

            
            lblValorTotal = new Label
            {

                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.MintCream,
                BackColor = Color.DarkSlateGray,
                Location = new Point(558, 418),
                Text = "Total: R$ 0,00"
            };
            panel5.Controls.Add(lblValorTotal);

            CriarColunasPedido();
        }

        private void CriarColunasPedido()
        {
            dgv_pedidos.Columns.Clear();
            dgv_pedidos.Columns.Add("IdProduto", "Id");
            dgv_pedidos.Columns.Add("Produto", "Produto");
            dgv_pedidos.Columns.Add("Quantidade", "Qtd.");
            dgv_pedidos.Columns.Add("PrecoUnitario", "Preço Unit.");
            dgv_pedidos.Columns.Add("PrecoTotal", "Total");

            dgv_pedidos.Columns["IdProduto"].Visible = false;
            dgv_pedidos.Columns["PrecoUnitario"].DefaultCellStyle.Format = "C2";
            dgv_pedidos.Columns["PrecoTotal"].DefaultCellStyle.Format = "C2";
        }

        private void CarregarProdutos()
        {
            try
            {
                dgv_produtos.DataSource = _produtoDao.ListarParaPedido();

                dgv_produtos.Columns["id_produto"].Visible = false;
                dgv_produtos.Columns["nome"].HeaderText = "Produto";
                dgv_produtos.Columns["cor"].HeaderText = "Cor";
                dgv_produtos.Columns["tamanho"].HeaderText = "Tamanho";
                dgv_produtos.Columns["preco"].HeaderText = "Preço";
                dgv_produtos.Columns["preco"].DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar produtos do banco: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CarregarClientes()
        {
            try
            {
                cbx_nome_cliente.DataSource = _clienteDao.ListarParaPedido();
                cbx_nome_cliente.DisplayMember = "nome";
                cbx_nome_cliente.ValueMember = "id_cliente";
                cbx_nome_cliente.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar clientes do banco: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbx_nome_cliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_nome_cliente.SelectedItem != null)
            {
                if (cbx_nome_cliente.SelectedItem is DataRowView linha)
                {
                    txb_Cpf.Text = linha["cpf"] != DBNull.Value ? linha["cpf"].ToString() : string.Empty;
                }
                else
                {

                    var clienteSelecionado = cbx_nome_cliente.SelectedItem;
                    var propriedadeCpf = clienteSelecionado.GetType().GetProperty("Cpf");

                    if (propriedadeCpf != null)
                    {
                        var valorCpf = propriedadeCpf.GetValue(clienteSelecionado, null);
                        txb_Cpf.Text = valorCpf != null ? valorCpf.ToString() : string.Empty;
                    }
                }
            }
            else
            {
                txb_Cpf.Clear();
            }
        }

        private void AtualizarTotalPedidos()
        {
            try
            {
                lblTotal.Text = $"Total cadastrado: {(_dao.ContarPedidos())} pedido(s)";
            }
            catch (MySqlException)
            {
                lblTotal.Text = "Total cadastrado: -";
            }
        }

        #endregion

        #region Botões de Ação do Pedido

        private void btn_Adicionar_Pedido_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgv_produtos.CurrentRow == null)
                {
                    Aviso("Selecione um produto na tabela acima.");
                    return;
                }

                int quantidade = (int)nud_quantidade.Value;
                if (quantidade <= 0)
                {
                    Aviso("Informe uma quantidade maior que zero.");
                    return;
                }

                var linha = dgv_produtos.CurrentRow;
                int idProduto = Convert.ToInt32(linha.Cells["id_produto"].Value);
                string nome = linha.Cells["nome"].Value.ToString();
                decimal preco = Convert.ToDecimal(linha.Cells["preco"].Value);


                foreach (DataGridViewRow item in dgv_pedidos.Rows)
                {
                    if (Convert.ToInt32(item.Cells["IdProduto"].Value) == idProduto)
                    {
                        int novaQtd = Convert.ToInt32(item.Cells["Quantidade"].Value) + quantidade;
                        item.Cells["Quantidade"].Value = novaQtd;
                        item.Cells["PrecoTotal"].Value = novaQtd * preco;
                        nud_quantidade.Value = 0;
                        AtualizarValorTotal();
                        return;
                    }
                }

                dgv_pedidos.Rows.Add(idProduto, nome, quantidade, preco, quantidade * preco);
                nud_quantidade.Value = 0;
                AtualizarValorTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao adicionar produto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Remover_Item_Click(object sender, EventArgs e)
        {
            if (dgv_pedidos.CurrentRow == null)
            {
                Aviso("Selecione um item na tabela de pedidos para remover.");
                return;
            }

            dgv_pedidos.Rows.Remove(dgv_pedidos.CurrentRow);
            AtualizarValorTotal();
        }

        private void btn_Finalizar_Pedido_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbx_nome_cliente.SelectedIndex == -1)
                {
                    Aviso("Selecione o nome do cliente.");
                    cbx_nome_cliente.Focus();
                    return;
                }

                if (cbx_forma_pagamento.SelectedIndex == -1)
                {
                    Aviso("Selecione a forma de pagamento.");
                    cbx_forma_pagamento.Focus();
                    return;
                }

                if (dgv_pedidos.Rows.Count == 0)
                {
                    Aviso("Adicione pelo menos um produto ao pedido antes de finalizar.");
                    return;
                }

                var itens = new List<Item_Pedido>();
                foreach (DataGridViewRow linha in dgv_pedidos.Rows)
                {
                    itens.Add(new Item_Pedido
                    {
                        IdProduto = Convert.ToInt32(linha.Cells["IdProduto"].Value),
                        Quantidade = Convert.ToInt32(linha.Cells["Quantidade"].Value),
                        PrecoUnitario = Convert.ToDecimal(linha.Cells["PrecoUnitario"].Value)
                    });
                }

                int idCliente = Convert.ToInt32(cbx_nome_cliente.SelectedValue);
                string forma = cbx_forma_pagamento.SelectedItem.ToString();
                string nomeCliente = cbx_nome_cliente.Text;

                int idPedido = _dao.SalvarPedido(idCliente, IdVendedorPadrao, forma, itens);

                MessageBox.Show($"Pedido nº {idPedido} salvo para {nomeCliente}!\n{lblTotal.Text}",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparTela();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao finalizar o pedido: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparTela();
        }

        #endregion

        #region Auxiliares

        private void AtualizarValorTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow linha in dgv_pedidos.Rows)
            {
                if (linha.IsNewRow) continue;
                total += Convert.ToDecimal(linha.Cells["PrecoTotal"].Value);
            }

            lblValorTotal.Text = $"Total: {total:C2}";
            AtualizarTotalPedidos();
            
        }

        private void LimparTela()
        {
            cbx_nome_cliente.SelectedIndex = -1;
            cbx_forma_pagamento.SelectedIndex = -1;
            txb_Cpf.Clear();
            nud_quantidade.Value = 0;
            txb_data.Text = DateTime.Now.ToString("dd/MM/yyyy");
            dgv_pedidos.Rows.Clear();
            AtualizarValorTotal();
        }

        private void Aviso(string mensagem)
        {
            MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        #endregion

        #region Navegação do Menu
        private void btnMenuInicio_Click(object sender, EventArgs e)
        {
            FrmMenu telaInicio = new FrmMenu();
            telaInicio.Show();
            this.Close();
        }

        private void btnMenuCadastrarCli_Click(object sender, EventArgs e)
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
        #endregion
    }
}