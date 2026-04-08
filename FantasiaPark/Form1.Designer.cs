namespace FantasiaPark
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnGestione = new Button();
            btnGiostre = new Button();
            btnAttrazioni = new Button();
            btnEsci = new Button();
            lblDescrizione = new Label();
            btnAudio = new Button();
            SuspendLayout();
            // 
            // btnGestione
            // 
            btnGestione.Image = (Image)resources.GetObject("btnGestione.Image");
            btnGestione.Location = new Point(138, 261);
            btnGestione.Name = "btnGestione";
            btnGestione.Size = new Size(90, 43);
            btnGestione.TabIndex = 3;
            btnGestione.Text = " ";
            btnGestione.UseVisualStyleBackColor = true;
            btnGestione.Click += btnGestione_Click;
            // 
            // btnGiostre
            // 
            btnGiostre.Image = (Image)resources.GetObject("btnGiostre.Image");
            btnGiostre.Location = new Point(375, 261);
            btnGiostre.Name = "btnGiostre";
            btnGiostre.Size = new Size(90, 43);
            btnGiostre.TabIndex = 4;
            btnGiostre.Text = " ";
            btnGiostre.UseVisualStyleBackColor = true;
            btnGiostre.Click += btnGiostre_Click;
            // 
            // btnAttrazioni
            // 
            btnAttrazioni.Image = (Image)resources.GetObject("btnAttrazioni.Image");
            btnAttrazioni.Location = new Point(607, 261);
            btnAttrazioni.Name = "btnAttrazioni";
            btnAttrazioni.Size = new Size(90, 43);
            btnAttrazioni.TabIndex = 5;
            btnAttrazioni.Text = " ";
            btnAttrazioni.UseVisualStyleBackColor = true;
            btnAttrazioni.Click += btnAttrazioni_Click;
            // 
            // btnEsci
            // 
            btnEsci.Image = (Image)resources.GetObject("btnEsci.Image");
            btnEsci.Location = new Point(713, 415);
            btnEsci.Name = "btnEsci";
            btnEsci.Size = new Size(75, 23);
            btnEsci.TabIndex = 6;
            btnEsci.Text = " ";
            btnEsci.UseVisualStyleBackColor = true;
            btnEsci.Click += btnEsci_Click;
            // 
            // lblDescrizione
            // 
            lblDescrizione.AutoSize = true;
            lblDescrizione.BackColor = Color.Transparent;
            lblDescrizione.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescrizione.ForeColor = SystemColors.ActiveCaption;
            lblDescrizione.Location = new Point(358, 243);
            lblDescrizione.Name = "lblDescrizione";
            lblDescrizione.Size = new Size(125, 15);
            lblDescrizione.TabIndex = 2;
            lblDescrizione.Text = "Software di Gestione";
            // 
            // btnAudio
            // 
            btnAudio.Image = (Image)resources.GetObject("btnAudio.Image");
            btnAudio.Location = new Point(12, 415);
            btnAudio.Name = "btnAudio";
            btnAudio.Size = new Size(95, 23);
            btnAudio.TabIndex = 7;
            btnAudio.Text = " ";
            btnAudio.UseVisualStyleBackColor = true;
            btnAudio.Click += btnAudio_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(btnAudio);
            Controls.Add(btnEsci);
            Controls.Add(btnAttrazioni);
            Controls.Add(btnGiostre);
            Controls.Add(btnGestione);
            Controls.Add(lblDescrizione);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnGestione;
        private Button btnGiostre;
        private Button btnAttrazioni;
        private Button btnEsci;
        private Label lblDescrizione;
        private Button btnAudio;
    }
}
