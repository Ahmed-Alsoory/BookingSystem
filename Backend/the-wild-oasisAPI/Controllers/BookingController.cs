using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using the_wild_oasisBuisness;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs.Booking;
using static the_wild_oasisBuisness.Booking;

namespace the_wild_oasisAPI.Controllers
{
    [Route("api/Booking")]
    [ApiController]
    public class BookingController : ControllerBase
    {




        [HttpGet("GetAllBooking")]

        public async Task< ActionResult<IEnumerable<BookingPrimaryDTO>>> GetAllBooking()
        {
            List<BookingPrimaryDTO> result = await Booking.GetAllBooking();
            if (result.Count == 0)
                return NotFound("Not Found");
            return Ok(result);
        }
        [HttpGet("GetBooking")]
        public async Task<ActionResult<IEnumerable<BookingPrimaryDTO>>> GetBooking(Filter_Booking Status, SortedBy_Booking SortBy, Direction_Booking Direction, byte Page, byte NumberOfItemInPage)
        {
            if (Page < 1 || NumberOfItemInPage < 1)
                return BadRequest();

            List<BookingPrimaryDTO> result = await Booking.GetBooking(Status, SortBy, Direction, Page, NumberOfItemInPage);
            if (result == null)
                return BadRequest();
            if (result.Count == 0)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("GetBookingCount")]
        public async Task< ActionResult<int>>GetBookingCount()
        {
            int count =await Booking.GetBookingCount();


            return Ok(count);
        }
        [HttpGet("GetBookingCountByStatus")]
        public async Task< ActionResult<int>> GetBookingCountByStatus(Filter_Booking Status)
        {
            int count = await Booking.GetBookingCountByStatus( Status);


            return Ok(count);
        }

        [HttpDelete("DeleteBooking/{BookingID}" , Name ="DeleteBooking")]

        public async Task< ActionResult> DeleteBooking(int BookingID)
        {
            if(BookingID <1)
                return BadRequest($"Not accepted ID {BookingID}");
            if(!await Booking.DeleteBooking(BookingID))
                return NotFound($"Booking has ID = {BookingID} is not found");

            return Ok("Delete is Successfully");
        }
        [HttpGet("GetBookingDeatils/{BookingID}",Name = "GetBookingDeatils")]
        public async Task < ActionResult<BookingDeatilsDTO>> GetBookingDeatils(int BookingID)
        {
            if (BookingID < 1) return BadRequest($"Not accepted ID {BookingID}");

            BookingDeatilsDTO? bookingDeatils =await Booking.GetBookingDeatils(BookingID);
            if(bookingDeatils == null)
                return NotFound("$Booking has ID = {BookingID} is not found");
            return Ok(bookingDeatils);

        }

        [HttpPost("AddNewBooking")]
        public async Task <ActionResult> AddNewBooking(BookingAddDTO bookingDTO)
        {

            if (await Booking.CheckBookingConflict(bookingDTO.CabinID, bookingDTO.StartDate, bookingDTO.EndDate))
            {
                return BadRequest("the booking date is valid cause ourred confilcted");
            }

            int? id = await Booking.AddNewBooking(bookingDTO);
            if (id > 0)
                return Ok($"add opeartion is successed ID = {id}");

            return BadRequest("add opeartion is faild");
        }
        [HttpGet("GetBookingDateAfterTodayByCabinID")]
        public  async Task<ActionResult< List<BookingDateDto>>> GetBookingDateAfterTodayByCabinID(int CabinID)
        {
            if (CabinID < 1)
                return BadRequest($"Cabin ID not vaild");

            List<BookingDateDto> bookingDate =  await Booking.GetBookingDateAfterTodayByCabinID(CabinID);
            return Ok(bookingDate);
        }

        [HttpGet("CheckBookingConflict")]
        public  async Task<ActionResult< bool>> CheckBookingConflict(int CabinID, DateTime StartDate, DateTime EndDate)
        {

            bool isValid =  await Booking.CheckBookingConflict(CabinID, StartDate, EndDate);

            if (isValid)
                return BadRequest("the booking date is not valid");

            return Ok("the booking date is valid");
        }



    }

}