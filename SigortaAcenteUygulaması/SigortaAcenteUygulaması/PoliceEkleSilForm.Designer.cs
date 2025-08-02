namespace SigortaAcenteUygulaması
{
    partial class PoliceEkleSilForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtPoliceNo;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxTelefon;
        private System.Windows.Forms.DateTimePicker dtpKesimTarihi;
        private System.Windows.Forms.ComboBox comboBoxSigortaSirketi;
        private System.Windows.Forms.DataGridView dgvPoliceler;
        private System.Windows.Forms.Button btnPoliceEkle;
        private System.Windows.Forms.Button btnPoliceSil;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.Label lblPoliceNo;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblKesimTarihi;
        private System.Windows.Forms.Label lblSigortaSirketi;

        private void InitializeComponent()
        {
            this.txtPoliceNo = new System.Windows.Forms.TextBox();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.maskedTextBoxTelefon = new System.Windows.Forms.MaskedTextBox();
            this.dtpKesimTarihi = new System.Windows.Forms.DateTimePicker();
            this.comboBoxSigortaSirketi = new System.Windows.Forms.ComboBox();
            this.dgvPoliceler = new System.Windows.Forms.DataGridView();
            this.btnPoliceEkle = new System.Windows.Forms.Button();
            this.btnPoliceSil = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.lblPoliceNo = new System.Windows.Forms.Label();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblKesimTarihi = new System.Windows.Forms.Label();
            this.lblSigortaSirketi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoliceler)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPoliceNo
            // 
            this.txtPoliceNo.Location = new System.Drawing.Point(160, 50);
            this.txtPoliceNo.Name = "txtPoliceNo";
            this.txtPoliceNo.Size = new System.Drawing.Size(250, 22);
            this.txtPoliceNo.TabIndex = 0;
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(160, 90);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(250, 22);
            this.txtAdSoyad.TabIndex = 1;
            // 
            // maskedTextBoxTelefon
            // 
            this.maskedTextBoxTelefon.Location = new System.Drawing.Point(160, 130);
            this.maskedTextBoxTelefon.Mask = "(999) 000-0000";
            this.maskedTextBoxTelefon.Name = "maskedTextBoxTelefon";
            this.maskedTextBoxTelefon.Size = new System.Drawing.Size(250, 22);
            this.maskedTextBoxTelefon.TabIndex = 2;
            // 
            // dtpKesimTarihi
            // 
            this.dtpKesimTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpKesimTarihi.Location = new System.Drawing.Point(160, 170);
            this.dtpKesimTarihi.Name = "dtpKesimTarihi";
            this.dtpKesimTarihi.Size = new System.Drawing.Size(250, 22);
            this.dtpKesimTarihi.TabIndex = 3;
            // 
            // comboBoxSigortaSirketi
            // 
            this.comboBoxSigortaSirketi.FormattingEnabled = true;
            this.comboBoxSigortaSirketi.Items.AddRange(new object[] {
            "Ak Sigorta",
            "Akbank Sigorta",
            "Allianz",
            "Anadolu Sigorta",
            "Axa",
            "Garanti Emeklilik ve Hayat",
            "MetLife",
            "Quick Sigorta",
            "Sompo",
            "Türkiye Sigorta",
            "Yapı Kredi Sigorta",
            "Ziraat Sigorta"});
            this.comboBoxSigortaSirketi.Location = new System.Drawing.Point(160, 210);
            this.comboBoxSigortaSirketi.Name = "comboBoxSigortaSirketi";
            this.comboBoxSigortaSirketi.Size = new System.Drawing.Size(250, 24);
            this.comboBoxSigortaSirketi.TabIndex = 4;
            // 
            // dgvPoliceler
            // 
            this.dgvPoliceler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPoliceler.Location = new System.Drawing.Point(430, 50);
            this.dgvPoliceler.Name = "dgvPoliceler";
            this.dgvPoliceler.RowHeadersWidth = 51;
            this.dgvPoliceler.Size = new System.Drawing.Size(500, 300);
            this.dgvPoliceler.TabIndex = 5;
            // 
            // btnPoliceEkle
            // 
            this.btnPoliceEkle.BackColor = System.Drawing.Color.Green;
            this.btnPoliceEkle.ForeColor = System.Drawing.Color.White;
            this.btnPoliceEkle.Location = new System.Drawing.Point(160, 250);
            this.btnPoliceEkle.Name = "btnPoliceEkle";
            this.btnPoliceEkle.Size = new System.Drawing.Size(110, 40);
            this.btnPoliceEkle.TabIndex = 6;
            this.btnPoliceEkle.Text = "Ekle";
            this.btnPoliceEkle.UseVisualStyleBackColor = false;
            this.btnPoliceEkle.Click += new System.EventHandler(this.btnPoliceEkle_Click);
            // 
            // btnPoliceSil
            // 
            this.btnPoliceSil.BackColor = System.Drawing.Color.Red;
            this.btnPoliceSil.ForeColor = System.Drawing.Color.White;
            this.btnPoliceSil.Location = new System.Drawing.Point(300, 250);
            this.btnPoliceSil.Name = "btnPoliceSil";
            this.btnPoliceSil.Size = new System.Drawing.Size(110, 40);
            this.btnPoliceSil.TabIndex = 7;
            this.btnPoliceSil.Text = "Sil";
            this.btnPoliceSil.UseVisualStyleBackColor = false;
            this.btnPoliceSil.Click += new System.EventHandler(this.btnPoliceSil_Click);
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.Gray;
            this.btnGeriDon.ForeColor = System.Drawing.Color.White;
            this.btnGeriDon.Location = new System.Drawing.Point(10, 10);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(75, 30);
            this.btnGeriDon.TabIndex = 8;
            this.btnGeriDon.Text = "Geri";
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // lblPoliceNo
            // 
            this.lblPoliceNo.AutoSize = true;
            this.lblPoliceNo.Location = new System.Drawing.Point(50, 50);
            this.lblPoliceNo.Name = "lblPoliceNo";
            this.lblPoliceNo.Size = new System.Drawing.Size(69, 16);
            this.lblPoliceNo.TabIndex = 9;
            this.lblPoliceNo.Text = "Poliçe No:";
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Location = new System.Drawing.Point(50, 90);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(70, 16);
            this.lblAdSoyad.TabIndex = 10;
            this.lblAdSoyad.Text = "Ad Soyad:";
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(50, 130);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(56, 16);
            this.lblTelefon.TabIndex = 11;
            this.lblTelefon.Text = "Telefon:";
            // 
            // lblKesimTarihi
            // 
            this.lblKesimTarihi.AutoSize = true;
            this.lblKesimTarihi.Location = new System.Drawing.Point(50, 170);
            this.lblKesimTarihi.Name = "lblKesimTarihi";
            this.lblKesimTarihi.Size = new System.Drawing.Size(84, 16);
            this.lblKesimTarihi.TabIndex = 12;
            this.lblKesimTarihi.Text = "Kesim Tarihi:";
            // 
            // lblSigortaSirketi
            // 
            this.lblSigortaSirketi.AutoSize = true;
            this.lblSigortaSirketi.Location = new System.Drawing.Point(50, 210);
            this.lblSigortaSirketi.Name = "lblSigortaSirketi";
            this.lblSigortaSirketi.Size = new System.Drawing.Size(93, 16);
            this.lblSigortaSirketi.TabIndex = 13;
            this.lblSigortaSirketi.Text = "Sigorta Şirketi:";
            // 
            // PoliceEkleSilForm
            // 
            this.ClientSize = new System.Drawing.Size(950, 380);
            this.Controls.Add(this.lblSigortaSirketi);
            this.Controls.Add(this.lblKesimTarihi);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.lblPoliceNo);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.btnPoliceSil);
            this.Controls.Add(this.btnPoliceEkle);
            this.Controls.Add(this.dgvPoliceler);
            this.Controls.Add(this.comboBoxSigortaSirketi);
            this.Controls.Add(this.dtpKesimTarihi);
            this.Controls.Add(this.maskedTextBoxTelefon);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.txtPoliceNo);
            this.Name = "PoliceEkleSilForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Poliçe Ekle / Sil";
            this.Load += new System.EventHandler(this.PoliceEkleSilForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoliceler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
