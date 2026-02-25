using FitClub.BD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FitClub
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtMessage.Text = "Заполните все поля!";
                return;
            }

      
            var user = DBClass1.connect.Users.FirstOrDefault(u => u.Login == login && u.Password_hash == password && u.Is_active == true);

            if (user == null)
            {
                txtMessage.Text = "Неверный логин или пароль!";
                return;
            }

           
            switch (user.ID_role)
            {
                case 1:
                    new ClientWindow(user).Show();
                    break;
                case 2:
                    new TrainerWindow(user).Show();
                    break;
                case 3:
                    new AdminWindow(user).Show();
                    break;
                default:
                    MessageBox.Show("Неизвестная роль пользователя");
                    return;
            }
            this.Close();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow regWin = new RegisterWindow();
            regWin.Owner = this;
            regWin.ShowDialog();
        }

    }
}
