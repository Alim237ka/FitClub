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
    /// Логика взаимодействия для AddMembershipWindow.xaml
    /// </summary>
    public partial class AddMembershipWindow : Window
    {
        private Users client;

        public AddMembershipWindow(Users client)
        {
            InitializeComponent();
            this.client = client;
            txtClient.Text = client.Full_name;
            dpStart.SelectedDate = DateTime.Today;
            dpEnd.SelectedDate = DateTime.Today.AddMonths(1);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (dpStart.SelectedDate == null || dpEnd.SelectedDate == null)
            {
                txtMessage.Text = "Выберите даты!";
                return;
            }
            if (dpEnd.SelectedDate < dpStart.SelectedDate)
            {
                txtMessage.Text = "Дата окончания не может быть раньше начала!";
                return;
            }

            var membership = new Memberships
            {
                ID_client = client.ID_user,
                Start_date = dpStart.SelectedDate.Value,
                End_date = dpEnd.SelectedDate.Value
            };
            DBClass1.connect.Memberships.Add(membership);
            DBClass1.connect.SaveChanges();

            MessageBox.Show("Абонемент добавлен!");
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
