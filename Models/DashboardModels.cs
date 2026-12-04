using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace Insight.Models
{
    public class DashboardViewModel
    {
        public DashboardViewModel()
        {
            PerformanceXAxis[0].Labels = CourseLabels;
        }

        public string WelcomeMessage { get; set; }
        public int AverageGrade { get; set; }
        public int AttendancePercentage { get; set; }
        public Margin PerformanceDrawMargin { get; } = new Margin(45, 20, 10, 30);
        public ISeries[] PerformanceSeries { get; set; } = Array.Empty<ISeries>();
        public Axis[] PerformanceXAxis { get; } =
        {
            new Axis
            {
                LabelsPaint = new SolidColorPaint(SKColors.Transparent),
                TextSize = 16,
                MinStep = 1,
                SeparatorsPaint = new SolidColorPaint(SKColors.Transparent)
            }
        };
        public Axis[] PerformanceYAxis { get; } =
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 100,
                LabelsPaint = new SolidColorPaint(SKColors.White),
                TextSize = 16,
                MinStep = 25,
                SeparatorsPaint = new SolidColorPaint(new SKColor(255, 255, 255, 32))
                {
                    StrokeThickness = 2
                }
            }
        };
        public List<string> CourseLabels { get; set; } = new List<string>();
        public List<ScheduleItemModel> UpcomingClasses { get; set; } = new List<ScheduleItemModel>();
        public List<RecentActivityItem> RecentActivities { get; set; } = new List<RecentActivityItem>();
    }

    public class RecentActivityItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string TimeAgo { get; set; }
        public string Grade { get; set; }
    }
}
