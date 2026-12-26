using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Data.SQLite;

namespace WordPuzzle
{
    public partial class GameForm : Form
    {
        private int userId;
        private string username;
        private int level;

        private int score = 0;
        private int correctAnswers = 0;
        private int wrongAnswers = 0;

        private int questionNumber = 1;
        private int totalQuestions = 10;

        private int timePerQuestion;
        private int remainingTime;
        private int pointsPerCorrect;

        private List<string> words = new List<string>();

        private string currentWord = "";
        private string shuffledWord = "";
        private string userAnswer = "";

        private Random random = new Random();


        // Constructor
        public GameForm(int userId, string username, int level)
        {
            InitializeComponent();

            this.userId = userId;
            this.username = username;
            this.level = level;

            ConfigureLevel();
            LoadWords();
            SelectRandomWord();
            ShuffleWord();
            CreateLetterButtons();
            gameTimer.Start();

            lblQuestion.Text = "Soru: 1 / " + totalQuestions;
            lblScore.Text = "Puan: 0";
            lblCorrect.Text = "Doğru: 0";
            lblWrong.Text = "Yanlış: 0";
        }


        // Seviye ayarları
        private void ConfigureLevel()
        {
            if (level == 1)
            {
                lblLevel.Text = "Level 1 - Kolay";
                timePerQuestion = 30;
                pointsPerCorrect = 10;
            }
            else
            {
                lblLevel.Text = "Level 2 - Zor";
                timePerQuestion = 20;
                pointsPerCorrect = 20;
            }

            remainingTime = timePerQuestion;

            lblTime.Text = "Süre: " + remainingTime;
        }


        // Dosyadan kelimeleri okuma
        private void LoadWords()
        {
            string fileName;

            if (level == 1)
            {
                fileName = "level1.txt";
            }
            else
            {
                fileName = "level2.txt";
            }

            string path = Path.Combine(
                Application.StartupPath,
                "Words",
                fileName
            );

            words = File.ReadAllLines(path)
                .Where(word => !string.IsNullOrWhiteSpace(word))
                .Select(word => word.Trim())
                .Where(word => word.Distinct().Count() > 1)
                .Distinct()
                .ToList();

            if (words.Count < totalQuestions)
            {
                throw new InvalidOperationException(
                    "Dosyada yeterli sayıda kelime bulunmuyor.");
            }
        }


        // Rastgele kelime seçme
        private void SelectRandomWord()
        {
            int index = random.Next(words.Count);

            currentWord = words[index];

            words.RemoveAt(index);
        }


        // Harfleri karıştırma
        private void ShuffleWord()
        {
            do
            {
                shuffledWord = new string(
                    currentWord
                        .OrderBy(letter => random.Next())
                        .ToArray()
                );

            } while (shuffledWord == currentWord);
        }


        // Harf butonlarını oluşturma
        private void CreateLetterButtons()
        {
            while (flpLetters.Controls.Count > 0)
            {
                flpLetters.Controls[0].Dispose();
            }

            foreach (char letter in shuffledWord)
            {
                Button btn = new Button();

                btn.Text = letter.ToString();
                btn.Size = new Size(45, 45);
                btn.Font = new Font("Segoe UI", 16, FontStyle.Bold);

                btn.BackColor = Color.WhiteSmoke;
                btn.ForeColor = Color.Black;
               

                btn.Click += LetterButton_Click;

                flpLetters.Controls.Add(btn);
            }
        }


        // Harf seçme
        private void LetterButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button selectedButton)
            {
                return;
            }

            userAnswer += selectedButton.Text;

            Button answerButton = new Button();

            answerButton.Text = selectedButton.Text;
            answerButton.Size = new Size(45, 45);
            answerButton.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            answerButton.BackColor = Color.LightGreen;
            

            answerButton.Tag = selectedButton;
            answerButton.Click += AnswerButton_Click;

            flpAnswer.Controls.Add(answerButton);

