using System;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs;


namespace the_wild_oasisBuisness
{
    public class Guest
    {
        public enum enMode { AddNew = 0, Update = 1 }
        enMode _Mode = enMode.AddNew;

        public int GuestID {  get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string NationalID { get; set; }
        public string Natoinalty { get; set; }
       
        public GuestDTO GuestDTO { get
            {
                return new GuestDTO(this.GuestID, this.FullName, this.Email, this.NationalID,this.Natoinalty);
            } }




        public Guest(GuestDTO Guest , enMode mode = enMode.AddNew)
#pragma warning restore IDE0290 // Use primary constructor
        {
            this.GuestID=Guest.GuestID;
            this.FullName=Guest.FullName;
            this.Email=Guest.Email;
            this.NationalID=Guest.NationalID;
            this.Natoinalty=Guest.Natoinalty;
            this._Mode = mode;
        }

        public static async Task< Guest?> Find(int GuestID)
        {
            GuestDTO? CDTO = await GuestsData.GetGuestByID(GuestID);
            if (CDTO != null)
            {
                return new Guest(CDTO, enMode.Update);
            }
            return null;
        }
        async Task< bool> _AddNew()
        {
            int GuestID = await GuestsData.AddNewGuest(this.FullName,this.Email, this.NationalID, this.Natoinalty);
            return GuestID != -1;
        }

        public async Task< bool> save()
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
                default:
                    return false;
            }
        }
    }
}
