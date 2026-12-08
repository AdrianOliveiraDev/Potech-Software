namespace PrototypePotech.Forms
{
    partial class FrmProdutos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProdutos));
            sts_Rodape = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblTotal = new ToolStripStatusLabel();
            label2 = new Label();
            txb_Codigo = new TextBox();
            label1 = new Label();
            cbxLinha = new ComboBox();
            txb_Preco = new TextBox();
            label10 = new Label();
            btnMenuPesquisar = new Button();
            btnMenuProdutos = new Button();
            btnMenuPedidos = new Button();
            txb_Tamanho = new TextBox();
            label9 = new Label();
            label8 = new Label();
            btnMenuClientes = new Button();
            NudQuantidade = new NumericUpDown();
            label3 = new Label();
            btnExcluir = new Button();
            panel2 = new Panel();
            btnAtualizar = new Button();
            btnLimpar = new Button();
            btnMenuRelatorio = new Button();
            btnMenuSair = new Button();
            btnCadastrar = new Button();
            txb_Nome = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            dgvProdutos = new DataGridView();
            label4 = new Label();
            btnMenuInicio = new Button();
            panel1 = new Panel();
            txb_Cor = new TextBox();
            sts_Rodape.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NudQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // sts_Rodape
            // 
            sts_Rodape.BackColor = SystemColors.Control;
            sts_Rodape.ImageScalingSize = new Size(20, 20);
            sts_Rodape.Items.AddRange(new ToolStripItem[] { lblStatus, lblTotal });
            sts_Rodape.Location = new Point(0, 705);
            sts_Rodape.Name = "sts_Rodape";
            sts_Rodape.Size = new Size(1344, 24);
            sts_Rodape.TabIndex = 66;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1204, 19);
            lblStatus.Spring = true;
            lblStatus.Text = "Conectando...";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 10F);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(125, 19);
            lblTotal.Text = "Total Cadastrado: -";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(23, 227);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(154, 32);
            label2.TabIndex = 59;
            label2.Text = "Quantidade:";
            // 
            // txb_Codigo
            // 
            txb_Codigo.Font = new Font("Microsoft Sans Serif", 15.75F);
            txb_Codigo.Location = new Point(691, 178);
            txb_Codigo.Margin = new Padding(4, 3, 4, 3);
            txb_Codigo.MaxLength = 40;
            txb_Codigo.Name = "txb_Codigo";
            txb_Codigo.Size = new Size(284, 31);
            txb_Codigo.TabIndex = 57;
            txb_Codigo.KeyPress += txb_Codigo_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(580, 175);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(103, 32);
            label1.TabIndex = 56;
            label1.Text = "Código:";
            // 
            // cbxLinha
            // 
            cbxLinha.Cursor = Cursors.Hand;
            cbxLinha.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxLinha.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbxLinha.FormattingEnabled = true;
            cbxLinha.Items.AddRange(new object[] { "Kids", "Refrigerador", "Armazenagem", "Microondas", "Freezer", "Gourmet", "Preparação", "Servir" });
            cbxLinha.Location = new Point(112, 139);
            cbxLinha.Name = "cbxLinha";
            cbxLinha.Size = new Size(214, 28);
            cbxLinha.TabIndex = 54;
            // 
            // txb_Preco
            // 
            txb_Preco.Font = new Font("Microsoft Sans Serif", 15.75F);
            txb_Preco.Location = new Point(691, 134);
            txb_Preco.Margin = new Padding(4, 3, 4, 3);
            txb_Preco.MaxLength = 40;
            txb_Preco.Name = "txb_Preco";
            txb_Preco.Size = new Size(284, 31);
            txb_Preco.TabIndex = 53;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label10.ForeColor = Color.DarkSlateGray;
            label10.Location = new Point(542, 131);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(141, 32);
            label10.TabIndex = 52;
            label10.Text = "Preço (R$):";
            // 
            // btnMenuPesquisar
            // 
            btnMenuPesquisar.BackColor = Color.MintCream;
            btnMenuPesquisar.Cursor = Cursors.Hand;
            btnMenuPesquisar.FlatStyle = FlatStyle.Popup;
            btnMenuPesquisar.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuPesquisar.ForeColor = Color.DarkSlateGray;
            btnMenuPesquisar.Location = new Point(13, 387);
            btnMenuPesquisar.Margin = new Padding(4, 3, 4, 3);
            btnMenuPesquisar.Name = "btnMenuPesquisar";
            btnMenuPesquisar.Size = new Size(208, 87);
            btnMenuPesquisar.TabIndex = 71;
            btnMenuPesquisar.Text = "Pesquisar";
            btnMenuPesquisar.UseVisualStyleBackColor = false;
            btnMenuPesquisar.Click += btnMenuPesquisar_Click;
            // 
            // btnMenuProdutos
            // 
            btnMenuProdutos.BackColor = Color.MintCream;
            btnMenuProdutos.Cursor = Cursors.Hand;
            btnMenuProdutos.FlatStyle = FlatStyle.Popup;
            btnMenuProdutos.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuProdutos.ForeColor = Color.DarkSlateGray;
            btnMenuProdutos.Location = new Point(13, 294);
            btnMenuProdutos.Margin = new Padding(4, 3, 4, 3);
            btnMenuProdutos.Name = "btnMenuProdutos";
            btnMenuProdutos.Size = new Size(208, 87);
            btnMenuProdutos.TabIndex = 70;
            btnMenuProdutos.Text = "Produtos";
            btnMenuProdutos.UseVisualStyleBackColor = false;
            btnMenuProdutos.Click += btnMenuProdutos_Click;
            // 
            // btnMenuPedidos
            // 
            btnMenuPedidos.BackColor = Color.MintCream;
            btnMenuPedidos.Cursor = Cursors.Hand;
            btnMenuPedidos.FlatStyle = FlatStyle.Popup;
            btnMenuPedidos.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuPedidos.ForeColor = Color.DarkSlateGray;
            btnMenuPedidos.Location = new Point(13, 201);
            btnMenuPedidos.Margin = new Padding(4, 3, 4, 3);
            btnMenuPedidos.Name = "btnMenuPedidos";
            btnMenuPedidos.Size = new Size(208, 87);
            btnMenuPedidos.TabIndex = 69;
            btnMenuPedidos.Text = "Pedidos";
            btnMenuPedidos.UseVisualStyleBackColor = false;
            btnMenuPedidos.Click += btnMenuPedidos_Click;
            // 
            // txb_Tamanho
            // 
            txb_Tamanho.Font = new Font("Microsoft Sans Serif", 15.75F);
            txb_Tamanho.Location = new Point(691, 87);
            txb_Tamanho.Margin = new Padding(4, 3, 4, 3);
            txb_Tamanho.MaxLength = 40;
            txb_Tamanho.Name = "txb_Tamanho";
            txb_Tamanho.Size = new Size(284, 31);
            txb_Tamanho.TabIndex = 51;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label9.ForeColor = Color.DarkSlateGray;
            label9.Location = new Point(558, 86);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(125, 32);
            label9.TabIndex = 50;
            label9.Text = "Tamanho:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label8.ForeColor = Color.DarkSlateGray;
            label8.Location = new Point(43, 175);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(62, 32);
            label8.TabIndex = 48;
            label8.Text = "Cor:";
            // 
            // btnMenuClientes
            // 
            btnMenuClientes.BackColor = Color.MintCream;
            btnMenuClientes.Cursor = Cursors.Hand;
            btnMenuClientes.FlatStyle = FlatStyle.Popup;
            btnMenuClientes.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuClientes.ForeColor = Color.DarkSlateGray;
            btnMenuClientes.Location = new Point(13, 105);
            btnMenuClientes.Margin = new Padding(4, 3, 4, 3);
            btnMenuClientes.Name = "btnMenuClientes";
            btnMenuClientes.Size = new Size(208, 87);
            btnMenuClientes.TabIndex = 68;
            btnMenuClientes.Text = "Clientes";
            btnMenuClientes.UseVisualStyleBackColor = false;
            btnMenuClientes.Click += btnMenuClientes_Click;
            // 
            // NudQuantidade
            // 
            NudQuantidade.Cursor = Cursors.Hand;
            NudQuantidade.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NudQuantidade.Location = new Point(184, 226);
            NudQuantidade.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            NudQuantidade.Name = "NudQuantidade";
            NudQuantidade.Size = new Size(126, 33);
            NudQuantidade.TabIndex = 47;
            // 
            // label3
            // 
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 58;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Maroon;
            btnExcluir.Cursor = Cursors.Hand;
            btnExcluir.FlatAppearance.BorderSize = 2;
            btnExcluir.FlatStyle = FlatStyle.Popup;
            btnExcluir.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(844, 317);
            btnExcluir.Margin = new Padding(4, 3, 4, 3);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(145, 60);
            btnExcluir.TabIndex = 43;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.DarkSlateGray;
            panel2.Location = new Point(3, 59);
            panel2.Name = "panel2";
            panel2.Size = new Size(1923, 10);
            panel2.TabIndex = 36;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.DarkSlateGray;
            btnAtualizar.Cursor = Cursors.Hand;
            btnAtualizar.FlatAppearance.BorderSize = 2;
            btnAtualizar.FlatStyle = FlatStyle.Popup;
            btnAtualizar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAtualizar.ForeColor = Color.White;
            btnAtualizar.Location = new Point(691, 317);
            btnAtualizar.Margin = new Padding(4, 3, 4, 3);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(145, 60);
            btnAtualizar.TabIndex = 42;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.DarkSlateGray;
            btnLimpar.Cursor = Cursors.Hand;
            btnLimpar.FlatAppearance.BorderSize = 2;
            btnLimpar.FlatStyle = FlatStyle.Popup;
            btnLimpar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.ForeColor = Color.White;
            btnLimpar.Location = new Point(844, 237);
            btnLimpar.Margin = new Padding(4, 3, 4, 3);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(145, 60);
            btnLimpar.TabIndex = 41;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnMenuRelatorio
            // 
            btnMenuRelatorio.BackColor = Color.MintCream;
            btnMenuRelatorio.Cursor = Cursors.Hand;
            btnMenuRelatorio.FlatStyle = FlatStyle.Popup;
            btnMenuRelatorio.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuRelatorio.ForeColor = Color.DarkSlateGray;
            btnMenuRelatorio.Location = new Point(13, 480);
            btnMenuRelatorio.Margin = new Padding(4, 3, 4, 3);
            btnMenuRelatorio.Name = "btnMenuRelatorio";
            btnMenuRelatorio.Size = new Size(208, 87);
            btnMenuRelatorio.TabIndex = 72;
            btnMenuRelatorio.Text = "Relatório";
            btnMenuRelatorio.UseVisualStyleBackColor = false;
            btnMenuRelatorio.Click += btnMenuRelatorio_Click;
            // 
            // btnMenuSair
            // 
            btnMenuSair.BackColor = Color.Maroon;
            btnMenuSair.Cursor = Cursors.Hand;
            btnMenuSair.FlatStyle = FlatStyle.Popup;
            btnMenuSair.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuSair.ForeColor = Color.White;
            btnMenuSair.Location = new Point(13, 573);
            btnMenuSair.Margin = new Padding(4, 3, 4, 3);
            btnMenuSair.Name = "btnMenuSair";
            btnMenuSair.Size = new Size(208, 87);
            btnMenuSair.TabIndex = 73;
            btnMenuSair.Text = "Sair";
            btnMenuSair.UseVisualStyleBackColor = false;
            btnMenuSair.Click += btnMenuSair_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.DarkSlateGray;
            btnCadastrar.Cursor = Cursors.Hand;
            btnCadastrar.FlatAppearance.BorderSize = 2;
            btnCadastrar.FlatStyle = FlatStyle.Popup;
            btnCadastrar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(691, 237);
            btnCadastrar.Margin = new Padding(4, 3, 4, 3);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(145, 60);
            btnCadastrar.TabIndex = 40;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // txb_Nome
            // 
            txb_Nome.Font = new Font("Microsoft Sans Serif", 15.75F);
            txb_Nome.Location = new Point(121, 87);
            txb_Nome.Margin = new Padding(4, 3, 4, 3);
            txb_Nome.MaxLength = 40;
            txb_Nome.Name = "txb_Nome";
            txb_Nome.Size = new Size(341, 31);
            txb_Nome.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label7.ForeColor = Color.DarkSlateGray;
            label7.Location = new Point(23, 84);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(90, 32);
            label7.TabIndex = 17;
            label7.Text = "Nome:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(17, 9);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(463, 47);
            label6.TabIndex = 13;
            label6.Text = "CADASTRO DE PRODUTOS";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(20, 355);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(315, 37);
            label5.TabIndex = 12;
            label5.Text = "TABELA DE PRODUTOS:";
            // 
            // dgvProdutos
            // 
            dgvProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProdutos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvProdutos.BackgroundColor = SystemColors.Control;
            dgvProdutos.BorderStyle = BorderStyle.Fixed3D;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Cursor = Cursors.Hand;
            dgvProdutos.Location = new Point(20, 405);
            dgvProdutos.Margin = new Padding(4, 3, 4, 3);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.Size = new Size(1074, 269);
            dgvProdutos.TabIndex = 11;
            dgvProdutos.CellClick += dgvProdutos_CellClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(23, 132);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(82, 32);
            label4.TabIndex = 6;
            label4.Text = "Linha:";
            // 
            // btnMenuInicio
            // 
            btnMenuInicio.BackColor = Color.MintCream;
            btnMenuInicio.Cursor = Cursors.Hand;
            btnMenuInicio.FlatStyle = FlatStyle.Popup;
            btnMenuInicio.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuInicio.ForeColor = Color.DarkSlateGray;
            btnMenuInicio.Location = new Point(15, 12);
            btnMenuInicio.Margin = new Padding(4, 3, 4, 3);
            btnMenuInicio.Name = "btnMenuInicio";
            btnMenuInicio.Size = new Size(208, 87);
            btnMenuInicio.TabIndex = 75;
            btnMenuInicio.Text = "Ínicio";
            btnMenuInicio.UseVisualStyleBackColor = false;
            btnMenuInicio.Click += btnMenuInicio_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.MintCream;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(txb_Cor);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txb_Codigo);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cbxLinha);
            panel1.Controls.Add(txb_Preco);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(txb_Tamanho);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(NudQuantidade);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnExcluir);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnAtualizar);
            panel1.Controls.Add(btnLimpar);
            panel1.Controls.Add(btnCadastrar);
            panel1.Controls.Add(txb_Nome);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(dgvProdutos);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(229, 6);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1102, 690);
            panel1.TabIndex = 67;
            // 
            // txb_Cor
            // 
            txb_Cor.Font = new Font("Microsoft Sans Serif", 15.75F);
            txb_Cor.Location = new Point(112, 178);
            txb_Cor.Margin = new Padding(4, 3, 4, 3);
            txb_Cor.MaxLength = 40;
            txb_Cor.Name = "txb_Cor";
            txb_Cor.Size = new Size(284, 31);
            txb_Cor.TabIndex = 60;
            txb_Cor.KeyPress += txb_Cor_KeyPress;
            // 
            // FrmProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(1344, 729);
            Controls.Add(sts_Rodape);
            Controls.Add(btnMenuPesquisar);
            Controls.Add(btnMenuProdutos);
            Controls.Add(btnMenuPedidos);
            Controls.Add(btnMenuClientes);
            Controls.Add(btnMenuRelatorio);
            Controls.Add(btnMenuSair);
            Controls.Add(btnMenuInicio);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmProdutos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POTECH - TELA DE CADASTRO DE PRODUTOS";
            WindowState = FormWindowState.Maximized;
            Load += FrmProdutos_Load;
            sts_Rodape.ResumeLayout(false);
            sts_Rodape.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NudQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip sts_Rodape;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblTotal;
        private Label label2;
        private TextBox txb_Codigo;
        private Label label1;
        private ComboBox cbxLinha;
        private TextBox txb_Preco;
        private Label label10;
        private Button btnMenuPesquisar;
        private Button btnMenuProdutos;
        private Button btnMenuPedidos;
        private TextBox txb_Tamanho;
        private Label label9;
        private Label label8;
        private Button btnMenuClientes;
        private NumericUpDown NudQuantidade;
        private Label label3;
        private Button btnExcluir;
        private Panel panel2;
        private Button btnAtualizar;
        private Button btnLimpar;
        private Button btnMenuRelatorio;
        private Button btnMenuSair;
        private Button btnCadastrar;
        private TextBox txb_Nome;
        private Label label7;
        private Label label6;
        private Label label5;
        private DataGridView dgvProdutos;
        private Label label4;
        private Button btnMenuInicio;
        private Panel panel1;
        private TextBox txb_Cor;
    }
}