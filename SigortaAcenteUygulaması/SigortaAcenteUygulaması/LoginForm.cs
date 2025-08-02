using System.Data.SQLite;
using System.Windows.Forms;
using System;

namespace SigortaAcenteUygulaması
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;

            
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifreyi boş bırakmayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            string connectionString = @"Data Source=C:\Users\furka\OneDrive\Masaüstü\SigortaAcente\SigortaAcenteUygulaması\SigortaAcenteUygulaması\bin\Debug\sigortadb.db";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM Kullanıcılar WHERE KullaniciAdi = @KullaniciAdi";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);

                        int result = Convert.ToInt32(command.ExecuteScalar());
                        if (result == 0)
                        {
                            MessageBox.Show("Kullanıcı adı sistemde kayıtlı değil. Lütfen kayıt olun.", "Kayıtlı Değil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        query = "SELECT COUNT(*) FROM Kullanıcılar WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre";
                        using (SQLiteCommand command2 = new SQLiteCommand(query, connection))
                        {
                            command2.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                            command2.Parameters.AddWithValue("@Sifre", sifre);

                            int result2 = Convert.ToInt32(command2.ExecuteScalar());
                            if (result2 > 0)
                            {
                                MessageBox.Show("Giriş başarılı!");
                                MainForm mainForm = new MainForm();
                                mainForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Şifre hatalı. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Veritabanı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide(); 
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
