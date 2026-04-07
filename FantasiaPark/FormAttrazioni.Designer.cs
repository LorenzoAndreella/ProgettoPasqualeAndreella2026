namespace FantasiaPark
{
    partial class FormAttrazioni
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAttrazioni));
            txtStelle = new TextBox();
            lblStelle = new Label();
            txtIllusioni = new TextBox();
            lblIllusioni = new Label();
            txtAggiunta = new TextBox();
            txtSpecchi = new TextBox();
            lblSpecchi = new Label();
            lblAggiunta = new Label();
            btnAggiungi = new Button();
            lblAttrazioni = new Label();
            cmbAttrazioni = new ComboBox();
            txtRimuovi = new TextBox();
            lblRimuovi = new Label();
            btnRimuovi = new Button();
            panel1 = new Panel();
            SuspendLayout();
            // 
            // txtStelle
            // 
            txtStelle.Location = new Point(527, 281);
            txtStelle.Name = "txtStelle";
            txtStelle.ReadOnly = true;
            txtStelle.Size = new Size(100, 23);
            txtStelle.TabIndex = 27;
            txtStelle.Text = "0";
            // 
            // lblStelle
            // 
            lblStelle.AutoSize = true;
            lblStelle.BackColor = SystemColors.ActiveBorder;
            lblStelle.Location = new Point(527, 263);
            lblStelle.Name = "lblStelle";
            lblStelle.Size = new Size(196, 15);
            lblStelle.TabIndex = 26;
            lblStelle.Text = "Persone Tunnel delle Stelle (max 15)";
            // 
            // txtIllusioni
            // 
            txtIllusioni.Location = new Point(527, 196);
            txtIllusioni.Name = "txtIllusioni";
            txtIllusioni.ReadOnly = true;
            txtIllusioni.Size = new Size(100, 23);
            txtIllusioni.TabIndex = 25;
            txtIllusioni.Text = "0";
            // 
            // lblIllusioni
            // 
            lblIllusioni.AutoSize = true;
            lblIllusioni.BackColor = SystemColors.ActiveBorder;
            lblIllusioni.Location = new Point(527, 178);
            lblIllusioni.Name = "lblIllusioni";
            lblIllusioni.Size = new Size(197, 15);
            lblIllusioni.TabIndex = 24;
            lblIllusioni.Text = "Persone Casa delle Illusioni (max 12)";
            // 
            // txtAggiunta
            // 
            txtAggiunta.Location = new Point(61, 196);
            txtAggiunta.MaxLength = 3;
            txtAggiunta.Name = "txtAggiunta";
            txtAggiunta.Size = new Size(100, 23);
            txtAggiunta.TabIndex = 23;
            txtAggiunta.KeyPress += txtAggiunta_KeyPress;
            // 
            // txtSpecchi
            // 
            txtSpecchi.Location = new Point(527, 115);
            txtSpecchi.Name = "txtSpecchi";
            txtSpecchi.ReadOnly = true;
            txtSpecchi.Size = new Size(100, 23);
            txtSpecchi.TabIndex = 22;
            txtSpecchi.Text = "0";
            // 
            // lblSpecchi
            // 
            lblSpecchi.AutoSize = true;
            lblSpecchi.BackColor = SystemColors.ActiveBorder;
            lblSpecchi.Location = new Point(527, 97);
            lblSpecchi.Name = "lblSpecchi";
            lblSpecchi.Size = new Size(207, 15);
            lblSpecchi.TabIndex = 21;
            lblSpecchi.Text = "Persone Stanza degli Specchi (max 10)";
            // 
            // lblAggiunta
            // 
            lblAggiunta.AutoSize = true;
            lblAggiunta.BackColor = SystemColors.ActiveCaption;
            lblAggiunta.Location = new Point(61, 178);
            lblAggiunta.Name = "lblAggiunta";
            lblAggiunta.Size = new Size(101, 15);
            lblAggiunta.TabIndex = 19;
            lblAggiunta.Text = "Aggiungi persone";
            // 
            // btnAggiungi
            // 
            btnAggiungi.BackgroundImage = (Image)resources.GetObject("btnAggiungi.BackgroundImage");
            btnAggiungi.Location = new Point(182, 189);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(86, 35);
            btnAggiungi.TabIndex = 18;
            btnAggiungi.Text = " ";
            btnAggiungi.UseVisualStyleBackColor = true;
            btnAggiungi.Click += btnAggiungi_Click;
            // 
            // lblAttrazioni
            // 
            lblAttrazioni.AutoSize = true;
            lblAttrazioni.BackColor = SystemColors.ActiveCaption;
            lblAttrazioni.Location = new Point(61, 97);
            lblAttrazioni.Name = "lblAttrazioni";
            lblAttrazioni.Size = new Size(58, 15);
            lblAttrazioni.TabIndex = 17;
            lblAttrazioni.Text = "Attrazioni";
            // 
            // cmbAttrazioni
            // 
            cmbAttrazioni.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAttrazioni.FormattingEnabled = true;
            cmbAttrazioni.Location = new Point(61, 115);
            cmbAttrazioni.Name = "cmbAttrazioni";
            cmbAttrazioni.Size = new Size(207, 23);
            cmbAttrazioni.TabIndex = 16;
            // 
            // txtRimuovi
            // 
            txtRimuovi.Location = new Point(61, 281);
            txtRimuovi.MaxLength = 3;
            txtRimuovi.Name = "txtRimuovi";
            txtRimuovi.Size = new Size(100, 23);
            txtRimuovi.TabIndex = 30;
            txtRimuovi.KeyPress += txtRimuovi_KeyPress;
            // 
            // lblRimuovi
            // 
            lblRimuovi.AutoSize = true;
            lblRimuovi.BackColor = SystemColors.ActiveCaption;
            lblRimuovi.Location = new Point(61, 263);
            lblRimuovi.Name = "lblRimuovi";
            lblRimuovi.Size = new Size(96, 15);
            lblRimuovi.TabIndex = 29;
            lblRimuovi.Text = "Rimuovi persone";
            // 
            // btnRimuovi
            // 
            btnRimuovi.Image = (Image)resources.GetObject("btnRimuovi.Image");
            btnRimuovi.Location = new Point(182, 274);
            btnRimuovi.Name = "btnRimuovi";
            btnRimuovi.Size = new Size(86, 35);
            btnRimuovi.TabIndex = 28;
            btnRimuovi.Text = " ";
            btnRimuovi.UseVisualStyleBackColor = true;
            btnRimuovi.Click += btnRimuovi_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 54);
            panel1.TabIndex = 31;
            // 
            // FormAttrazioni
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(txtRimuovi);
            Controls.Add(lblRimuovi);
            Controls.Add(btnRimuovi);
            Controls.Add(txtStelle);
            Controls.Add(lblStelle);
            Controls.Add(txtIllusioni);
            Controls.Add(lblIllusioni);
            Controls.Add(txtAggiunta);
            Controls.Add(txtSpecchi);
            Controls.Add(lblSpecchi);
            Controls.Add(lblAggiunta);
            Controls.Add(btnAggiungi);
            Controls.Add(lblAttrazioni);
            Controls.Add(cmbAttrazioni);
            Name = "FormAttrazioni";
            Text = "FormAttrazioni";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStelle;
        private Label lblStelle;
        private TextBox txtIllusioni;
        private Label lblIllusioni;
        private TextBox txtAggiunta;
        private TextBox txtSpecchi;
        private Label lblSpecchi;
        private Label lblAggiunta;
        private Button btnAggiungi;
        private Label lblAttrazioni;
        private ComboBox cmbAttrazioni;
        private TextBox txtRimuovi;
        private Label lblRimuovi;
        private Button btnRimuovi;
        private Panel panel1;
    }
}