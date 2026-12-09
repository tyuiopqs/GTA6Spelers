namespace GTA6Spelers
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
            lblSpelers = new Label();
            lstSpelers = new ListBox();
            lblSpelerDetails = new Label();
            lblMissies = new Label();
            lstMissies = new ListBox();
            lblMissieDetails = new Label();
            lblBeste = new Label();
            btnBesteSpeler = new Button();
            lblBesteSpeler = new Label();
            SuspendLayout();
            // 
            // lblSpelers
            // 
            lblSpelers.AutoSize = true;
            lblSpelers.Location = new Point(39, 33);
            lblSpelers.Margin = new Padding(4, 0, 4, 0);
            lblSpelers.Name = "lblSpelers";
            lblSpelers.Size = new Size(73, 25);
            lblSpelers.TabIndex = 0;
            lblSpelers.Text = "Spelers:";
            // 
            // lstSpelers
            // 
            lstSpelers.FormattingEnabled = true;
            lstSpelers.Location = new Point(43, 67);
            lstSpelers.Margin = new Padding(4, 5, 4, 5);
            lstSpelers.Name = "lstSpelers";
            lstSpelers.Size = new Size(255, 304);
            lstSpelers.TabIndex = 1;
            lstSpelers.SelectedIndexChanged += lstSpelers_SelectedIndexChanged;
            // 
            // lblSpelerDetails
            // 
            lblSpelerDetails.Location = new Point(39, 400);
            lblSpelerDetails.Margin = new Padding(4, 0, 4, 0);
            lblSpelerDetails.Name = "lblSpelerDetails";
            lblSpelerDetails.Size = new Size(286, 217);
            lblSpelerDetails.TabIndex = 2;
            // 
            // lblMissies
            // 
            lblMissies.AutoSize = true;
            lblMissies.Location = new Point(339, 33);
            lblMissies.Margin = new Padding(4, 0, 4, 0);
            lblMissies.Name = "lblMissies";
            lblMissies.Size = new Size(162, 25);
            lblMissies.TabIndex = 3;
            lblMissies.Text = "Volbrachte missies:";
            // 
            // lstMissies
            // 
            lstMissies.FormattingEnabled = true;
            lstMissies.Location = new Point(343, 67);
            lstMissies.Margin = new Padding(4, 5, 4, 5);
            lstMissies.Name = "lstMissies";
            lstMissies.Size = new Size(327, 304);
            lstMissies.TabIndex = 4;
            lstMissies.SelectedIndexChanged += lstMissies_SelectedIndexChanged;
            // 
            // lblMissieDetails
            // 
            lblMissieDetails.Location = new Point(339, 400);
            lblMissieDetails.Margin = new Padding(4, 0, 4, 0);
            lblMissieDetails.Name = "lblMissieDetails";
            lblMissieDetails.Size = new Size(329, 125);
            lblMissieDetails.TabIndex = 5;
            // 
            // lblBeste
            // 
            lblBeste.AutoSize = true;
            lblBeste.Location = new Point(710, 33);
            lblBeste.Margin = new Padding(4, 0, 4, 0);
            lblBeste.Name = "lblBeste";
            lblBeste.Size = new Size(110, 25);
            lblBeste.TabIndex = 6;
            lblBeste.Text = "Beste speler:";
            // 
            // btnBesteSpeler
            // 
            btnBesteSpeler.Location = new Point(714, 67);
            btnBesteSpeler.Margin = new Padding(4, 5, 4, 5);
            btnBesteSpeler.Name = "btnBesteSpeler";
            btnBesteSpeler.Size = new Size(329, 50);
            btnBesteSpeler.TabIndex = 7;
            btnBesteSpeler.Text = "Toon de beste speler";
            btnBesteSpeler.UseVisualStyleBackColor = true;
            btnBesteSpeler.Click += btnBesteSpeler_Click;
            // 
            // lblBesteSpeler
            // 
            lblBesteSpeler.Location = new Point(710, 142);
            lblBesteSpeler.Margin = new Padding(4, 0, 4, 0);
            lblBesteSpeler.Name = "lblBesteSpeler";
            lblBesteSpeler.Size = new Size(400, 67);
            lblBesteSpeler.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 642);
            Controls.Add(lblBesteSpeler);
            Controls.Add(btnBesteSpeler);
            Controls.Add(lblBeste);
            Controls.Add(lblMissieDetails);
            Controls.Add(lstMissies);
            Controls.Add(lblMissies);
            Controls.Add(lblSpelerDetails);
            Controls.Add(lstSpelers);
            Controls.Add(lblSpelers);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "GTA VI - Spelersoverzicht";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSpelers;
        private System.Windows.Forms.ListBox lstSpelers;
        private System.Windows.Forms.Label lblSpelerDetails;
        private System.Windows.Forms.Label lblMissies;
        private System.Windows.Forms.ListBox lstMissies;
        private System.Windows.Forms.Label lblMissieDetails;
        private System.Windows.Forms.Label lblBeste;
        private System.Windows.Forms.Button btnBesteSpeler;
        private System.Windows.Forms.Label lblBesteSpeler;
    }
}
