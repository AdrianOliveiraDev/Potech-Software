namespace PrototypePotech
{
    partial class FrmPedidos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPedidos));
            panel1 = new Panel();
            panel4 = new Panel();
            cbx_nome_cliente = new ComboBox();
            cbx_forma_pagamento = new ComboBox();
            label8 = new Label();
            txb_data = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label1 = new Label();
            txb_Cpf = new TextBox();
            label2 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            label6 = new Label();
            panel5 = new Panel();
            btnLimpar = new Button();
            label5 = new Label();
            btnFinalizar = new Button();
            label4 = new Label();
            btnMarcarRemover = new Button();
            label7 = new Label();
            btnAdicionar = new Button();
            dgv_pedidos = new DataGridView();
            dgv_produtos = new DataGridView();
            nud_quantidade = new NumericUpDown();
            btnMenuInicio = new Button();
            btnMenuSair = new Button();
            btnMenuRelatorio = new Button();
            btnMenuPesquisar = new Button();
            btnMenuProdutos = new Button();
            btnMenuPedidos = new Button();
            btnMenuCadastrarCli = new Button();
            sts_Rodape = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblTotal = new ToolStripStatusLabel();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_pedidos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv_produtos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_quantidade).BeginInit();
            sts_Rodape.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoScroll = true;
            panel1.AutoSize = true;
            panel1.BackColor = Color.MintCream;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(panel5);
            panel1.Location = new Point(229, 12);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1127, 742);
            panel1.TabIndex = 23;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.DarkSlateGray;
            panel4.Controls.Add(cbx_nome_cliente);
            panel4.Controls.Add(cbx_forma_pagamento);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(txb_data);
            panel4.Controls.Add(label9);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(txb_Cpf);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(38, 66);
            panel4.Name = "panel4";
            panel4.Size = new Size(1030, 110);
            panel4.TabIndex = 53;
            // 
            // cbx_nome_cliente
            // 
            cbx_nome_cliente.Cursor = Cursors.Hand;
            cbx_nome_cliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cbx_nome_cliente.FormattingEnabled = true;
            cbx_nome_cliente.Location = new Point(212, 19);
            cbx_nome_cliente.Name = "cbx_nome_cliente";
            cbx_nome_cliente.Size = new Size(239, 23);
            cbx_nome_cliente.TabIndex = 53;
            cbx_nome_cliente.SelectedIndexChanged += cbx_nome_cliente_SelectedIndexChanged;
            // 
            // cbx_forma_pagamento
            // 
            cbx_forma_pagamento.Cursor = Cursors.Hand;
            cbx_forma_pagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cbx_forma_pagamento.FormattingEnabled = true;
            cbx_forma_pagamento.Items.AddRange(new object[] { "Dinheiro", "Pix", "Débito", "Crédito", "Crediário" });
            cbx_forma_pagamento.Location = new Point(274, 66);
            cbx_forma_pagamento.Name = "cbx_forma_pagamento";
            cbx_forma_pagamento.Size = new Size(121, 23);
            cbx_forma_pagamento.TabIndex = 52;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.DarkSlateGray;
            label8.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.MintCream;
            label8.Location = new Point(38, 59);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(229, 30);
            label8.TabIndex = 47;
            label8.Text = "Forma de pagamento:";
            // 
            // txb_data
            // 
            txb_data.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txb_data.Location = new Point(572, 60);
            txb_data.Margin = new Padding(4, 3, 4, 3);
            txb_data.MaxLength = 10000;
            txb_data.Name = "txb_data";
            txb_data.Size = new Size(169, 31);
            txb_data.TabIndex = 50;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.MintCream;
            label9.Location = new Point(513, 62);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(58, 25);
            label9.TabIndex = 49;
            label9.Text = "Data:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.DarkSlateGray;
            label10.Location = new Point(538, 96);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(0, 25);
            label10.TabIndex = 51;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MintCream;
            label1.Location = new Point(38, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(150, 30);
            label1.TabIndex = 0;
            label1.Text = "Nome cliente:";
            // 
            // txb_Cpf
            // 
            txb_Cpf.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txb_Cpf.Location = new Point(572, 13);
            txb_Cpf.Margin = new Padding(4, 3, 4, 3);
            txb_Cpf.MaxLength = 10000;
            txb_Cpf.Name = "txb_Cpf";
            txb_Cpf.Size = new Size(348, 31);
            txb_Cpf.TabIndex = 45;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MintCream;
            label2.Location = new Point(513, 15);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(51, 25);
            label2.TabIndex = 44;
            label2.Text = "CPF:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(538, 49);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(0, 25);
            label3.TabIndex = 46;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.DarkSlateGray;
            panel2.Location = new Point(3, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(1092, 10);
            panel2.TabIndex = 31;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(3, 0);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(388, 45);
            label6.TabIndex = 13;
            label6.Text = "CADASTRO DE PEDIDOS";
            // 
            // panel5
            // 
            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel5.AutoScroll = true;
            panel5.AutoSize = true;
            panel5.BackColor = Color.DarkSlateGray;
            panel5.Controls.Add(btnLimpar);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(btnFinalizar);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(btnMarcarRemover);
            panel5.Controls.Add(label7);
            panel5.Controls.Add(btnAdicionar);
            panel5.Controls.Add(dgv_pedidos);
            panel5.Controls.Add(dgv_produtos);
            panel5.Controls.Add(nud_quantidade);
            panel5.Location = new Point(38, 182);
            panel5.Name = "panel5";
            panel5.Size = new Size(1030, 542);
            panel5.TabIndex = 54;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.MintCream;
            btnLimpar.Cursor = Cursors.Hand;
            btnLimpar.FlatStyle = FlatStyle.Popup;
            btnLimpar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.ForeColor = Color.DarkSlateGray;
            btnLimpar.Location = new Point(879, 457);
            btnLimpar.Margin = new Padding(4, 3, 4, 3);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(147, 65);
            btnLimpar.TabIndex = 55;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkSlateGray;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.MintCream;
            label5.Location = new Point(558, 0);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(87, 25);
            label5.TabIndex = 50;
            label5.Text = "Pedidos:";
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = Color.MintCream;
            btnFinalizar.Cursor = Cursors.Hand;
            btnFinalizar.FlatStyle = FlatStyle.Popup;
            btnFinalizar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFinalizar.ForeColor = Color.DarkSlateGray;
            btnFinalizar.Location = new Point(566, 457);
            btnFinalizar.Margin = new Padding(4, 3, 4, 3);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(147, 65);
            btnFinalizar.TabIndex = 54;
            btnFinalizar.Text = "Finalizar pedido";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btn_Finalizar_Pedido_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkSlateGray;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.MintCream;
            label4.Location = new Point(15, 0);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(100, 25);
            label4.TabIndex = 47;
            label4.Text = "Produtos:";
            // 
            // btnMarcarRemover
            // 
            btnMarcarRemover.BackColor = Color.MintCream;
            btnMarcarRemover.Cursor = Cursors.Hand;
            btnMarcarRemover.FlatStyle = FlatStyle.Popup;
            btnMarcarRemover.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMarcarRemover.ForeColor = Color.DarkSlateGray;
            btnMarcarRemover.Location = new Point(721, 457);
            btnMarcarRemover.Margin = new Padding(4, 3, 4, 3);
            btnMarcarRemover.Name = "btnMarcarRemover";
            btnMarcarRemover.Size = new Size(150, 65);
            btnMarcarRemover.TabIndex = 53;
            btnMarcarRemover.Text = "Marque para remover";
            btnMarcarRemover.UseVisualStyleBackColor = false;
            btnMarcarRemover.Click += btn_Remover_Item_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkSlateGray;
            label7.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.MintCream;
            label7.Location = new Point(16, 468);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(134, 30);
            label7.TabIndex = 51;
            label7.Text = "Quantidade:";
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.MintCream;
            btnAdicionar.Cursor = Cursors.Hand;
            btnAdicionar.FlatStyle = FlatStyle.Popup;
            btnAdicionar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.ForeColor = Color.DarkSlateGray;
            btnAdicionar.Location = new Point(304, 457);
            btnAdicionar.Margin = new Padding(4, 3, 4, 3);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(168, 65);
            btnAdicionar.TabIndex = 50;
            btnAdicionar.Text = "Adicionar pedido";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btn_Adicionar_Pedido_Click;
            // 
            // dgv_pedidos
            // 
            dgv_pedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv_pedidos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv_pedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_pedidos.Location = new Point(558, 28);
            dgv_pedidos.Name = "dgv_pedidos";
            dgv_pedidos.Size = new Size(455, 387);
            dgv_pedidos.TabIndex = 48;
            // 
            // dgv_produtos
            // 
            dgv_produtos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv_produtos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv_produtos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_produtos.Location = new Point(15, 28);
            dgv_produtos.Name = "dgv_produtos";
            dgv_produtos.Size = new Size(457, 387);
            dgv_produtos.TabIndex = 49;
            // 
            // nud_quantidade
            // 
            nud_quantidade.Cursor = Cursors.Hand;
            nud_quantidade.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nud_quantidade.Location = new Point(157, 466);
            nud_quantidade.Name = "nud_quantidade";
            nud_quantidade.Size = new Size(120, 33);
            nud_quantidade.TabIndex = 52;
            // 
            // btnMenuInicio
            // 
            btnMenuInicio.BackColor = Color.MintCream;
            btnMenuInicio.Cursor = Cursors.Hand;
            btnMenuInicio.FlatStyle = FlatStyle.Popup;
            btnMenuInicio.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuInicio.ForeColor = Color.DarkSlateGray;
            btnMenuInicio.Location = new Point(13, 12);
            btnMenuInicio.Margin = new Padding(4, 3, 4, 3);
            btnMenuInicio.Name = "btnMenuInicio";
            btnMenuInicio.Size = new Size(208, 87);
            btnMenuInicio.TabIndex = 49;
            btnMenuInicio.Text = "Ínicio";
            btnMenuInicio.UseVisualStyleBackColor = false;
            btnMenuInicio.Click += btnMenuInicio_Click;
            // 
            // btnMenuSair
            // 
            btnMenuSair.AutoSize = true;
            btnMenuSair.BackColor = Color.Maroon;
            btnMenuSair.Cursor = Cursors.Hand;
            btnMenuSair.FlatStyle = FlatStyle.Popup;
            btnMenuSair.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            btnMenuSair.ForeColor = Color.MintCream;
            btnMenuSair.Location = new Point(13, 571);
            btnMenuSair.Margin = new Padding(4, 3, 4, 3);
            btnMenuSair.Name = "btnMenuSair";
            btnMenuSair.Size = new Size(208, 87);
            btnMenuSair.TabIndex = 47;
            btnMenuSair.Text = "Sair";
            btnMenuSair.UseVisualStyleBackColor = false;
            btnMenuSair.Click += btnMenuSair_Click;
            // 
            // btnMenuRelatorio
            // 
            btnMenuRelatorio.BackColor = Color.MintCream;
            btnMenuRelatorio.Cursor = Cursors.Hand;
            btnMenuRelatorio.FlatStyle = FlatStyle.Popup;
            btnMenuRelatorio.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuRelatorio.ForeColor = Color.DarkSlateGray;
            btnMenuRelatorio.Location = new Point(13, 478);
            btnMenuRelatorio.Margin = new Padding(4, 3, 4, 3);
            btnMenuRelatorio.Name = "btnMenuRelatorio";
            btnMenuRelatorio.Size = new Size(208, 87);
            btnMenuRelatorio.TabIndex = 46;
            btnMenuRelatorio.Text = "Relatório";
            btnMenuRelatorio.UseVisualStyleBackColor = false;
            btnMenuRelatorio.Click += btnMenuRelatorio_Click;
            // 
            // btnMenuPesquisar
            // 
            btnMenuPesquisar.BackColor = Color.MintCream;
            btnMenuPesquisar.Cursor = Cursors.Hand;
            btnMenuPesquisar.FlatStyle = FlatStyle.Popup;
            btnMenuPesquisar.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuPesquisar.ForeColor = Color.DarkSlateGray;
            btnMenuPesquisar.Location = new Point(13, 385);
            btnMenuPesquisar.Margin = new Padding(4, 3, 4, 3);
            btnMenuPesquisar.Name = "btnMenuPesquisar";
            btnMenuPesquisar.Size = new Size(208, 87);
            btnMenuPesquisar.TabIndex = 45;
            btnMenuPesquisar.Text = "Pesquisa";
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
            btnMenuProdutos.Location = new Point(13, 292);
            btnMenuProdutos.Margin = new Padding(4, 3, 4, 3);
            btnMenuProdutos.Name = "btnMenuProdutos";
            btnMenuProdutos.Size = new Size(208, 87);
            btnMenuProdutos.TabIndex = 44;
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
            btnMenuPedidos.Location = new Point(13, 199);
            btnMenuPedidos.Margin = new Padding(4, 3, 4, 3);
            btnMenuPedidos.Name = "btnMenuPedidos";
            btnMenuPedidos.Size = new Size(208, 87);
            btnMenuPedidos.TabIndex = 43;
            btnMenuPedidos.Text = "Pedidos";
            btnMenuPedidos.UseVisualStyleBackColor = false;
            btnMenuPedidos.Click += btnMenuPedidos_Click;
            // 
            // btnMenuCadastrarCli
            // 
            btnMenuCadastrarCli.BackColor = Color.MintCream;
            btnMenuCadastrarCli.Cursor = Cursors.Hand;
            btnMenuCadastrarCli.FlatStyle = FlatStyle.Popup;
            btnMenuCadastrarCli.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuCadastrarCli.ForeColor = Color.DarkSlateGray;
            btnMenuCadastrarCli.Location = new Point(13, 105);
            btnMenuCadastrarCli.Margin = new Padding(4, 3, 4, 3);
            btnMenuCadastrarCli.Name = "btnMenuCadastrarCli";
            btnMenuCadastrarCli.Size = new Size(208, 87);
            btnMenuCadastrarCli.TabIndex = 42;
            btnMenuCadastrarCli.Text = "Clientes";
            btnMenuCadastrarCli.UseVisualStyleBackColor = false;
            btnMenuCadastrarCli.Click += btnMenuCadastrarCli_Click;
            // 
            // sts_Rodape
            // 
            sts_Rodape.BackColor = SystemColors.Control;
            sts_Rodape.ImageScalingSize = new Size(20, 20);
            sts_Rodape.Items.AddRange(new ToolStripItem[] { lblStatus, lblTotal });
            sts_Rodape.Location = new Point(0, 725);
            sts_Rodape.Name = "sts_Rodape";
            sts_Rodape.Size = new Size(1344, 24);
            sts_Rodape.TabIndex = 67;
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
            // FrmPedidos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(1344, 749);
            Controls.Add(sts_Rodape);
            Controls.Add(btnMenuInicio);
            Controls.Add(btnMenuSair);
            Controls.Add(btnMenuRelatorio);
            Controls.Add(btnMenuPesquisar);
            Controls.Add(btnMenuProdutos);
            Controls.Add(btnMenuPedidos);
            Controls.Add(btnMenuCadastrarCli);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPedidos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POTECH - TELA DE CADASTRO DE PEDIDOS";
            WindowState = FormWindowState.Maximized;
            Load += FrmPedidos_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_pedidos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv_produtos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_quantidade).EndInit();
            sts_Rodape.ResumeLayout(false);
            sts_Rodape.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Label label6;
        private Panel panel2;
        private Button btnMenuInicio;
        private Button btnMenuSair;
        private Button btnMenuRelatorio;
        private Button btnMenuPesquisar;
        private Button btnMenuProdutos;
        private Button btnMenuPedidos;
        private Button btnMenuCadastrarCli;
        private Label label3;
        private TextBox txb_Cpf;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label7;
        private Button btnAdicionar;
        private Label label5;
        private DataGridView dgv_produtos;
        private DataGridView dgv_pedidos;
        private NumericUpDown nud_quantidade;
        private Panel panel4;
        private Panel panel5;
        private Button btnMarcarRemover;
        private Button btnLimpar;
        private Button btnFinalizar;
        private ComboBox cbx_forma_pagamento;
        private Label label8;
        private TextBox txb_data;
        private Label label9;
        private Label label10;
        private ComboBox cbx_nome_cliente;
        private StatusStrip sts_Rodape;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblTotal;
    }
}