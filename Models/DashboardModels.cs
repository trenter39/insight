using LiveCharts;
using LiveCharts.Wpf;

namespace Insight.Models
{
    public class DashboardViewModel
    {
        public string WelcomeMessage { get; set; }
        public int AverageGrade { get; set; }
        public int AttendancePercentage { get; set; }
        public SeriesCollection PerformanceSeries { get; set; } = new SeriesCollection();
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
