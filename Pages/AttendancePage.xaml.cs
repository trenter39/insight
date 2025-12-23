using System.Windows;
using System.Windows.Controls;
using Insight.Models;
using Insight.Services;
using Insight.Windows;


namespace Insight.Pages
{
    public partial class AttendancePage : UserControl
    {
        private AttendanceRepository _repository;
        private int _currentStudentId;

        public List<CourseModel> Courses { get; set; }
        public AttendancePage(int studentId)
        {
            InitializeComponent();
            _repository = new AttendanceRepository();
            _currentStudentId = studentId;

            LoadData();
        }

        private void LoadData()
        {
            Courses = _repository.GetStudentAttendanceSummary(_currentStudentId);

            this.DataContext = this;
        }

        private void OpenCourseAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CourseModel course)
            {
                var attendancePage = new CourseAttendancePage(_currentStudentId, course.Id);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(attendancePage, "Attendance");
            }
        }
    }
}
