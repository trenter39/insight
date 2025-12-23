using System.Windows;
using System.Windows.Controls;
using Insight.Models;
using Insight.Services;
using Insight.Windows;

namespace Insight.Pages
{
    public partial class CourseOverviewPage : UserControl
    {
        private readonly CourseRepository _repository;
        private int _courseId;
        private int _studentId;
        public CourseOverviewPage(int courseId, int studentId)
        {
            InitializeComponent();

            _repository = new CourseRepository();
            _courseId = courseId;
            _studentId = studentId;

            LoadData();
        }
        private void LoadData() {
            CourseDetailModel courseData = _repository.GetCourseDetails(_courseId, _studentId);

            if(courseData == null)
            {
                courseData = new CourseDetailModel
                {
                    Name = "Course Data Not Found",
                    Description = "Could not load details from the database.",
                    Lecturer = new TeacherModel { LastName = "N/A" },
                    Assistant = new TeacherModel { LastName = "N/A" }
                };
            }

            this.DataContext = courseData;
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var coursesPage = new CoursesPage(_studentId);
                this.Content = coursesPage;
            }
        }
        private void OpenCourseGrades_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var gradesPage = new CourseGradesPage(_studentId, _courseId);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.SilentNavigate("Grades");
                this.Content = gradesPage;
            }
        }
        private void OpenCourseAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var attendancePage = new CourseAttendancePage(_studentId, _courseId);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.SilentNavigate("Attendance");
                this.Content = attendancePage;
            }
        }
    }
}
