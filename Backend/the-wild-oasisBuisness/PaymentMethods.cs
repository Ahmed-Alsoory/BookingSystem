using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisBuisness
{
    public class PaymentMethods
    {
        public enum enMode { AddNew = 0, Update = 1 }
        enMode _Mode = enMode.AddNew;
        public byte PaymentMethodID { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsActive { get; set; }
        
        public PaymentMethodDTO PaymentMethodDTO
        {
            get { return new  PaymentMethodDTO(this.PaymentMethodID,this.PaymentMethod,this.IsActive); }
        }

        public PaymentMethods(PaymentMethodDTO PaymentMethodDTO , enMode mode = enMode.AddNew)
        {
            this.PaymentMethodID = PaymentMethodDTO.PaymentMethodID;
            this.PaymentMethod = PaymentMethodDTO.PaymentMethod;
            this.IsActive = PaymentMethodDTO.IsActive;
            _Mode = mode;

        }
        public PaymentMethods(string PaymentMethod, enMode mode = enMode.AddNew)
        {
            this.PaymentMethod = PaymentMethod;
            this.IsActive = true;   
            _Mode = mode;

        }
        public static async Task< List<PaymentMethodDTO>> GetAllPaymentMethod()
        {
            return await PaymentMethodsData.GetAllPaymentMethod();
        }

        async Task< bool> _AddNew()
        {
            this.PaymentMethodID = await PaymentMethodsData.AddNewPaymentMethod(this.PaymentMethod);
            return this.PaymentMethodID != 0;
        }
        
        public async Task<bool> save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if(await _AddNew())
                    {
                        _Mode = enMode.Update;
                        this.IsActive = true;
                        return true;
                    }
                    break;
                default:
                    return false;
            }
            return false;
        }

        public static async Task<bool> ChangePaymentMethodActive(byte PaymentMethodID, bool IsActive)
        {
            return await PaymentMethodsData.ChangePaymentMethodActive(PaymentMethodID, IsActive);
        }
        public  async Task<bool> ChangePaymentMethodActive()
        {
            return await PaymentMethodsData.ChangePaymentMethodActive(this.PaymentMethodID,this.IsActive);
        }
    }
}
