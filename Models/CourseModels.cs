namespace Insight.Models
{
    public class CourseModel
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string LecturerShortName { get; set; }
        public int? TotalGrade { get; set; }
        public string AttendancePercentage { get; set; } = "0%";
    }
    public class CourseDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ECTS { get; set; }
        public int TotalHours { get; set; }
        public string AttendancePercentage { get; set; } = "0%";
        public int TotalGrade { get; set; } = 0;
        public TeacherModel Lecturer { get; set; }
        public TeacherModel Assistant { get; set; }
        public bool IsSameTeacher
        {
            get
            {
                if (Lecturer != null && Assistant != null)
                {
                    return Lecturer.Id == Assistant.Id;
                }
                return false;
            }
        }
        public List<GradeModel> Grades { get; set; } = new List<GradeModel>();
    }
}
