using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs.Booking
{
    public class BookingPaymentAddDTO
    {
        [Range(0.01, float.MaxValue, ErrorMessage = "Cabin Price must be greater than zero.")]
        public float CabinPrice {  get; set; }

        [Range(0.00, float.MaxValue, ErrorMessage = "Meal Price cannot be negative.")]
        public float MealPrice {  get; set; }
        public bool IsPaid { get; set; }
        [Range(1, 7, ErrorMessage = "Payment Method is invalid.")]
        public byte PaymentMethod { get; set; }

        public BookingPaymentAddDTO(float CabinPrice , float MealPrice , 
            bool IsPaid , byte PaymentMethod)
        {
            
            this.CabinPrice = CabinPrice;
            this.MealPrice = MealPrice; 
            this.IsPaid = IsPaid;
            this.PaymentMethod = PaymentMethod;
        }

    }
}
