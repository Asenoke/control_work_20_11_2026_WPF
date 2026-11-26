using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace control_work_20_11_2026_WPF.models
{
    public class Task: INotifyPropertyChanged
    {
        // Поля (приватные)
        private string _title;
        private string _status;


        // Автосвойтсва (публичные)
        public string Title
        {
            get { return _title; }
            set { _title = value; OnPropertyChanged(); }
        }


        public string Status
        {
            get { return _status; }
            set { _status = value; OnPropertyChanged(); }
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
