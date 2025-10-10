using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisBuisness
{
    public class Cabin
    {
       public enum enMode { AddNew = 0, Update=1}
        enMode _Mode = enMode.AddNew;

        public CabinDTO CDTO { get {
                return (new CabinDTO(this.CabinID, this.Name, this.MaxCapacity, this.RegularPrice,
            this.Discount,this.PriceAfterDiscount, this.Description, this.ImagePath));
            } }

        public short CabinID { get; set; }
        [Required(ErrorMessage = "اسم الكابينة مطلوب.")]
        [StringLength(100, ErrorMessage = "يجب أن يكون اسم الكابينة أقل من 100 حرف.")]
        public string Name { get; set; }
        [Range(1, 20, ErrorMessage = "يجب أن تكون السعة القصوى بين 1 و 20.")]
        public byte MaxCapacity { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "يجب أن يكون السعر المنتظم أكبر من 0.")]
        public float RegularPrice { get; set; }
        [Range(0, 100, ErrorMessage = "يجب أن يكون الخصم بين 0 و 100.")]
        public byte Discount { get; set; }

        public float PriceAfterDiscount { get; set; }

        [StringLength(500, ErrorMessage = "يجب أن يكون الوصف أقل من 500 حرف.")]
        public string? Description { get; set; }
        [Url(ErrorMessage = "يجب أن يكون مسار الصورة عنوان URL صالح.")]
        public string? ImagePath { get; set; }

      

        public Cabin(CabinDTO CDTO,enMode mode = enMode.AddNew)
        {
            this.CabinID =CDTO.CabinID;
            this.Name = CDTO.Name;
            this.MaxCapacity =CDTO.MaxCapacity;
            this.RegularPrice =CDTO.RegularPrice;
            this.Discount =CDTO.Discount;
            this.Description = CDTO.Description;
            this.ImagePath = CDTO.ImagePath;

            _Mode = mode;
           // this.Any();

        }

        async Task< bool> _AddNew()
        {
            this.CabinID = await CabinsData.AddNewCabin(this.CDTO);
            return this.CabinID != -1;

        }
        async Task< bool> _Update()
        {
            return await CabinsData.UpdateCabin(this.CDTO);
        }
        public async Task< bool> Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (await _AddNew())
                    {
                        this._Mode = enMode.Update;
                        return true;
                    }
                    return false;
                case enMode.Update:
                    return await _Update();
            }
            return false ;
        }

      
        public static async Task<bool> DeleteCabin(short CabinID)
        {
            return await CabinsData.DeleteCabin(CabinID);
        }
        
        public static async Task< Cabin?> Find(short CabinID)
        {
            CabinDTO? CDTO = await CabinsData.GetCabinByID(CabinID);
            if(CDTO != null)
            {
                return new Cabin(CDTO,enMode.Update);
            }
            return null;
        }

        public static async Task< List<CabinDTO>> GetAllCabins()
        {
          
            return await CabinsData.GetAllCabins();
        }
        public static async Task<List<CabinDTO>> GetCabins(SortedBy_Cabin sortedBy,Direction_Cabin direction,
            Fillter_Cabin fillter,byte page,byte NumberOfItemInPage)
        {
            return await CabinsData.GetCabins(sortedBy, direction, fillter, page, NumberOfItemInPage);
        }
        public static async Task<int> GetCabinsCount()
        {
            return await CabinsData.GetCabinsCount();
        }
        public static async Task<int> GetBookingCountByStatus(Fillter_Cabin Fillter)
        {
            return await CabinsData.GetBookingCountByStatus(Fillter);
        }
    }
}
