using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs.Booking
{
    public class BookingPrimaryDTO
    {
        public int BookingID { get; set; }

        [Required(ErrorMessage = "Start Date is required.")]
        [FutureOrPresentDate(ErrorMessage = "Start Date must be today or a future date.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required.")]
        [EndDateGreaterThanStartDate("StartDate", ErrorMessage = "End Date must be greater than the Start Date.")]
        public DateTime EndDate { get; set; }

        [Range(1, 7, ErrorMessage = "Number of Guests must be at least one.")]
        public byte Status { get; set; }
        public string CabinName { get; set; }

        [Required(ErrorMessage = "Guest information is required.")]
        public BookingGuestDTO Guest { get; set; }

        [Range(0.01, float.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public float Amount { get; set; }

        public BookingPrimaryDTO(int BookingID, DateTime StartDate, DateTime EndDate, byte Status, string CabinName,
            string GuestName, string GuestEmail, float Amount)
        {
            this.BookingID = BookingID;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.Status = Status;
            this.Amount = Amount;
            this.CabinName = CabinName;
            this.Guest = new BookingGuestDTO(GuestName, GuestEmail);


        }
    }

}
