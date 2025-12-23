using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Text.RegularExpressions;
using Insight.Models;
using Insight.Services;
using Insight.Windows;

namespace Insight.Pages
{
    public partial class CourseGradesPage : UserControl
    {
        private readonly GradeRepository _repository;
        private int _studentId;
        private int _courseId;
        private string _groupName = "BIP2-22";
        public CourseGradesPage(int studentId, int courseId)
        {
            InitializeComponent();
            _repository = new GradeRepository();
            _studentId = studentId;
            _courseId = courseId;

            LoadData();
        }

        private string GetSafeKey(string topicName)
        {
            return Regex.Replace(topicName, @"[.,\(\))\s&]", "_");
        }

        private void LoadData()
        {
            var model = _repository.GetCourseGradesTable(_courseId, _groupName);

            this.DataContext = model;

            GradesGrid.Columns.Clear();

            GradesGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "#",
                Binding = new Binding("Number"),
                Width = 50,
                MinWidth = 50,
                ElementStyle = CreateCellStyle(HorizontalAlignment.Center)
            });

            var nameColumn = new DataGridTextColumn
            {
                Header = "Student Name",
                Binding = new Binding("StudentName"),
                Width = 250,
                MinWidth = 100
            };

            var leftStyle = new Style(typeof(TextBlock));
            leftStyle.Setters.Add(new Setter(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Left));
            leftStyle.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(4, 0, 0, 0)));
            nameColumn.ElementStyle = leftStyle;

            GradesGrid.Columns.Add(nameColumn);

            GradesGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Total",
                Binding = new Binding("TotalDisplay"),
                Width = 70,
                MinWidth = 70,
                FontWeight = FontWeights.Bold,
                Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#ffffff"),
                ElementStyle = CreateCellStyle(HorizontalAlignment.Center)
            });

            foreach (var topic in model.Topics)
            {
                string safeKey = GetSafeKey(topic.TopicName);
                var col = new DataGridTextColumn
                {
                    Header = topic.HeaderDisplay,
                    Binding = new Binding($"Grades[{safeKey}]") { Mode = BindingMode.OneWay },
                    IsReadOnly = true,
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                    MinWidth = 80,
                    ElementStyle = CreateCellStyle(HorizontalAlignment.Center)
                };
                GradesGrid.Columns.Add(col);
            }

            GradesGrid.ItemsSource = model.Rows;
        }
        private Style CreateCellStyle(HorizontalAlignment alignment, bool isBold = false)
        {
            var style = new Style(typeof(TextBlock));

            style.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));
            style.Setters.Add(new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center));
            style.Setters.Add(new Setter(TextBlock.HorizontalAlignmentProperty, alignment));
            style.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(10, 0, 10, 0)));
            if (isBold)
                style.Setters.Add(new Setter(TextBlock.FontWeightProperty, FontWeights.Bold));
            return style;
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            
            if (sender is DataGridRow row && row.DataContext is StudentGradeRow studentRow)
            {
                int targetStudentId = studentRow.StudentId;
                int currentCourseId = _courseId;
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                if (homeWindow != null) {
                    var detailsPage = new StudentCourseGradesPage(currentCourseId, _studentId, targetStudentId);
                    this.Content = detailsPage;
                }
            }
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
    }
}
