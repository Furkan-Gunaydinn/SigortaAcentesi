using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SigortaAcenteUygulaması
{
    public partial class PoliceEkleSilForm : Form
    {
        private string connectionString = @"Data Source=C:\Users\furka\OneDrive\Masaüstü\SigortaAcente\SigortaAcenteUygulaması\SigortaAcenteUygulaması\bin\Debug\sigortadb.db;Version=3;";

        public PoliceEkleSilForm()
        {
            InitializeComponent();
        }

        private void PoliceEkleSilForm_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
        }

        private void LoadDataGridView()
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT * FROM Policeler";
                    SQLiteDataAdapter dataAdapter = new SQLiteDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    dgvPoliceler.DataSource = dataTable;
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Veri yüklenirken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPoliceEkle_Click(object sender, EventArgs e)
        {
            string poliçeNo = txtPoliceNo.Text.Trim();
            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = maskedTextBoxTelefon.Text.Trim();
            string kesimTarihi = dtpKesimTarihi.Value.ToString();
            string sigortaSirketi = comboBoxSigortaSirketi.Text.Trim();

            if (string.IsNullOrWhiteSpace(poliçeNo) || string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(telefon) || string.IsNullOrWhiteSpace(sigortaSirketi))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsPoliceNoExists(poliçeNo))
            {
                MessageBox.Show("Bu poliçe numarası zaten mevcut. Lütfen başka bir numara girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "INSERT INTO Policeler (PoliçeNo, AdSoyad, Telefon, KesimTarihi, SigortaSirketi) VALUES (@PoliçeNo, @AdSoyad, @Telefon, @KesimTarihi, @SigortaSirketi)";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PoliçeNo", poliçeNo);
                        command.Parameters.AddWithValue("@AdSoyad", adSoyad);
                        command.Parameters.AddWithValue("@Telefon", telefon);
                        command.Parameters.AddWithValue("@KesimTarihi", kesimTarihi);
                        command.Parameters.AddWithValue("@SigortaSirketi", sigortaSirketi);

                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Poliçe başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            txtPoliceNo.Clear();
                            txtAdSoyad.Clear();
                            maskedTextBoxTelefon.Clear();
                            comboBoxSigortaSirketi.SelectedIndex = -1;
                            dtpKesimTarihi.Value = DateTime.Now;

                            LoadDataGridView();
                        }
                        else
                        {
                            MessageBox.Show("Poliçe eklenemedi. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Veri eklenirken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool IsPoliceNoExists(string poliçeNo)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM Policeler WHERE PoliçeNo = @PoliçeNo";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PoliçeNo", poliçeNo);
                        long count = (long)command.ExecuteScalar();
                        return count > 0;  
                    }
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Veri kontrol edilirken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        private void ClearInputFields()
        {
            txtPoliceNo.Clear();
            txtAdSoyad.Clear();
            maskedTextBoxTelefon.Clear();
            comboBoxSigortaSirketi.SelectedIndex = -1;
            dtpKesimTarihi.Value = DateTime.Now;
        }

        private void LoadSpecificData(string poliçeNo)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT * FROM Policeler WHERE PoliçeNo = @PoliçeNo";
                    SQLiteDataAdapter dataAdapter = new SQLiteDataAdapter(query, connection);
                    dataAdapter.SelectCommand.Parameters.AddWithValue("@PoliçeNo", poliçeNo);

                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    dgvPoliceler.DataSource = dataTable;
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Veri yüklenirken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPoliceSil_Click(object sender, EventArgs e)
        {
            string poliçeNo = txtPoliceNo.Text.Trim();
            string telefon = maskedTextBoxTelefon.Text.Trim();

            if (string.IsNullOrWhiteSpace(poliçeNo) && string.IsNullOrWhiteSpace(telefon))
            {
                MessageBox.Show("Lütfen silmek için Poliçe No veya Telefon No girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query;
                    if (!string.IsNullOrWhiteSpace(poliçeNo))
                    {
                        query = "DELETE FROM Policeler WHERE PoliçeNo = @PoliçeNo";
                    }
                    else
                    {
                        query = "DELETE FROM Policeler WHERE Telefon = @Telefon";
                    }

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(poliçeNo))
                        {
                            command.Parameters.AddWithValue("@PoliçeNo", poliçeNo);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@Telefon", telefon);
                        }

                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Poliçe başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataGridView(); 
                        }
                        else
                        {
                            MessageBox.Show("Poliçe silinemedi. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Veri silinirken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }
    }
}
