namespace WordPuzzle
{
    partial class RegisterFormcs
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
            lblSubtitle = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            lblConfirmPassword = new Label();
            txtUsername = new TextBox();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            btnRegister = new Button();
            btnBack = new Button();
            lbltitle = new Label();
            SuspendLayout();
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSubtitle.Location = new Point(250, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(300, 30);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Kullanıcı Kaydı";
            lblSubtitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUsername.Location = new Point(275, 120);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(250, 25);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Kullanıcı Adı";
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblPassword.Location = new Point(275, 195);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(250, 25);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Şifre";
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblConfirmPassword.Location = new Point(275, 270);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(250, 25);
            lblConfirmPassword.TabIndex = 3;
            lblConfirmPassword.Text = "Şifre Tekrar";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(275, 150);
            txtUsername.MaxLength = 20;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(250, 27);
            txtUsername.TabIndex = 4;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(275, 300);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(250, 27);
            txtConfirmPassword.TabIndex = 5;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(275, 225);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(250, 27);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.SeaGreen;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(275, 355);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(250, 45);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Kayıt Ol";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DimGray;
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(275, 415);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(250, 45);
            btnBack.TabIndex = 8;
            btnBack.Text = "Geri Dön";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lbltitle
            // 
            lbltitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbltitle.Location = new Point(200, 9);
            lbltitle.Name = "lbltitle";
            lbltitle.Size = new Size(400, 50);
            lbltitle.TabIndex = 9;
            lbltitle.Text = "WORD PUZZLE";
            lbltitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // RegisterFormcs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(lbltitle);
            Controls.Add(btnBack);
            Controls.Add(btnRegister);
            Controls.Add(txtPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblConfirmPassword);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(lblSubtitle);
            Name = "RegisterFormcs";
            Text = "RegisterFormcs";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubtitle;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblConfirmPassword;
        private TextBox txtUsername;
        private TextBox txtConfirmPassword;
        private TextBox txtPassword;
        private Button btnRegister;
        private Button btnBack;
        private Label lbltitle;
    }
}