using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisBuisness
{
    public class Users
    {

        public enum enMode { AddNew = 0, Update = 1 }
        enMode _Mode = enMode.AddNew;

        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public UserDTO UserDTO { get
            {
                return new UserDTO(this.UserID,this.Username,this.Email,this.Password);
            } }
        public Users(UserDTO userDTO , enMode mode = enMode.AddNew)
#pragma warning restore IDE0290 // Use primary constructor
        {
            this.UserID = userDTO.UserID;
            this.Password = userDTO.Password;
            this.Username = userDTO.Username;
            this.Email = userDTO.Email; 
            this._Mode = mode;
        }
        public static async Task<Users?> Find(string Username , string Password)
        {
            UserDTO? userDTO = await UserData.GetUserByUsernameAndPassword(Username, Password);
            if (userDTO != null)
                return new Users(userDTO, enMode.Update);
            return null;
        }
        public static async Task<Users?> Find(int UserID)
        {
            UserDTO? userDTO = await UserData.GetUserByID(UserID);
            if (userDTO != null)
                return new Users(userDTO, enMode.Update);
            return null;
        }
        async Task< bool> _AddNew()
        {
            this.UserID =await UserData.AddNewUser(this.UserDTO);
            return this.UserID > 0;
        }
        
        public async Task< bool>Save()
        {
            switch (_Mode)
            {
               case enMode.AddNew:
                    if (await _AddNew())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;
            }
            return false;
        }

        public static async Task<List<UserDTO>> GetAllUser()
        {
            return await UserData.GetAllUser(); 
        }

        public static async Task<bool> IsUserExistByUsername(string Username)
        {
            return await UserData.IsUserExistByUsername(Username);
        }

        public static async Task<bool> IsUserExistByEmail(string Email)
        {
            return await UserData.IsUserExistByEmail(Email);
        }
    }
}
