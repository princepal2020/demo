using BlazorDemoWithApi.ApiData.Modal;
using BlazorDemoWithApi.ApiData.RepositoryI;
using Microsoft.Data.SqlClient;

namespace BlazorDemoWithApi.ApiData.Repository
{
    public class UserRepo : IUserRepo
    {
        private readonly IConnectionRepository _configuration;
        private string _connectionString = "";
        public UserRepo(IConnectionRepository connection)
        {
            _configuration = connection;

        }
        public async Task InitializeAsync()
        {
            _connectionString = await _configuration.GetConnectionIdAsync();
        }
        public async Task<List<MdlUser>> UserListansc()
        {
            List<MdlUser> users = new List<MdlUser>();
            try
            {
                if (string.IsNullOrEmpty(_connectionString))
                    await InitializeAsync();

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    string query = @"SELECT * FROM Employees";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                MdlUser mdlUser = new MdlUser();
                                mdlUser.Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0;
                                mdlUser.FullName = reader["FullName"]?.ToString();
                                mdlUser.Email = reader["Email"]?.ToString();
                                mdlUser.Phone = reader["Phone"]?.ToString();
                                mdlUser.Department = reader["Department"]?.ToString();
                                mdlUser.HireDate = Convert.ToDateTime(reader["HireDate"]);
                                users.Add(mdlUser);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log your exception here
                throw; // rethrow so the caller sees the error
            }

            return users;
        }

        public async Task<int> Userlogin(string username)
        {
            if (string.IsNullOrEmpty(_connectionString))
                await InitializeAsync();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT COUNT(1) FROM Employees WHERE FullName = @FullName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", username);
                    var result = await cmd.ExecuteScalarAsync();
                    int count = Convert.ToInt32(result);

                    return count > 0 ? 1 : 0;
                }
            }
        }
        public async Task<bool> Usermodifyansc(MdlUser mdlUser)
        {
            try
            {
                if (string.IsNullOrEmpty(_connectionString))
                    await InitializeAsync();
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Employees SET FullName = @FullName,Email = @Email,Phone = @Phone,Department = @Department,HireDate = @HireDate WHERE Id = @Id"; // assuming you identify the row by Id

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                       
                        cmd.Parameters.AddWithValue("@Id", mdlUser.Id);
                        cmd.Parameters.AddWithValue("@FullName", mdlUser.FullName);
                        cmd.Parameters.AddWithValue("@Email", mdlUser.Email);
                        cmd.Parameters.AddWithValue("@Phone", mdlUser.Phone);
                        cmd.Parameters.AddWithValue("@Department", mdlUser.Department);
                        cmd.Parameters.AddWithValue("@HireDate", mdlUser.HireDate);
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected > 0; // Returns true if insert succeeded
                    }
                }
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UserRegisteransc(MdlUser mdlUser)
        {
            try
            {
                if (string.IsNullOrEmpty(_connectionString))
                    await InitializeAsync();
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                    INSERT INTO Employees (FullName, Email, Phone, Department, HireDate)
                    VALUES (@FullName, @Email, @Phone, @Department, @HireDate)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", mdlUser.FullName);
                        cmd.Parameters.AddWithValue("@Email", mdlUser.Email);
                        cmd.Parameters.AddWithValue("@Phone", mdlUser.Phone);
                        cmd.Parameters.AddWithValue("@Department", mdlUser.Department);
                        cmd.Parameters.AddWithValue("@HireDate", mdlUser.HireDate);
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected > 0; // Returns true if insert succeeded
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                if (string.IsNullOrEmpty(_connectionString))
                    await InitializeAsync();
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    string query = @"DELETE FROM Employees WHERE ID=" + id;
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        int i = await cmd.ExecuteNonQueryAsync();
                        return i > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
