using Insight.Models;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows.Media;

namespace Insight.Services
{
    public class DashboardRepository
    {
        private string ConnectionString = "Server=localhost;Database=insightdb;Uid=root;Pwd=adminadmin;";

        public DashboardViewModel GetDashboardData(int studentId)
        {
            var model = new DashboardViewModel();

            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();

                    string sqlName = "select first_name, last_name from students where id = @id";
                    using (var cmd = new MySqlCommand(sqlName, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                model.WelcomeMessage = $"Welcome back, {reader["first_name"]} {reader["last_name"]}!";
                            }
                        }
                    }

                    string sqlAvg = @"select avg(score) from (
                        select (sum(grade) / sum(max_grade) * 100) as score
                        from grades where student_id = @id group by course_id
                        ) as T";
                    using (var cmd = new MySqlCommand(sqlAvg, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);
                        var res = cmd.ExecuteScalar();
                        if (res != DBNull.Value && res != null) model.AverageGrade = Convert.ToInt32(res);
                    }

                    string sqlAtt = @"select (count(case when status = 'present' then 1 end) * 100.0 / count(*))
                        from attendance where student_id = @id";
                    using (var cmd = new MySqlCommand(sqlAtt, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);
                        var res = cmd.ExecuteScalar();
                        if (res != DBNull.Value && res != null) model.AttendancePercentage = Convert.ToInt32(res);
                    }

                    var columnSeries = new ColumnSeries
                    {
                        Title = "Grade:",
                        Values = new ChartValues<double>(),
                        DataLabels = true,
                        FontSize = 14,
                        LabelPoint = point => $"{point.Y}",
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
                        Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#622C63")),
                        StrokeThickness = 0,
                        MaxColumnWidth = 80
                    };
                    string sqlChart = @"
                        select c.name, sum(g.grade) as got, sum(g.max_grade) as max
                        from courses c
                        join grades g on c.id = g.course_id
                        where g.student_id = @id
                        group by c.id, c.name";
                    using (var cmd = new MySqlCommand(sqlChart, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string courseName = reader["name"].ToString();
                                double got = Convert.ToDouble(reader["got"]);
                                double max = Convert.ToDouble(reader["max"]);

                                string shortName = courseName;
                                var words = courseName.Split(' ');
                                if (words.Length >= 2)
                                {
                                    shortName = $"{words[0]} {words[1]}";
                                    if (shortName.Length > 12) shortName = words[0];
                                } else if (courseName.Length > 10)
                                {
                                    shortName = courseName.Substring(0, 10) + "..";
                                }
                                int pct = max > 0 ? (int)(got / max * 100) : 0;

                                columnSeries.Values.Add((double)pct);
                                model.CourseLabels.Add(courseName);
                            }
                        }
                    }

                    model.PerformanceSeries.Add(columnSeries);

                    string sqlActivity = @"
                        select g.topic_name, g.grade, g.max_grade, g.date_received, c.name as course_name
                        from grades g
                        join courses c on g.course_id = c.id
                        where g.student_id = @id
                        order by g.date_received desc
                        limit 4";

                    using (var cmd = new MySqlCommand(sqlActivity, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime date = Convert.ToDateTime(reader["date_received"]);
                                int daysDiff = (DateTime.Now - date).Days;
                                string timeAgo = daysDiff == 0 ? "Today" : $"{daysDiff} days ago";

                                model.RecentActivities.Add(new RecentActivityItem
                                {
                                    Title = reader["topic_name"].ToString(),
                                    Description = reader["course_name"].ToString(),
                                    TimeAgo = timeAgo,
                                    Grade = $"{reader["grade"]} / {reader["max_grade"]}"
                                });
                            }
                        }
                    }

                    string sqlNext = @"
                        select s.lesson_date, s.lesson_start_time, s.lesson_end_time, s.lesson_type, s.classroom, c.name
                        from schedule s
                        join courses c on s.course_id = c.id
                        where s.lesson_date >= curdate() - interval 2 month
                        order by s.lesson_date, s.lesson_start_time
                        limit 3";

                    using (var cmd = new MySqlCommand(sqlNext, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime dt = Convert.ToDateTime(reader["lesson_date"]);
                                TimeSpan st = (TimeSpan)reader["lesson_start_time"];
                                TimeSpan et = (TimeSpan)reader["lesson_end_time"];
                                string startTimeFormatted = st.ToString(@"hh\:mm");
                                string endTimeFormatted = et.ToString(@"hh\:mm");
                                DateTime date = Convert.ToDateTime(reader["lesson_date"]);
                                int dayIndex = (int)date.DayOfWeek;

                                model.UpcomingClasses.Add(new ScheduleItemModel
                                {
                                    CourseName = reader["name"].ToString(),
                                    Type = reader["lesson_type"].ToString(),
                                    Classroom = reader["classroom"].ToString(),
                                    Date = dt,
                                    StartTime = startTimeFormatted,
                                    EndTime = endTimeFormatted
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Dashboard Error: {ex.Message}");
                }
            }
            return model;
        }
    }
}
