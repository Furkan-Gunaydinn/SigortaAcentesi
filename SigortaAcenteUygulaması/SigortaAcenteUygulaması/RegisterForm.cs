using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SigortaAcenteUygulaması
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnKaydol_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler uyuşmuyor!");
                return;
            }

            string connectionString = @"Data Source=C:\Users\furka\OneDrive\Masaüstü\SigortaAcente\SigortaAcenteUygulaması\SigortaAcenteUygulaması\bin\Debug\sigortadb.db";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "INSERT INTO Kullanıcılar (KullaniciAdi, Sifre) VALUES (@KullaniciAdi, @Sifre)";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                        command.Parameters.AddWithValue("@Sifre", sifre);

                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Kayıt başarılı!");
                            LoginForm loginForm = new LoginForm();
                            loginForm.Show();
                            this.Hide(); 
                        }
                        else
                        {
                            MessageBox.Show("Kayıt sırasında bir hata oluştu.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Veritabanı hatası: {ex.Message}");
                }
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide(); 
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
