using System;
using System.ComponentModel.DataAnnotations;

namespace the_wild_oasisDataAccess.DTOs.Booking
{
    public class BookingAddDTO
    {
        [Required(ErrorMessage = "UserID is required.")]
        public byte CreatedByUserID { get; set; }

        [Required(ErrorMessage = "Start Date is required.")]
        [FutureOrPresentDate(ErrorMessage = "Start Date must be today or a future date.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required.")]
        [EndDateGreaterThanStartDate("StartDate", ErrorMessage = "End Date must be greater than the Start Date.")]
        public DateTime EndDate { get; set; }

        [Range(1, byte.MaxValue, ErrorMessage = "Number of Guests must be at least one.")]
        public byte NumberOfGuests { get; set; }

        [Range(1, 7, ErrorMessage = "Number of Guests must be at least one.")]
        public byte Status { get; set; }

        [Range(1, byte.MaxValue, ErrorMessage = "Number of Guests must be at least one.")]
        public byte MealNumber { get; set; }

        [Required(ErrorMessage = "Cabin ID is required.")]
        public int CabinID { get; set; }

        [Required(ErrorMessage = "Guest information is required.")]
        public BookingGuestAddDTO Guest { get; set; }

        [Required(ErrorMessage = "Payment information is required.")]
        public BookingPaymentAddDTO Payment { get; set; }
    
        public BookingAddDTO(byte CreatedByUserID, DateTime StartDate, DateTime EndDate, byte NumberOfGuests, byte Status,
            int CabinID,byte MealNumber , BookingGuestAddDTO Guest,
            BookingPaymentAddDTO Payment
            )
        {
            this.CreatedByUserID = CreatedByUserID;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.NumberOfGuests = NumberOfGuests;
            this.MealNumber = MealNumber;
            this.Status = Status;
            this.CabinID = CabinID;
            this.Guest = Guest;
            this.Payment = Payment;

        }
    }
}
