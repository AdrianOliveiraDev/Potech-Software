namespace PrototypePotech
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            label1 = new Label();
            panel1 = new Panel();
            btnMenuSair = new Button();
            btnMenuEntrar = new Button();
            txbSenha = new TextBox();
            txbUsuario = new TextBox();
            label6 = new Label();
            label5 = new Label();
            panel3 = new Panel();
            label4 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 32.25F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(621, 59);
            label1.TabIndex = 0;
            label1.Text = "POTECH - Seja Bem-Vindo(a)!";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.MintCream;
            panel1.Controls.Add(btnMenuSair);
            panel1.Controls.Add(btnMenuEntrar);
            panel1.Controls.Add(txbSenha);
            panel1.Controls.Add(txbUsuario);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(12, 101);
            panel1.Name = "panel1";
            panel1.Size = new Size(1320, 616);
            panel1.TabIndex = 2;
            // 
            // btnMenuSair
            // 
            btnMenuSair.Anchor = AnchorStyles.Top;
            btnMenuSair.BackColor = Color.Maroon;
            btnMenuSair.Cursor = Cursors.Hand;
            btnMenuSair.FlatAppearance.BorderSize = 2;
            btnMenuSair.FlatStyle = FlatStyle.Popup;
            btnMenuSair.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuSair.ForeColor = Color.White;
            btnMenuSair.Location = new Point(627, 336);
            btnMenuSair.Name = "btnMenuSair";
            btnMenuSair.Size = new Size(147, 65);
            btnMenuSair.TabIndex = 8;
            btnMenuSair.Text = "SAIR";
            btnMenuSair.UseVisualStyleBackColor = false;
            btnMenuSair.Click += btnMenuSair_Click;
            // 
            // btnMenuEntrar
            // 
            btnMenuEntrar.Anchor = AnchorStyles.Top;
            btnMenuEntrar.BackColor = Color.DarkSlateGray;
            btnMenuEntrar.Cursor = Cursors.Hand;
            btnMenuEntrar.FlatAppearance.BorderSize = 2;
            btnMenuEntrar.FlatStyle = FlatStyle.Popup;
            btnMenuEntrar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuEntrar.ForeColor = Color.White;
            btnMenuEntrar.Location = new Point(474, 336);
            btnMenuEntrar.Name = "btnMenuEntrar";
            btnMenuEntrar.Size = new Size(147, 65);
            btnMenuEntrar.TabIndex = 6;
            btnMenuEntrar.Text = "ENTRAR";
            btnMenuEntrar.UseVisualStyleBackColor = false;
            btnMenuEntrar.Click += btnMenuEntrar_Click;
            // 
            // txbSenha
            // 
            txbSenha.Anchor = AnchorStyles.Top;
            txbSenha.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txbSenha.Location = new Point(367, 255);
            txbSenha.MaxLength = 32;
            txbSenha.Name = "txbSenha";
            txbSenha.Size = new Size(450, 39);
            txbSenha.TabIndex = 7;
            txbSenha.UseSystemPasswordChar = true;
            // 
            // txbUsuario
            // 
            txbUsuario.Anchor = AnchorStyles.Top;
            txbUsuario.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txbUsuario.Location = new Point(367, 164);
            txbUsuario.MaxLength = 62;
            txbUsuario.Name = "txbUsuario";
            txbUsuario.Size = new Size(450, 39);
            txbUsuario.TabIndex = 6;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(260, 254);
            label6.Name = "label6";
            label6.Size = new Size(101, 37);
            label6.TabIndex = 5;
            label6.Text = "Senha:";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(238, 163);
            label5.Name = "label5";
            label5.Size = new Size(123, 37);
            label5.TabIndex = 4;
            label5.Text = "Usuário:";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.DarkSlateGray;
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(label4);
            panel3.Location = new Point(3, 107);
            panel3.Name = "panel3";
            panel3.Size = new Size(1314, 10);
            panel3.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 39.75F, FontStyle.Bold);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(241, 23);
            label4.Name = "label4";
            label4.Size = new Size(494, 71);
            label4.TabIndex = 2;
            label4.Text = "Acesso ao sistema ";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 39.75F, FontStyle.Bold);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(367, 16);
            label2.Name = "label2";
            label2.Size = new Size(494, 71);
            label2.TabIndex = 2;
            label2.Text = "Acesso ao sistema ";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.MintCream;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label3);
            panel2.Location = new Point(12, 76);
            panel2.Name = "panel2";
            panel2.Size = new Size(1320, 19);
            panel2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 39.75F, FontStyle.Bold);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(241, 23);
            label3.Name = "label3";
            label3.Size = new Size(494, 71);
            label3.TabIndex = 2;
            label3.Text = "Acesso ao sistema ";
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(1344, 729);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POTECH - TELA DE LOGIN";
            WindowState = FormWindowState.Maximized;
            Load += FrmLogin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Label label3;
        private Label label2;
        private Panel panel3;
        private Label label4;
        private Label label5;
        private Button btnMenuEntrar;
        private TextBox txbSenha;
        private TextBox txbUsuario;
        private Label label6;
        private Button btnMenuSair;
    }
}
