using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SigortaAcenteUygulaması
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            this.BackgroundImage = Properties.Resources.Mainarkaplan ;  
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }
        private void btnPoliceEkleSil_Click(object sender, EventArgs e)
        {
            PoliceEkleSilForm ekleSilForm = new PoliceEkleSilForm();
            ekleSilForm.Show();
            this.Hide();
        }

        private void btnPoliceAra_Click(object sender, EventArgs e)
        {
            PoliceAraForm araForm = new PoliceAraForm();
            araForm.Show();
            this.Hide();
        }

        private void btnIstatistik_Click(object sender, EventArgs e)
        {
            IstatistikForm istatistikForm = new IstatistikForm();
            istatistikForm.Show();
            this.Hide();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {
        }

        private void pictureBoxLogo_Click(object sender, EventArgs e)
        {
        }

        private void labelDescription_Click(object sender, EventArgs e)
        {
        }

        private void MainForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
