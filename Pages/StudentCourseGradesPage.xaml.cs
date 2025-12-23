using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Insight.Models;
using Insight.Services;
using Insight.Windows;

namespace Insight.Pages
{
    public partial class StudentCourseGradesPage : UserControl
    {
        private readonly GradeRepository _repository;
        private int _courseId;
        private int _studentId;
        private int _targetStudentId;
        public StudentCourseGradesPage(int courseId, int studentId, int targetStudentId)
        {
            InitializeComponent();
            _repository = new GradeRepository();
            _courseId = courseId;
            _studentId = studentId;
            _targetStudentId = targetStudentId;

            LoadData();
        }

        private void LoadData()
        {
            var model = _repository.GetStudentGradesForCourse(_courseId, _targetStudentId);

            var totalRow = new GradeModel
            {
                TopicName = "Total",
                Score = model.TotalScore,
                MaxScore = model.MaxScore
            };

            model.Grades.Add(totalRow);

            this.DataContext = model;

            CourseGradesGrid.Columns.Clear();

            var topicColumn = new DataGridTextColumn
            {
                Header = "Topic / Assignment",
                Binding = new Binding("TopicName"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                ElementStyle = CreateCellStyle(HorizontalAlignment.Left)
            };
            CourseGradesGrid.Columns.Add(topicColumn);

            var dateColumn = new DataGridTextColumn
            {
                Header = "Grade Received",
                Binding = new Binding("DateDisplay"),
                Width = 150,
                ElementStyle = CreateCellStyle(HorizontalAlignment.Center)
            };
            CourseGradesGrid.Columns.Add(dateColumn);

            var scoreColumn = new DataGridTextColumn
            {
                Header = "Score",
                Binding = new Binding("ScoreDisplay"),
                Width = 120,
                ElementStyle = CreateCellStyle(HorizontalAlignment.Center)
            };
            CourseGradesGrid.Columns.Add(scoreColumn);

            CourseGradesGrid.ItemsSource = model.Grades;
        }

        private Style CreateCellStyle(HorizontalAlignment alignment, bool isBold = false)
        {
            var style = new Style(typeof(TextBlock));

            style.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));
            style.Setters.Add(new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center));
            style.Setters.Add(new Setter(TextBlock.HorizontalAlignmentProperty, alignment));
            style.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(10, 0, 10, 0)));

            var dateTrigger = new DataTrigger
            {
                Binding = new Binding("TopicName"),
                Value = "Total"
            };
            if (isBold)
                style.Setters.Add(new Setter(TextBlock.FontWeightProperty, FontWeights.Bold));
            return style;
        }

        private void OpenCourseGrades_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                if (homeWindow != null)
                {
                    var gradesPage = new CourseGradesPage(_studentId, _courseId);
                    homeWindow?.NavigateToPage(gradesPage, "Grades");
                }
            }
        }
    }
}
