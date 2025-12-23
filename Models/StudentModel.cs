namespace Insight.Models
{
    public class StudentModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Group { get; set; }
        public string Faculty { get; set; }
        public string Specialization { get; set; }
        public string StudyYear { get; set; }
        public string CuratorName { get; set; }
        public int AttendancePercentage { get; set; }
        public int AverageGrade { get; set; }
        public List<CourseModel> Courses { get; set; }
        public string FullName => $"{LastName} {FirstName} {MiddleName}";
        public string FacultyDisplay => $"Student of {Faculty}";
    }
}
