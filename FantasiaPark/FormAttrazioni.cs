using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace FantasiaPark
{
    public partial class FormAttrazioni : Form
    {
        enum Attrazione
        {
            Stanza_degli_Specchi,
            Casa_delle_Illusioni,
            Tunnel_delle_Stelle
        }
        struct DatiAttrazioni
        {
            public Attrazione attrazione;
            public int capienza;
            public int persone;

            public DatiAttrazioni(Attrazione attrazione, int capienza, int persone)
            {
                this.attrazione = attrazione;
                this.capienza = capienza;
                this.persone = persone;
            }

            public string Stampa()
            {
                return $"{attrazione};{capienza};{persone}";
            }
        }

        DatiAttrazioni[] dati = new DatiAttrazioni[3];
        int[] cap = { 10, 12, 15 };
        public FormAttrazioni()
        {
            InitializeComponent();
            int[] pers = new int[3];

            cmbAttrazioni.DataSource = Enum.GetValues(typeof(Attrazione));

            if (!File.Exists("attrazioni.csv"))
            {
                string intestazione = "Attrazione;Capienza;PersoneAttuali";
                File.AppendAllLines("attrazioni.csv", new string[] { intestazione });
                pers = new int[] {0,0,0};
            } else
            {
                string[] righe = File.ReadAllLines("attrazioni.csv");
                for (int i = 1; i < righe.Length; i++)
                {
                    string[] riga = righe[i].Split(';');
                    pers[i-1] = int.Parse(riga[2]);
                }
            }
            
            for (int i = 0; i< 3; i++)
            {
                dati[i] = new DatiAttrazioni((Attrazione)i, cap[i], pers[i]);
                ScritturaCode(i);
            }
            
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            
            bool x = int.TryParse(txtAggiunta.Text, out int val);

            if (!x || val <= 0 || val > 15)
            {
                MessageBox.Show("Inserisci un numero valido!");
                txtAggiunta.Clear();
                return; 
            }

            int indice = cmbAttrazioni.SelectedIndex;

            if (dati[indice].persone + val > dati[indice].capienza)
            {
                MessageBox.Show($"Troppe persone. Capienza massima: {dati[indice].capienza}");
            } else
            {
                dati[indice].persone += val;
                ScritturaCode(cmbAttrazioni.SelectedIndex);
                AggiornoFile();
            }
            txtAggiunta.Clear();
        }

        private void btnRimuovi_Click(object sender, EventArgs e)
        {
            bool x = int.TryParse(txtRimuovi.Text, out int val);

            if (!x || val <= 0 || val > 15)
            {
                MessageBox.Show("Inserisci un numero valido!");
                txtRimuovi.Clear();
                return;
            }

            int indice = cmbAttrazioni.SelectedIndex;

            if (dati[indice].persone - val < 0)
            {
                MessageBox.Show($"Impossibile rimuovere {val} persone. Persone rimaste: {dati[indice].persone}");
            }
            else
            {
                dati[indice].persone -= val;
                ScritturaCode(cmbAttrazioni.SelectedIndex);
                AggiornoFile();
            }
            txtRimuovi.Clear();
        }

        private void AggiornoFile()
        {
            string intestazione = "Attrazione;Capienza;PersoneAttuali";
            File.WriteAllLines("attrazioni.csv", new string[] { intestazione });
            for (int i = 0; i < 3; i++)
            {
                File.AppendAllLines("attrazioni.csv", new string[] { dati[i].Stampa() });
            }
        }

        private void ScritturaCode(int i)
        {
            switch (i)
            {
                case 0:
                    txtSpecchi.Text = dati[i].persone.ToString();
                    break;
                case 1:
                    txtIllusioni.Text = dati[i].persone.ToString();
                    break;
                case 2:
                    txtStelle.Text = dati[i].persone.ToString();
                    break;
            }
        }

        private void txtAggiunta_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Clear && e.KeyChar != (char)Keys.Back)
            {
                e.KeyChar = (char)0;
            }

        }

        private void txtRimuovi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Clear && e.KeyChar != (char)Keys.Back)
            {
                e.KeyChar = (char)0;
            }
        }
    }
}
