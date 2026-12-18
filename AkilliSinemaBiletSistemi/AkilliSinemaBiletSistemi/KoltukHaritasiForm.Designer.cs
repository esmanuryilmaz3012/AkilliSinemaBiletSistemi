namespace AkilliSinemaBiletSistemi
{
    partial class KoltukHaritasiForm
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
            pnlHarita = new Panel();
            lblSecim = new Label();
            pnlHarita.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHarita
            // 
            pnlHarita.Controls.Add(lblSecim);
            pnlHarita.Dock = DockStyle.Fill;
            pnlHarita.Location = new Point(0, 0);
            pnlHarita.Name = "pnlHarita";
            pnlHarita.Size = new Size(800, 450);
            pnlHarita.TabIndex = 0;
            // 
            // lblSecim
            // 
            lblSecim.AutoSize = true;
            lblSecim.Dock = DockStyle.Bottom;
            lblSecim.Location = new Point(0, 435);
            lblSecim.Name = "lblSecim";
            lblSecim.Size = new Size(38, 15);
            lblSecim.TabIndex = 0;
            lblSecim.Text = "label1";
            // 
            // KoltukHaritasiForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlHarita);
            Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            Name = "KoltukHaritasiForm";
            Text = "KoltukHaritasiForm";
            pnlHarita.ResumeLayout(false);
            pnlHarita.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHarita;
        private Label lblSecim;
    }
}