namespace Find_Word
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
            lblGizliSoz = new Label();
            lblCanBasliq = new Label();
            lblCanSayi = new Label();
            txtHerfGiris = new TextBox();
            btnYoxlaHerf = new Button();
            SuspendLayout();
            // 
            // lblGizliSoz
            // 
            lblGizliSoz.AutoSize = true;
            lblGizliSoz.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGizliSoz.Location = new Point(55, 48);
            lblGizliSoz.Name = "lblGizliSoz";
            lblGizliSoz.Size = new Size(133, 60);
            lblGizliSoz.TabIndex = 0;
            lblGizliSoz.Text = "_ _ _ _";
            // 
            // lblCanBasliq
            // 
            lblCanBasliq.AutoSize = true;
            lblCanBasliq.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCanBasliq.Location = new Point(55, 136);
            lblCanBasliq.Name = "lblCanBasliq";
            lblCanBasliq.Size = new Size(121, 31);
            lblCanBasliq.TabIndex = 1;
            lblCanBasliq.Text = "Qalan can:";
            // 
            // lblCanSayi
            // 
            lblCanSayi.AutoSize = true;
            lblCanSayi.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCanSayi.Location = new Point(182, 136);
            lblCanSayi.Name = "lblCanSayi";
            lblCanSayi.Size = new Size(26, 31);
            lblCanSayi.TabIndex = 2;
            lblCanSayi.Text = "3";
            // 
            // txtHerfGiris
            // 
            txtHerfGiris.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHerfGiris.Location = new Point(65, 179);
            txtHerfGiris.MaxLength = 1;
            txtHerfGiris.Name = "txtHerfGiris";
            txtHerfGiris.Size = new Size(59, 38);
            txtHerfGiris.TabIndex = 3;
            // 
            // btnYoxlaHerf
            // 
            btnYoxlaHerf.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnYoxlaHerf.Location = new Point(159, 179);
            btnYoxlaHerf.Name = "btnYoxlaHerf";
            btnYoxlaHerf.Size = new Size(94, 37);
            btnYoxlaHerf.TabIndex = 4;
            btnYoxlaHerf.Text = "Yoxla";
            btnYoxlaHerf.UseVisualStyleBackColor = true;
            btnYoxlaHerf.Click += btnYoxlaHerf_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 284);
            Controls.Add(btnYoxlaHerf);
            Controls.Add(txtHerfGiris);
            Controls.Add(lblCanSayi);
            Controls.Add(lblCanBasliq);
            Controls.Add(lblGizliSoz);
            Name = "Form1";
            Text = "Sözü tap";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGizliSoz;
        private Label lblCanBasliq;
        private Label lblCanSayi;
        private TextBox txtHerfGiris;
        private Button btnYoxlaHerf;
    }
}