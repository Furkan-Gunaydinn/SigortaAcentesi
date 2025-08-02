namespace SigortaAcenteUygulaması
{
    partial class IstatistikForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnIstatislikleriGoster;
        private System.Windows.Forms.Label lblToplamPolice;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.ListBox lstSigortaSirketleri; 

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnIstatislikleriGoster = new System.Windows.Forms.Button();
            this.lblToplamPolice = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnGeri = new System.Windows.Forms.Button();
            this.lstSigortaSirketleri = new System.Windows.Forms.ListBox(); 
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnIstatislikleriGoster
            // 
            this.btnIstatislikleriGoster.BackColor = System.Drawing.Color.Green;
            this.btnIstatislikleriGoster.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnIstatislikleriGoster.ForeColor = System.Drawing.Color.White;
            this.btnIstatislikleriGoster.Location = new System.Drawing.Point(320, 340);
            this.btnIstatislikleriGoster.Name = "btnIstatislikleriGoster";
            this.btnIstatislikleriGoster.Size = new System.Drawing.Size(160, 63);
            this.btnIstatislikleriGoster.TabIndex = 0;
            this.btnIstatislikleriGoster.Text = "İstatistikleri Göster";
            this.btnIstatislikleriGoster.UseVisualStyleBackColor = false;
            this.btnIstatislikleriGoster.Click += new System.EventHandler(this.btnIstatislikleriGoster_Click);
            // 
            // lblToplamPolice
            // 
            this.lblToplamPolice.AutoSize = true;
            this.lblToplamPolice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblToplamPolice.Location = new System.Drawing.Point(30, 30);
            this.lblToplamPolice.Name = "lblToplamPolice";
            this.lblToplamPolice.Size = new System.Drawing.Size(239, 25);
            this.lblToplamPolice.TabIndex = 1;
            this.lblToplamPolice.Text = "Toplam Poliçe Sayısı: 0";
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chart1.Location = new System.Drawing.Point(30, 70);
            this.chart1.Name = "chart1";
            this.chart1.Size = new System.Drawing.Size(500, 250);
            this.chart1.TabIndex = 2;
            this.chart1.Text = "chart1";
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.Gray;
            this.btnGeri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(20, 340);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(80, 40);
            this.btnGeri.TabIndex = 3;
            this.btnGeri.Text = "Geri";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // lstSigortaSirketleri
            // 
            this.lstSigortaSirketleri.FormattingEnabled = true;
            this.lstSigortaSirketleri.ItemHeight = 16;
            this.lstSigortaSirketleri.Location = new System.Drawing.Point(540, 70);
            this.lstSigortaSirketleri.Name = "lstSigortaSirketleri";
            this.lstSigortaSirketleri.Size = new System.Drawing.Size(230, 250);
            this.lstSigortaSirketleri.TabIndex = 4;
            // 
            // IstatistikForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstSigortaSirketleri);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.lblToplamPolice);
            this.Controls.Add(this.btnIstatislikleriGoster);
            this.Name = "IstatistikForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İstatistikler";
            this.Load += new System.EventHandler(this.IstatistikForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
