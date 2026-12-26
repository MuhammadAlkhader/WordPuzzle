namespace WordPuzzle
{
    partial class MainMenuForm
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
            lblTitle = new Label();
            lblWelcome = new Label();
            btnLevel1 = new Button();
            btnLevel2 = new Button();
            btnStatistics = new Button();
            btnLogout = new Button();
            menuStrip1 = new MenuStrip();
            menuGame = new ToolStripMenuItem();
            level1KolayToolStripMenuItem = new ToolStripMenuItem();
            level2ZorToolStripMenuItem = new ToolStripMenuItem();
            istatistiklerToolStripMenuItem = new ToolStripMenuItem();
            hesapToolStripMenuItem = new ToolStripMenuItem();
            oturumuKapatToolStripMenuItem = new ToolStripMenuItem();
            çıkışToolStripMenuItem = new ToolStripMenuItem();
            yardımToolStripMenuItem = new ToolStripMenuItem();
            nasılOynanırToolStripMenuItem = new ToolStripMenuItem();
            oyunHakkındaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.Location = new Point(268, 43);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(281, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "WORD PUZZLE";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblWelcome.Location = new Point(303, 104);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(83, 20);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Hoş Geldin";
            // 
            // btnLevel1
            // 
            btnLevel1.BackColor = Color.SeaGreen;
            btnLevel1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnLevel1.ForeColor = SystemColors.ControlText;
            btnLevel1.Location = new Point(288, 137);
            btnLevel1.Name = "btnLevel1";
            btnLevel1.Size = new Size(250, 55);
            btnLevel1.TabIndex = 2;
            btnLevel1.Text = "Level 1 - Kolay";
            btnLevel1.UseVisualStyleBackColor = false;
            btnLevel1.Click += btnLevel1_Click;
            // 
            // btnLevel2
            // 
            btnLevel2.BackColor = Color.DarkOrange;
            btnLevel2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnLevel2.Location = new Point(288, 218);
            btnLevel2.Name = "btnLevel2";
            btnLevel2.Size = new Size(250, 55);
            btnLevel2.TabIndex = 3;
            btnLevel2.Text = "Level 2 - Zor";
            btnLevel2.UseVisualStyleBackColor = false;
            btnLevel2.Click += btnLevel2_Click;
            // 
            // btnStatistics
            // 
            btnStatistics.BackColor = Color.SteelBlue;
            btnStatistics.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnStatistics.ForeColor = Color.Black;
            btnStatistics.Location = new Point(288, 295);
            btnStatistics.Name = "btnStatistics";
            btnStatistics.Size = new Size(250, 55);
            btnStatistics.TabIndex = 4;
            btnStatistics.Text = "İstatistikler";
            btnStatistics.UseVisualStyleBackColor = false;
            btnStatistics.Click += btnStatistics_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.DimGray;
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnLogout.ForeColor = SystemColors.Control;
            btnLogout.Location = new Point(288, 377);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(250, 55);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Oturumu Kapat";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.DimGray;
            menuStrip1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuGame, hesapToolStripMenuItem, yardımToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(815, 33);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuGame
            // 
            menuGame.DropDownItems.AddRange(new ToolStripItem[] { level1KolayToolStripMenuItem, level2ZorToolStripMenuItem, istatistiklerToolStripMenuItem });
            menuGame.ForeColor = Color.Black;
            menuGame.Name = "menuGame";
            menuGame.Size = new Size(69, 29);
            menuGame.Text = "Oyun";
            // 
            // level1KolayToolStripMenuItem
            // 
            level1KolayToolStripMenuItem.Name = "level1KolayToolStripMenuItem";
            level1KolayToolStripMenuItem.Size = new Size(212, 30);
            level1KolayToolStripMenuItem.Text = "Level 1 - Kolay";
            level1KolayToolStripMenuItem.Click += level1KolayToolStripMenuItem_Click;
            // 
            // level2ZorToolStripMenuItem
            // 
            level2ZorToolStripMenuItem.Name = "level2ZorToolStripMenuItem";
            level2ZorToolStripMenuItem.Size = new Size(212, 30);
            level2ZorToolStripMenuItem.Text = "Level 2 - Zor";
            level2ZorToolStripMenuItem.Click += level2ZorToolStripMenuItem_Click;
            // 
            // istatistiklerToolStripMenuItem
            // 
            istatistiklerToolStripMenuItem.Name = "istatistiklerToolStripMenuItem";
            istatistiklerToolStripMenuItem.Size = new Size(212, 30);
            istatistiklerToolStripMenuItem.Text = "İstatistikler";
            istatistiklerToolStripMenuItem.Click += istatistiklerToolStripMenuItem_Click;
            // 
            // hesapToolStripMenuItem
            // 
            hesapToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { oturumuKapatToolStripMenuItem, çıkışToolStripMenuItem });
            hesapToolStripMenuItem.Name = "hesapToolStripMenuItem";
            hesapToolStripMenuItem.Size = new Size(76, 29);
            hesapToolStripMenuItem.Text = "Hesap";
            // 
            // oturumuKapatToolStripMenuItem
            // 
            oturumuKapatToolStripMenuItem.Name = "oturumuKapatToolStripMenuItem";
            oturumuKapatToolStripMenuItem.Size = new Size(220, 30);
            oturumuKapatToolStripMenuItem.Text = "Oturumu Kapat";
            oturumuKapatToolStripMenuItem.Click += oturumuKapatToolStripMenuItem_Click;
            // 
            // çıkışToolStripMenuItem
            // 
            çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            çıkışToolStripMenuItem.Size = new Size(220, 30);
            çıkışToolStripMenuItem.Text = "Çıkış";
            çıkışToolStripMenuItem.Click += çıkışToolStripMenuItem_Click;
            // 
            // yardımToolStripMenuItem
            // 
            yardımToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nasılOynanırToolStripMenuItem, oyunHakkındaToolStripMenuItem });
            yardımToolStripMenuItem.Name = "yardımToolStripMenuItem";
            yardımToolStripMenuItem.Size = new Size(80, 29);
            yardımToolStripMenuItem.Text = "Yardım";
            // 
            // nasılOynanırToolStripMenuItem
            // 
            nasılOynanırToolStripMenuItem.Name = "nasılOynanırToolStripMenuItem";
            nasılOynanırToolStripMenuItem.Size = new Size(220, 30);
            nasılOynanırToolStripMenuItem.Text = "Nasıl Oynanır?";
            nasılOynanırToolStripMenuItem.Click += nasılOynanırToolStripMenuItem_Click;
            // 
            // oyunHakkındaToolStripMenuItem
            // 
            oyunHakkındaToolStripMenuItem.Name = "oyunHakkındaToolStripMenuItem";
            oyunHakkındaToolStripMenuItem.Size = new Size(220, 30);
            oyunHakkındaToolStripMenuItem.Text = "Oyun Hakkında";
            oyunHakkındaToolStripMenuItem.Click += oyunHakkındaToolStripMenuItem_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(815, 467);
            Controls.Add(btnLogout);
            Controls.Add(btnStatistics);
            Controls.Add(btnLevel2);
            Controls.Add(btnLevel1);
            Controls.Add(lblWelcome);
            Controls.Add(lblTitle);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainMenuForm";
            Text = "MainMenuForm";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblWelcome;
        private Button btnLevel1;
        private Button btnLevel2;
        private Button btnStatistics;
        private Button btnLogout;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuGame;
        private ToolStripMenuItem level1KolayToolStripMenuItem;
        private ToolStripMenuItem level2ZorToolStripMenuItem;
        private ToolStripMenuItem istatistiklerToolStripMenuItem;
        private ToolStripMenuItem hesapToolStripMenuItem;
        private ToolStripMenuItem oturumuKapatToolStripMenuItem;
        private ToolStripMenuItem çıkışToolStripMenuItem;
        private ToolStripMenuItem yardımToolStripMenuItem;
        private ToolStripMenuItem nasılOynanırToolStripMenuItem;
        private ToolStripMenuItem oyunHakkındaToolStripMenuItem;
    }
}