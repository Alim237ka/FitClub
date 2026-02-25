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
    /// Логика взаимодействия для TrainerWindow.xaml
    /// </summary>
    public partial class TrainerWindow : Window
    {
        private Users currentTrainer;

        public TrainerWindow(Users trainer)
        {
            InitializeComponent();
            currentTrainer = trainer;
            LoadSchedules();
        }

        private void LoadSchedules()
        {
            var schedules = DBClass1.connect.Schedules
                .Where(s => s.ID_trainer == currentTrainer.ID_user)
                .OrderBy(s => s.Start_time)
                .ToList();
            dgMySchedules.ItemsSource = schedules;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSchedules();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEditScheduleWindow win = new AddEditScheduleWindow(currentTrainer, null);
            win.Owner = this;
            if (win.ShowDialog() == true)
                LoadSchedules();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgMySchedules.SelectedItem == null)
            {
                MessageBox.Show("Выберите расписание для редактирования!");
                return;
            }
            var selected = (Schedules)dgMySchedules.SelectedItem;
            AddEditScheduleWindow win = new AddEditScheduleWindow(currentTrainer, selected);
            win.Owner = this;
            if (win.ShowDialog() == true)
                LoadSchedules();
        }

        private void btnAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (dgMySchedules.SelectedItem == null)
            {
                MessageBox.Show("Выберите тренировку для отметки посещаемости!");
                return;
            }
            var selected = (Schedules)dgMySchedules.SelectedItem;
            MarkAttendanceWindow win = new MarkAttendanceWindow(selected);
            win.Owner = this;
            if (win.ShowDialog() == true)
                LoadSchedules();
        }
    }
}
