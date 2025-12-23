using Insight.Models;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Insight.Services
{
    public class GradeRepository
    {
        private string ConnectionString = "Server=localhost;Database=insightdb;Uid=root;Pwd=adminadmin;";

        private string GetSafeKey(string topicName)
        {
            return Regex.Replace(topicName, @"[.,\(\))\s&]", "_");
        }

        public int GetGlobalAverageGrade(int studentId)
        {
            using (var connection = new MySqlConnection(ConnectionString))
            {
                connection.Open();
                string sql = @"
                    select
                        avg(course_score)
                    from (
                        select (sum(grade) / sum(max_grade) * 100) as course_score
                        from grades
                        where student_id = @id
                        group by course_id
                    ) as course_averages";

                using (var cmd = new MySqlCommand(sql, connection))
                {
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);
                        var res = cmd.ExecuteScalar();
                        if (res != DBNull.Value && res != null)
                        {
                            return Convert.ToInt32(Math.Round(Convert.ToDouble(res)));
                        }
                    }
                }
            }
            return 0;
        }
        public List<CourseModel> GetStudentGradesSummary(int studentId)
        {
            var list = new List<CourseModel>();

            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string sql = @"
                        select
                            c.id, c.name,
                            t.last_name, t.first_name, t.middle_name,
                            coalesce(sum(g.grade), 0) as total_score
                        from courses c
                        join studentcourses sc on c.id = sc.course_id
                        left join teachers t on c.lecturer_id = t.id
                        left join grades g on c.id = g.course_id and g.student_id = @sid
                        where sc.student_id = @sid
                        group by c.id, c.name, t.last_name, t.first_name, t.middle_name";

                    using (var cmd = new MySqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@sid", studentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string lLast = reader["last_name"]?.ToString() ?? "";
                                string lFirst = reader["first_name"]?.ToString() ?? "";
                                string lMid = reader["middle_name"]?.ToString() ?? "";

                                string shortName = "";
                                if (!string.IsNullOrEmpty(lLast))
                                {
                                    string f = string.IsNullOrEmpty(lFirst) ? "" : $"{lFirst[0]}";
                                    string m = string.IsNullOrEmpty(lMid) ? "" : $"{lMid[0]}";
                                    shortName = $"{lLast} {f}. {m}.".Trim();
                                }

                                list.Add(new CourseModel
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    CourseName = reader["name"].ToString(),
                                    LecturerShortName = shortName,
                                    TotalGrade = Convert.ToInt32(reader["total_score"])
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error fetching grades summary: {ex.Message}");
                }
            }
            return list;
        }

        public CourseGradesViewModel GetCourseGradesTable(int courseId, string groupName)
        {
            var model = new CourseGradesViewModel { GroupName = groupName };

            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();

                    string sqlCourse = "select name from courses where id = @cid";
                    using (var cmd = new MySqlCommand(sqlCourse, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        model.CourseName = cmd.ExecuteScalar()?.ToString();
                    }

                    string sqlTopics = @"
                        select distinct topic_name, max_grade, date_received
                        from grades
                        where course_id = @cid
                        order by date_received asc";

                    using (var cmd = new MySqlCommand(sqlTopics, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                model.Topics.Add(new GradeColumn
                                {
                                    TopicName = reader["topic_name"].ToString(),
                                    MaxPoints = Convert.ToInt32(reader["max_grade"])
                                });
                            }
                        }
                    }

                    var rowsMap = new Dictionary<int, StudentGradeRow>();

                    int semesterMax = 0;
                    foreach (var t in model.Topics) semesterMax += t.MaxPoints;

                    string sqlData = @"
                    select
                        s.id as student_id, s.last_name, s.first_name, s.middle_name,
                        g.topic_name, g.grade
                    from students s
                    left join grades g on s.id = g.student_id and g.course_id = @cid
                    where s.group_name = @grp
                    order by s.last_name, s.first_name";

                    using (var cmd = new MySqlCommand(sqlData, connection))
                    {
                        cmd.Parameters.AddWithValue("@grp", groupName);
                        cmd.Parameters.AddWithValue("@cid", courseId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            int counter = 1;
                            while (reader.Read())
                            {
                                int sId = Convert.ToInt32(reader["student_id"]);

                                if (!rowsMap.ContainsKey(sId))
                                {
                                    string mName = reader["middle_name"]?.ToString() ?? "";
                                    string fullName = $"{reader["last_name"]} {reader["first_name"]} {mName}".Trim();

                                    rowsMap[sId] = new StudentGradeRow
                                    {
                                        StudentId = sId,
                                        Number = 0,
                                        StudentName = fullName,
                                        MaxTotalScore = semesterMax
                                    };
                                }

                                var row = rowsMap[sId];

                                if (reader["topic_name"] != DBNull.Value)
                                {
                                    string topic = reader["topic_name"].ToString();
                                    int grade = Convert.ToInt32(reader["grade"]);

                                    string safeKey = GetSafeKey(topic);

                                    row.Grades[safeKey] = grade;
                                    row.TotalScore += grade;
                                } 
                            }
                        }
                    }

                    int i = 1;
                    foreach (var kvp in rowsMap)
                    {
                        kvp.Value.Number = i++;
                        model.Rows.Add(kvp.Value);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error fetching grade table: {ex.Message}");
                }
            }
            return model;
        }

        public StudentCourseGradesViewModel GetStudentGradesForCourse(int courseId, int studentId)
        {
            var model = new StudentCourseGradesViewModel();

            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();

                    string sqlInfo = @"
                        select
                            c.name as course_name,
                            s.last_name, s.first_name, s.middle_name
                        from courses c, students s
                        where c.id = @cid and s.id = @sid";

                    using (var cmd = new MySqlCommand(sqlInfo, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        cmd.Parameters.AddWithValue("@sid", studentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                model.CourseName = reader["course_name"].ToString();
                                string mName = reader["middle_name"]?.ToString() ?? "";
                                model.StudentName = $"{reader["last_name"]} {reader["first_name"]} {mName}".Trim();
                            }
                        }
                    }

                    string sqlGrades = @"
                        select topic_name, grade, max_grade, date_received
                        from grades
                        where course_id = @cid and student_id = @sid
                        order by date_received asc";

                    using (var cmd = new MySqlCommand(sqlGrades, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        cmd.Parameters.AddWithValue("@sid", studentId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int grade = Convert.ToInt32(reader["grade"]);
                                int max = Convert.ToInt32(reader["max_grade"]);

                                model.Grades.Add(new GradeModel
                                {
                                    TopicName = reader["topic_name"].ToString(),
                                    Score = grade,
                                    MaxScore = max,
                                    DateReceived = Convert.ToDateTime(reader["date_received"])
                                });

                                model.TotalScore += grade;
                                model.MaxScore += max;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error fetching student grades details: {ex.Message}");
                }
            }
            return model;
        }
    }
}
