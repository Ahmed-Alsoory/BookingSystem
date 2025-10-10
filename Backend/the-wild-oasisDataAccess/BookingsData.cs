using Microsoft.Data.SqlClient;
using System.Data;
using Serilog;
using the_wild_oasisDataAccess.DTOs.Booking;


namespace the_wild_oasisDataAccess
{

    public enum SortedBy_Booking { StartDate = 1, TotalPrice = 2 }

    public enum Direction_Booking { ACS = 1, DESC = 2 }
    public enum Filter_Booking { All = 0, Checked_out = 1, Checked_in = 2, Unconfirmed = 3 }
    public enum Status_Booking { Checked_out = 1, Checked_in = 2, Unconfirmed = 3 , Confirmed = 4 , Canceled = 5 }
  
    public static class BookingsData
    {

        public static async Task< List<BookingPrimaryDTO>> GetAllBooking()
        {
            List<BookingPrimaryDTO> bookingShowDTOs = new List<BookingPrimaryDTO>();

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetPrimaryDataForBookings", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {
                       await connection.OpenAsync();
                        using (SqlDataReader reader =await command.ExecuteReaderAsync())
                        {
                            while ( await reader.ReadAsync())
                            {
                                bookingShowDTOs.Add(new BookingPrimaryDTO(
                                    Convert.ToInt32(reader["BookingID"]),
                                    Convert.ToDateTime(reader["StartDate"]),
                                    Convert.ToDateTime(reader["EndDate"]),
                                    Convert.ToByte(reader["Status"]),
                                    (string)reader["CabinName"],
                                    (string)reader["GuestName"],
                                    (string)reader["GuestEmail"],
                                    Convert.ToSingle(reader["Amount"])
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




            return bookingShowDTOs;
        }

        public static async Task< List<BookingPrimaryDTO>> GetBooking(Filter_Booking Filter, SortedBy_Booking SortBy, Direction_Booking Direction, byte Page, byte NumberOfItemInPage)
        {
            List<BookingPrimaryDTO> bookingShowDTOs = new List<BookingPrimaryDTO>();

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetBooking", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Filter", Convert.ToByte(Filter));
                    command.Parameters.AddWithValue("@SortBy",Convert.ToByte(SortBy));
                    command.Parameters.AddWithValue("@Direction",Convert.ToByte(Direction));
                    command.Parameters.AddWithValue("@Page", Page);
                    command.Parameters.AddWithValue("@NumberOfItemInPage", NumberOfItemInPage);
                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader =await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                bookingShowDTOs.Add(new BookingPrimaryDTO(
                                    Convert.ToInt32(reader["BookingID"]),
                                    Convert.ToDateTime(reader["StartDate"]),
                                    Convert.ToDateTime(reader["EndDate"]),
                                    Convert.ToByte(reader["Status"]),
                                    (string)reader["CabinName"],
                                    (string)reader["GuestName"],
                                    (string)reader["GuestEmail"],
                                    Convert.ToSingle(reader["Amount"])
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


            return bookingShowDTOs;
        }

        public static async Task< int> GetBookingCount()
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetBookingCount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        await connection.OpenAsync();
                        object? result =await command.ExecuteScalarAsync();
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

        public static async Task< int> GetBookingCountByStatus(Filter_Booking Filter)
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetBookingCountByStatus", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Status",Convert.ToByte(Filter));
                    try
                    {
                        await connection.OpenAsync();
                        object? result =await command.ExecuteScalarAsync();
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

        public static async Task< BookingDeatilsDTO?> GetBookingDeatils(int BookingID)
        {

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetBookingDeatils", connection)) 
                {
                    command.CommandType= CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BookingID", BookingID);

                    try
                    {
                        await connection.OpenAsync ();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if(await reader.ReadAsync())
                            {
                                return new BookingDeatilsDTO(
                                    (string)reader["NationalID"],
                                    Convert.ToByte(reader["NumberOfGuests"]),
                                    reader["Observations"] != DBNull.Value ? (string)reader["Observation"] : null,
                                    Convert.ToSingle(reader["CabinPriceForDay"]),
                                    Convert.ToSingle(reader["CabinPrice"]),
                                    reader["MealPrice"] != DBNull.Value ? Convert.ToSingle(reader["MealPrice"]) : null,
                                    Convert.ToBoolean(reader["IsPaid"]),
                                    Convert.ToDateTime(reader["CreatedAt"])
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

        public static async Task< bool> DeleteBooking(int BookingID)
        {
            bool isSucceed = false;

            using (SqlConnection connection = new SqlConnection( DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteBooking", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BookingID", BookingID);

                    try
                    {
                        await connection.OpenAsync();
                        isSucceed = await command.ExecuteNonQueryAsync()>0;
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

        public static async Task< int> AddNewBooking(BookingAddDTO Booking)
        {


            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewBooking", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@GuestFullName", Booking.Guest.FullName);
                    command.Parameters.AddWithValue("@GuestEmail", Booking.Guest.Email);
                    command.Parameters.AddWithValue("@NationalID", Booking.Guest.NationalID);
                    command.Parameters.AddWithValue("@Nationalty", Booking.Guest.Nationalty);

                    command.Parameters.AddWithValue("@PaymentCabinPrice", Booking.Payment.CabinPrice);
                    command.Parameters.AddWithValue("@PaymentMealPrice", Booking.Payment.MealPrice);
                    command.Parameters.AddWithValue("@PaymentIsPaid", Booking.Payment.IsPaid);
                    command.Parameters.AddWithValue("@PaymentMethod", Booking.Payment.PaymentMethod);

                    command.Parameters.AddWithValue("@BookingMeal", Booking.MealNumber);
                    command.Parameters.AddWithValue("@CreatedByUser", Booking.CreatedByUserID);
                    command.Parameters.AddWithValue("@BookingStartDate", Booking.StartDate);
                    command.Parameters.AddWithValue("@BookingEndDate", Booking.EndDate);
                    command.Parameters.AddWithValue("@BookingNumberOfGuests", Booking.NumberOfGuests);
                    command.Parameters.AddWithValue("@BookingStatus", Booking.Status);
                    command.Parameters.AddWithValue("@CabinID", Booking.CabinID);

                 

                    try
                    {
                        await connection.OpenAsync();
                        object bookingIdResult = await command.ExecuteScalarAsync();

                       
                        if (bookingIdResult != null && bookingIdResult != DBNull.Value)
                        {
                            return Convert.ToInt32(bookingIdResult);
                        }
                        else
                        {
                 
                            return 0;
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception(ex.Message, ex);
                    }
                    catch (Exception ex) // التقاط أي استثناءات أخرى
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); // رمي استثناء جديد مع InnerException
                    }
                }
            }

         
        }
        
        public static async Task<List<BookingDateDto>> GetBookingDateAfterTodayByCabinID(int CabinID)
        {
            List<BookingDateDto> bookedDateDtos = new List<BookingDateDto>();

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetDateBookingForCabin", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CabinID", CabinID);

                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                bookedDateDtos.Add(new BookingDateDto(
                                    Convert.ToDateTime(reader["StartDate"]),
                                    Convert.ToDateTime( reader["EndDate"])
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




            return bookedDateDtos;
        }

        public static async Task<bool> CheckBookingConflict(int CabinID, DateTime StartDate, DateTime EndDate)
        {
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_isBookingDateNotValid", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", EndDate);
                    command.Parameters.AddWithValue("@CabinID", CabinID);
                    SqlParameter returnValue = new SqlParameter("@ReturnValue", SqlDbType.Int);
                    returnValue.Direction = ParameterDirection.ReturnValue;
                    command.Parameters.Add(returnValue);

                    try
                    {
                        await connection.OpenAsync();
                        await command.ExecuteNonQueryAsync();
                        int result = Convert.ToInt32(command.Parameters["@ReturnValue"].Value);
                        return result == 1;
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("An error occurred while checking for a booking date conflict.", ex);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("An unexpected error occurred in the data access layer.", ex);
                    }
                }
            }
        }

        public static async Task<bool> ConvertStatus(int BookingID, Status_Booking newStatus)
        {
            bool isSucceed = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BookingID", BookingID);
                    command.Parameters.AddWithValue("@newStatus", newStatus);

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

    }
}