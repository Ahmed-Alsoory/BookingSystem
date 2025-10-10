
using Microsoft.Data.SqlClient;
using System.Data;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisDataAccess
{
    public static class UserData
    {
        public static async Task<UserDTO> GetUserByUsernameAndPassword(string Username, string Password)
        {
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetUserByUsernameAndPassword", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", Username);
                    command.Parameters.AddWithValue("@Password", Password);

                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserDTO(
                                    Convert.ToInt32(reader["UserID"]),
                                    (string)reader["Username"],
                                    (string)reader["Email"]
                                    );
                            }
                        }
                    }
                    catch (SqlException ex) // التقاط أخطاء SQL Server المحددة
                    {

                        throw new Exception("An error occurred while retrieving bookings from the database.", ex); // رمي استثناء جديد مع InnerException
                    }
                    catch (Exception ex) // التقاط أي استثناءات أخرى
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); // رمي استثناء جديد مع InnerException
                    }

                }
            }



            return null;
        }

        public static async Task<int> AddNewUser(UserDTO user)
        {

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@Password", user.Password);
                  
                    SqlParameter parameter = new SqlParameter("id", SqlDbType.Int);
                    parameter.Direction = ParameterDirection.ReturnValue;
                    command.Parameters.Add(parameter);
                    try
                    {
                        await connection.OpenAsync();
                        await command.ExecuteNonQueryAsync();
                        return Convert.ToInt16(parameter.Value);
                    }
                    catch (SqlException ex) // التقاط أخطاء SQL Server المحددة
                    {

                        throw new Exception("An error occurred while retrieving bookings from the database.", ex); // رمي استثناء جديد مع InnerException
                    }
                    catch (Exception ex) // التقاط أي استثناءات أخرى
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); // رمي استثناء جديد مع InnerException
                    }

                }
        
            }
        }

        public static async Task<bool> ChangePassword(int UserID,string NewPassword)
        {
         
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_ChangePassword", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@NewPassword", NewPassword);
                   

                    SqlParameter parameter = new SqlParameter("id", SqlDbType.Int);
                    parameter.Direction = ParameterDirection.ReturnValue;
                    command.Parameters.Add(parameter);
                    try
                    {
                        await connection.OpenAsync();
                        return await command.ExecuteNonQueryAsync() > 0;
                    
                    }
                    catch (SqlException ex) // التقاط أخطاء SQL Server المحددة
                    {

                        throw new Exception("An error occurred while retrieving bookings from the database.", ex); // رمي استثناء جديد مع InnerException
                    }
                    catch (Exception ex) // التقاط أي استثناءات أخرى
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); // رمي استثناء جديد مع InnerException
                    }

                }

            }



 
        }

        public static async Task<List<UserDTO>> GetAllUser()
        {
            List<UserDTO> UserList = new List<UserDTO>();

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllUsers", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {


                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {

                                UserList.Add(new UserDTO(
                                    Convert.ToInt32( reader["UserID"]),
                                    (string)reader["Username"],
                                    (string)reader["Email"]
                                    ));
                            }
                        }
                    }
                    catch (SqlException ex) // التقاط أخطاء SQL Server المحددة
                    {

                        throw new Exception("An error occurred while retrieving bookings from the database.", ex); // رمي استثناء جديد مع InnerException
                    }
                    catch (Exception ex) // التقاط أي استثناءات أخرى
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); // رمي استثناء جديد مع InnerException
                    }

                }

            }



            return UserList;
        }

        public static async Task<UserDTO?> GetUserByID(int UserID)
        {
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetUserByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", UserID);

                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserDTO(
                                    Convert.ToInt32(reader["UserID"]),
                                     (string)reader["Username"],
                                    (string)reader["Email"]
                                    );
                            }
                        }
                    }
                    catch (SqlException ex) // التقاط أخطاء SQL Server المحددة
                    {

                        throw new Exception("An error occurred while retrieving bookings from the database.", ex); // رمي استثناء جديد مع InnerException
                    }
                    catch (Exception ex) // التقاط أي استثناءات أخرى
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); // رمي استثناء جديد مع InnerException
                    }

                }
            }


            return null;
        }

        public static async Task<bool> IsUserExistByUsername(string Username)
        {
            bool isExist=false;
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_isUserExistByUsername", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", Username);

                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader= await command.ExecuteReaderAsync())
                            isExist = reader.HasRows;
                        
                    }
                    catch (SqlException ex) // التقاط أخطاء SQL Server المحددة
                    {

                        throw new Exception("An error occurred while retrieving bookings from the database.", ex); // رمي استثناء جديد مع InnerException
                    }
                    catch (Exception ex) // التقاط أي استثناءات أخرى
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); // رمي استثناء جديد مع InnerException
                    }

                }
            }

            return isExist;
        }


        public static async Task<bool> IsUserExistByEmail(string Email)
        {
            bool isExist = false;
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_isUserExistByEmail", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Email", Email);

                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                            isExist = reader.HasRows;

                    }
                    catch (SqlException ex) 
                    {

                        throw new Exception("An error occurred while retrieving bookings from the database.", ex); // رمي استثناء جديد مع InnerException
                    }
                    catch (Exception ex) 
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); // رمي استثناء جديد مع InnerException
                    }

                }
            }

            return isExist;
        }
    }
}
