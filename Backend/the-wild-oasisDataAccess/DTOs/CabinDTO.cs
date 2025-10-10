using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs
{
    public class CabinDTO
    {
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
        [StringLength(500, ErrorMessage = "يجب أن يكون الوصف أقل من 500 حرف.")]
        public string? Description { get; set; }

        public float PriceAfterDiscount { get; set; }
        public string? ImagePath { get; set; }

        public CabinDTO(short CabinID, string Name, byte MaxCapacity, float RegularPrice, byte Discount,float PriceAfterDiscount, string? Description, string? ImagePath)
        {
            this.CabinID = CabinID;
            this.Name = Name;
            this.MaxCapacity = MaxCapacity;
            this.RegularPrice = RegularPrice;
            this.Discount = Discount;
            this.Description = Description;
            this.ImagePath = ImagePath;
            this.PriceAfterDiscount = PriceAfterDiscount;

        }
    }

}
