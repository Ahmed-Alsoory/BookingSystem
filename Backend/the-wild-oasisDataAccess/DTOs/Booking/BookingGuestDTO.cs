using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs.Booking
{
    public class BookingGuestDTO
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(255, ErrorMessage = "Full Name cannot exceed 255 characters.")]
        public string GuestName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters.")]
        public string GuestEmail { get; set; }

        public BookingGuestDTO(string GuestName, string GuestEmail)
        {
            this.GuestName = GuestName;
            this.GuestEmail = GuestEmail;
        }
    }
}
