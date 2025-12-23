namespace Insight.Models
{
    public class GradeModel
    {
        public string TopicName { get; set; }
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public System.DateTime DateReceived { get; set; }

        public string ScoreDisplay => $"{Score} / {MaxScore}";
        public string DateDisplay => DateReceived == System.DateTime.MinValue ? "" : DateReceived.ToString("dd.MM.yyyy");
    }
    public class GradeColumn
    {
        public string TopicName { get; set; }
        public int MaxPoints { get; set; }
        public string HeaderDisplay
        {
            get
            {
                string name = TopicName ?? "";

                var prefixes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    { "Topic", "T" },
                    { "Lab", "L" },
                    { "Theme", "Th" }
                };
                foreach (var p in prefixes)
                {
                    if (name.StartsWith(p.Key, StringComparison.OrdinalIgnoreCase))
                    {
                        var parts = name.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            string numberRaw = parts[1].TrimEnd('.');
                            if (int.TryParse(numberRaw, out int num))
                            {
                                string rest = parts.Length == 3 ? parts[2] : "";
                                name = $"{p.Value}{num}. {rest}".Trim();
                            }
                        }
                        break;
                    }
                }

                if (name.Length > 20)
                {
                    name = name.Substring(0, 19) + "...";
                }

                return $"{name}\n(Max: {MaxPoints})";
            }
        }
    }

    public class StudentGradeRow
    {
        public int StudentId { get; set; }
        public int Number {  get; set; }
        public string StudentName { get; set; }
        public Dictionary<string, int> Grades { get; set; } = new Dictionary<string, int>();
        public int TotalScore { get; set; }
        public int MaxTotalScore { get; set; }
        public string TotalDisplay => $"{TotalScore}";
    }

    public class StudentCourseGradesViewModel
    {
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public List<GradeModel> Grades { get; set; } = new List<GradeModel>();
        public int TotalScore { get; set; }
        public int MaxScore { get; set; }
        public string TotalDisplay => $"{TotalScore}";
    }

    public class CourseGradesViewModel
    {
        public string CourseName { get; set; }
        public string GroupName { get; set; }
        public List<GradeColumn> Topics { get; set; } = new List<GradeColumn>();
        public List<StudentGradeRow> Rows { get; set; } = new List<StudentGradeRow>();
    }
}
