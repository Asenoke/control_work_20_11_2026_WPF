using control_work_20_11_2026_WPF.models;
using System;
using System.Windows;
using System.Windows.Controls;
using Task = control_work_20_11_2026_WPF.models.Task;

namespace control_work_20_11_2026_WPF
{
    public partial class TasksManagerWindow : Window
    {
        private readonly Project _project;

        public TasksManagerWindow(Project project = null)
        {
            InitializeComponent();
            _project = project ?? new Project(
                "Редизайн", "Иванов", "В работе", "Высокий",
                DateTime.Today.AddMonths(-2), DateTime.Today.AddMonths(1), 500000);
            DataContext = _project;
            TaskStatusComboBox.SelectedIndex = 0;
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TaskTitleTextBox.Text))
            {
                MessageBox.Show("Введите название задачи");
                return;
            }

            var task = new Task
            {
                Title = TaskTitleTextBox.Text.Trim(),
                Status = "Новая"
            };

            _project.Tasks.Add(task);
            _project.RecalculateProgress();
            TaskTitleTextBox.Clear();
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу");
                return;
            }

            _project.Tasks.Remove((Task)TasksListBox.SelectedItem);
            _project.RecalculateProgress();
        }

        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу");
                return;
            }

            var task = (Task)TasksListBox.SelectedItem;
            task.Status = ((ComboBoxItem)TaskStatusComboBox.SelectedItem).Content.ToString();
            _project.RecalculateProgress();
        }
    }
}