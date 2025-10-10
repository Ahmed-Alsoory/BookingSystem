using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_wild_oasisDataAccess.DTOs
{
   public struct PaymentMethodDTO
    {
        public byte PaymentMethodID {  get; set; }
        public string PaymentMethod { get; set; }
        public bool IsActive { get; set; }
        public PaymentMethodDTO(byte PaymentMethodID, string PaymentMethod, bool IsActive)
        {
            this.PaymentMethodID = PaymentMethodID;
            this.PaymentMethod = PaymentMethod;
            this.IsActive = IsActive;
        }
    }
}
