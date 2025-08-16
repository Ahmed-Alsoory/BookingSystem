using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisBuisness
{
    public static class Global
    {
        public static Dictionary<byte, MealTypeDTO> MealType =MealTypesData.GetAllMealTypes();
    }
}
