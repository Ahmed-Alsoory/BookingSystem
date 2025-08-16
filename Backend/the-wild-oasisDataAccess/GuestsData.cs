using Microsoft.Data.SqlClient;
using System.Data;
using the_wild_oasisDataAccess.DTOs;
namespace the_wild_oasisDataAccess
{

    public static class GuestsData
    {

        public static async Task< GuestDTO?> GetGuestByID(int GuestID)
        {
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetGuestByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@GuestID", GuestID);

                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new GuestDTO(
                                    Convert.ToInt32(reader["GuestID"]),
                                    (string)reader["FullName"],
                                    (string)reader["Email"],
                                    (string)reader["NationalID"],
                                    (string)reader["Nationalty"]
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

        public static async Task< int> AddNewGuest( string FullName ,string Email,string NationalID,string Natoinalty)
        {
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewGuest", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FullName", FullName);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@NationalID", NationalID);
                    command.Parameters.AddWithValue("@Natoinalty", Natoinalty);
                    SqlParameter parameter = new SqlParameter("id", SqlDbType.Int);
                    parameter.Direction = ParameterDirection.ReturnValue;
                    command.Parameters.Add(parameter);
                    try
                    {
                        await connection.OpenAsync();
                        await command.ExecuteNonQueryAsync();
                        return Convert.ToInt32(parameter.Value);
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
    }
}
