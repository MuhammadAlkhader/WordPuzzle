using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Windows.Forms.DataVisualization.Charting;

namespace WordPuzzle
{
    public partial class StatisticsForm : Form
    {
        private int userId;

        private int totalGames = 0;
        private int highestScore = 0;
        private double averageScore = 0;
        private int totalCorrect = 0;
        private int totalWrong = 0;

        private List<int> scores = new List<int>();

        // Kullanıcı bilgilerini alır ve istatistik ekranını hazırlar.
        public StatisticsForm(int userId, string username)
        {
            InitializeComponent();

            this.userId = userId;

            lblUsername.Text = "Oyuncu: " + username;

            try
            {
                LoadStatistics();
                CalculateStatistics();
                DisplayStatistics();
                DisplayChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İstatistikler yüklenemedi: " + ex.Message);
            }
        }

        // Kullanıcının oyun sonuçlarını veritabanından okur.
        private void LoadStatistics()
        {
            using SQLiteConnection connection =
                DatabaseHelper.GetConnection();

            connection.Open();

            string query = @"SELECT Score, CorrectAnswers, WrongAnswers
                             FROM GameResults
                             WHERE UserId = @userId
                             ORDER BY Id ASC";

            using SQLiteCommand cmd = new SQLiteCommand(query, connection);

            cmd.Parameters.AddWithValue("@userId", userId);

            using SQLiteDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                scores.Add(Convert.ToInt32(reader["Score"]));

                totalCorrect += Convert.ToInt32(reader["CorrectAnswers"]);

                totalWrong += Convert.ToInt32(reader["WrongAnswers"]);
            }
        }

        // Toplam oyun sayısını, en yüksek ve ortalama puanı hesaplar.
        private void CalculateStatistics()
        {
            totalGames = scores.Count;

            if (totalGames > 0)
            {
                highestScore = scores.Max();
                averageScore = scores.Average();
            }
        }

        // Hesaplanan istatistikleri Label kontrollerinde gösterir.
        private void DisplayStatistics()
        {
            lblTotalGames.Text = "Toplam Oyun: " + totalGames;

            lblHighestScore.Text = "En Yüksek Puan: " + highestScore;

            lblAverageScore.Text = "Ortalama Puan: " + averageScore.ToString("F2");

            lblTotalCorrect.Text = "Toplam Doğru: " + totalCorrect;

            lblTotalWrong.Text = "Toplam Yanlış: " + totalWrong;
        }

        // Oyun puanlarını sütun grafiği olarak gösterir.
        // Oyun puanlarını sütun grafiği olarak gösterir.
        private void DisplayChart()
        {
            chartScores.Series.Clear();
            chartScores.Titles.Clear();

            Series series = new Series("Puan");

            series.ChartType = SeriesChartType.Column;
            series.Color = Color.SteelBlue;
            series.IsValueShownAsLabel = true;
            series.IsXValueIndexed = true;

            for (int i = 0; i < scores.Count; i++)
            {
                int index = series.Points.AddXY(i + 1, scores[i]);

                series.Points[index].AxisLabel = "Oyun " + (i + 1);
            }

            chartScores.Series.Add(series);

            chartScores.Titles.Add("Oyunlara Göre Puan Grafiği");

            chartScores.ChartAreas[0].AxisX.Title = "Oyunlar";
            chartScores.ChartAreas[0].AxisY.Title = "Puan";

            chartScores.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chartScores.ChartAreas[0].AxisX.Interval = 1;
            chartScores.ChartAreas[0].AxisY.Minimum = 0;
        }
        // İstatistik ekranını kapatır ve ana menüye döner.
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}