using Microsoft.AspNetCore.Mvc;
using the_wild_oasisBuisness;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisAPI.Controllers
{
    [Route("api/PaymentMethod")]
    [ApiController]
    public class PaymentMethodController : Controller
    {

        [HttpGet("GetAllPaymentMethods")]

        public async Task<ActionResult<List<PaymentMethodDTO>>> GetAllPaymentMethod()
        {
            List<PaymentMethodDTO> result = await PaymentMethods.GetAllPaymentMethod();

            if (result.Count == 0)
                return NotFound("Not Found");

            return Ok(result);
        }

        [HttpPost("AddNewPaymentMethod")]
        public async Task<ActionResult< byte>> AddNewPaymentMethod(string PaymentMethod)
        {
            PaymentMethods paymentMethods = new PaymentMethods(PaymentMethod);
            if (!await paymentMethods.save())
                return BadRequest("Payment Method do not added");
            return Ok(paymentMethods.PaymentMethodID);
        }

    }
}
