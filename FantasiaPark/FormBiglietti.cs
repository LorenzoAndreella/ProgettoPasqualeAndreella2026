using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FantasiaPark 
{
    public partial class FormBiglietti : Form
    {
        public enum Tipo
        {
            Bambino,
            Ragazzo,
            Adulto,
            Anziano
        }
        public struct Biglietto
        {
            public int num;
            public string nome;
            public Tipo tipo;
            public DateTime data;

            public Biglietto(int num, string nome, Tipo tipo, DateTime data)
            {
                this.num = num;
                this.nome = nome;
                this.tipo = tipo;
                this.data = data;
            }

            public string Conversione()
            {
                string numero;
                if (num < 10)
                {
                    numero = "000" + num;
                }
                else if (num < 100)
                {
                    numero = "00" + num;
                }
                else if (num < 1000)
                {
                    numero = "0" + num;
                }
                else
                {
                    numero = num.ToString();
                }
                return numero;      //sistema per ottenere il numero di 4 cifre
            }

            public string Stampa()
            {
                string numero = Conversione();
                return $"{numero};{nome};{tipo};{data.ToString()}";
            }

            public string StampaLst()
            {
                string numero = Conversione();
                return $"Biglietto: {numero}   Visitatore: {nome}  Tipo: {tipo} Data: {data.ToString("dd/MM/yyyy")}";
            }
        }
        public List<Biglietto> biglietti = new List<Biglietto>();
        public int tot;
        public FormBiglietti()
        {
            InitializeComponent();
            cmbTipo.DataSource = Enum.GetValues(typeof(Tipo));
            mntPrenotazione.MinDate = DateTime.Today;
            tot = 0;
            if (!File.Exists("biglietti.csv"))
            {
                string intestazione = "Numero;Visitatore;Tipo;Data";
                File.AppendAllLines("biglietti.csv", new string[] { intestazione });
                return;
            }

            string[] righe = File.ReadAllLines("biglietti.csv");

            for (int i = 1; i < righe.Length; i++)
            {
                string[] riga = righe[i].Split(';');

                Biglietto bigl = new Biglietto();
                bigl.num = int.Parse(riga[0]);
                bigl.nome = riga[1];
                bigl.tipo = (Tipo)Enum.Parse<Tipo>(riga[2]);
                bigl.data = DateTime.Parse(riga[3]);
                biglietti.Add(bigl);
                lstBiglietti.Items.Add(bigl.StampaLst());
            }
            if (biglietti.Count > 0)
            {

                tot = biglietti[biglietti.Count - 1].num;
            }

        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("Scrivi un nome!");
                return;
            }

            Biglietto bigl = new Biglietto();
            bigl.num = tot + 1;
            tot++;
            bigl.nome = txtNome.Text;
            bigl.tipo = (Tipo)cmbTipo.SelectedIndex;
            bigl.data = mntPrenotazione.SelectionStart;

            biglietti.Add(bigl);
            File.AppendAllLines("biglietti.csv", new string[] { bigl.Stampa() });
            lstBiglietti.Items.Add(bigl.StampaLst());
        }

        private void txtCerca_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Clear && e.KeyChar != (char)Keys.Back)
            {
                e.KeyChar = (char)0;
            }
        }

        private void btnCerca_Click(object sender, EventArgs e)
        {
            if (txtCerca.Text.Length != 4)
            {
                MessageBox.Show("Errore! Inserisci numero tipo: 0000");
                return;
            }
            bool x = int.TryParse(txtCerca.Text, out int numero);
            if (!x || numero < 0)
            {
                MessageBox.Show("Numero non valido");
                return;
            }

            bool trovato = false;

            for (int i = 0; i < biglietti.Count; i++)
            {
                if (biglietti[i].num == numero)
                {
                    MessageBox.Show(biglietti[i].StampaLst());
                    trovato = true;
                    break;
                }
            }
            if (!trovato)//sistema
            {
                MessageBox.Show("Biglietto non trovato");
                return;
            }

        }



        private void btnElimina_Click_1(object sender, EventArgs e)
        {
            if (txtCerca.Text.Length != 4)
            {
                MessageBox.Show("Errore! Inserisci numero tipo: 0000");
                return;
            }
            bool x = int.TryParse(txtCerca.Text, out int numero);
            if (!x || numero < 0)
            {
                MessageBox.Show("Numero non valido");
                return;
            }


            bool trovato = false;

            for (int i = 0; i < biglietti.Count; i++)
            {
                if (biglietti[i].num == numero)
                {
                    lstBiglietti.Items.RemoveAt(i);
                    biglietti.RemoveAt(i);
                    trovato = true;
                    break;
                }
            }
            if (!trovato)
            {
                MessageBox.Show("Biglietto non trovato");
                return;
            }
            File.WriteAllText("biglietti.csv", "Numero;Visitatore;Tipo;Data");

            for (int i = 0; i < biglietti.Count; i++)
            {
                {
                    File.AppendAllLines("biglietti.csv", new string[] { biglietti[i].Stampa() });
                }

            }
        }
    }
}
