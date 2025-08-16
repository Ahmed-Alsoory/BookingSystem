using Microsoft.Data.SqlClient;
using Serilog;
using System.Data;
using the_wild_oasisDataAccess.DTOs;


namespace the_wild_oasisDataAccess
{

    public static  class MealTypesData
    {
        
        public static Dictionary<byte, MealTypeDTO> GetAllMealTypes()
        {
            Dictionary<byte, MealTypeDTO> MealType = new Dictionary<byte, MealTypeDTO>();

            using (SqlConnection connection = new SqlConnection(DataAccessSetup.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllMealTypes", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader =  command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                MealType.Add(Convert.ToByte(reader["MealTypeID"]),new MealTypeDTO(
                                    Convert.ToByte(reader["MealTypeID"]),
                                    (string)reader["MealType"],
                                    Convert.ToSingle(reader["MealTypePrice"])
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

            
            return MealType;
        }
    }
}
