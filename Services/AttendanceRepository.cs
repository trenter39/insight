using Insight.Models;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace Insight.Services
{
    public class AttendanceRepository : BaseRepository
    {

        public int GetGlobalAttendancePercentage(int studentId)
        {
            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string sql = @"
                    select
                        (count(case when status = 'present' then 1 end) * 100.0 / count(*))
                    from attendance
                    where student_id = @id";

                    using (var cmd = new MySqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);
                        var res = cmd.ExecuteScalar();

                        if (res != DBNull.Value && res != null)
                        {
                            if (double.TryParse(res.ToString(), out double val))
                                return Convert.ToInt32(Math.Round(val));
                        }
                    }
                } catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error fetching global attendance: {ex.Message}");
                }
            }
            return 0;
        }

        public List<CourseModel> GetStudentAttendanceSummary(int studentId)
        {
            var list = new List<CourseModel>();

            using (var connection = new MySqlConnection(ConnectionString)) {
                try
                {
                    connection.Open();

                    string sql = @"
                        select 
                            c.id, c.name, 
                            t.last_name, t.first_name, t.middle_name,
                            (select count(*) from Schedule sch where sch.course_id = c.id) as total_lessons,
                            (select count(*) from Attendance a 
                             join Schedule sch on a.schedule_id = sch.id 
                             where a.student_id = @sid and sch.course_id = c.id and a.status = 'present') as attended_lessons
                        from Courses c
                        join StudentCourses sc on c.id = sc.course_id
                        left join Teachers t on c.lecturer_id = t.id
                        where sc.student_id = @sid";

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
                                string shortName = !string.IsNullOrEmpty(lLast) ? $"{lLast} {lFirst[0]}. {lMid[0]}." : "";

                                int total = Convert.ToInt32(reader["total_lessons"]);
                                int attended = Convert.ToInt32(reader["attended_lessons"]);
                                string pct = "0%";

                                if (total > 0)
                                {
                                    pct = $"{(int)((double)attended / total * 100)}%";
                                }

                                list.Add(new CourseModel
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    CourseName = reader["name"].ToString(),
                                    LecturerShortName = shortName,
                                    AttendancePercentage = pct
                                });
                            }
                        }
                    }
                } catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            return list;
        }

        public CourseAttendanceModel GetAttendanceForGroup(int courseId, string groupName)
        {
            var model = new CourseAttendanceModel { GroupName = groupName };

            using(var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();

                    string sqlCourse = "select name from courses where id = @cid";
                    using (var cmd = new MySqlCommand(sqlCourse, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        object res = cmd.ExecuteScalar();
                        model.CourseName = res?.ToString() ?? "Unknown Course";
                    }

                    string sqlSchedule = @"
                        select id, lesson_date, lesson_number, lesson_type
                        from schedule
                        where course_id = @cid
                        order by lesson_date, lesson_number";
                    using (var cmd = new MySqlCommand(sqlSchedule, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                model.Lessons.Add(new LessonColumn
                                {
                                    ScheduleId = Convert.ToInt32(reader["id"]),
                                    Date = Convert.ToDateTime(reader["lesson_date"]),
                                    LessonNumber = reader["lesson_number"] != DBNull.Value ? Convert.ToInt32(reader["lesson_number"]) : 0,
                                    Type = reader["lesson_type"].ToString()
                                });
                            }
                        }
                    }

                    var rowsMap = new Dictionary<int, StudentAttendanceRow>();

                    string sqlFull = @"
                        select
                            s.id as student_id, s.last_name, s.first_name, s.middle_name,
                            sch.id as schedule_id, a.status
                        from students s
                        cross join schedule sch
                        left join attendance a on s.id = a.student_id and sch.id = a.schedule_id
                        where sch.course_id = @cid and s.group_name = @gname
                        order by s.last_name, s.first_name, sch.lesson_date, sch.lesson_number";

                    using (var cmd = new MySqlCommand(sqlFull, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        cmd.Parameters.AddWithValue("@gname", groupName);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int studentId = Convert.ToInt32(reader["student_id"]);
                                string studentName = $"{reader["last_name"]} {reader["first_name"]} {reader["middle_name"]}";
                                if (!rowsMap.ContainsKey(studentId))
                                {
                                    rowsMap[studentId] = new StudentAttendanceRow
                                    {
                                        StudentName = studentName,
                                        TotalLessons = model.Lessons.Count
                                    };
                                }

                                var row = rowsMap[studentId];
                                int schId = Convert.ToInt32(reader["schedule_id"]);

                                string dbStatus = reader["status"] == DBNull.Value ? null : reader["status"].ToString();
                                string display = "";

                                if (dbStatus == "present") { display = "+"; row.TotalVisits++; }
                                else if (dbStatus == "absent") { display = "-"; }

                                row.AttendanceStatuses[schId] = display;
                            }
                        }
                    }
                    int counter = 1;
                    foreach (var row in rowsMap.Values)
                    {
                        row.Number = counter++;
                        model.Rows.Add(row);
                    }
                } catch (Exception ex)
                {
                    Debug.WriteLine($"Error fetching attendance table: {ex.Message}");
                }
            }
            return model;
        }
    }
}
