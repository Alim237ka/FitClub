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
    /// Логика взаимодействия для MarkAttendanceWindow.xaml
    /// </summary>
    public partial class MarkAttendanceWindow : Window
    {
        private Schedules schedule;

        public MarkAttendanceWindow(Schedules schedule)
        {
            InitializeComponent();
            this.schedule = schedule;

            LoadRegistrations();

            
            var statuses = new List<string> { "Записан", "Посетил", "Не пришёл" };
            DataGridComboBoxColumn statusColumn = new DataGridComboBoxColumn
            {
                Header = "Статус",
                ItemsSource = statuses,
                SelectedItemBinding = new System.Windows.Data.Binding("Attendance_status")
            };
            dgRegistrations.Columns.Add(statusColumn);
        }

        private void LoadRegistrations()
        {
            var regs = DBClass1.connect.Registrations
                .Where(r => r.ID_schedule == schedule.ID_schedule)
                .ToList();
            dgRegistrations.ItemsSource = regs;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            DBClass1.connect.SaveChanges();
            MessageBox.Show("Статусы обновлены!");
            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
