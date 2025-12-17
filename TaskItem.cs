using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeeklyPlanner
{
    internal class TaskItem
    {
        public string Title { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Description { get; set; }
        public bool Completed { get; set; }

        // DataGridView üçün istifadə olunur
        public string DisplayTime => $"{StartTime.ToString(@"hh\:mm")} - {EndTime.ToString(@"hh\:mm")}";
        public string StatusText => Completed ? "Completed" : "Pending";
    }
}
