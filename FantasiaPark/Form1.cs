namespace FantasiaPark
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGestione_Click(object sender, EventArgs e)
        {
            FormBiglietti output = new FormBiglietti();
            output.Show();
        }

        private void btnGiostre_Click(object sender, EventArgs e)
        {
            FormGiostre output = new FormGiostre();
            output.Show();
        }

        private void btnAttrazioni_Click(object sender, EventArgs e)
        {
            FormAttrazioni output = new FormAttrazioni();
            output.Show();
        }

        private void btnEsci_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
