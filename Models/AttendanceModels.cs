namespace Insight.Models
{
    public class LessonColumn
    {
        public int ScheduleId { get; set; }
        public DateTime Date { get; set; }
        public int LessonNumber { get; set; }
        public string Type { get; set; }

        public string HeaderDisplay {
            get
            {
                if (string.IsNullOrEmpty(Type)) return $"{Date:dd.MM} ({LessonNumber})";
                string shortType = Type.Length > 4 ? Type.Substring(0, 4) : Type;
                return $"{Date:dd.MM} {shortType}({LessonNumber})";
            }
        }
    }

    public class StudentAttendanceRow
    {
        public int Number { get; set; }
        public string StudentName { get; set; }
        public Dictionary<int, string> AttendanceStatuses { get; set; } = new Dictionary<int, string>();
        public int TotalVisits { get; set; }
        public int TotalLessons { get; set; }
        public string AttendancePercentage => TotalLessons == 0 ? "0%" : $"{(double)TotalVisits / TotalLessons * 100:F0}%";
    }

    public class CourseAttendanceModel
    {
        public string CourseName { get; set; }
        public string GroupName { get; set; }
        public List<LessonColumn> Lessons { get; set; } = new List<LessonColumn>();
        public List<StudentAttendanceRow> Rows { get; set; } = new List<StudentAttendanceRow>();
    }
}
