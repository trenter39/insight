using System.Windows;
using System.Diagnostics;
using System.Windows.Controls;
using Insight.Services;
using Insight.Windows;

namespace Insight.Pages
{
    public partial class HomePage : UserControl
    {
        private readonly DashboardRepository _repository = new DashboardRepository();
        private int _studentId;
        public HomePage(int studentId)
        {
            InitializeComponent();
            Debug.WriteLine($"HomePage is loaded for Student ID: {studentId}");
            _studentId = studentId;
            LoadData();
        }

        private void LoadData()
        {
            var data = _repository.GetDashboardData(_studentId);
            this.DataContext = data;
        }

        private void OpenGradesPage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var gradesPage = new GradesPage(_studentId);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(gradesPage, "Grades");
            }
        }

        private void OpenAttendancePage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var attendancePage = new AttendancePage(_studentId);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(attendancePage, "Attendance");
            }
        }

        private void OpenSchedulePage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var schedulePage = new SchedulePage(_studentId);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(schedulePage, "Schedule");
            }
        }
    }
}
