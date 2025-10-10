using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs.Booking
{
    public struct BookingDateDto
    {
        [Required(ErrorMessage = "Start Date is required.")]
        [FutureOrPresentDate(ErrorMessage = "Start Date must be today or a future date.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required.")]
        [EndDateGreaterThanStartDate("StartDate", ErrorMessage = "End Date must be greater than the Start Date.")]
        public DateTime EndDate { get; set; }

        public BookingDateDto(DateTime StartDate, DateTime EndDate)
        {
            this.StartDate = StartDate;
            this.EndDate = EndDate;
        }
    }
}
