namespace FantasiaPark
{
    partial class FormBiglietti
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBiglietti));
            lstBiglietti = new ListBox();
            cmbTipo = new ComboBox();
            mntPrenotazione = new MonthCalendar();
            lblTipo = new Label();
            lblData = new Label();
            txtNome = new TextBox();
            lblVisitatore = new Label();
            btnAggiungi = new Button();
            btnCerca = new Button();
            btnElimina = new Button();
            txtCerca = new TextBox();
            pnlTitolo = new Panel();
            SuspendLayout();
            // 
            // lstBiglietti
            // 
            lstBiglietti.BackColor = Color.LightSteelBlue;
            lstBiglietti.Font = new Font("Verdana", 9F);
            lstBiglietti.FormattingEnabled = true;
            lstBiglietti.Location = new Point(12, 73);
            lstBiglietti.Name = "lstBiglietti";
            lstBiglietti.Size = new Size(516, 284);
            lstBiglietti.TabIndex = 0;
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Verdana", 9F);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(540, 160);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 22);
            cmbTipo.TabIndex = 2;
            // 
            // mntPrenotazione
            // 
            mntPrenotazione.Font = new Font("Verdana", 9F);
            mntPrenotazione.Location = new Point(540, 222);
            mntPrenotazione.MaxDate = new DateTime(2040, 12, 31, 0, 0, 0, 0);
            mntPrenotazione.Name = "mntPrenotazione";
            mntPrenotazione.TabIndex = 3;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.BackColor = SystemColors.ActiveCaption;
            lblTipo.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTipo.Location = new Point(540, 142);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(88, 14);
            lblTipo.TabIndex = 4;
            lblTipo.Text = "Tipo Biglietto";
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.BackColor = SystemColors.ActiveCaption;
            lblData.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblData.Location = new Point(540, 199);
            lblData.Name = "lblData";
            lblData.Size = new Size(91, 14);
            lblData.TabIndex = 5;
            lblData.Text = "Prenotazione";
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Verdana", 9F);
            txtNome.Location = new Point(540, 91);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(100, 22);
            txtNome.TabIndex = 6;
            // 
            // lblVisitatore
            // 
            lblVisitatore.AutoSize = true;
            lblVisitatore.BackColor = SystemColors.ActiveCaption;
            lblVisitatore.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVisitatore.Location = new Point(540, 73);
            lblVisitatore.Name = "lblVisitatore";
            lblVisitatore.Size = new Size(106, 14);
            lblVisitatore.TabIndex = 7;
            lblVisitatore.Text = "Nome visitatore";
            // 
            // btnAggiungi
            // 
            btnAggiungi.BackgroundImage = (Image)resources.GetObject("btnAggiungi.BackgroundImage");
            btnAggiungi.Location = new Point(540, 396);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(91, 28);
            btnAggiungi.TabIndex = 8;
            btnAggiungi.Text = " ";
            btnAggiungi.UseVisualStyleBackColor = true;
            btnAggiungi.Click += btnAggiungi_Click;
            // 
            // btnCerca
            // 
            btnCerca.Image = (Image)resources.GetObject("btnCerca.Image");
            btnCerca.Location = new Point(123, 383);
            btnCerca.Name = "btnCerca";
            btnCerca.Size = new Size(75, 23);
            btnCerca.TabIndex = 9;
            btnCerca.Text = " ";
            btnCerca.UseVisualStyleBackColor = true;
            btnCerca.Click += btnCerca_Click;
            // 
            // btnElimina
            // 
            btnElimina.BackgroundImage = (Image)resources.GetObject("btnElimina.BackgroundImage");
            btnElimina.Location = new Point(123, 412);
            btnElimina.Name = "btnElimina";
            btnElimina.Size = new Size(75, 26);
            btnElimina.TabIndex = 10;
            btnElimina.Text = " ";
            btnElimina.UseVisualStyleBackColor = true;
            btnElimina.Click += btnElimina_Click_1;
            // 
            // txtCerca
            // 
            txtCerca.Font = new Font("Verdana", 9F);
            txtCerca.Location = new Point(17, 383);
            txtCerca.MaxLength = 4;
            txtCerca.Name = "txtCerca";
            txtCerca.Size = new Size(100, 22);
            txtCerca.TabIndex = 11;
            txtCerca.KeyPress += txtCerca_KeyPress;
            // 
            // pnlTitolo
            // 
            pnlTitolo.BackColor = Color.Transparent;
            pnlTitolo.BackgroundImage = (Image)resources.GetObject("pnlTitolo.BackgroundImage");
            pnlTitolo.Location = new Point(0, 0);
            pnlTitolo.Name = "pnlTitolo";
            pnlTitolo.Size = new Size(841, 55);
            pnlTitolo.TabIndex = 12;
            // 
            // FormBiglietti
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(pnlTitolo);
            Controls.Add(txtCerca);
            Controls.Add(btnElimina);
            Controls.Add(btnCerca);
            Controls.Add(btnAggiungi);
            Controls.Add(lblVisitatore);
            Controls.Add(txtNome);
            Controls.Add(lblData);
            Controls.Add(lblTipo);
            Controls.Add(mntPrenotazione);
            Controls.Add(cmbTipo);
            Controls.Add(lstBiglietti);
            Name = "FormBiglietti";
            Text = "FormBiglietti";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstBiglietti;
        private ComboBox cmbTipo;
        private MonthCalendar mntPrenotazione;
        private Label lblTipo;
        private Label lblData;
        private TextBox txtNome;
        private Label lblVisitatore;
        private Button btnAggiungi;
        private Button btnCerca;
        private Button btnElimina;
        private TextBox txtCerca;
        private Panel pnlTitolo;
    }
}