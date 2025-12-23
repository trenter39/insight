using System.Windows;
using System.Windows.Controls;
using Insight.Models;
using Insight.Services;
using Insight.Windows;

namespace Insight.Pages
{
    public partial class ProfilePage : UserControl
    {
        private ProfileRepository _repository;
        private int _currentStudentId;
        public ProfilePage(int studentId)
        {
            InitializeComponent();
            _repository = new ProfileRepository();
            _currentStudentId = studentId;
            LoadData();
        }

        private void LoadData()
        {
            StudentModel profileData = _repository.GetStudentProfile(_currentStudentId);
            this.DataContext = profileData;
        }

        private void OpenCourseGrades_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CourseModel course)
            {
                var gradesPage = new CourseGradesPage(_currentStudentId, course.Id);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.SilentNavigate("Grades");
                this.Content = gradesPage;
            }
        }

        private void ViewCourses_Click(object sender, RoutedEventArgs e)
        {
            var coursesPage = new CoursesPage(_currentStudentId);
            var homeWindow = Window.GetWindow(this) as HomeWindow;
            homeWindow?.NavigateToPage(coursesPage, "Courses");
        }

        private void OpenCourseAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CourseModel course)
            {
                var attendancePage = new CourseAttendancePage(_currentStudentId, course.Id);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.SilentNavigate("Attendance");
                this.Content = attendancePage;
            }
        }
    }
}
