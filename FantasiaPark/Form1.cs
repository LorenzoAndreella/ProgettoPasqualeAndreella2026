using System.Media;

namespace FantasiaPark
{
    public partial class Form1 : Form
    {
        bool musicaOn = false;
        SoundPlayer musica = new SoundPlayer("tema_parco.wav");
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

        private void btnAudio_Click(object sender, EventArgs e)
        {
            if (!musicaOn)
            {
                musica.PlayLooping();
                musicaOn = true;
            } else
            {
                musica.Stop();
                musicaOn = false;
            }
            
        }
    }
}
