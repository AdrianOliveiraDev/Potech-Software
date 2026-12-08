namespace PrototypePotech.Forms
{
    partial class FrmRelatorio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRelatorio));
            btnMenuSair = new Button();
            btnMenuRelatorio = new Button();
            btnMenuPesquisar = new Button();
            btnMenuProdutos = new Button();
            btnMenuPedidos = new Button();
            btnMenuCadastrarCli = new Button();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            btnGerarPdf = new Button();
            Cbx_relatorio = new ComboBox();
            dgvRelatorios = new DataGridView();
            panel2 = new Panel();
            btnMostrar = new Button();
            btnLimpar = new Button();
            label6 = new Label();
            btnMenuInicio = new Button();
            sts_Rodape = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblTotal = new ToolStripStatusLabel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorios).BeginInit();
            sts_Rodape.SuspendLayout();
            SuspendLayout();
            // 
            // btnMenuSair
            // 
            btnMenuSair.AutoSize = true;
            btnMenuSair.BackColor = Color.Maroon;
            btnMenuSair.Cursor = Cursors.Hand;
            btnMenuSair.FlatStyle = FlatStyle.Popup;
            btnMenuSair.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            btnMenuSair.ForeColor = Color.White;
            btnMenuSair.Location = new Point(13, 564);
            btnMenuSair.Margin = new Padding(4, 3, 4, 3);
            btnMenuSair.Name = "btnMenuSair";
            btnMenuSair.Size = new Size(208, 87);
            btnMenuSair.TabIndex = 25;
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
            btnMenuRelatorio.Location = new Point(13, 471);
            btnMenuRelatorio.Margin = new Padding(4, 3, 4, 3);
            btnMenuRelatorio.Name = "btnMenuRelatorio";
            btnMenuRelatorio.Size = new Size(208, 87);
            btnMenuRelatorio.TabIndex = 24;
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
            btnMenuPesquisar.Location = new Point(13, 378);
            btnMenuPesquisar.Margin = new Padding(4, 3, 4, 3);
            btnMenuPesquisar.Name = "btnMenuPesquisar";
            btnMenuPesquisar.Size = new Size(208, 87);
            btnMenuPesquisar.TabIndex = 23;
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
            btnMenuProdutos.Location = new Point(13, 285);
            btnMenuProdutos.Margin = new Padding(4, 3, 4, 3);
            btnMenuProdutos.Name = "btnMenuProdutos";
            btnMenuProdutos.Size = new Size(208, 87);
            btnMenuProdutos.TabIndex = 22;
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
            btnMenuPedidos.Location = new Point(13, 192);
            btnMenuPedidos.Margin = new Padding(4, 3, 4, 3);
            btnMenuPedidos.Name = "btnMenuPedidos";
            btnMenuPedidos.Size = new Size(208, 87);
            btnMenuPedidos.TabIndex = 21;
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
            btnMenuCadastrarCli.Location = new Point(13, 99);
            btnMenuCadastrarCli.Margin = new Padding(4, 3, 4, 3);
            btnMenuCadastrarCli.Name = "btnMenuCadastrarCli";
            btnMenuCadastrarCli.Size = new Size(208, 87);
            btnMenuCadastrarCli.TabIndex = 20;
            btnMenuCadastrarCli.Text = "Clientes";
            btnMenuCadastrarCli.UseVisualStyleBackColor = false;
            btnMenuCadastrarCli.Click += btnMenuClientes_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.MintCream;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnGerarPdf);
            panel1.Controls.Add(Cbx_relatorio);
            panel1.Controls.Add(dgvRelatorios);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnMostrar);
            panel1.Controls.Add(btnLimpar);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(228, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1104, 679);
            panel1.TabIndex = 26;
            panel1.Paint += panel1_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(9, 103);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(403, 37);
            label2.TabIndex = 35;
            label2.Text = "Escolha o tipo de informação :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(9, 178);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(197, 40);
            label1.TabIndex = 34;
            label1.Text = "Informações:";
            // 
            // btnGerarPdf
            // 
            btnGerarPdf.BackColor = Color.DarkSlateGray;
            btnGerarPdf.FlatStyle = FlatStyle.Popup;
            btnGerarPdf.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGerarPdf.ForeColor = Color.White;
            btnGerarPdf.Location = new Point(762, 110);
            btnGerarPdf.Margin = new Padding(4, 3, 4, 3);
            btnGerarPdf.Name = "btnGerarPdf";
            btnGerarPdf.Size = new Size(145, 60);
            btnGerarPdf.TabIndex = 33;
            btnGerarPdf.Text = "Gerar PDF";
            btnGerarPdf.UseVisualStyleBackColor = false;
            btnGerarPdf.Click += btnGerarPdf_Click;
            // 
            // Cbx_relatorio
            // 
            Cbx_relatorio.DropDownStyle = ComboBoxStyle.DropDownList;
            Cbx_relatorio.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cbx_relatorio.FormattingEnabled = true;
            Cbx_relatorio.Location = new Point(419, 110);
            Cbx_relatorio.Name = "Cbx_relatorio";
            Cbx_relatorio.Size = new Size(162, 33);
            Cbx_relatorio.TabIndex = 32;
            Cbx_relatorio.SelectedIndexChanged += Cbx_relatorio_SelectedIndexChanged;
            // 
            // dgvRelatorios
            // 
            dgvRelatorios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRelatorios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvRelatorios.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvRelatorios.BackgroundColor = SystemColors.Control;
            dgvRelatorios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelatorios.Location = new Point(9, 221);
            dgvRelatorios.Margin = new Padding(4, 3, 4, 3);
            dgvRelatorios.Name = "dgvRelatorios";
            dgvRelatorios.Size = new Size(934, 445);
            dgvRelatorios.TabIndex = 31;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.DarkSlateGray;
            panel2.Location = new Point(3, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(1098, 10);
            panel2.TabIndex = 30;
            // 
            // btnMostrar
            // 
            btnMostrar.BackColor = Color.DarkSlateGray;
            btnMostrar.FlatStyle = FlatStyle.Popup;
            btnMostrar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMostrar.ForeColor = Color.White;
            btnMostrar.Location = new Point(609, 110);
            btnMostrar.Margin = new Padding(4, 3, 4, 3);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(145, 60);
            btnMostrar.TabIndex = 29;
            btnMostrar.Text = "Mostrar ";
            btnMostrar.UseVisualStyleBackColor = false;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.DarkSlateGray;
            btnLimpar.FlatStyle = FlatStyle.Popup;
            btnLimpar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.ForeColor = Color.White;
            btnLimpar.Location = new Point(915, 110);
            btnLimpar.Margin = new Padding(4, 3, 4, 3);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(145, 60);
            btnLimpar.TabIndex = 28;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(4, 0);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(345, 47);
            label6.TabIndex = 20;
            label6.Text = "RELATÓRIO GERAIS";
            // 
            // btnMenuInicio
            // 
            btnMenuInicio.BackColor = Color.MintCream;
            btnMenuInicio.Cursor = Cursors.Hand;
            btnMenuInicio.FlatStyle = FlatStyle.Popup;
            btnMenuInicio.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuInicio.ForeColor = Color.DarkSlateGray;
            btnMenuInicio.Location = new Point(13, 6);
            btnMenuInicio.Margin = new Padding(4, 3, 4, 3);
            btnMenuInicio.Name = "btnMenuInicio";
            btnMenuInicio.Size = new Size(208, 87);
            btnMenuInicio.TabIndex = 33;
            btnMenuInicio.Text = "Ínicio";
            btnMenuInicio.UseVisualStyleBackColor = false;
            btnMenuInicio.Click += btnMenuInicio_Click;
            // 
            // sts_Rodape
            // 
            sts_Rodape.BackColor = SystemColors.Control;
            sts_Rodape.ImageScalingSize = new Size(20, 20);
            sts_Rodape.Items.AddRange(new ToolStripItem[] { lblStatus, lblTotal });
            sts_Rodape.Location = new Point(0, 705);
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
            // FrmRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(1344, 729);
            Controls.Add(sts_Rodape);
            Controls.Add(btnMenuInicio);
            Controls.Add(panel1);
            Controls.Add(btnMenuSair);
            Controls.Add(btnMenuRelatorio);
            Controls.Add(btnMenuPesquisar);
            Controls.Add(btnMenuProdutos);
            Controls.Add(btnMenuPedidos);
            Controls.Add(btnMenuCadastrarCli);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmRelatorio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POTECH - TELA DE RELATÓRIOS";
            WindowState = FormWindowState.Maximized;
            Load += FrmRelatorio_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorios).EndInit();
            sts_Rodape.ResumeLayout(false);
            sts_Rodape.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMenuSair;
        private Button btnMenuRelatorio;
        private Button btnMenuPesquisar;
        private Button btnMenuProdutos;
        private Button btnMenuPedidos;
        private Button btnMenuCadastrarCli;
        private Panel panel1;
        private Label label6;
        private Button btnLimpar;
        private Panel panel2;
        private Button btnMostrar;
        private Button btnMenuInicio;
        private DataGridView dgvRelatorios;
        private ComboBox Cbx_relatorio;
        private Button btnGerarPdf;
        private Label label1;
        private StatusStrip sts_Rodape;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblTotal;
        private Label label2;
    }
}