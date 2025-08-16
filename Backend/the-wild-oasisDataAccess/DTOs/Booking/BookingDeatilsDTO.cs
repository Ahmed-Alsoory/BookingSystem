using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs.Booking
{
    public class BookingDeatilsDTO
    {
        [Required(ErrorMessage = "National ID is required.")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "National ID must be between 10 and 20 characters.")]
        public string NationalID { get; set; }

        [Range(1, byte.MaxValue, ErrorMessage = "Number of Guests must be at least one.")]
        public byte NumberOfGuests { get; set; }
        [StringLength(255, ErrorMessage = "Observations cannot exceed 500 characters.")]
        public string? Observations { get; set; }

        [Range(0.01, float.MaxValue, ErrorMessage = "Cabin Price Per Day must be greater than zero.")]
        public float CabinPriceForDay { get; set; }

        [Range(0.01, float.MaxValue, ErrorMessage = "Cabin Price must be greater than zero.")]
        public float CabinPrice { get; set; }

        [Range(0.01, float.MaxValue, ErrorMessage = "Meal Price must be greater than zero.")]
        public float? MealPrice { get; set; }
        public bool IsPaid { get; set; }

        [Required(ErrorMessage = "CreatedAt is required.")]
        public DateTime CreatedAt { get; set; }

        public BookingDeatilsDTO(string NationalID, byte NumberOfGuests, string? Observations, float CabinPriceForDay
            , float CabinPrice, float? MealPrice, bool IsPaid, DateTime CreatedAt)
        {
            this.NationalID = NationalID;
            this.NumberOfGuests = NumberOfGuests;
            this.Observations = Observations;
            this.CabinPriceForDay = CabinPriceForDay;
            this.CabinPrice = CabinPrice;
            this.MealPrice = MealPrice;
            this.IsPaid = IsPaid;
            this.CreatedAt = CreatedAt;
        }
    }
}
