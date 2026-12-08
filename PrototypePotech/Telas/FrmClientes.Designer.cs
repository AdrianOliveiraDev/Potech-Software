namespace PrototypePotech
{
    partial class FrmClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmClientes));
            panel1 = new Panel();
            mtxb_Telefone = new MaskedTextBox();
            cbxEstado = new ComboBox();
            txbNumero = new TextBox();
            label13 = new Label();
            mtxb_DataNascimento = new MaskedTextBox();
            txbComplemento = new TextBox();
            txbCidade = new TextBox();
            txbBairro = new TextBox();
            txbRua = new TextBox();
            txbCep = new TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label4 = new Label();
            panel2 = new Panel();
            btnExcluir = new Button();
            BtnAlterar = new Button();
            BtnLimpar = new Button();
            label7 = new Label();
            BtnCadastrar = new Button();
            label6 = new Label();
            label5 = new Label();
            dgvClientes = new DataGridView();
            label3 = new Label();
            txbCpf = new TextBox();
            txbNome = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnMenuInicio = new Button();
            btnMenuSair = new Button();
            btnMenuRelatorio = new Button();
            btnMenuPesquisar = new Button();
            btnMenuProdutos = new Button();
            btnMenuPedidos = new Button();
            btnMenuCadastrarCli = new Button();
            stsRodape = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblTotal = new ToolStripStatusLabel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            stsRodape.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.MintCream;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(mtxb_Telefone);
            panel1.Controls.Add(cbxEstado);
            panel1.Controls.Add(txbNumero);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(mtxb_DataNascimento);
            panel1.Controls.Add(txbComplemento);
            panel1.Controls.Add(txbCidade);
            panel1.Controls.Add(txbBairro);
            panel1.Controls.Add(txbRua);
            panel1.Controls.Add(txbCep);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnExcluir);
            panel1.Controls.Add(BtnAlterar);
            panel1.Controls.Add(BtnLimpar);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(BtnCadastrar);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(dgvClientes);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txbCpf);
            panel1.Controls.Add(txbNome);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(229, 12);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1104, 690);
            panel1.TabIndex = 12;
            panel1.Paint += panel1_Paint;
            // 
            // mtxb_Telefone
            // 
            mtxb_Telefone.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mtxb_Telefone.Location = new Point(578, 135);
            mtxb_Telefone.Margin = new Padding(3, 2, 3, 2);
            mtxb_Telefone.Mask = "(99) 00000-0000";
            mtxb_Telefone.Name = "mtxb_Telefone";
            mtxb_Telefone.Size = new Size(208, 29);
            mtxb_Telefone.TabIndex = 14;
            mtxb_Telefone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // cbxEstado
            // 
            cbxEstado.Cursor = Cursors.Hand;
            cbxEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEstado.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Items.AddRange(new object[] { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" });
            cbxEstado.Location = new Point(529, 357);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(76, 29);
            cbxEstado.TabIndex = 55;
            // 
            // txbNumero
            // 
            txbNumero.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbNumero.Location = new Point(578, 196);
            txbNumero.Margin = new Padding(4, 3, 4, 3);
            txbNumero.MaxLength = 12;
            txbNumero.Name = "txbNumero";
            txbNumero.Size = new Size(208, 29);
            txbNumero.TabIndex = 54;
            txbNumero.KeyPress += SomenteDigitos_KeyPress;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.DarkSlateGray;
            label13.Location = new Point(455, 192);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(115, 32);
            label13.TabIndex = 53;
            label13.Text = "Número:";
            // 
            // mtxb_DataNascimento
            // 
            mtxb_DataNascimento.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mtxb_DataNascimento.Location = new Point(272, 132);
            mtxb_DataNascimento.Margin = new Padding(3, 2, 3, 2);
            mtxb_DataNascimento.Mask = "00/00/0000";
            mtxb_DataNascimento.Name = "mtxb_DataNascimento";
            mtxb_DataNascimento.Size = new Size(110, 29);
            mtxb_DataNascimento.TabIndex = 52;
            mtxb_DataNascimento.ValidatingType = typeof(DateTime);
            mtxb_DataNascimento.MaskInputRejected += mtxb_DataNascimento_MaskInputRejected;
            // 
            // txbComplemento
            // 
            txbComplemento.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbComplemento.Location = new Point(203, 245);
            txbComplemento.Margin = new Padding(4, 3, 4, 3);
            txbComplemento.MaxLength = 45;
            txbComplemento.Name = "txbComplemento";
            txbComplemento.Size = new Size(319, 29);
            txbComplemento.TabIndex = 51;
            // 
            // txbCidade
            // 
            txbCidade.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbCidade.Location = new Point(122, 354);
            txbCidade.Margin = new Padding(4, 3, 4, 3);
            txbCidade.MaxLength = 45;
            txbCidade.Name = "txbCidade";
            txbCidade.Size = new Size(295, 29);
            txbCidade.TabIndex = 49;
            // 
            // txbBairro
            // 
            txbBairro.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbBairro.Location = new Point(122, 296);
            txbBairro.Margin = new Padding(4, 3, 4, 3);
            txbBairro.MaxLength = 45;
            txbBairro.Name = "txbBairro";
            txbBairro.Size = new Size(298, 29);
            txbBairro.TabIndex = 48;
            // 
            // txbRua
            // 
            txbRua.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbRua.Location = new Point(89, 192);
            txbRua.Margin = new Padding(4, 3, 4, 3);
            txbRua.MaxLength = 45;
            txbRua.Name = "txbRua";
            txbRua.Size = new Size(346, 29);
            txbRua.TabIndex = 47;
            // 
            // txbCep
            // 
            txbCep.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbCep.Location = new Point(531, 297);
            txbCep.Margin = new Padding(4, 3, 4, 3);
            txbCep.MaxLength = 8;
            txbCep.Name = "txbCep";
            txbCep.Size = new Size(183, 29);
            txbCep.TabIndex = 12;
            txbCep.KeyPress += txbCep_KeyPress;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.DarkSlateGray;
            label12.Location = new Point(16, 241);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(182, 32);
            label12.TabIndex = 45;
            label12.Text = "Complemento:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.DarkSlateGray;
            label11.Location = new Point(425, 354);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(97, 32);
            label11.TabIndex = 44;
            label11.Text = "Estado:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.DarkSlateGray;
            label10.Location = new Point(25, 351);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(99, 32);
            label10.TabIndex = 43;
            label10.Text = "Cidade:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DarkSlateGray;
            label9.Location = new Point(23, 292);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(91, 32);
            label9.TabIndex = 42;
            label9.Text = "Bairro:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DarkSlateGray;
            label8.Location = new Point(16, 187);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(65, 32);
            label8.TabIndex = 41;
            label8.Text = "Rua:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(455, 293);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(64, 32);
            label4.TabIndex = 40;
            label4.Text = "CEP:";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.DarkSlateGray;
            panel2.Location = new Point(4, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(1093, 11);
            panel2.TabIndex = 31;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Maroon;
            btnExcluir.Cursor = Cursors.Hand;
            btnExcluir.FlatStyle = FlatStyle.Popup;
            btnExcluir.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(935, 354);
            btnExcluir.Margin = new Padding(4, 3, 4, 3);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(145, 60);
            btnExcluir.TabIndex = 39;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // BtnAlterar
            // 
            BtnAlterar.BackColor = Color.DarkSlateGray;
            BtnAlterar.Cursor = Cursors.Hand;
            BtnAlterar.FlatStyle = FlatStyle.Popup;
            BtnAlterar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAlterar.ForeColor = Color.White;
            BtnAlterar.Location = new Point(769, 354);
            BtnAlterar.Margin = new Padding(4, 3, 4, 3);
            BtnAlterar.Name = "BtnAlterar";
            BtnAlterar.Size = new Size(145, 60);
            BtnAlterar.TabIndex = 38;
            BtnAlterar.Text = "Alterar";
            BtnAlterar.UseVisualStyleBackColor = false;
            BtnAlterar.Click += BtnAlterar_Click;
            // 
            // BtnLimpar
            // 
            BtnLimpar.BackColor = Color.DarkSlateGray;
            BtnLimpar.Cursor = Cursors.Hand;
            BtnLimpar.FlatStyle = FlatStyle.Popup;
            BtnLimpar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnLimpar.ForeColor = Color.White;
            BtnLimpar.Location = new Point(935, 274);
            BtnLimpar.Margin = new Padding(4, 3, 4, 3);
            BtnLimpar.Name = "BtnLimpar";
            BtnLimpar.Size = new Size(145, 60);
            BtnLimpar.TabIndex = 37;
            BtnLimpar.Text = "Limpar";
            BtnLimpar.UseVisualStyleBackColor = false;
            BtnLimpar.Click += BtnLimpar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkSlateGray;
            label7.Location = new Point(455, 132);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(118, 32);
            label7.TabIndex = 17;
            label7.Text = "Telefone:";
            // 
            // BtnCadastrar
            // 
            BtnCadastrar.BackColor = Color.DarkSlateGray;
            BtnCadastrar.Cursor = Cursors.Hand;
            BtnCadastrar.FlatStyle = FlatStyle.Popup;
            BtnCadastrar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCadastrar.ForeColor = Color.White;
            BtnCadastrar.Location = new Point(769, 274);
            BtnCadastrar.Margin = new Padding(4, 3, 4, 3);
            BtnCadastrar.Name = "BtnCadastrar";
            BtnCadastrar.Size = new Size(145, 60);
            BtnCadastrar.TabIndex = 36;
            BtnCadastrar.Text = "Cadastrar";
            BtnCadastrar.UseVisualStyleBackColor = false;
            BtnCadastrar.Click += BtnCadastrar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(4, 0);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(393, 45);
            label6.TabIndex = 13;
            label6.Text = "CADASTRO DE CLIENTES";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(7, 405);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(290, 37);
            label5.TabIndex = 12;
            label5.Text = "TABELA DE CLIENTES:";
            // 
            // dgvClientes
            // 
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvClientes.BackgroundColor = SystemColors.Control;
            dgvClientes.BorderStyle = BorderStyle.Fixed3D;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(7, 454);
            dgvClientes.Margin = new Padding(4, 3, 4, 3);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(1089, 229);
            dgvClientes.TabIndex = 11;
            dgvClientes.CellClick += dgvClientes_CellClick;
            dgvClientes.CellContentClick += dgvClientes_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(17, 130);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(248, 32);
            label3.TabIndex = 4;
            label3.Text = "Data de nascimento:";
            // 
            // txbCpf
            // 
            txbCpf.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbCpf.Location = new Point(684, 87);
            txbCpf.Margin = new Padding(4, 3, 4, 3);
            txbCpf.MaxLength = 11;
            txbCpf.Name = "txbCpf";
            txbCpf.Size = new Size(286, 29);
            txbCpf.TabIndex = 3;
            txbCpf.KeyPress += txbCpf_KeyPress;
            // 
            // txbNome
            // 
            txbNome.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbNome.Location = new Point(116, 91);
            txbNome.Margin = new Padding(4, 3, 4, 3);
            txbNome.MaxLength = 100;
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(482, 29);
            txbNome.TabIndex = 2;
            txbNome.TextChanged += txb_Nome_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(614, 83);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(63, 32);
            label2.TabIndex = 1;
            label2.Text = "CPF:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(18, 87);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(90, 32);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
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
            btnMenuInicio.TabIndex = 41;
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
            btnMenuSair.Location = new Point(13, 571);
            btnMenuSair.Margin = new Padding(4, 3, 4, 3);
            btnMenuSair.Name = "btnMenuSair";
            btnMenuSair.Size = new Size(208, 87);
            btnMenuSair.TabIndex = 39;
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
            btnMenuRelatorio.TabIndex = 38;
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
            btnMenuPesquisar.TabIndex = 37;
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
            btnMenuProdutos.TabIndex = 36;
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
            btnMenuPedidos.Location = new Point(13, 198);
            btnMenuPedidos.Margin = new Padding(4, 3, 4, 3);
            btnMenuPedidos.Name = "btnMenuPedidos";
            btnMenuPedidos.Size = new Size(208, 87);
            btnMenuPedidos.TabIndex = 35;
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
            btnMenuCadastrarCli.TabIndex = 34;
            btnMenuCadastrarCli.Text = "Clientes";
            btnMenuCadastrarCli.UseVisualStyleBackColor = false;
            btnMenuCadastrarCli.Click += btnMenuClientes_Click;
            // 
            // stsRodape
            // 
            stsRodape.BackColor = SystemColors.Control;
            stsRodape.ImageScalingSize = new Size(20, 20);
            stsRodape.Items.AddRange(new ToolStripItem[] { lblStatus, lblTotal });
            stsRodape.Location = new Point(0, 705);
            stsRodape.Name = "stsRodape";
            stsRodape.Size = new Size(1344, 24);
            stsRodape.TabIndex = 67;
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
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(1344, 729);
            Controls.Add(stsRodape);
            Controls.Add(btnMenuInicio);
            Controls.Add(btnMenuSair);
            Controls.Add(btnMenuRelatorio);
            Controls.Add(btnMenuPesquisar);
            Controls.Add(btnMenuProdutos);
            Controls.Add(btnMenuPedidos);
            Controls.Add(btnMenuCadastrarCli);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POTECH - TELA DE CADASTRO DE CLIENTES";
            WindowState = FormWindowState.Maximized;
            Load += FrmClientes_Load;
            KeyPress += FrmClientes_KeyPress;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            stsRodape.ResumeLayout(false);
            stsRodape.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txbCpf;
        private System.Windows.Forms.TextBox txbNome;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private Label label7;
        private Button btnExcluir;
        private Button BtnAlterar;
        private Button BtnLimpar;
        private Button BtnCadastrar;
        private Panel panel2;
        private Button btnMenuInicio;
        private Button btnMenuSair;
        private Button btnMenuRelatorio;
        private Button btnMenuPesquisar;
        private Button btnMenuProdutos;
        private Button btnMenuPedidos;
        private Button btnMenuCadastrarCli;
        private DataGridView dgvClientes;
        private Label label8;
        private Label label4;
        private TextBox txbCep;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private TextBox txbComplemento;
        private TextBox txbCidade;
        private TextBox txbBairro;
        private TextBox txbRua;
        private MaskedTextBox mtxb_DataNascimento;
        private StatusStrip stsRodape;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblTotal;
        private TextBox txbNumero;
        private Label label13;
        private ComboBox cbxEstado;
        private MaskedTextBox mtxb_Telefone;
    }
}