using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs
{
    public class GuestDTO
    {
        public int GuestID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string NationalID { get; set; }
        public string Natoinalty { get; set; }

        public GuestDTO(int GuestID, string FullName, string Email,
            string NationalID, string Natoinalty)
        {
            this.GuestID = GuestID;
            this.FullName = FullName;
            this.Email = Email;
            this.NationalID = NationalID;
            this.Natoinalty = Natoinalty;
        }
    }
}
