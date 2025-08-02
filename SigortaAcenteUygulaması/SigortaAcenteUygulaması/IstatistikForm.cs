using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SigortaAcenteUygulaması
{
    public partial class IstatistikForm : Form
    {
        private string connectionString = @"Data Source=C:\Users\furka\OneDrive\Masaüstü\SigortaAcente\SigortaAcenteUygulaması\SigortaAcenteUygulaması\bin\Debug\sigortadb.db;Version=3;";
        private Color[] predefinedColors = new Color[]
        {
            Color.Red, Color.Blue, Color.Green, Color.Orange, Color.Purple, Color.Cyan, Color.Yellow,
            Color.Pink, Color.Brown, Color.Gray, Color.Lime, Color.Teal, Color.Violet, Color.Indigo, Color.DarkGoldenrod
        };

        public IstatistikForm()
        {
            InitializeComponent();
        }

        private void IstatistikForm_Load(object sender, EventArgs e)
        {
            GosterIstatistikler();
        }

        private void btnIstatislikleriGoster_Click(object sender, EventArgs e)
        {
            
            GosterIstatistikler();
        }

        private void GosterIstatistikler()
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT SigortaSirketi, COUNT(*) AS PoliçeSayisi FROM Policeler GROUP BY SigortaSirketi";
                SQLiteDataAdapter dataAdapter = new SQLiteDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                string totalCountQuery = "SELECT COUNT(*) FROM Policeler";
                SQLiteCommand totalCountCommand = new SQLiteCommand(totalCountQuery, connection);
                int totalPoliceCount = Convert.ToInt32(totalCountCommand.ExecuteScalar());

                lblToplamPolice.Text = "Toplam Poliçe Sayısı: " + totalPoliceCount.ToString();

                chart1.Series.Clear();
                chart1.Legends.Clear();  

                if (chart1.ChartAreas.Count == 0)
                {
                    chart1.ChartAreas.Add(new ChartArea("ChartArea1"));
                }

                Series series = new Series
                {
                    Name = "Poliçe Dağılımı",
                    IsVisibleInLegend = true,
                    ChartType = SeriesChartType.Pie, 
                    IsValueShownAsLabel = false 
                };

                int colorIndex = 0;
                foreach (DataRow row in dataTable.Rows)
                {
                    string sirketAdi = row["SigortaSirketi"].ToString();
                    int poliçeSayisi = Convert.ToInt32(row["PoliçeSayisi"]);
                    double percentage = (double)poliçeSayisi / totalPoliceCount * 100;

                    series.Points.AddXY(sirketAdi, poliçeSayisi);

                    series.Points[series.Points.Count - 1].Color = predefinedColors[colorIndex % predefinedColors.Length];
                    colorIndex++;
                }

                chart1.Series.Add(series);

                chart1.ChartAreas[0].Area3DStyle.Enable3D = true; 

                var legend = new Legend("legend")
                {
                    Docking = Docking.Right, 
                    Alignment = StringAlignment.Center
                };
                chart1.Legends.Add(legend); 

                colorIndex = 0; 

                lstSigortaSirketleri.Items.Clear();
                foreach (DataRow row in dataTable.Rows)
                {
                    string sirketAdi = row["SigortaSirketi"].ToString();
                    int poliçeSayisi = Convert.ToInt32(row["PoliçeSayisi"]);
                    double percentage = (double)poliçeSayisi / totalPoliceCount * 100;

                    lstSigortaSirketleri.Items.Add($"{sirketAdi}: {poliçeSayisi} ({Math.Round(percentage, 2)}%)");
                }
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }
    }
}
