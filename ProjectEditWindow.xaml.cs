using control_work_20_11_2026_WPF.models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace control_work_20_11_2026_WPF
{
    /// <summary>
    /// Interaction logic for ProjectEditWindow.xaml
    /// </summary>
    public partial class ProjectEditWindow : Window
    {
        public ProjectEditWindow(Project project = null)
        {
            InitializeComponent();
            DataContext = project ?? new Project(
                "Редизайн",
                "Иванов",
                "В работе",
                "Высокий",
                DateTime.Today.AddMonths(-2),
                DateTime.Today.AddMonths(1),
                500000
            );
        }

        // Обработчик сохранения
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameTextBox.Text) &&
                !string.IsNullOrWhiteSpace(ManagerTextBox.Text) &&
                StatusComboBox.SelectedItem != null &&
                PriorityComboBox.SelectedItem != null &&
                StartDatePicker.SelectedDate != null &&
                DeadlineDate.SelectedDate != null &&
                !string.IsNullOrWhiteSpace(BudgetTextBox.Text))
            {

                if (!decimal.TryParse(BudgetTextBox.Text, out decimal budget) || budget <= 0)
                {
                    MessageBox.Show("Бюджет должен быть числом больше 0");
                    return;
                }

                if (DeadlineDate.SelectedDate.Value.Date < DateTime.Today)
                {
                    MessageBox.Show("Дедлайн не может быть в прошлом");
                    return;
                }

                this.DialogResult = true;
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
        }
    }
}
