namespace WordPuzzle
{
    partial class GameForm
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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblLevel = new Label();
            lblScore = new Label();
            lblQuestion = new Label();
            lblTime = new Label();
            lblLetters = new Label();
            lblAnswer = new Label();
            lblCorrect = new Label();
            lblWrong = new Label();
            btnBack = new Button();
            btnCheck = new Button();
            btnClear = new Button();
            flpLetters = new FlowLayoutPanel();
            flpAnswer = new FlowLayoutPanel();
            gameTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.Location = new Point(249, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(334, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "WORD PUZZLE";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblLevel.Location = new Point(310, 75);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(169, 31);
            lblLevel.TabIndex = 1;
            lblLevel.Text = "Level 1 - Kolay";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblScore.Location = new Point(50, 125);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(93, 31);
            lblScore.TabIndex = 2;
            lblScore.Text = "Puan: 0";
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblQuestion.Location = new Point(320, 125);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(137, 31);
            lblQuestion.TabIndex = 3;
            lblQuestion.Text = "Soru: 1 / 10";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTime.ForeColor = Color.Firebrick;
            lblTime.Location = new Point(620, 125);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(100, 31);
            lblTime.TabIndex = 4;
            lblTime.Text = "Süre: 30";
            // 
            // lblLetters
            // 
            lblLetters.AutoSize = true;
            lblLetters.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblLetters.Location = new Point(310, 186);
            lblLetters.Name = "lblLetters";
            lblLetters.Size = new Size(170, 31);
            lblLetters.TabIndex = 5;
            lblLetters.Text = "Karışık Harfler";
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAnswer.Location = new Point(330, 286);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(117, 31);
            lblAnswer.TabIndex = 6;
            lblAnswer.Text = "Cevabınız";
            // 
            // lblCorrect
            // 
            lblCorrect.AutoSize = true;
            lblCorrect.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblCorrect.ForeColor = Color.ForestGreen;
            lblCorrect.Location = new Point(530, 455);
            lblCorrect.Name = "lblCorrect";
            lblCorrect.Size = new Size(94, 28);
            lblCorrect.TabIndex = 7;
            lblCorrect.Text = "Doğru: 0";
            // 
            // lblWrong
            // 
            lblWrong.AutoSize = true;
            lblWrong.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblWrong.ForeColor = Color.Firebrick;
            lblWrong.Location = new Point(650, 455);
            lblWrong.Name = "lblWrong";
            lblWrong.Size = new Size(89, 28);
            lblWrong.TabIndex = 8;
            lblWrong.Text = "Yanlış: 0";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DimGray;
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(50, 455);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 45);
            btnBack.TabIndex = 9;
            btnBack.Text = "Ana Menü";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnCheck
            // 
            btnCheck.BackColor = Color.ForestGreen;
            btnCheck.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCheck.ForeColor = Color.Black;
            btnCheck.Location = new Point(400, 405);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(150, 45);
            btnCheck.TabIndex = 10;
            btnCheck.Text = "Kontrol Et";
            btnCheck.UseVisualStyleBackColor = false;
            btnCheck.Click += btnCheck_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Firebrick;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(230, 405);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 45);
            btnClear.TabIndex = 11;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // flpLetters
            // 
            flpLetters.Location = new Point(173, 220);
            flpLetters.Name = "flpLetters";
            flpLetters.Size = new Size(475, 51);
            flpLetters.TabIndex = 12;
            // 
            // flpAnswer
            // 
            flpAnswer.Location = new Point(173, 320);
            flpAnswer.Name = "flpAnswer";
            flpAnswer.Size = new Size(475, 51);
            flpAnswer.TabIndex = 13;
            // 
            // gameTimer
            // 
            gameTimer.Interval = 1000;
            gameTimer.Tick += gameTimer_Tick;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 507);
            Controls.Add(flpAnswer);
            Controls.Add(flpLetters);
            Controls.Add(btnClear);
            Controls.Add(btnCheck);
            Controls.Add(btnBack);
            Controls.Add(lblWrong);
            Controls.Add(lblCorrect);
            Controls.Add(lblAnswer);
            Controls.Add(lblLetters);
            Controls.Add(lblTime);
            Controls.Add(lblQuestion);
            Controls.Add(lblScore);
            Controls.Add(lblLevel);
            Controls.Add(lblTitle);
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GameForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblLevel;
        private Label lblScore;
        private Label lblQuestion;
        private Label lblTime;
        private Label lblLetters;
        private Label lblAnswer;
        private Label lblCorrect;
        private Label lblWrong;
        private Button btnBack;
        private Button btnCheck;
        private Button btnClear;
        private FlowLayoutPanel flpLetters;
        private FlowLayoutPanel flpAnswer;
        private System.Windows.Forms.Timer gameTimer;
    }
}