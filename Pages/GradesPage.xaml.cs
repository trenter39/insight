using System.Windows;
using System.Windows.Controls;
using Insight.Models;
using Insight.Services;
using Insight.Windows;

namespace Insight.Pages
{
    public partial class GradesPage : UserControl
    {
        private readonly GradeRepository _repository;
        private int _currentStudentId;

        public List<CourseModel> Courses { get; set; }
        public GradesPage(int studentId)
        {
            InitializeComponent();

            _repository = new GradeRepository();
            _currentStudentId = studentId;

            LoadData();
        }

        private void LoadData()
        {
            Courses = _repository.GetStudentGradesSummary(_currentStudentId);

            this.DataContext = this;
        }

        private void OpenCourseGrades_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CourseModel course)
            {
                var gradesPage = new CourseGradesPage(_currentStudentId, course.Id);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(gradesPage, "Grades");
            }
        }

        private void OpenStudentCourseGrades_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CourseModel course)
            {
                var gradesPage = new StudentCourseGradesPage(course.Id, _currentStudentId, _currentStudentId);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(gradesPage, "Grades");
            }
        }
    }
}
