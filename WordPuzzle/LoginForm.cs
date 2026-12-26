using System.Data.SQLite;
using System.Security.Cryptography;

namespace WordPuzzle
{
    public partial class LoginForm : Form
    {
        // Giriþ ekranýný baþlatýr.
        public LoginForm()
        {
            InitializeComponent();
        }

        // Girilen þifreyi veritabanýndaki þifre hash'i ile karþýlaþtýrýr.
        private bool VerifyPassword(string password, string storedPassword)
        {
            string[] parts = storedPassword.Split(':');

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] storedHash = Convert.FromBase64String(parts[1]);

            byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32
            );

            return CryptographicOperations.FixedTimeEquals(storedHash, newHash);
        }

        // Kullanýcý bilgilerini aktararak ana menüyü açar.
        private void OpenMainMenu(int userId, string username)
        {
            using MainMenuForm mainMenu = new MainMenuForm(userId, username);

            this.Hide();

            mainMenu.ShowDialog();

            if (!this.IsDisposed)
            {
                txtPassword.Clear();
                this.Show();
            }
        }

        // Kullanýcý bilgilerini kontrol eder ve giriþ iþlemini gerçekleþtirir.
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Tüm alanlarý doldurunuz.");
                return;
            }

            try
            {
                int userId;

                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Id, PasswordHash
                                     FROM Users
                                     WHERE Username = @username";

                    using SQLiteCommand cmd = new SQLiteCommand(query, connection);

                    cmd.Parameters.AddWithValue("@username", username);

                    using SQLiteDataReader reader = cmd.ExecuteReader();

                    if (!reader.Read())
                    {
                        MessageBox.Show("Kullanýcý bulunamadý.");
                        return;
                    }

                    string storedPassword = reader["PasswordHash"].ToString();

                    if (!VerifyPassword(password, storedPassword))
                    {
                        MessageBox.Show("Þifre hatalý.");
                        return;
                    }

                    userId = Convert.ToInt32(reader["Id"]);
                }

                OpenMainMenu(userId, username);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Yeni kullanýcý oluþturmak için kayýt ekranýný açar.
        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterFormcs registerForm = new RegisterFormcs())
            {
                registerForm.ShowDialog();
            }
        }

        // Uygulamayý tamamen kapatýr.
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}