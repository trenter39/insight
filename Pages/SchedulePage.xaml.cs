using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Insight.Services;
using Insight.Models;

namespace Insight.Pages
{
    public partial class SchedulePage : UserControl
    {
        private readonly ScheduleRepository _repository;
        private int _currentStudentId;
        private readonly DateTime _week1Start = new DateTime(2026, 08, 04);
        private readonly DateTime _week2Start = new DateTime(2026, 08, 11);
        public SchedulePage(int currentStudentId)
        {
            InitializeComponent();

            _repository = new ScheduleRepository();

            LoadSchedule(_week1Start, "First week");
            _currentStudentId = currentStudentId;
        }

        private void FirstWeek_Click(object sender, RoutedEventArgs e)
        {
            LoadSchedule(_week1Start, "First week");
        }

        private void SecondWeek_Click(object sender, RoutedEventArgs e)
        {
            LoadSchedule(_week2Start, "Second week");
        }

        private void LoadSchedule(DateTime mondayDate, string naming)
        {
            WeekTitle.Text = naming;

            var toRemove = new List<UIElement>();
            foreach(UIElement child in ScheduleGrid.Children)
            {
                if (child is Border b && b.Tag?.ToString() == "DynamicLesson")
                {
                    toRemove.Add(child);
                }
            }
            foreach (var item in toRemove) ScheduleGrid.Children.Remove(item);

            DateTime fridayDate = mondayDate.AddDays(4);
            var lessons = _repository.GetScheduleForWeek(mondayDate, fridayDate);

            for (int day = 1; day <= 5; day++)
            {
                for (int lessonNum = 1; lessonNum <= 6; lessonNum++)
                {
                    var lesson = lessons.FirstOrDefault(l => l.DayOfWeek == day && l.LessonNumber == lessonNum);

                    if (lesson != null) {
                        AddLessonCard(lesson);
                    }
                    else
                    {
                        AddEmptyCard(day, lessonNum);
                    }
                }
            }
        }

        private void AddLessonCard(ScheduleItemModel lesson)
        {
            int colIndex = lesson.DayOfWeek * 2;
            int rowIndex = (lesson.LessonNumber - 1) * 2;

            if (rowIndex < 0 || rowIndex > 10 || colIndex < 2 || colIndex > 10) return;

            var card = new Border
            {
                Background = (Brush)FindResource("BrushAccentDark"),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10),
                Tag = "DynamicLesson"
            };

            var stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

            stack.Children.Add(new TextBlock
            {
                Text = $"{lesson.CourseName}",
                Foreground = (Brush)FindResource("BrushWhite"),
                FontSize = 14,
                Width = 180,
                FontWeight = FontWeights.Bold,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            });
            stack.Children.Add(new TextBlock
            {
                Text = $"({lesson.Type})",
                Foreground = (Brush)FindResource("BrushWhite"),
                FontSize = 14,
                Width = 180,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            });
            stack.Children.Add(new TextBlock
            {
                Text = $"aud. {lesson.Classroom}",
                Foreground = (Brush)FindResource("BrushWhite"),
                FontSize = 14,
                Width = 180,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            });

            card.Child = stack;

            Grid.SetColumn(card, colIndex);
            Grid.SetRow(card, rowIndex);
            ScheduleGrid.Children.Add(card);
        }

        private void AddEmptyCard(int dayOfWeek, int lessonNumber)
        {
            int colIndex = dayOfWeek * 2;
            int rowIndex = (lessonNumber - 1) * 2;

            var card = new Border
            {
                Background = (Brush)FindResource("BrushAccentDark"),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10),
                Tag = "DynamicLesson"
            };

            Grid.SetColumn(card, colIndex);
            Grid.SetRow(card, rowIndex);
            ScheduleGrid.Children.Add(card);
        }
    }
}
