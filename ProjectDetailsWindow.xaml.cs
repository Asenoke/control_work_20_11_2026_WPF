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
    /// Interaction logic for ProjectDetailsWindow.xaml
    /// </summary>
    public partial class ProjectDetailsWindow : Window
    {
        public ProjectDetailsWindow(Project project = null)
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

        private void EditTasks_Click(object sender, RoutedEventArgs e)
        {
            Window window = new TasksManagerWindow((Project)DataContext);
            window.Owner = this;
            window.ShowDialog();
        }
    }
}
