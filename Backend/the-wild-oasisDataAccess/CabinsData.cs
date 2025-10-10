using Microsoft.Data.SqlClient;
using System.Data;
using Serilog;
using the_wild_oasisDataAccess.DTOs;
using System.Globalization;
using the_wild_oasisDataAccess.DTOs.Booking;
namespace the_wild_oasisDataAccess
{
    public enum SortedBy_Cabin { Name = 1, Price = 2 , Capacity=3 }

    public enum Direction_Cabin { ACS = 1, DESC = 2 }
    public enum Fillter_Cabin { All = 0, WithDiscount = 1, WithoutDiscount = 2}


    public static  class CabinsData
    {

        public static async Task<int> GetCabinsCount()
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetCabinsCount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        await connection.OpenAsync();
                        object? result = await command.ExecuteScalarAsync();
                        if (result != null && int.TryParse(result.ToString(), out int _count))
                            count = _count;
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
            return count;
        }
        public static async Task<int> GetBookingCountByStatus(Fillter_Cabin Fillter)
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetCabinsCountByDiscount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Discount", Convert.ToByte(Fillter));
                    try
                    {
                        await connection.OpenAsync();
                        object? result = await command.ExecuteScalarAsync();
                        if (result != null && int.TryParse(result.ToString(), out int _count))
                            count = _count;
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
            return count;

        }

        public static async Task <CabinDTO?> GetCabinByID(short CabinID)
        {
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetCabinByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CabinID",CabinID);

                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new CabinDTO(
                                    (short)(reader["CabinID"]),
                                    (string)reader["Name"],
                                    Convert.ToByte(reader["MaxCapacity"]),
                                    Convert.ToSingle(reader["RegularPrice"]),
                                    Convert.ToByte(reader["Discount"]),
                                    Convert.ToSingle(reader["PriceAfterDiscount"]),
                                    reader["Description"] != DBNull.Value ? (string)reader["Description"] : null,
                                    reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : null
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
        public static  async Task< short> AddNewCabin(CabinDTO cabin)
        {
          
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewCabin", connection))
                {
                    command.CommandType=CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name",cabin.Name);
                    command.Parameters.AddWithValue("@RegularPrice", cabin.RegularPrice);
                    command.Parameters.AddWithValue("@Discount", cabin.Discount);
                    command.Parameters.AddWithValue("@Description", cabin.Description==null ?DBNull.Value: cabin.Description);
                    command.Parameters.AddWithValue("@MaxCapacity", cabin.MaxCapacity);
                    command.Parameters.AddWithValue("@ImagePath",cabin.ImagePath==null ? DBNull.Value:cabin.ImagePath);

                    SqlParameter parameter = new SqlParameter("id", SqlDbType.Int);
                    parameter.Direction = ParameterDirection.ReturnValue;
                    command.Parameters.Add(parameter);
                    try
                    {
                        await connection.OpenAsync();
                        await command.ExecuteNonQueryAsync();
                        return Convert.ToInt16( parameter.Value);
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
                return -1;
            }
        }

        public static async Task< bool> UpdateCabin(CabinDTO cabin)
        {
            bool isSucceed = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateCabin", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CabinID", cabin.CabinID);
                    command.Parameters.AddWithValue("@Name", cabin.Name);
                    command.Parameters.AddWithValue("@RegularPrice", cabin.RegularPrice);
                    command.Parameters.AddWithValue("@Discount", cabin.Discount);
                    command.Parameters.AddWithValue("@Description", cabin.Description == null ? DBNull.Value : cabin.Description);
                    command.Parameters.AddWithValue("@MaxCapacity", cabin.MaxCapacity);
                    command.Parameters.AddWithValue("@ImagePath", cabin.ImagePath == null ? DBNull.Value : cabin.ImagePath);

                    try
                    {
                       await connection.OpenAsync();
                        isSucceed = await command.ExecuteNonQueryAsync() > 0 ;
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


            return isSucceed;
        }

        public static async Task< bool> DeleteCabin(short CabinID)
        {
            bool isSucceed = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteCabin", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CabinID", CabinID);
                 

                    try
                    {
                        await connection.OpenAsync();
                        isSucceed = await command.ExecuteNonQueryAsync() > 0;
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


            return isSucceed;
        }

        public static async Task< List<CabinDTO>> GetAllCabins()
        {
            List<CabinDTO> CabinsList = new List<CabinDTO>();

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCabins", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {


                        await connection.OpenAsync();
                        using (SqlDataReader reader =await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                
                                CabinsList.Add(new CabinDTO(
                                    (short)(reader["CabinID"]),
                                    (string)reader["Name"],
                                    Convert.ToByte(reader["MaxCapacity"]),
                                    Convert.ToSingle(reader["RegularPrice"]),
                                    Convert.ToByte(reader["Discount"]),
                                         Convert.ToSingle(reader["PriceAfterDiscount"]),
                                    reader["Description"] != DBNull.Value ? (string)reader["Description"] : null,
                                    reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : null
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



            return CabinsList;
        }


        public static async Task<List<CabinDTO>> GetCabins(SortedBy_Cabin sortedBy , Direction_Cabin direction , Fillter_Cabin fillter,
             byte Page, byte NumberOfItemInPage)
        {
            List<CabinDTO> CabinsList = new List<CabinDTO>();

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetCabinByPage", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Discount", Convert.ToByte(fillter));
                    command.Parameters.AddWithValue("@SortBy", Convert.ToByte(sortedBy));
                    command.Parameters.AddWithValue("@Direction", Convert.ToByte(direction));
                    command.Parameters.AddWithValue("@Page", Page);
                    command.Parameters.AddWithValue("@NumberOfItemInPage", NumberOfItemInPage);
                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CabinsList.Add(new CabinDTO(
                                   (short)(reader["CabinID"]),
                                    (string)reader["Name"],
                                    Convert.ToByte(reader["MaxCapacity"]),
                                    Convert.ToSingle(reader["RegularPrice"]),
                                    Convert.ToByte(reader["Discount"]),
                                         Convert.ToSingle(reader["PriceAfterDiscount"]),
                                    reader["Description"] != DBNull.Value ? (string)reader["Description"] : null,
                                    reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : null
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


            return CabinsList;
        }
    }
}
