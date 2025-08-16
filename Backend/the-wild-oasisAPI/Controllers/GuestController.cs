using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using the_wild_oasisBuisness;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisAPI.Controllers
{
    [Route("api/Guest")]
    [ApiController]
    public class GuestController : ControllerBase
    {


        [HttpGet("GetGuestByID/{GuestID}", Name = "GetGuestByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task< ActionResult<CabinDTO>> GetGuestByID(short GuestID)
        {
            if (GuestID < 0)
                return BadRequest($"Not accepted ID {GuestID}");

            Guest? guest =await Guest.Find(GuestID);
            if (guest == null)
                return NotFound($"Guest with ID {GuestID} not found.");

            return Ok(guest.GuestDTO);

        }


        [HttpPost("AddNewGuest")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task< ActionResult<GuestDTO>> AddNewGuest(GuestDTO guest)
        {
            if (!Validation.GuestValidation(guest))
                return BadRequest("Invalid guest data.");

            Guest  Guest = new Guest(guest);
            if(!await Guest.save())
                return BadRequest("Guest save failed.");

            return CreatedAtRoute("GetCabinByID", new { GuestID = Guest.GuestDTO.GuestID }, Guest.GuestDTO);

        }
    }
}
