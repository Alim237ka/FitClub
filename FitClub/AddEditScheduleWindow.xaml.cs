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
    /// Логика взаимодействия для AddEditScheduleWindow.xaml
    /// </summary>
    public partial class AddEditScheduleWindow : Window
    {
        private Users trainer;
        private Schedules editItem;

        public AddEditScheduleWindow(Users trainer, Schedules item = null)
        {
            InitializeComponent();
            this.trainer = trainer;
            editItem = item;

            cmbWorkout.ItemsSource = DBClass1.connect.Workouts.ToList();

            if (editItem != null)
            {
                cmbWorkout.SelectedValue = editItem.ID_workout;
                dpDate.SelectedDate = editItem.Start_time.Date;
                txtTime.Text = editItem.Start_time.ToString("HH:mm");
                txtMax.Text = editItem.Max_participants.ToString();
                chkCancelled.IsChecked = editItem.Is_cancelled;
                Title = "Редактирование расписания";
            }
            else
            {
                dpDate.SelectedDate = DateTime.Today.AddDays(1);
                txtMax.Text = "10";
                chkCancelled.IsChecked = false;
                Title = "Добавление расписания";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbWorkout.SelectedValue == null)
            {
                txtMessage.Text = "Выберите тренировку!";
                return;
            }
            if (dpDate.SelectedDate == null)
            {
                txtMessage.Text = "Выберите дату!";
                return;
            }
            if (!TimeSpan.TryParse(txtTime.Text, out TimeSpan time))
            {
                txtMessage.Text = "Неверный формат времени!";
                return;
            }
            if (!int.TryParse(txtMax.Text, out int max) || max <= 0)
            {
                txtMessage.Text = "Введите корректное число участников!";
                return;
            }

            DateTime start = dpDate.SelectedDate.Value.Add(time);

            if (editItem == null)
            {
                var newSchedule = new Schedules
                {
                    ID_workout = (int)cmbWorkout.SelectedValue,
                    ID_trainer = trainer.ID_user,
                    Start_time = start,
                    Max_participants = max,
                    Is_cancelled = chkCancelled.IsChecked ?? false,
                    Created_at = DateTime.Now
                };
                DBClass1.connect.Schedules.Add(newSchedule);
            }
            else
            {
                editItem.ID_workout = (int)cmbWorkout.SelectedValue;
                editItem.Start_time = start;
                editItem.Max_participants = max;
                editItem.Is_cancelled = chkCancelled.IsChecked ?? false;
            }

            DBClass1.connect.SaveChanges();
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
