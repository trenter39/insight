using System.Windows;
using System.Windows.Controls;
using Insight.Models;
using Insight.Services;
using Insight.Windows;

namespace Insight.Pages
{
    public partial class CoursesPage : UserControl
    {
        private CourseRepository _repository;
        private int _studentId;
        public CoursesPage(int studentId)
        {
            InitializeComponent();
            _repository = new CourseRepository();
            _studentId = studentId;

            LoadData();
        }

        private void LoadData()
        {
            var courses = _repository.GetStudentCourses(_studentId);
            this.DataContext = new {Courses = courses};
        }

        private void OpenCourseInfo_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CourseModel course)
            {
                var infoPage = new CourseOverviewPage(course.Id, _studentId);
                this.Content = infoPage;
            }
        }

        private void OpenCourseGrades_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CourseModel course)
            {
                var gradesPage = new CourseGradesPage(_studentId, course.Id);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(gradesPage, "Grades");
            }
        }

        private void OpenCourseAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CourseModel course)
            {
                var attendancePage = new CourseAttendancePage(_studentId, course.Id);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(attendancePage, "Attendance");
            }
        }
    }
}
