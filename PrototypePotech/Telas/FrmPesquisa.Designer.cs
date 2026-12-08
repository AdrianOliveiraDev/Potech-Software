
namespace PrototypePotech.Forms
{
    partial class FrmPesquisa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPesquisa));
            cbxPesquisa = new Panel();
            panel2 = new Panel();
            cbxTipoTabela = new ComboBox();
            label3 = new Label();
            label6 = new Label();
            label5 = new Label();
            dgvDados = new DataGridView();
            panel4 = new Panel();
            BtnLimpar = new Button();
            cbxFiltro = new ComboBox();
            btn_Pesquisar = new Button();
            cbxBaixoEstoque = new CheckBox();
            label10 = new Label();
            label2 = new Label();
            txb_Codigo = new TextBox();
            btnMostrar = new Button();
            btnMenuInicio = new Button();
            btnMenuSair = new Button();
            btnMenuRelatorio = new Button();
            btnMenuPesquisar = new Button();
            btnMenuProdutos = new Button();
            btnMenuPedidos = new Button();
            btnMenuClientes = new Button();
            sts_Rodape = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblTotal = new ToolStripStatusLabel();
            cbxPesquisa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDados).BeginInit();
            panel4.SuspendLayout();
            sts_Rodape.SuspendLayout();
            SuspendLayout();
            // 
            // cbxPesquisa
            // 
            cbxPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cbxPesquisa.BackColor = Color.MintCream;
            cbxPesquisa.BorderStyle = BorderStyle.Fixed3D;
            cbxPesquisa.Controls.Add(panel2);
            cbxPesquisa.Controls.Add(cbxTipoTabela);
            cbxPesquisa.Controls.Add(label3);
            cbxPesquisa.Controls.Add(label6);
            cbxPesquisa.Controls.Add(label5);
            cbxPesquisa.Controls.Add(dgvDados);
            cbxPesquisa.Controls.Add(panel4);
            cbxPesquisa.Location = new Point(267, 12);
            cbxPesquisa.Margin = new Padding(4, 3, 4, 3);
            cbxPesquisa.Name = "cbxPesquisa";
            cbxPesquisa.Size = new Size(1064, 690);
            cbxPesquisa.TabIndex = 37;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.DarkSlateGray;
            panel2.Location = new Point(5, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(1052, 10);
            panel2.TabIndex = 31;
            // 
            // cbxTipoTabela
            // 
            cbxTipoTabela.Cursor = Cursors.Hand;
            cbxTipoTabela.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxTipoTabela.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbxTipoTabela.FormattingEnabled = true;
            cbxTipoTabela.Location = new Point(304, 92);
            cbxTipoTabela.Name = "cbxTipoTabela";
            cbxTipoTabela.Size = new Size(172, 33);
            cbxTipoTabela.TabIndex = 18;
            cbxTipoTabela.SelectedIndexChanged += cbxTipoTabela_SelectedIndexChanged_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkSlateGray;
            label3.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MintCream;
            label3.Location = new Point(20, 85);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(275, 40);
            label3.TabIndex = 17;
            label3.Text = "Qual dados deseja:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(4, 0);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(508, 47);
            label6.TabIndex = 13;
            label6.Text = "PESQUISA DE INFORMAÇÕES";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(4, 338);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(164, 37);
            label5.TabIndex = 12;
            label5.Text = "Resultados:";
            // 
            // dgvDados
            // 
            dgvDados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDados.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvDados.BackgroundColor = SystemColors.Control;
            dgvDados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDados.Location = new Point(4, 380);
            dgvDados.Margin = new Padding(4, 3, 4, 3);
            dgvDados.Name = "dgvDados";
            dgvDados.Size = new Size(1052, 303);
            dgvDados.TabIndex = 11;
            dgvDados.CellContentClick += dgvDados_CellContentClick;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.DarkSlateGray;
            panel4.Controls.Add(BtnLimpar);
            panel4.Controls.Add(cbxFiltro);
            panel4.Controls.Add(btn_Pesquisar);
            panel4.Controls.Add(cbxBaixoEstoque);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(txb_Codigo);
            panel4.Controls.Add(btnMostrar);
            panel4.Location = new Point(4, 74);
            panel4.Name = "panel4";
            panel4.Size = new Size(1052, 196);
            panel4.TabIndex = 54;
            // 
            // BtnLimpar
            // 
            BtnLimpar.BackColor = Color.MintCream;
            BtnLimpar.Cursor = Cursors.Hand;
            BtnLimpar.FlatAppearance.BorderSize = 2;
            BtnLimpar.FlatStyle = FlatStyle.Popup;
            BtnLimpar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            BtnLimpar.ForeColor = Color.DarkSlateGray;
            BtnLimpar.Location = new Point(885, 115);
            BtnLimpar.Margin = new Padding(4, 3, 4, 3);
            BtnLimpar.Name = "BtnLimpar";
            BtnLimpar.Size = new Size(145, 60);
            BtnLimpar.TabIndex = 32;
            BtnLimpar.Text = "Limpar ";
            BtnLimpar.UseVisualStyleBackColor = false;
            BtnLimpar.Click += BtnLimpar_Click;
            // 
            // cbxFiltro
            // 
            cbxFiltro.Cursor = Cursors.Hand;
            cbxFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxFiltro.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbxFiltro.FormattingEnabled = true;
            cbxFiltro.Location = new Point(236, 76);
            cbxFiltro.Name = "cbxFiltro";
            cbxFiltro.Size = new Size(172, 33);
            cbxFiltro.TabIndex = 19;
            // 
            // btn_Pesquisar
            // 
            btn_Pesquisar.BackColor = Color.MintCream;
            btn_Pesquisar.Cursor = Cursors.Hand;
            btn_Pesquisar.FlatAppearance.BorderSize = 2;
            btn_Pesquisar.FlatStyle = FlatStyle.Popup;
            btn_Pesquisar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btn_Pesquisar.ForeColor = Color.DarkSlateGray;
            btn_Pesquisar.Location = new Point(885, 41);
            btn_Pesquisar.Margin = new Padding(4, 3, 4, 3);
            btn_Pesquisar.Name = "btn_Pesquisar";
            btn_Pesquisar.Size = new Size(145, 60);
            btn_Pesquisar.TabIndex = 55;
            btn_Pesquisar.Text = "Pesquisar";
            btn_Pesquisar.UseVisualStyleBackColor = false;
            btn_Pesquisar.Click += btn_Pesquisar_Click;
            // 
            // cbxBaixoEstoque
            // 
            cbxBaixoEstoque.AutoSize = true;
            cbxBaixoEstoque.Cursor = Cursors.Hand;
            cbxBaixoEstoque.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbxBaixoEstoque.ForeColor = Color.MintCream;
            cbxBaixoEstoque.Location = new Point(722, 81);
            cbxBaixoEstoque.Name = "cbxBaixoEstoque";
            cbxBaixoEstoque.Size = new Size(137, 25);
            cbxBaixoEstoque.TabIndex = 33;
            cbxBaixoEstoque.Text = "Baixo estoque";
            cbxBaixoEstoque.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.DarkSlateGray;
            label10.Location = new Point(479, 96);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(0, 25);
            label10.TabIndex = 51;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkSlateGray;
            label2.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MintCream;
            label2.Location = new Point(16, 69);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(213, 40);
            label2.TabIndex = 15;
            label2.Text = "Pesquisar por:";
            // 
            // txb_Codigo
            // 
            txb_Codigo.Font = new Font("Segoe UI", 14.25F);
            txb_Codigo.Location = new Point(418, 76);
            txb_Codigo.Margin = new Padding(4, 3, 4, 3);
            txb_Codigo.MaxLength = 10000;
            txb_Codigo.Name = "txb_Codigo";
            txb_Codigo.Size = new Size(297, 33);
            txb_Codigo.TabIndex = 2;
            // 
            // btnMostrar
            // 
            btnMostrar.BackColor = Color.MintCream;
            btnMostrar.Cursor = Cursors.Hand;
            btnMostrar.FlatAppearance.BorderSize = 2;
            btnMostrar.FlatStyle = FlatStyle.Popup;
            btnMostrar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnMostrar.ForeColor = Color.DarkSlateGray;
            btnMostrar.Location = new Point(706, 115);
            btnMostrar.Margin = new Padding(4, 3, 4, 3);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(162, 60);
            btnMostrar.TabIndex = 14;
            btnMostrar.Text = "Mostrar Todos";
            btnMostrar.UseVisualStyleBackColor = false;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // btnMenuInicio
            // 
            btnMenuInicio.BackColor = Color.MintCream;
            btnMenuInicio.Cursor = Cursors.Hand;
            btnMenuInicio.FlatStyle = FlatStyle.Popup;
            btnMenuInicio.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuInicio.ForeColor = Color.DarkSlateGray;
            btnMenuInicio.Location = new Point(13, 9);
            btnMenuInicio.Margin = new Padding(4, 3, 4, 3);
            btnMenuInicio.Name = "btnMenuInicio";
            btnMenuInicio.Size = new Size(208, 87);
            btnMenuInicio.TabIndex = 57;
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
            btnMenuSair.ForeColor = Color.White;
            btnMenuSair.Location = new Point(13, 567);
            btnMenuSair.Margin = new Padding(4, 3, 4, 3);
            btnMenuSair.Name = "btnMenuSair";
            btnMenuSair.Size = new Size(208, 87);
            btnMenuSair.TabIndex = 55;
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
            btnMenuRelatorio.Location = new Point(13, 474);
            btnMenuRelatorio.Margin = new Padding(4, 3, 4, 3);
            btnMenuRelatorio.Name = "btnMenuRelatorio";
            btnMenuRelatorio.Size = new Size(208, 87);
            btnMenuRelatorio.TabIndex = 54;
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
            btnMenuPesquisar.Location = new Point(13, 381);
            btnMenuPesquisar.Margin = new Padding(4, 3, 4, 3);
            btnMenuPesquisar.Name = "btnMenuPesquisar";
            btnMenuPesquisar.Size = new Size(208, 87);
            btnMenuPesquisar.TabIndex = 53;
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
            btnMenuProdutos.Location = new Point(13, 288);
            btnMenuProdutos.Margin = new Padding(4, 3, 4, 3);
            btnMenuProdutos.Name = "btnMenuProdutos";
            btnMenuProdutos.Size = new Size(208, 87);
            btnMenuProdutos.TabIndex = 52;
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
            btnMenuPedidos.Location = new Point(13, 195);
            btnMenuPedidos.Margin = new Padding(4, 3, 4, 3);
            btnMenuPedidos.Name = "btnMenuPedidos";
            btnMenuPedidos.Size = new Size(208, 87);
            btnMenuPedidos.TabIndex = 51;
            btnMenuPedidos.Text = "Pedidos";
            btnMenuPedidos.UseVisualStyleBackColor = false;
            btnMenuPedidos.Click += btnMenuPedidos_Click;
            // 
            // btnMenuClientes
            // 
            btnMenuClientes.BackColor = Color.MintCream;
            btnMenuClientes.Cursor = Cursors.Hand;
            btnMenuClientes.FlatStyle = FlatStyle.Popup;
            btnMenuClientes.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuClientes.ForeColor = Color.DarkSlateGray;
            btnMenuClientes.Location = new Point(13, 102);
            btnMenuClientes.Margin = new Padding(4, 3, 4, 3);
            btnMenuClientes.Name = "btnMenuClientes";
            btnMenuClientes.Size = new Size(208, 87);
            btnMenuClientes.TabIndex = 50;
            btnMenuClientes.Text = "Clientes";
            btnMenuClientes.UseVisualStyleBackColor = false;
            btnMenuClientes.Click += btnMenuClientes_Click;
            // 
            // sts_Rodape
            // 
            sts_Rodape.BackColor = SystemColors.Control;
            sts_Rodape.ImageScalingSize = new Size(20, 20);
            sts_Rodape.Items.AddRange(new ToolStripItem[] { lblStatus, lblTotal });
            sts_Rodape.Location = new Point(0, 705);
            sts_Rodape.Name = "sts_Rodape";
            sts_Rodape.Size = new Size(1344, 24);
            sts_Rodape.TabIndex = 68;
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
            // FrmPesquisa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(1344, 729);
            Controls.Add(sts_Rodape);
            Controls.Add(btnMenuInicio);
            Controls.Add(btnMenuSair);
            Controls.Add(btnMenuRelatorio);
            Controls.Add(btnMenuPesquisar);
            Controls.Add(btnMenuProdutos);
            Controls.Add(btnMenuPedidos);
            Controls.Add(btnMenuClientes);
            Controls.Add(cbxPesquisa);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPesquisa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POTECH - TELA DE PESQUISA";
            WindowState = FormWindowState.Maximized;
            Load += FrmPesquisa_Load;
            cbxPesquisa.ResumeLayout(false);
            cbxPesquisa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDados).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            sts_Rodape.ResumeLayout(false);
            sts_Rodape.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private Panel cbxPesquisa;
        private Button btnMostrar;
        private Label label6;
        private Label label5;
        private DataGridView dgvDados;
        private TextBox txb_Codigo;
        private Label label2;
        private ComboBox cbxTipoTabela;
        private Label label3;
        private ComboBox cbxFiltro;
        private Panel panel2;
        private Button btnMenuInicio;
        private Button btnMenuSair;
        private Button btnMenuRelatorio;
        private Button btnMenuPesquisar;
        private Button btnMenuProdutos;
        private Button btnMenuPedidos;
        private Button btnMenuClientes;
        private Button BtnLimpar;
        private CheckBox cbxBaixoEstoque;
        private Panel panel4;
        private Label label10;
        private Button btn_Pesquisar;
        private StatusStrip sts_Rodape;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblTotal;
    }
}