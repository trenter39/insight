using Insight.Models;

namespace Insight.Services
{
    public class ProfileRepository
    {
        private readonly StudentRepository _studentRepo;
        private readonly GradeRepository _gradeRepo;
        private readonly AttendanceRepository _attendanceRepo;
        private readonly CourseRepository _courseRepo;

        public ProfileRepository()
        {
            _studentRepo = new StudentRepository();
            _gradeRepo = new GradeRepository();
            _attendanceRepo = new AttendanceRepository();
            _courseRepo = new CourseRepository();
        }

        public StudentModel GetStudentProfile(int studentId)
        {
            var student = _studentRepo.GetStudentInfo(studentId);
            if (student == null) return null;
            student.AverageGrade = _gradeRepo.GetGlobalAverageGrade(studentId);
            student.AttendancePercentage = _attendanceRepo.GetGlobalAttendancePercentage(studentId);
            student.Courses = _courseRepo.GetStudentCourses(studentId);
            return student;
        }
    }
}
