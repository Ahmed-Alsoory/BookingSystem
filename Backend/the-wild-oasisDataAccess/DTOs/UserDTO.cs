using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs
{
    public class UserDTO
    {

        public int UserID { get; set; }
        public string Username { get; set; }
        
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        public string? Password {  get; set; }
   
        public UserDTO(int UserID , string Username , string Email)
        {
            this.UserID = UserID;
            this.Username = Username;
            this.Email = Email;
            
        }
        [JsonConstructor]
        public UserDTO(int UserID, string Username, string Email, string? Password)
        {
            this.UserID = UserID;
            this.Username = Username;
            this.Email = Email;
            this.Password = Password;
        }
    }
}
