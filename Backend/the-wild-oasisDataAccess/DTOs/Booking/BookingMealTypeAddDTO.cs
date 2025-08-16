using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs.Booking
{
    public class BookingMealTypeAddDTO
    {
        public byte MealTypeID { get; set; }

        [Required(ErrorMessage = "Meal Type is required.")]
        [StringLength(100, ErrorMessage = "Meal Type cannot exceed 100 characters.")]
        public string MealType { get; set; }

        [Range(0.01, float.MaxValue, ErrorMessage = "Meal Price must be greater than zero.")]

        public float MealPrice { get; set; }

        public BookingMealTypeAddDTO(byte MealTypeID, string MealType,float MealPrice) 
        { 
            this.MealTypeID = MealTypeID;
            this.MealType = MealType;
            this.MealPrice = MealPrice;
        }
    }

}
