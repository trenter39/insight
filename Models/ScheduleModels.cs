namespace Insight.Models
{
    public class ScheduleItemModel
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string Type { get; set; }
        public string Classroom {  get; set; }
        public int DayOfWeek { get; set; }
        public int LessonNumber { get; set; }
        public DateTime Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }
}
