using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FantasiaPark
{
    public partial class FormGiostre : Form
    {
        enum Giostre
        {
            Montagne_Ruggenti,
            Turbo_Ruota,
            Volo_dei_Pirati
        }

        struct DatiGiostre
        {
            public Giostre giostra;
            public int max;
            public int persone;

            public DatiGiostre(Giostre giostra, int max, int persone)
            {
                this.giostra = giostra;
                this.max = max;
                this.persone = persone; 
            }

            public string Stampa()
            {
                return $"{giostra};{max};{persone}";
            }
        }
        DatiGiostre[] dati = new DatiGiostre[3];
        
        int[] max = new int[3] { 6, 4, 8};
        public FormGiostre()
        {
            InitializeComponent();
            int[] persone = new int[3];

            cmbGiostre.DataSource = Enum.GetValues(typeof(Giostre));
            if (!File.Exists("giostre.csv"))
            {
                string intestazione = "Giostra;Max;PersoneAttuali";
                File.AppendAllLines("giostre.csv", new string[] { intestazione });
                persone = new int[] { 0, 0, 0 };
            }
            else
            {
                string[] righe = File.ReadAllLines("giostre.csv");
                for (int i = 1; i < righe.Length; i++)
                {
                    string[] riga = righe[i].Split(';');
                    persone[i - 1] = int.Parse(riga[2]);
                }
            }

            for (int i = 0; i < 3; i++)
            {
                dati[i] = new DatiGiostre((Giostre)i, max[i], persone[i]);
                ScritturaCode(i);
            }
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            bool x = int.TryParse(txtAggiunta.Text, out int coda);
            if (!x || coda <= 0 || coda > 500)
            {
                MessageBox.Show("Errore, inserisci un numero valido");
                txtAggiunta.Clear();
                return;
            }
            dati[cmbGiostre.SelectedIndex].persone += coda;
            ScritturaCode(cmbGiostre.SelectedIndex);
            AggiornoFile();
            txtAggiunta.Clear();
        }

        private void btnPartire_Click(object sender, EventArgs e)
        {
            int i = cmbGiostre.SelectedIndex;
            if (dati[i].persone - dati[i].max < 0)
            {
                dati[i].persone = 0;
            }
            else
            {
                dati[i].persone -= dati[i].max;
            }
            ScritturaCode(i);
        }

        private void ScritturaCode(int i)
        {
            switch (i)
            {
                case 0:
                    txtCodaMontagne.Text = dati[i].persone.ToString();
                    break;
                case 1:
                    txtCodaTurbo.Text = dati[i].persone.ToString();
                    break;
                case 2:
                    txtCodaPirati.Text = dati[i].persone.ToString();
                    break;
            }
            AggiornoFile();
        }
        private void AggiornoFile()
        {
            string intestazione = "Giostra;Max;PersoneAttuali";
            File.WriteAllLines("giostre.csv", new string[] { intestazione });
            for (int i = 0; i < 3; i++)
            {
                File.AppendAllLines("giostre.csv", new string[] { dati[i].Stampa() });
            }
        }
        private void txtAggiunta_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Clear)
            {
                e.KeyChar = (char)0;
            }
        }
    }
}
