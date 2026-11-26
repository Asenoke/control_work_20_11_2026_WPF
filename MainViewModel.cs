using control_work_20_11_2026_WPF.models;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Task = control_work_20_11_2026_WPF.models.Task;

namespace control_work_20_11_2026_WPF
{
    public class MainViewModel
    {
        // Поля
        public ObservableCollection<Project> Projects { get; private set; }
        public ObservableCollection<Project> FilteredProjects { get; private set; }

        private Project selectedProject;
        public Project SelectedProject
        {
            get { return selectedProject; }
            set
            {
                selectedProject = value;
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private string searchText = "";
        public string SearchText
        {
            get { return searchText; }
            set { searchText = value ?? ""; ApplyFilters(); }
        }

        private string filterStatus = "Все статусы";
        public string FilterStatus
        {
            get { return filterStatus; }
            set { filterStatus = value ?? "Все статусы"; ApplyFilters(); }
        }

        private string filterPriority = "Все приоритеты";
        public string FilterPriority
        {
            get { return filterPriority; }
            set { filterPriority = value ?? "Все приоритеты"; ApplyFilters(); }
        }

        public string StatusText { get; set; }
        public string BudgetText { get; set; }
        public string ProgressText { get; set; }

        public ICommand AddProjectCommand { get; private set; }
        public ICommand EditProjectCommand { get; private set; }
        public ICommand DeleteProjectCommand { get; private set; }
        public ICommand ShowDetailsCommand { get; private set; }
        public ICommand AboutCommand { get; private set; }
        public ICommand ExitCommand { get; private set; }

        // Конструктор
        public MainViewModel()
        {
            Projects = new ObservableCollection<Project>();
            FilteredProjects = new ObservableCollection<Project>();

            Projects.CollectionChanged += (s, e) =>
            {
                if (e.NewItems != null)
                    foreach (Project p in e.NewItems) p.PropertyChanged += ProjectChanged;
                if (e.OldItems != null)
                    foreach (Project p in e.OldItems) p.PropertyChanged -= ProjectChanged;
                ApplyFilters();
            };

            Project p1 = new Project("Редизайн сайта", "Иванов И.И.", "В работе", "Высокий",
                DateTime.Today.AddMonths(-2), DateTime.Today.AddMonths(1), 500000);
            p1.Tasks.Add(new Task { Title = "Анализ", Status = "Готова" });
            p1.Tasks.Add(new Task { Title = "Разработка", Status = "В работе" });
            p1.RecalculateProgress();

            Project p2 = new Project("Мобильное приложение", "Петров П.П.", "Планирование", "Критический",
                DateTime.Today, DateTime.Today.AddMonths(6), 1500000);

            Project p3 = new Project("Интеграция с CRM", "Сидоров С.С.", "Завершён", "Средний",
                DateTime.Today.AddMonths(-6), DateTime.Today.AddMonths(-1), 300000);
            p3.Tasks.Add(new Task { Title = "Анализ", Status = "Готова" });
            p3.Tasks.Add(new Task { Title = "Разработка", Status = "Готова" });
            p3.RecalculateProgress();

            Projects.Add(p1);
            Projects.Add(p2);
            Projects.Add(p3);

            // Привязка команд
            AddProjectCommand = new RelayCommand(OnAddProject, null);
            EditProjectCommand = new RelayCommand(OnEditProject, CanEditOrDeleteOrDetails);
            DeleteProjectCommand = new RelayCommand(OnDeleteProject, CanEditOrDeleteOrDetails);
            ShowDetailsCommand = new RelayCommand(OnShowDetails, CanEditOrDeleteOrDetails);
            AboutCommand = new RelayCommand(OnAbout, null);
            ExitCommand = new RelayCommand(OnExit, null);

            // Применение фильтров
            ApplyFilters();
        }

        private void ProjectChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Project.Budget) ||
                e.PropertyName == nameof(Project.Progress) ||
                e.PropertyName == nameof(Project.Name) ||
                e.PropertyName == nameof(Project.Status) ||
                e.PropertyName == nameof(Project.Priority))
            {
                ApplyFilters();
            }
        }

        private bool OpenDialog(Project project)
        {
            ProjectEditWindow dialog = new ProjectEditWindow(project);
            dialog.Owner = Application.Current.MainWindow;
            bool? result = dialog.ShowDialog();
            return result == true;
        }

        private void OnAddProject(object parameter)
        {
            Project newProject = new Project("", "", "Планирование", "Средний",
                DateTime.Today, DateTime.Today.AddDays(30), 0);
            if (OpenDialog(newProject))
                Projects.Add(newProject);
        }

        private void OnEditProject(object parameter)
        {
            if (SelectedProject != null)
                OpenDialog(SelectedProject);
        }

        private void OnDeleteProject(object parameter)
        {
            if (SelectedProject != null)
            {
                Projects.Remove(SelectedProject);
                SelectedProject = null;
            }
        }

        private void OnShowDetails(object parameter)
        {
            if (SelectedProject == null) return;
            var window = new ProjectDetailsWindow(SelectedProject)
            { Owner = Application.Current.MainWindow };
            window.ShowDialog();
        }

        private void OnAbout(object parameter)
        {
            var window = new AboutWindow { Owner = Application.Current.MainWindow };
            window.ShowDialog();
        }

        private void OnExit(object parameter)
        {
            Application.Current.Shutdown();
        }

        private bool CanEditOrDeleteOrDetails(object parameter)
        {
            return SelectedProject != null;
        }

        private void ApplyFilters()
        {
            FilteredProjects.Clear();
            foreach (Project p in Projects)
            {
                bool match = true;

                if (!string.IsNullOrWhiteSpace(SearchText) &&
                    !p.Name.ToLower().Contains(SearchText.ToLower()))
                    match = false;

                if (FilterStatus != "Все статусы" && p.Status != FilterStatus)
                    match = false;

                if (FilterPriority != "Все приоритеты" && p.Priority != FilterPriority)
                    match = false;

                if (match)
                    FilteredProjects.Add(p);
            }
            UpdateStats();
        }

        private void UpdateStats()
        {
            int total = Projects.Count;
            decimal totalBudget = 0;
            int totalProgress = 0;
            foreach (Project p in Projects)
            {
                totalBudget += p.Budget;
                totalProgress += p.Progress;
            }
            StatusText = $"Проектов: {total}";
            BudgetText = $"Общий бюджет: {totalBudget:N0} руб.";
            ProgressText = $"Средний прогресс: {(total > 0 ? totalProgress / total : 0)}%";
        }
    }
}