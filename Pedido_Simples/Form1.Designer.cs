namespace Pedido_Simples
{
    partial class Form1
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
            Cadastrado_Simples = new Label();
            groupBox1 = new GroupBox();
            txtQuntidade = new TextBox();
            lbl_Quantidade = new Label();
            cmbProdutos = new ComboBox();
            label2 = new Label();
            TxtCliente = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            RdbEntrega = new RadioButton();
            RdbRetirada = new RadioButton();
            label3 = new Label();
            lstItensPedido = new ListBox();
            btnAdicionarList = new Button();
            groupBox3 = new GroupBox();
            lblDataHora = new Label();
            lblProtocolo = new Label();
            lblResumo = new Label();
            Btn_GerarPedido = new Button();
            btn_GerarNovoPedido = new Button();
            btn_Sair = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // Cadastrado_Simples
            // 
            Cadastrado_Simples.BackColor = SystemColors.ActiveBorder;
            Cadastrado_Simples.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Cadastrado_Simples.Location = new Point(0, -1);
            Cadastrado_Simples.Name = "Cadastrado_Simples";
            Cadastrado_Simples.Size = new Size(800, 37);
            Cadastrado_Simples.TabIndex = 1;
            Cadastrado_Simples.Text = "Cadastrado Simples";
            Cadastrado_Simples.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtQuntidade);
            groupBox1.Controls.Add(lbl_Quantidade);
            groupBox1.Controls.Add(cmbProdutos);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(TxtCliente);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 54);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(234, 229);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do Cliente";
            // 
            // txtQuntidade
            // 
            txtQuntidade.Location = new Point(6, 143);
            txtQuntidade.Name = "txtQuntidade";
            txtQuntidade.Size = new Size(213, 23);
            txtQuntidade.TabIndex = 5;
            // 
            // lbl_Quantidade
            // 
            lbl_Quantidade.AutoSize = true;
            lbl_Quantidade.Location = new Point(6, 125);
            lbl_Quantidade.Name = "lbl_Quantidade";
            lbl_Quantidade.Size = new Size(72, 15);
            lbl_Quantidade.TabIndex = 4;
            lbl_Quantidade.Text = "Quantidade:";
            // 
            // cmbProdutos
            // 
            cmbProdutos.AutoCompleteCustomSource.AddRange(new string[] { "Laptop", "Teclado", "Mouse", "Impressora", "Retirada na Loja", "Entrega Na Loja", "Entrega Expressa", " \t" });
            cmbProdutos.FormattingEnabled = true;
            cmbProdutos.Items.AddRange(new object[] { "Laptop", "Teclado", "Mouse", "Impressora", "Retirada na Loja", "Entrega na Loja", "Entrega Expressa" });
            cmbProdutos.Location = new Point(6, 93);
            cmbProdutos.Name = "cmbProdutos";
            cmbProdutos.Size = new Size(213, 23);
            cmbProdutos.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 75);
            label2.Name = "label2";
            label2.Size = new Size(50, 15);
            label2.TabIndex = 2;
            label2.Text = "Produto";
            // 
            // TxtCliente
            // 
            TxtCliente.Location = new Point(6, 48);
            TxtCliente.Name = "TxtCliente";
            TxtCliente.Size = new Size(213, 23);
            TxtCliente.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 30);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome do Cliente";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(RdbEntrega);
            groupBox2.Controls.Add(RdbRetirada);
            groupBox2.Location = new Point(12, 289);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(234, 72);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tipo de Entrega";
            // 
            // RdbEntrega
            // 
            RdbEntrega.AutoSize = true;
            RdbEntrega.Location = new Point(6, 47);
            RdbEntrega.Name = "RdbEntrega";
            RdbEntrega.Size = new Size(65, 19);
            RdbEntrega.TabIndex = 1;
            RdbEntrega.TabStop = true;
            RdbEntrega.Text = "Entrega";
            RdbEntrega.UseVisualStyleBackColor = true;
            // 
            // RdbRetirada
            // 
            RdbRetirada.AutoSize = true;
            RdbRetirada.Location = new Point(6, 22);
            RdbRetirada.Name = "RdbRetirada";
            RdbRetirada.Size = new Size(68, 19);
            RdbRetirada.TabIndex = 0;
            RdbRetirada.TabStop = true;
            RdbRetirada.Text = "Retirada";
            RdbRetirada.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(252, 219);
            label3.Name = "label3";
            label3.Size = new Size(87, 15);
            label3.TabIndex = 4;
            label3.Text = "Lista de Pedido";
            // 
            // lstItensPedido
            // 
            lstItensPedido.FormattingEnabled = true;
            lstItensPedido.Location = new Point(252, 237);
            lstItensPedido.Name = "lstItensPedido";
            lstItensPedido.Size = new Size(198, 124);
            lstItensPedido.TabIndex = 5;
            // 
            // btnAdicionarList
            // 
            btnAdicionarList.Location = new Point(456, 338);
            btnAdicionarList.Name = "btnAdicionarList";
            btnAdicionarList.Size = new Size(95, 23);
            btnAdicionarList.TabIndex = 6;
            btnAdicionarList.Text = "Adicionar Item";
            btnAdicionarList.UseVisualStyleBackColor = true;
            btnAdicionarList.Click += btnAdicionarList_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblDataHora);
            groupBox3.Controls.Add(lblProtocolo);
            groupBox3.Controls.Add(lblResumo);
            groupBox3.Location = new Point(560, 54);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(228, 307);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            groupBox3.Text = "Resumo do Pedido";
            // 
            // lblDataHora
            // 
            lblDataHora.AutoSize = true;
            lblDataHora.Location = new Point(3, 283);
            lblDataHora.Name = "lblDataHora";
            lblDataHora.Size = new Size(72, 15);
            lblDataHora.TabIndex = 2;
            lblDataHora.Text = "Data e Hora:";
            // 
            // lblProtocolo
            // 
            lblProtocolo.Location = new Point(3, 259);
            lblProtocolo.Name = "lblProtocolo";
            lblProtocolo.Size = new Size(222, 17);
            lblProtocolo.TabIndex = 1;
            lblProtocolo.Text = "Protocolo:";
            // 
            // lblResumo
            // 
            lblResumo.Location = new Point(3, 19);
            lblResumo.Name = "lblResumo";
            lblResumo.Size = new Size(219, 210);
            lblResumo.TabIndex = 0;
            lblResumo.Text = "Pedido:";
            // 
            // Btn_GerarPedido
            // 
            Btn_GerarPedido.Location = new Point(12, 384);
            Btn_GerarPedido.Name = "Btn_GerarPedido";
            Btn_GerarPedido.Size = new Size(228, 54);
            Btn_GerarPedido.TabIndex = 8;
            Btn_GerarPedido.Text = "Gerar Pedido";
            Btn_GerarPedido.UseVisualStyleBackColor = true;
            Btn_GerarPedido.Click += Btn_GerarPedido_Click;
            // 
            // btn_GerarNovoPedido
            // 
            btn_GerarNovoPedido.Location = new Point(280, 384);
            btn_GerarNovoPedido.Name = "btn_GerarNovoPedido";
            btn_GerarNovoPedido.Size = new Size(228, 54);
            btn_GerarNovoPedido.TabIndex = 9;
            btn_GerarNovoPedido.Text = "Gerar Novo Pedido";
            btn_GerarNovoPedido.UseVisualStyleBackColor = true;
            btn_GerarNovoPedido.Click += btn_GerarNovoPedido_Click;
            // 
            // btn_Sair
            // 
            btn_Sair.Location = new Point(560, 384);
            btn_Sair.Name = "btn_Sair";
            btn_Sair.Size = new Size(228, 54);
            btn_Sair.TabIndex = 10;
            btn_Sair.Text = "Sair";
            btn_Sair.UseVisualStyleBackColor = true;
            btn_Sair.Click += btn_Sair_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Sair);
            Controls.Add(btn_GerarNovoPedido);
            Controls.Add(Btn_GerarPedido);
            Controls.Add(groupBox3);
            Controls.Add(btnAdicionarList);
            Controls.Add(lstItensPedido);
            Controls.Add(label3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(Cadastrado_Simples);
            Name = "Form1";
            Text = " ";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Cadastrado_Simples;
        private GroupBox groupBox1;
        private TextBox TxtCliente;
        private Label label1;
        private ComboBox cmbProdutos;
        private Label label2;
        private GroupBox groupBox2;
        private RadioButton RdbEntrega;
        private RadioButton RdbRetirada;
        private Label label3;
        private ListBox lstItensPedido;
        private Button btnAdicionarList;
        private GroupBox groupBox3;
        private Label lblDataHora;
        private Label lblProtocolo;
        private Label lblResumo;
        private Button Btn_GerarPedido;
        private Button btn_GerarNovoPedido;
        private Button btn_Sair;
        private TextBox txtQuntidade;
        private Label lbl_Quantidade;
    }
}
