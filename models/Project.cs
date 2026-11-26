using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace control_work_20_11_2026_WPF.models
{
    public class Project : INotifyPropertyChanged
    {
        // Поля (приватные)
        private string _name;
        private string _manager;
        private string _status;
        private string _priority;
        private DateTime _startDate;
        private DateTime _deadline;
        private int _progress;
        private int _tasksCount;
        private decimal _budget;

        // Автосвойства
        public ObservableCollection<Task> Tasks { get; set; }

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(); }
        }

        public string Manager
        {
            get { return _manager; }
            set { _manager = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; OnPropertyChanged(); }
        }

        public string Priority
        {
            get { return _priority; }
            set { _priority = value; OnPropertyChanged(); }
        }

        public DateTime StartDate
        {
            get { return _startDate; }
            set { _startDate = value; OnPropertyChanged(); }
        }

        public DateTime Deadline
        {
            get { return _deadline; }
            set { _deadline = value; OnPropertyChanged(); }
        }

        public int Progress
        {
            get { return _progress; }
            private set { _progress = value; OnPropertyChanged(); }
        }

        public int TasksCount
        {
            get { return _tasksCount; }
            private set { _tasksCount = value; OnPropertyChanged(); }
        }

        public decimal Budget
        {
            get { return _budget; }
            set { _budget = value; OnPropertyChanged(); }
        }


        public Project(
            string name,
            string manager,
            string status,
            string priority,
            DateTime startDate,
            DateTime deadline,
            decimal budget
        )
        {
            Name = name;
            Manager = manager;
            Status = status;
            Priority = priority;
            StartDate = startDate;
            Deadline = deadline;
            Budget = budget;
            Tasks = new ObservableCollection<Task>();
        }

        /// <summary>
        /// Пересчитать прогресс и количество задач на основе списка задач
        /// </summary>
        public void RecalculateProgress()
        {
            TasksCount = Tasks?.Count ?? 0;

            if (Tasks == null || Tasks.Count == 0)
            {
                Progress = 0;
                return;
            }

            int done = 0;
            foreach (Task t in Tasks)
            {
                if (t.Status == "Готова")
                    done++;
            }

            Progress = done * 100 / Tasks.Count;
        }



        /// <summary>
        /// Событие, изменяющее значение объекта
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Обработка изменения свойств
        /// </summary>
        /// <param name="propertyName">Название параметра, которое будем менять (берет по правилу CallerMemberName - забирает название свойства вызываемого</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
