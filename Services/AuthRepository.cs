using MySql.Data.MySqlClient;

namespace Insight.Services
{
    public class UserAuthResult
    {
        public int Id { get; set; }
        public string Role { get; set; }
        public int? StudentId { get; set; }
        public bool IsSuccess { get; set; }
    }
    public class AuthRepository
    {
        private string ConnectionString = "Server=localhost;Database=insightdb;Uid=root;Pwd=adminadmin;";

        public UserAuthResult Authenticate(string username, string password)
        {
            var result = new UserAuthResult { IsSuccess = false };

            using (var connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();
                    string sql = "select id, role, student_id from users where username = @u and password = @p";

                    using (var cmd = new MySqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                result.IsSuccess = true;
                                result.Id = Convert.ToInt32(reader["id"]);
                                result.Role = reader["role"].ToString();

                                if (reader["student_id"] != DBNull.Value)
                                {
                                    result.StudentId = Convert.ToInt32(reader["student_id"]);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("DB Error: " + ex.Message);
                }
            }

            return result;
        }
    }
}
