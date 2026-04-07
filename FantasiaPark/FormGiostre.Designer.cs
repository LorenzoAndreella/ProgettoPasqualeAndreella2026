namespace FantasiaPark
{
    partial class FormGiostre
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGiostre));
            cmbGiostre = new ComboBox();
            lblGiostre = new Label();
            btnAggiungi = new Button();
            lblAggiunta = new Label();
            btnPartire = new Button();
            lblCodaMontagneRuggenti = new Label();
            txtCodaMontagne = new TextBox();
            txtAggiunta = new TextBox();
            txtCodaTurbo = new TextBox();
            lblCodaTurboRuota = new Label();
            txtCodaPirati = new TextBox();
            lblCodaVoloDeiPirati = new Label();
            panel1 = new Panel();
            SuspendLayout();
            // 
            // cmbGiostre
            // 
            cmbGiostre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGiostre.Font = new Font("Verdana", 9F);
            cmbGiostre.FormattingEnabled = true;
            cmbGiostre.Location = new Point(50, 159);
            cmbGiostre.Name = "cmbGiostre";
            cmbGiostre.Size = new Size(207, 22);
            cmbGiostre.TabIndex = 1;
            // 
            // lblGiostre
            // 
            lblGiostre.AutoSize = true;
            lblGiostre.BackColor = SystemColors.ActiveCaption;
            lblGiostre.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGiostre.Location = new Point(50, 141);
            lblGiostre.Name = "lblGiostre";
            lblGiostre.Size = new Size(52, 14);
            lblGiostre.TabIndex = 2;
            lblGiostre.Text = "Giostre";
            // 
            // btnAggiungi
            // 
            btnAggiungi.Image = (Image)resources.GetObject("btnAggiungi.Image");
            btnAggiungi.Location = new Point(185, 289);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(94, 31);
            btnAggiungi.TabIndex = 3;
            btnAggiungi.Text = " ";
            btnAggiungi.UseVisualStyleBackColor = true;
            btnAggiungi.Click += btnAggiungi_Click;
            // 
            // lblAggiunta
            // 
            lblAggiunta.AutoSize = true;
            lblAggiunta.BackColor = SystemColors.ActiveCaption;
            lblAggiunta.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAggiunta.Location = new Point(50, 276);
            lblAggiunta.Name = "lblAggiunta";
            lblAggiunta.Size = new Size(117, 14);
            lblAggiunta.TabIndex = 5;
            lblAggiunta.Text = "Aggiungi persone";
            // 
            // btnPartire
            // 
            btnPartire.BackgroundImage = (Image)resources.GetObject("btnPartire.BackgroundImage");
            btnPartire.Location = new Point(263, 154);
            btnPartire.Name = "btnPartire";
            btnPartire.Size = new Size(94, 31);
            btnPartire.TabIndex = 7;
            btnPartire.Text = " ";
            btnPartire.UseVisualStyleBackColor = true;
            btnPartire.Click += btnPartire_Click;
            // 
            // lblCodaMontagneRuggenti
            // 
            lblCodaMontagneRuggenti.AutoSize = true;
            lblCodaMontagneRuggenti.BackColor = SystemColors.ActiveBorder;
            lblCodaMontagneRuggenti.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCodaMontagneRuggenti.Location = new Point(520, 141);
            lblCodaMontagneRuggenti.Name = "lblCodaMontagneRuggenti";
            lblCodaMontagneRuggenti.Size = new Size(252, 14);
            lblCodaMontagneRuggenti.TabIndex = 8;
            lblCodaMontagneRuggenti.Text = "Coda Montagne Ruggenti (6 per corsa)";
            // 
            // txtCodaMontagne
            // 
            txtCodaMontagne.Font = new Font("Verdana", 9F);
            txtCodaMontagne.Location = new Point(520, 159);
            txtCodaMontagne.Name = "txtCodaMontagne";
            txtCodaMontagne.ReadOnly = true;
            txtCodaMontagne.Size = new Size(100, 22);
            txtCodaMontagne.TabIndex = 9;
            txtCodaMontagne.Text = "0";
            // 
            // txtAggiunta
            // 
            txtAggiunta.Font = new Font("Verdana", 9F);
            txtAggiunta.Location = new Point(50, 294);
            txtAggiunta.MaxLength = 3;
            txtAggiunta.Name = "txtAggiunta";
            txtAggiunta.Size = new Size(100, 22);
            txtAggiunta.TabIndex = 10;
            txtAggiunta.KeyPress += txtAggiunta_KeyPress;
            // 
            // txtCodaTurbo
            // 
            txtCodaTurbo.Font = new Font("Verdana", 9F);
            txtCodaTurbo.Location = new Point(520, 240);
            txtCodaTurbo.Name = "txtCodaTurbo";
            txtCodaTurbo.ReadOnly = true;
            txtCodaTurbo.Size = new Size(100, 22);
            txtCodaTurbo.TabIndex = 12;
            txtCodaTurbo.Text = "0";
            // 
            // lblCodaTurboRuota
            // 
            lblCodaTurboRuota.AutoSize = true;
            lblCodaTurboRuota.BackColor = SystemColors.ActiveBorder;
            lblCodaTurboRuota.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCodaTurboRuota.Location = new Point(520, 222);
            lblCodaTurboRuota.Name = "lblCodaTurboRuota";
            lblCodaTurboRuota.Size = new Size(205, 14);
            lblCodaTurboRuota.TabIndex = 11;
            lblCodaTurboRuota.Text = "Coda Turbo Ruota (4 per corsa)";
            // 
            // txtCodaPirati
            // 
            txtCodaPirati.Font = new Font("Verdana", 9F);
            txtCodaPirati.Location = new Point(520, 325);
            txtCodaPirati.Name = "txtCodaPirati";
            txtCodaPirati.ReadOnly = true;
            txtCodaPirati.Size = new Size(100, 22);
            txtCodaPirati.TabIndex = 14;
            txtCodaPirati.Text = "0";
            // 
            // lblCodaVoloDeiPirati
            // 
            lblCodaVoloDeiPirati.AutoSize = true;
            lblCodaVoloDeiPirati.BackColor = SystemColors.ActiveBorder;
            lblCodaVoloDeiPirati.Font = new Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCodaVoloDeiPirati.Location = new Point(520, 307);
            lblCodaVoloDeiPirati.Name = "lblCodaVoloDeiPirati";
            lblCodaVoloDeiPirati.Size = new Size(214, 14);
            lblCodaVoloDeiPirati.TabIndex = 13;
            lblCodaVoloDeiPirati.Text = "Coda Volo dei Pirati (8 per corsa)";
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 54);
            panel1.TabIndex = 15;
            // 
            // FormGiostre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(txtCodaPirati);
            Controls.Add(lblCodaVoloDeiPirati);
            Controls.Add(txtCodaTurbo);
            Controls.Add(lblCodaTurboRuota);
            Controls.Add(txtAggiunta);
            Controls.Add(txtCodaMontagne);
            Controls.Add(lblCodaMontagneRuggenti);
            Controls.Add(btnPartire);
            Controls.Add(lblAggiunta);
            Controls.Add(btnAggiungi);
            Controls.Add(lblGiostre);
            Controls.Add(cmbGiostre);
            Name = "FormGiostre";
            Text = "FormGiostre";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbGiostre;
        private Label lblGiostre;
        private Button btnAggiungi;
        private Label lblAggiunta;
        private Button btnPartire;
        private Label lblCodaMontagneRuggenti;
        private TextBox txtCodaMontagne;
        private TextBox txtAggiunta;
        private TextBox txtCodaTurbo;
        private Label lblCodaTurboRuota;
        private TextBox txtCodaPirati;
        private Label lblCodaVoloDeiPirati;
        private Panel panel1;
    }
}