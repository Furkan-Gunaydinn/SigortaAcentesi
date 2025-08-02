using System.Drawing;
using System;

namespace SigortaAcenteUygulaması
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Button btnPoliceEkleSil;
        private System.Windows.Forms.Button btnPoliceAra;
        private System.Windows.Forms.Button btnIstatistik;
        private System.Windows.Forms.Button btnCikis;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelDescription = new System.Windows.Forms.Label();
            this.btnPoliceEkleSil = new System.Windows.Forms.Button();
            this.btnPoliceAra = new System.Windows.Forms.Button();
            this.btnIstatistik = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxLogo.Image")));
            this.pictureBoxLogo.Location = new System.Drawing.Point(12, 12);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(100, 100);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            this.pictureBoxLogo.Click += new System.EventHandler(this.pictureBoxLogo_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.labelTitle.Location = new System.Drawing.Point(118, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(345, 39);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Poliçe Takip Sistemi";
            this.labelTitle.Click += new System.EventHandler(this.labelTitle_Click);
            // 
            // labelDescription
            // 
            this.labelDescription.AutoSize = true;
            this.labelDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.labelDescription.Location = new System.Drawing.Point(119, 51);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(306, 16);
            this.labelDescription.TabIndex = 2;
            this.labelDescription.Text = "Sigorta poliçelerinizi kolayca yönetin ve takip edin.";
            this.labelDescription.Click += new System.EventHandler(this.labelDescription_Click);
            // 
            // btnPoliceEkleSil
            // 
            this.btnPoliceEkleSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(75)))), ((int)(((byte)(171)))));
            this.btnPoliceEkleSil.FlatAppearance.BorderSize = 0;
            this.btnPoliceEkleSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoliceEkleSil.ForeColor = System.Drawing.Color.White;
            this.btnPoliceEkleSil.Location = new System.Drawing.Point(125, 100);
            this.btnPoliceEkleSil.Name = "btnPoliceEkleSil";
            this.btnPoliceEkleSil.Size = new System.Drawing.Size(150, 40);
            this.btnPoliceEkleSil.TabIndex = 3;
            this.btnPoliceEkleSil.Text = "Poliçe Ekle/Sil";
            this.btnPoliceEkleSil.UseVisualStyleBackColor = false;
            this.btnPoliceEkleSil.Click += new System.EventHandler(this.btnPoliceEkleSil_Click);
            this.btnPoliceEkleSil.MouseEnter += new System.EventHandler(this.btnPoliceEkleSil_MouseEnter);
            this.btnPoliceEkleSil.MouseLeave += new System.EventHandler(this.btnPoliceEkleSil_MouseLeave);
            // 
            // btnPoliceAra
            // 
            this.btnPoliceAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(75)))), ((int)(((byte)(171)))));
            this.btnPoliceAra.FlatAppearance.BorderSize = 0;
            this.btnPoliceAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoliceAra.ForeColor = System.Drawing.Color.White;
            this.btnPoliceAra.Location = new System.Drawing.Point(125, 150);
            this.btnPoliceAra.Name = "btnPoliceAra";
            this.btnPoliceAra.Size = new System.Drawing.Size(150, 40);
            this.btnPoliceAra.TabIndex = 4;
            this.btnPoliceAra.Text = "Poliçe Ara";
            this.btnPoliceAra.UseVisualStyleBackColor = false;
            this.btnPoliceAra.Click += new System.EventHandler(this.btnPoliceAra_Click);
            this.btnPoliceAra.MouseEnter += new System.EventHandler(this.btnPoliceAra_MouseEnter);
            this.btnPoliceAra.MouseLeave += new System.EventHandler(this.btnPoliceAra_MouseLeave);
            // 
            // btnIstatistik
            // 
            this.btnIstatistik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(75)))), ((int)(((byte)(171)))));
            this.btnIstatistik.FlatAppearance.BorderSize = 0;
            this.btnIstatistik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIstatistik.ForeColor = System.Drawing.Color.White;
            this.btnIstatistik.Location = new System.Drawing.Point(125, 200);
            this.btnIstatistik.Name = "btnIstatistik";
            this.btnIstatistik.Size = new System.Drawing.Size(150, 40);
            this.btnIstatistik.TabIndex = 5;
            this.btnIstatistik.Text = "İstatistikler";
            this.btnIstatistik.UseVisualStyleBackColor = false;
            this.btnIstatistik.Click += new System.EventHandler(this.btnIstatistik_Click);
            this.btnIstatistik.MouseEnter += new System.EventHandler(this.btnIstatistik_MouseEnter);
            this.btnIstatistik.MouseLeave += new System.EventHandler(this.btnIstatistik_MouseLeave);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(125, 250);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(150, 40);
            this.btnCikis.TabIndex = 6;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            this.btnCikis.MouseEnter += new System.EventHandler(this.btnCikis_MouseEnter);
            this.btnCikis.MouseLeave += new System.EventHandler(this.btnCikis_MouseLeave);
            // 
            // MainForm
            // 
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(500, 320);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnIstatistik);
            this.Controls.Add(this.btnPoliceAra);
            this.Controls.Add(this.btnPoliceEkleSil);
            this.Controls.Add(this.labelDescription);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.pictureBoxLogo);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Poliçe Takip Sistemi";
            this.Load += new System.EventHandler(this.MainForm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

       
        private void btnPoliceEkleSil_MouseEnter(object sender, EventArgs e)
        {
            btnPoliceEkleSil.BackColor = Color.FromArgb(28, 63, 132); 
        }

        private void btnPoliceEkleSil_MouseLeave(object sender, EventArgs e)
        {
            btnPoliceEkleSil.BackColor = Color.FromArgb(32, 75, 171); 
        }

        private void btnPoliceAra_MouseEnter(object sender, EventArgs e)
        {
            btnPoliceAra.BackColor = Color.FromArgb(28, 63, 132);
        }

        private void btnPoliceAra_MouseLeave(object sender, EventArgs e)
        {
            btnPoliceAra.BackColor = Color.FromArgb(32, 75, 171); 
        }

        private void btnIstatistik_MouseEnter(object sender, EventArgs e)
        {
            btnIstatistik.BackColor = Color.FromArgb(28, 63, 132); 
        }

        private void btnIstatistik_MouseLeave(object sender, EventArgs e)
        {
            btnIstatistik.BackColor = Color.FromArgb(32, 75, 171); 
        }

        private void btnCikis_MouseEnter(object sender, EventArgs e)
        {
            btnCikis.BackColor = Color.FromArgb(255, 30, 30); 
        }

        private void btnCikis_MouseLeave(object sender, EventArgs e)
        {
            btnCikis.BackColor = Color.FromArgb(255, 0, 0); 
        }
    }
}
