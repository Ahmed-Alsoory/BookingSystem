using System.Text.RegularExpressions;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisBuisness
{
    public static class Validation
    {
        public static bool CabinValidation(CabinDTO cabinDTO)
        {
            if(cabinDTO.Discount<0 || string.IsNullOrEmpty( cabinDTO.Name) || cabinDTO.RegularPrice < 0 ||cabinDTO.MaxCapacity<2)
                return false;
            return true;
        }
        public static bool GuestValidation(GuestDTO guestDTO)
        {
            string emailRegex = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (string.IsNullOrEmpty(guestDTO.FullName) || string.IsNullOrEmpty(guestDTO.Email) || string.IsNullOrEmpty(guestDTO.NationalID)
                ||string.IsNullOrEmpty(guestDTO.Natoinalty))
                return false;
            Regex regex = new Regex(emailRegex);
            if(!regex.IsMatch(guestDTO.Email))return false;
            return true;
        }
    }
}
