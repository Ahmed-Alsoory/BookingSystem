using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs
{
    public class MealTypeDTO
    {
        public byte MealTypeID {  get; set; }
        public string MealType { get; set; }
        public float MealPrice { get; set; }

        public MealTypeDTO(byte MealTypeID, string MealType, float MealPrice)
        {
            this.MealTypeID = MealTypeID;
            this.MealType = MealType; 
            this.MealPrice = MealPrice;
        }
    }
}
