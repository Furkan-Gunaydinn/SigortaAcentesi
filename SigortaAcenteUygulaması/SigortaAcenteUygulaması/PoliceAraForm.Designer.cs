namespace SigortaAcenteUygulaması
{
    partial class PoliceAraForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvPoliceAra;
        private System.Windows.Forms.Button btnPoliceAra;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.TextBox txtPoliceNo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;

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
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPoliceNo = new System.Windows.Forms.TextBox();
            this.btnPoliceAra = new System.Windows.Forms.Button();
            this.btnGeri = new System.Windows.Forms.Button();
            this.dgvPoliceAra = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoliceAra)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtPoliceNo);
            this.panel1.Controls.Add(this.btnPoliceAra);
            this.panel1.Controls.Add(this.btnGeri);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ForeColor = System.Drawing.Color.White;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 150);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(539, 73);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Yeni Sorgu";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(70, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Poliçe No:";
            // 
            // txtPoliceNo
            // 
            this.txtPoliceNo.Location = new System.Drawing.Point(150, 60);
            this.txtPoliceNo.Name = "txtPoliceNo";
            this.txtPoliceNo.Size = new System.Drawing.Size(200, 22);
            this.txtPoliceNo.TabIndex = 0;
            this.txtPoliceNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnPoliceAra
            // 
            this.btnPoliceAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnPoliceAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoliceAra.ForeColor = System.Drawing.Color.White;
            this.btnPoliceAra.Location = new System.Drawing.Point(375, 60);
            this.btnPoliceAra.Name = "btnPoliceAra";
            this.btnPoliceAra.Size = new System.Drawing.Size(100, 40);
            this.btnPoliceAra.TabIndex = 2;
            this.btnPoliceAra.Text = "Ara";
            this.btnPoliceAra.UseVisualStyleBackColor = false;
            this.btnPoliceAra.Click += new System.EventHandler(this.btnPoliceAra_Click);
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(675, 60);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(75, 40);
            this.btnGeri.TabIndex = 3;
            this.btnGeri.Text = "Geri";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // dgvPoliceAra
            // 
            this.dgvPoliceAra.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPoliceAra.BackgroundColor = System.Drawing.Color.White;
            this.dgvPoliceAra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPoliceAra.Location = new System.Drawing.Point(0, 150);
            this.dgvPoliceAra.Name = "dgvPoliceAra";
            this.dgvPoliceAra.RowHeadersVisible = false;
            this.dgvPoliceAra.RowHeadersWidth = 51;
            this.dgvPoliceAra.Size = new System.Drawing.Size(800, 300);
            this.dgvPoliceAra.TabIndex = 1;
            // 
            // PoliceAraForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvPoliceAra);
            this.Controls.Add(this.panel1);
            this.Name = "PoliceAraForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Poliçe Ara";
            this.Load += new System.EventHandler(this.PoliceAraForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoliceAra)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