            selectedButton.Enabled = false;
        }


        // Seçilen harfi geri alma
        private void AnswerButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button answerButton)
            {
                return;
            }

            if (answerButton.Tag is Button originalButton)
            {
                originalButton.Enabled = true;
            }

            flpAnswer.Controls.Remove(answerButton);
            answerButton.Dispose();

            userAnswer = "";

            foreach (Control control in flpAnswer.Controls)
            {
                userAnswer += control.Text;
            }
        }


        // Cevabı temizleme
        private void ClearAnswer()
        {
            userAnswer = "";

            while (flpAnswer.Controls.Count > 0)
            {
                flpAnswer.Controls[0].Dispose();
            }

            foreach (Control control in flpLetters.Controls)
            {
                control.Enabled = true;
            }
        }


        // Cevabı kontrol etme
        private void CheckAnswer()
        {
            if (userAnswer.Length != currentWord.Length)
            {
                MessageBox.Show("Tüm harfleri seçiniz.");
                return;
            }

            if (userAnswer == currentWord)
            {
                score += pointsPerCorrect;
                correctAnswers++;

                lblScore.Text = "Puan: " + score;
                lblCorrect.Text = "Doğru: " + correctAnswers;

                btnCheck.Enabled = false;

                MessageBox.Show("Doğru cevap!");

                NextQuestion();
            }
            else
            {
                MessageBox.Show("Yanlış cevap! Tekrar deneyiniz.");

                ClearAnswer();
            }
        }


        // Sonraki soruya geçme
        private void NextQuestion()
        {
            gameTimer.Stop();

            if (questionNumber >= totalQuestions)
            {
                FinishGame();
                return;
            }

            questionNumber++;

            lblQuestion.Text = "Soru: " + questionNumber
                + " / " + totalQuestions;

            ClearAnswer();

            SelectRandomWord();
            ShuffleWord();
            CreateLetterButtons();

            remainingTime = timePerQuestion;

            lblTime.Text = "Süre: " + remainingTime;

            btnCheck.Enabled = true;

            gameTimer.Start();
        }

        private void gameTimer_Tick(object? sender, EventArgs e)
        {
            remainingTime--;

            lblTime.Text = "Süre: " + remainingTime;

            if (remainingTime <= 0)
            {
                gameTimer.Stop();

                wrongAnswers++;

                lblWrong.Text = "Yanlış: " + wrongAnswers;

                MessageBox.Show("Süre doldu! Doğru kelime: " + currentWord);

                NextQuestion();
            }
        }


        private void FinishGame()
        {
            gameTimer.Stop();

            try
            {
                SaveGameResult();

                MessageBox.Show(
                    "Oyun tamamlandı!\n\n" +
                    "Toplam Puan: " + score + "\n" +
                    "Doğru Cevap: " + correctAnswers + "\n" +
                    "Yanlış Cevap: " + wrongAnswers + "\n\n" +
                    "Sonuç kaydedildi.",
                    "Oyun Sonucu"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sonuç kaydedilemedi: " + ex.Message);
            }

            this.Close();
        }

        private void SaveGameResult()
        {
            using SQLiteConnection connection = DatabaseHelper.GetConnection();

            connection.Open();

            string query = @"INSERT INTO GameResults
                    (UserId, Level, Score, CorrectAnswers,
                     WrongAnswers, PlayDate)
                    VALUES
                    (@userId, @level, @score, @correctAnswers,
                     @wrongAnswers, @playDate)";

            using SQLiteCommand cmd = new SQLiteCommand(query, connection);

            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@level", level);
            cmd.Parameters.AddWithValue("@score", score);
            cmd.Parameters.AddWithValue("@correctAnswers", correctAnswers);
            cmd.Parameters.AddWithValue("@wrongAnswers", wrongAnswers);
            cmd.Parameters.AddWithValue("@playDate",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            cmd.ExecuteNonQuery();
        }


        // Temizle butonu
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAnswer();
        }


        // Kontrol Et butonu
        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckAnswer();
        }


        // Ana Menü butonu
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}