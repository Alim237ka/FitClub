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
    /// Логика взаимодействия для ClientWindow.xaml
    /// </summary>
    public partial class ClientWindow : Window
    {
        private Users currentUser;

        public ClientWindow(Users user)
        {
            InitializeComponent();
            currentUser = user;
            LoadSchedules();
        }

        private void LoadSchedules()
        {
            var schedules = DBClass1.connect.Schedules
                .Where(s => s.Is_cancelled == false && s.Start_time > DateTime.Now)
                .OrderBy(s => s.Start_time)
                .ToList();
            dgSchedules.ItemsSource = schedules;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSchedules();
        }

        private void btnSignUp_Click(object sender, RoutedEventArgs e)
        {
            if (dgSchedules.SelectedItem == null)
            {
                MessageBox.Show("Выберите тренировку!");
                return;
            }

            var selected = (Schedules)dgSchedules.SelectedItem;

            if (DBClass1.connect.Registrations.Any(r => r.ID_schedule == selected.ID_schedule && r.ID_client == currentUser.ID_user))
            {
                MessageBox.Show("Вы уже записаны на эту тренировку!");
                return;
            }

            int currentCount = DBClass1.connect.Registrations.Count(r => r.ID_schedule == selected.ID_schedule);
            if (currentCount >= selected.Max_participants)
            {
                MessageBox.Show("Нет свободных мест!");
                return;
            }

            var membership = DBClass1.connect.Memberships
                .FirstOrDefault(m => m.ID_client == currentUser.ID_user &&
                                     m.Start_date <= selected.Start_time.Date &&
                                     m.End_date >= selected.Start_time.Date);
            if (membership == null)
            {
                MessageBox.Show("У вас нет активного абонемента на эту дату!");
                return;
            }

            var reg = new Registrations
            {
                ID_schedule = selected.ID_schedule,
                ID_client = currentUser.ID_user,
                Registration_date = DateTime.Now,
                Attendance_status = "Записан"
            };
            DBClass1.connect.Registrations.Add(reg);
            DBClass1.connect.SaveChanges();

            MessageBox.Show("Вы успешно записаны!");
            LoadSchedules();
        }

        private void btnMyRegistrations_Click(object sender, RoutedEventArgs e)
        {
            MyRegistrationsWindow win = new MyRegistrationsWindow(currentUser);
            win.Owner = this;
            win.ShowDialog();
            LoadSchedules();
        }
    }
}
