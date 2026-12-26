namespace WordPuzzle
{
    partial class StatisticsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            lblTitle = new Label();
            lblUsername = new Label();
            lblTotalGames = new Label();
            lblHighestScore = new Label();
            lblAverageScore = new Label();
            lblTotalCorrect = new Label();
            lblTotalWrong = new Label();
            btnBack = new Button();
            chartScores = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)chartScores).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.Location = new Point(100, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "OYUN İSTATİSTİKLERİ";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblUsername.Location = new Point(200, 70);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(400, 30);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Oyuncu:";
            lblUsername.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblTotalGames
            // 
            lblTotalGames.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTotalGames.Location = new Point(50, 120);
            lblTotalGames.Name = "lblTotalGames";
            lblTotalGames.Size = new Size(350, 30);
            lblTotalGames.TabIndex = 2;
            lblTotalGames.Text = "Toplam Oyun: 0";
            // 
            // lblHighestScore
            // 
            lblHighestScore.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHighestScore.ForeColor = Color.DarkSlateGray;
            lblHighestScore.Location = new Point(50, 160);
            lblHighestScore.Name = "lblHighestScore";
            lblHighestScore.Size = new Size(350, 30);
            lblHighestScore.TabIndex = 3;
            lblHighestScore.Text = "En Yüksek Puan: 0";
            // 
            // lblAverageScore
            // 
            lblAverageScore.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAverageScore.ForeColor = Color.DarkSlateGray;
            lblAverageScore.Location = new Point(50, 200);
            lblAverageScore.Name = "lblAverageScore";
            lblAverageScore.Size = new Size(350, 30);
            lblAverageScore.TabIndex = 4;
            lblAverageScore.Text = "Ortalama Puan: 0";
            // 
            // lblTotalCorrect
            // 
            lblTotalCorrect.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTotalCorrect.ForeColor = Color.SeaGreen;
            lblTotalCorrect.Location = new Point(440, 140);
            lblTotalCorrect.Name = "lblTotalCorrect";
            lblTotalCorrect.Size = new Size(310, 30);
            lblTotalCorrect.TabIndex = 5;
            lblTotalCorrect.Text = "Toplam Doğru: 0";
            // 
            // lblTotalWrong
            // 
            lblTotalWrong.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTotalWrong.ForeColor = Color.Firebrick;
            lblTotalWrong.Location = new Point(440, 180);
            lblTotalWrong.Name = "lblTotalWrong";
            lblTotalWrong.Size = new Size(310, 30);
            lblTotalWrong.TabIndex = 6;
            lblTotalWrong.Text = "Toplam Yanlış: 0";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DimGray;
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(275, 475);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(250, 45);
            btnBack.TabIndex = 7;
            btnBack.Text = "Ana Menü";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // chartScores
            // 
            chartArea1.Name = "ChartArea1";
            chartScores.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartScores.Legends.Add(legend1);
            chartScores.Location = new Point(50, 250);
            chartScores.Name = "chartScores";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartScores.Series.Add(series1);
            chartScores.Size = new Size(700, 200);
            chartScores.TabIndex = 0;
            chartScores.Text = "chart1";
            // 
            // StatisticsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 563);
            Controls.Add(chartScores);
            Controls.Add(btnBack);
            Controls.Add(lblTotalWrong);
            Controls.Add(lblTotalCorrect);
            Controls.Add(lblAverageScore);
            Controls.Add(lblHighestScore);
            Controls.Add(lblTotalGames);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            Name = "StatisticsForm";
            Text = "StatisticsForm";
            ((System.ComponentModel.ISupportInitialize)chartScores).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblUsername;
        private Label lblTotalGames;
        private Label lblHighestScore;
        private Label lblAverageScore;
        private Label lblTotalCorrect;
        private Label lblTotalWrong;
        private Button btnBack;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartScores;
    }
}