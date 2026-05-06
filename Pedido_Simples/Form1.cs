namespace Pedido_Simples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdicionarList_Click(object sender, EventArgs e)
        {
            lstItensPedido.Items.Add(cmbProdutos.Text);
        }

        private void Btn_GerarPedido_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCliente.Text))
            {
                MessageBox.Show("Informe o nome do cliente.", "Validação");
                TxtCliente.Focus();
                return;
            }

            if (cmbProdutos.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um produto.", "Validação");
                cmbProdutos.Focus();
                return;
            }

            // Grava data e hora no momento do clique
            DateTime dataHoraPedido = DateTime.Now;
            lblDataHora.Text = dataHoraPedido.ToString("dd/MM/yyyy HH:mm:ss");

            // Protocolo único baseado em data/hora
            string protocolo = "PED-" + dataHoraPedido.ToString("yyyyMMddHHmmss");
            lblProtocolo.Text = protocolo;

            string entrega = RdbRetirada.Checked ? "Retirada" : "Entrega";

            string itens = "";

            for (int i = 0; i < lstItensPedido.Items.Count; i++)
            {
                itens += "- " + lstItensPedido.Items[i].ToString() + Environment.NewLine;
            }

            lblResumo.Text =
                "Cliente: " + TxtCliente.Text + Environment.NewLine +
                "Produto: " + cmbProdutos.Text + Environment.NewLine +
                "Quantidade: " + txtQuntidade.Text + Environment.NewLine +
                "Entrega: " + entrega + Environment.NewLine +
                "Itens:" + Environment.NewLine + itens;
        }

        private void btn_GerarNovoPedido_Click(object sender, EventArgs e)
        {
            TxtCliente.Clear();
            txtQuntidade.Clear();
            cmbProdutos.SelectedIndex = -1;
            RdbRetirada.Checked = false;
            RdbEntrega.Checked = false;
            lstItensPedido.Items.Clear();

            // Limpa saídas do protocolo
            lblResumo.Text = "";
            lblDataHora.Text = "";
            lblProtocolo.Text = "";

            TxtCliente.Focus();
        }

        private void btn_Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}

