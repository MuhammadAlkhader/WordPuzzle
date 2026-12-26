using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Security.Cryptography;

namespace WordPuzzle
{
    public partial class RegisterFormcs : Form
    {
        public RegisterFormcs()
        {
            InitializeComponent();
        }

        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32
            );

            return Convert.ToBase64String(salt) + ":" +
                   Convert.ToBase64String(hash);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Boş alan kontrolü
            if (username == "" || password == "" || confirmPassword == "")
            {
                MessageBox.Show("Tüm alanları doldurunuz.");
                return;
            }

            // Kullanıcı adı uzunluk kontrolü
            if (username.Length < 3 || username.Length > 20)
            {
                MessageBox.Show("Kullanıcı adı 3-20 karakter olmalıdır.");
                return;
            }

            // Özel karakter kontrolü
            if (username.Any(c => !char.IsLetterOrDigit(c)))
            {
                MessageBox.Show("Kullanıcı adı sadece harf ve rakam içermelidir.");
                return;
            }

            // En az bir harf kontrolü
            if (!username.Any(char.IsLetter))
            {
                MessageBox.Show("Kullanıcı adı en az bir harf içermelidir.");
                return;
            }

            // Şifre uzunluk kontrolü
            if (password.Length < 8)
            {
                MessageBox.Show("Şifre en az 8 karakter olmalıdır.");
                return;
            }

            // Şifre eşleşme kontrolü
            if (password != confirmPassword)
            {
                MessageBox.Show("Şifreler eşleşmiyor.");
                return;
            }

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO Users (Username, PasswordHash)
                             VALUES (@username, @password)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", HashPassword(password));

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kayıt başarılı!");
                this.Close();
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten mevcut.");
                }
                else
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
