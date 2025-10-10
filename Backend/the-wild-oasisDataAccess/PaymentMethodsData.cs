using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisDataAccess
{
    public static class PaymentMethodsData
    {
        public static async Task<List<PaymentMethodDTO>> GetAllPaymentMethod()
        {
            List<PaymentMethodDTO> paymentMethodDTOs = new List<PaymentMethodDTO>();

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPaymentMethods", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        await connection.OpenAsync();
                        
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {

                                paymentMethodDTOs.Add(new PaymentMethodDTO()
                                {
                                    PaymentMethodID = Convert.ToByte(reader["PaymentMethodID"]),
                                    PaymentMethod = (string)reader["PaymentMethod"],
                                    IsActive = Convert.ToBoolean(reader["isActive"]),
                                });
                            }
                        }
                    }
                    catch (SqlException ex) 
                    {

                        throw new Exception("An error occurred while retrieving bookings from the database.", ex); 
                    }
                    catch (Exception ex) 
                    {

                        throw new Exception("An unexpected error occurred in the data access layer.", ex); 
                    }

                }


            }
              
            
            return paymentMethodDTOs;
        }

        public static async Task<byte> AddNewPaymentMethod(string paymentMothod)
        {
            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddPaymentMethod", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PaymentMethod", paymentMothod);
             
                    SqlParameter parameter = new SqlParameter("id", SqlDbType.TinyInt);
                    parameter.Direction = ParameterDirection.ReturnValue;
                    command.Parameters.Add(parameter);
                    try
                    {
                        await connection.OpenAsync();
                        await command.ExecuteNonQueryAsync();
                        return Convert.ToByte(parameter.Value);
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
        }

        public static async Task<bool> ChangePaymentMethodActive(byte PaymentMethodID, bool IsActive)
        {
            bool isChaged = false;


            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddPaymentMethod", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PaymentMethodID", PaymentMethodID);
                    command.Parameters.AddWithValue("@IsActive", IsActive);

         
                    try
                    {
                        await connection.OpenAsync();
                        isChaged= await command.ExecuteNonQueryAsync() > 0;
                      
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

            return isChaged;
        }
    }
}
