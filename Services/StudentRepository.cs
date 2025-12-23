using Insight.Models;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace Insight.Services
{
    public class StudentRepository
    {
        private string ConnectionString = "Server=localhost;Database=insightdb;Uid=root;Pwd=adminadmin;";
        public StudentModel GetStudentInfo(int studentId)
        {
            StudentModel student = null;

            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"
                        select s.id, s.first_name, s.last_name, s.middle_name,
                        s.specialty, s.study_year, s.degree, s.group_name, s.faculty,
                        t.last_name as cur_last, t.first_name as cur_first, t.middle_name as cur_mid
                        from students s
                        left join teachers t on s.curator_teacher_id = t.id
                        where s.id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                student = new StudentModel
                                {
                                    Id = reader.GetInt32("id"),
                                    FirstName = reader.GetString("first_name"),
                                    LastName = reader.GetString("last_name"),
                                    MiddleName = reader.GetString("middle_name"),
                                    Group = reader.GetString("group_name"),
                                    Faculty = reader.GetString("faculty"),

                                    Specialization = reader.GetString("specialty"),
                                    StudyYear = $"{reader["study_year"]}th year of {reader["degree"]}"
                                };

                                string cLast = reader.GetString("cur_last");
                                if (!string.IsNullOrEmpty(cLast))
                                {
                                    string cFirst = reader.GetString("cur_first");
                                    string cMid = reader.GetString("cur_mid");
                                    student.CuratorName = $"{cLast} {cFirst} {cMid}".Trim();
                                } else
                                {
                                    student.CuratorName = "Not assigned";
                                }
                            }
                        }
                    }
                } catch (Exception ex)
                {
                    Debug.WriteLine($"DB error loading student profile: {ex.Message}");
                }
            }
            return student;
        }
    }
}
