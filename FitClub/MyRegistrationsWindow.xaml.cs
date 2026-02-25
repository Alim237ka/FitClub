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
    /// Логика взаимодействия для MyRegistrationsWindow.xaml
    /// </summary>
    public partial class MyRegistrationsWindow : Window
    {
        private Users currentUser;

        public MyRegistrationsWindow(Users user)
        {
            InitializeComponent();
            currentUser = user;
            LoadRegistrations();
        }

        private void LoadRegistrations()
        {
            var regs = DBClass1.connect.Registrations
                .Where(r => r.ID_client == currentUser.ID_user)
                .OrderBy(r => r.Schedules.Start_time)
                .ToList();
            dgMyRegs.ItemsSource = regs;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (dgMyRegs.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для отмены!");
                return;
            }

            var selected = (Registrations)dgMyRegs.SelectedItem;

            if (selected.Schedules.Start_time <= DateTime.Now)
            {
                MessageBox.Show("Нельзя отменить прошедшую тренировку!");
                return;
            }
            if (selected.Attendance_status != "Записан")
            {
                MessageBox.Show("Нельзя отменить запись с этим статусом!");
                return;
            }

            var result = MessageBox.Show("Отменить выбранную запись?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                DBClass1.connect.Registrations.Remove(selected);
                DBClass1.connect.SaveChanges();
                LoadRegistrations();
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
