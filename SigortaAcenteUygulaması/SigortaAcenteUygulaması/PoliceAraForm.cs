using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SigortaAcenteUygulaması
{
    public partial class PoliceAraForm : Form
    {
        private string connectionString = @"Data Source=C:\Users\furka\OneDrive\Masaüstü\SigortaAcente\SigortaAcenteUygulaması\SigortaAcenteUygulaması\bin\Debug\sigortadb.db;Version=3;";

        public PoliceAraForm()
        {
            InitializeComponent();
        }

        private void PoliceAraForm_Load(object sender, EventArgs e)
        {
            dgvPoliceAra.Columns.Add("PoliçeNo", "Poliçe No");
            dgvPoliceAra.Columns.Add("AdSoyad", "Ad Soyad");
            dgvPoliceAra.Columns.Add("Telefon", "Telefon No");
            dgvPoliceAra.Columns.Add("KesimTarihi", "Kesim Tarihi");
            dgvPoliceAra.Columns.Add("SigortaSirketi", "Sigorta Şirketi");

            dgvPoliceAra.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            LoadAllPolicies();
        }

        private void LoadAllPolicies()
        {
            string query = "SELECT * FROM Policeler";  

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        SQLiteDataReader reader = command.ExecuteReader();

                        dgvPoliceAra.Rows.Clear();

                        while (reader.Read())
                        {
                            dgvPoliceAra.Rows.Add(reader["PoliçeNo"], reader["AdSoyad"], reader["Telefon"], reader["KesimTarihi"], reader["SigortaSirketi"]);
                        }

                        if (dgvPoliceAra.Rows.Count == 0)
                        {
                            MessageBox.Show("Veritabanında poliçe bulunamadı.", "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"Veritabanı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPoliceAra_Click(object sender, EventArgs e)
        {
            string policeNo = txtPoliceNo.Text.Trim();     

            if (string.IsNullOrWhiteSpace(policeNo))
            {
                MessageBox.Show("Lütfen Poliçe No'yu girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT * FROM Policeler WHERE PoliçeNo LIKE @PoliceNo";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PoliceNo", "%" + policeNo + "%");  

                        SQLiteDataReader reader = command.ExecuteReader();

                        dgvPoliceAra.Rows.Clear();  

                        bool isDataFound = false; 
                        while (reader.Read())
                        {
                            dgvPoliceAra.Rows.Add(reader["PoliçeNo"], reader["AdSoyad"], reader["Telefon"], reader["KesimTarihi"], reader["SigortaSirketi"]);
                            isDataFound = true; 
                        }

                        if (!isDataFound)
                        {
                            MessageBox.Show("Aradığınız kriterlere uygun poliçe bulunamadı.", "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                txtPoliceNo.Clear();

            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"Veritabanı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtPoliceNo.Clear();

            LoadAllPolicies();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
