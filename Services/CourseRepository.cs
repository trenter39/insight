using Insight.Models;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace Insight.Services
{
    public class CourseRepository
    {
        private string ConnectionString = "Server=localhost;Database=insightdb;Uid=root;Pwd=adminadmin;";

        public List<CourseModel> GetStudentCourses(int studentId)
        {
            var list = new List<CourseModel>();
            using (var connection = new MySqlConnection(ConnectionString))
            {
                connection.Open();
                string sql = @"
                    select c.id, c.name, t.last_name, t.first_name, t.middle_name
                    from courses c
                    join studentcourses sc on c.id = sc.course_id
                    left join teachers t on c.lecturer_id = t.id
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

                            list.Add(new CourseModel
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                CourseName = reader["name"].ToString(),
                                LecturerShortName = shortName
                            });
                        }
                    }
                }
                return list;
            }
        }
        public CourseDetailModel GetCourseDetails(int courseId, int studentId) {
            var course = new CourseDetailModel();
            course.Grades = new List<GradeModel>();

            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();

                    string sqlCourse = @"
                        select
                            c.name, c.description, c.ects, c.total_hours,

                            l.id as l_id, l.last_name as l_last, l.first_name as l_first, l.middle_name as l_mid, l.department as l_dept, l.academic_rank as l_rank,
                            a.id as a_id, a.last_name as a_last, a.first_name as a_first, a.middle_name as a_mid, a.department as a_dept, a.academic_rank as a_rank,

                            (select coalesce(sum(g.grade), 0) from grades g where g.course_id = c.id and g.student_id = @sid) as total_score,
                            (select count(*) from schedule sch where sch.course_id = c.id) as total_lessons,
                            (select count(*) from attendance att
                            join schedule sch on att.schedule_id = sch.id
                            where att.student_id = @sid and sch.course_id = c.id and att.status = 'present') as attended_lessons
                        from courses c
                        left join teachers l on c.lecturer_id = l.id
                        left join teachers a on c.assistant_id = a.id
                        where c.id = @cid";

                    using (var cmd = new MySqlCommand(sqlCourse, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        cmd.Parameters.AddWithValue("@sid", studentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                course.Id = courseId;
                                course.Name = reader["name"].ToString();
                                course.Description = reader["description"].ToString();
                                course.ECTS = Convert.ToInt32(reader["ects"]);
                                course.TotalHours = Convert.ToInt32(reader["total_hours"]);

                                course.TotalGrade = Convert.ToInt32(reader["total_score"]);

                                int totalL = Convert.ToInt32(reader["total_lessons"]);
                                int visitedL = Convert.ToInt32(reader["attended_lessons"]);
                                if (totalL > 0)
                                {
                                    course.AttendancePercentage = $"{(int)((double)visitedL / totalL * 100)}%";
                                } else
                                {
                                    course.AttendancePercentage = "0%";
                                }

                                if (reader["l_last"] != DBNull.Value)
                                {
                                    course.Lecturer = new TeacherModel
                                    {
                                        Id = Convert.ToInt32(reader["l_id"]),
                                        LastName = reader["l_last"].ToString(),
                                        FirstName = reader["l_first"].ToString(),
                                        MiddleName = reader["l_mid"].ToString(),
                                        AcademicRank = reader["l_rank"].ToString(),
                                        Department = reader["l_dept"].ToString()
                                    };
                                }

                                if (reader["a_last"] != DBNull.Value)
                                {
                                    course.Assistant = new TeacherModel
                                    {
                                        Id = Convert.ToInt32(reader["a_id"]),
                                        LastName = reader["a_last"].ToString(),
                                        FirstName = reader["a_first"].ToString(),
                                        MiddleName = reader["a_mid"].ToString(),
                                        AcademicRank = reader["a_rank"].ToString(),
                                        Department = reader["a_dept"].ToString()
                                    };
                                } else
                                {
                                    course.Assistant = null;
                                }
                            }
                        }
                    }

                    string sqlGrades = @"
                        select topic_name, grade, max_grade, date_received
                        from grades
                        where course_id = @cid and student_id = @sid
                        order by date_received desc";
                    using (var cmd = new MySqlCommand(sqlGrades, connection))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseId);
                        cmd.Parameters.AddWithValue("@sid", studentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                course.Grades.Add(new GradeModel
                                {
                                    TopicName = reader["topic_name"].ToString(),
                                    Score = Convert.ToInt32(reader["grade"]),
                                    MaxScore = Convert.ToInt32(reader["max_grade"]),
                                    DateReceived = Convert.ToDateTime(reader["date_received"])
                                });
                            }
                        }
                    }
                } catch (Exception ex)
                {
                    Debug.WriteLine($"Error fetching course details: {ex.Message}");
                    return null;
                }
            }
            return course;
        }
    }
}
