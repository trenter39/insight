using Insight.Models;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace Insight.Services
{
    class ScheduleRepository
    {
        private string ConnectionString = "Server=localhost;Database=insightdb;Uid=root;Pwd=adminadmin;";

        public List<ScheduleItemModel> GetScheduleForWeek(DateTime startDate, DateTime endDate)
        {
            var list = new List<ScheduleItemModel>();
            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string sql = @"
                        select s.id, s.lesson_date, s.lesson_number, s.lesson_type, s.classroom, c.name
                        from schedule s
                        join courses c on s.course_id = c.id
                        where s.lesson_date >= @start and s.lesson_date <= @end";

                    using (var cmd = new MySqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@start", startDate);
                        cmd.Parameters.AddWithValue("@end", endDate);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime date = Convert.ToDateTime(reader["lesson_date"]);
                                int dayIndex = (int)date.DayOfWeek;

                                list.Add(new ScheduleItemModel
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    CourseName = reader["name"].ToString(),
                                    Type = reader["lesson_type"].ToString(),
                                    Classroom = reader["classroom"].ToString(),
                                    LessonNumber = Convert.ToInt32(reader["lesson_number"]),
                                    DayOfWeek = dayIndex,
                                    Date = date
                                });
                            }
                        }
                    }
                }
                catch (Exception ex) {
                    Debug.WriteLine($"Error loading schedule: {ex.Message}");
                }
            }
            return list;
        }
    }
}
