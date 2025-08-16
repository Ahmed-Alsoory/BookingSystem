using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs.Booking
{
    public class BookingGuestAddDTO
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(255, ErrorMessage = "Full Name cannot exceed 255 characters.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "National ID is required.")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "National ID must be between 10 and 20 characters.")]
        public string NationalID { get; set; }

        [Required(ErrorMessage = "Nationality is required.")]
        [StringLength(100, ErrorMessage = "Nationality cannot exceed 100 characters.")]
        public string Nationalty { get; set; }

        public BookingGuestAddDTO(string FullName,string Email,
            string NationalID,string Nationalty) 
        {
            this.FullName = FullName;
            this.Email = Email;
            this.NationalID = NationalID;
            this.Nationalty = Nationalty;
        }
    }

}
