using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Insight.Services;
using Insight.Windows;

namespace Insight.Pages
{
    public partial class CourseAttendancePage : UserControl
    {
        private readonly AttendanceRepository _repository;
        private int _studentId;
        private int _courseId;
        private string _groupName = "BIP2-22";
        public CourseAttendancePage(int studentId, int courseId)
        {
            InitializeComponent();
            _repository = new AttendanceRepository();
            _studentId = studentId;
            _courseId = courseId;

            LoadData();
        }

        private void LoadData()
        {
            var model = _repository.GetAttendanceForGroup(_courseId, _groupName);
            this.DataContext = model;
            AttendanceGrid.Columns.Clear();
            AttendanceGrid.Columns.Add(new DataGridTextColumn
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
            AttendanceGrid.Columns.Add(nameColumn);

            AttendanceGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Total",
                Binding = new Binding("AttendancePercentage"),
                Width = 70,
                MinWidth = 70,
                FontWeight = FontWeights.Bold,
                Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#ffffff"),
                ElementStyle = CreateCellStyle(HorizontalAlignment.Center)
            });
            foreach (var lesson in model.Lessons)
            {
                var col = new DataGridTextColumn
                {
                    Header = lesson.HeaderDisplay,
                    Binding = new Binding($"AttendanceStatuses[{lesson.ScheduleId}]"),
                    Width = 50,
                    ElementStyle = CreateCellStyle(HorizontalAlignment.Center)
                };
                AttendanceGrid.Columns.Add(col);
            }

            AttendanceGrid.ItemsSource = model.Rows;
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

        private void OpenAttendancePage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var attendancePage = new AttendancePage(_studentId);
                var homeWindow = Window.GetWindow(this) as HomeWindow;
                homeWindow?.NavigateToPage(attendancePage, "Attendance");
            }
        }
    }
}
