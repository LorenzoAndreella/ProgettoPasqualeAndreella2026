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
        int[] num = new int[3] { 0, 0, 0 };
        int pers;
        public FormGiostre()
        {
            InitializeComponent();
            cmbGiostre.DataSource = Enum.GetValues(typeof(Giostre));
        }

        private int NumeroPers()
        {
            switch (cmbGiostre.SelectedIndex)
            {
                case 0:
                    pers = 6;
                    break;
                case 1:
                    pers = 4;
                    break;
                case 2:
                    pers = 8;
                    break;
            }
            return pers;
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
            num[cmbGiostre.SelectedIndex] += coda;
            ScritturaCode();
            txtAggiunta.Clear();
        }

        private void btnPartire_Click(object sender, EventArgs e)
        {
            pers = NumeroPers();

            if ((num[cmbGiostre.SelectedIndex] - pers) < 0)
            {
                num[cmbGiostre.SelectedIndex] = 0;
            }
            else
            {
                num[cmbGiostre.SelectedIndex] -= pers;
            }
            ScritturaCode();
        }

        private void ScritturaCode()
        {
            switch (cmbGiostre.SelectedIndex)
            {
                case 0:
                    txtCodaMontagne.Text = num[cmbGiostre.SelectedIndex].ToString();
                    break;
                case 1:
                    txtCodaTurbo.Text = num[cmbGiostre.SelectedIndex].ToString();
                    break;
                case 2:
                    txtCodaPirati.Text = num[cmbGiostre.SelectedIndex].ToString();
                    break;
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
