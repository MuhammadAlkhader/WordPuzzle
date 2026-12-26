using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WordPuzzle
{
    public partial class MainMenuForm : Form
    {
        private int userId;
        private string username;

        // Kullanıcı bilgilerini alır ve ana menüyü hazırlar.
        public MainMenuForm(int userId, string username)
        {
            InitializeComponent();

            this.userId = userId;
            this.username = username;

            lblWelcome.Text = "Hoş Geldin, " + username;
        }

        // Menü üzerinden kolay seviyeyi başlatır.
        private void level1KolayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnLevel1.PerformClick();
        }

        // Menü üzerinden zor seviyeyi başlatır.
        private void level2ZorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnLevel2.PerformClick();
        }

        // Menü üzerinden istatistik ekranını açar.
        private void istatistiklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnStatistics.PerformClick();
        }

        // Menü üzerinden kullanıcının oturumunu kapatır.
        private void oturumuKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnLogout.PerformClick();
        }

        // Uygulamayı tamamen kapatır.
        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Oyunun nasıl oynandığını kullanıcıya açıklar.
        private void nasılOynanırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "1. Bir seviye seçiniz.\n" +
                "2. Karışık harflere doğru sırayla tıklayınız.\n" +
                "3. Anlamlı bir kelime oluşturunuz.\n" +
                "4. Süre bitmeden kelimeyi tamamlayınız.\n" +
                "5. Doğru cevaplarla puan kazanınız.",
                "Nasıl Oynanır?",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Oyun ve proje hakkında bilgi gösterir.
        private void oyunHakkındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Word Puzzle\n\n" +
                "Eğitici Kelime Bulmaca Oyunu\n" +
                "Görsel Programlama Dönem Projesi\n" +
                "Sürüm: 1.0",
                "Oyun Hakkında",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Kolay seviyeyi başlatır.
        private void btnLevel1_Click(object sender, EventArgs e)
        {
            OpenGame(1);
        }

        // Zor seviyeyi başlatır.
        private void btnLevel2_Click(object sender, EventArgs e)
        {
            OpenGame(2);
        }

        // Kullanıcı bilgilerini aktararak istatistik ekranını açar.
        private void btnStatistics_Click(object sender, EventArgs e)
        {
            using StatisticsForm statisticsForm =
                new StatisticsForm(userId, username);

            this.Hide();

            statisticsForm.ShowDialog();

            if (!this.IsDisposed)
            {
                this.Show();
            }
        }

        // Oturumu kapatır ve giriş ekranına döner.
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Seçilen seviyeye göre oyun ekranını açar.
        private void OpenGame(int level)
        {
            using GameForm gameForm =
                new GameForm(userId, username, level);

            this.Hide();

            gameForm.ShowDialog();

            if (!this.IsDisposed)
            {
                this.Show();
            }
        }
    }
}