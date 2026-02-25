using FitClub.BD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FitClub
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;
            string confirm = txtConfirm.Password;
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email))
            {
                txtMessage.Text = "Заполните обязательные поля!";
                return;
            }

            
            if (!IsValidEmail(email))
            {
                txtMessage.Text = "Некорректный формат email!";
                return;
            }

            
            if (DBClass1.connect.Users.Any(u => u.Login == login))
            {
                txtMessage.Text = "Пользователь с таким логином уже существует!";
                return;
            }

            
            if (DBClass1.connect.Users.Any(u => u.Email == email))
            {
                txtMessage.Text = "Пользователь с таким email уже зарегистрирован!";
                return;
            }

            
            if (!IsValidPassword(password))
            {
                txtMessage.Text = "Пароль должен быть не менее 6 символов и содержать хотя бы одну цифру, одну букву и один спецсимвол (!@#?$)";
                return;
            }

            
            if (password != confirm)
            {
                txtMessage.Text = "Пароли не совпадают!";
                return;
            }

            
            var newUser = new Users
            {
                Login = login,
                Password_hash = password,   
                Full_name = fullName,
                Email = email,
                Phone = phone,
                ID_role = 1,                
                Registration_date = DateTime.Today,
                Is_active = true
            };

            try
            {
                DBClass1.connect.Users.Add(newUser);
                DBClass1.connect.SaveChanges();
                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                txtMessage.Text = "Ошибка при сохранении: " + ex.Message;
            }
        }

        
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        
        private bool IsValidPassword(string password)
        {
            if (password.Length < 6) return false;
            bool hasDigit = Regex.IsMatch(password, @"\d");
            bool hasLetter = Regex.IsMatch(password, @"[a-zA-Zа-яА-Я]");
            bool hasSpecial = Regex.IsMatch(password, @"[!@#?$]");
            return hasDigit && hasLetter && hasSpecial;
        }
    }
}
