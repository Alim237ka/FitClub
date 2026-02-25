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
using System.Windows.Shapes;

namespace FitClub
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow(Users admin)
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            var clients = DBClass1.connect.Users
                .Where(u => u.ID_role == 1)
                .OrderBy(u => u.Full_name)
                .ToList();
            dgClients.ItemsSource = clients;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void btnAddMembership_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента из списка!");
                return;
            }
            var selectedClient = (Users)dgClients.SelectedItem;
            AddMembershipWindow win = new AddMembershipWindow(selectedClient);
            win.Owner = this;
            win.ShowDialog();
        }
    }
}
