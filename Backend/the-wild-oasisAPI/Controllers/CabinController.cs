using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using the_wild_oasisBuisness;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs;

namespace the_wild_oasisAPI.Controllers
{
    [Route("api/Cabin")]
    [ApiController]
    public class CabinController : ControllerBase
    {
        

        [HttpGet("GetAllCabins",Name= "GetAllCabins")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task< ActionResult<IEnumerable<CabinDTO>>> GetAllCabin()
        {
            
            List<CabinDTO> CabinList =await Cabin.GetAllCabins();
            if (CabinList.Count == 0)
            {
                return NotFound("No Cabin Found");
            }
            return Ok(CabinList);
        }

        

        [HttpGet("GetCabins", Name = "GetCabins")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<CabinDTO>>> GetCabins(SortedBy_Cabin sortedBy, Direction_Cabin direction,
            Fillter_Cabin fillter, byte page, byte NumberOfItemInPage)
        {
            List<CabinDTO> CabinList = await Cabin.GetCabins(sortedBy,direction,fillter,page,NumberOfItemInPage);
            if (CabinList.Count == 0)
            {
                return NotFound("No Cabin Found");
            }
            return Ok(CabinList);
        }

        [HttpGet("GetCabinByID/{CabinID}", Name ="GetCabinByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task< ActionResult<CabinDTO>>  GetCabinByID(short CabinID)
        {
            
            if (CabinID < 0)
                return BadRequest($"Not accepted ID {CabinID}");

            Cabin? cabin = await Cabin.Find(CabinID);
          
            
            if (cabin == null)
                return NotFound($"Cabin with ID {CabinID} not found.");

            return Ok(cabin.CDTO);

        }

        [HttpPost("AddNewCabin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
    
        public async Task< ActionResult<CabinDTO>> AddNewCabin(CabinDTO cabin)
        {
            if (!Validation.CabinValidation(cabin))
            {
                return BadRequest("Invalid cabin data.");
            }
            Cabin cabin1 = new Cabin(cabin);
            if(!await cabin1.Save())
                return BadRequest("Cabin save failed.");


            return CreatedAtRoute("GetCabinByID", new { CabinID=cabin1.CDTO.CabinID },cabin1.CDTO);
        }
        [HttpPut("UpdateCabin/{CabinID}",Name ="UpdateCabin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CabinDTO>> UpdateCabin(short CabinID,CabinDTO UpdatedCabin)
        {
            if (!Validation.CabinValidation(UpdatedCabin))
            {
                return BadRequest("Invalid cabin data.");
            }
            Cabin? cabin = await Cabin.Find(CabinID);
            if(cabin == null)
            {
                return NotFound($"Cabin with ID {CabinID} not found");
            }

            cabin.MaxCapacity = UpdatedCabin.MaxCapacity;
            cabin.Description = UpdatedCabin.Description;
            cabin.Discount = UpdatedCabin.Discount;
            cabin.ImagePath = UpdatedCabin.ImagePath;
            cabin.Name = UpdatedCabin.Name;
            cabin.RegularPrice = UpdatedCabin.RegularPrice;

            if (!await cabin.Save())
            {
                return BadRequest("data is not saved");
            }
            return Ok(cabin.CDTO);

        }

        [HttpDelete("DeleteCabin/{CabinID}",Name ="DeleteCabin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task< ActionResult >DeleteCabin(short CabinID)
        {
            if (CabinID < 0)
                return BadRequest($"Not accepted ID {CabinID}");

            if (await Cabin.DeleteCabin(CabinID))
            {
              
                return Ok($"Cabin with ID {CabinID} has been deleted.");
            }
            return NotFound($"Cabin with ID {CabinID} not found. now rows deleted!");
        }


        [HttpGet("GetCabinCountByFillter")]
        public  async Task<ActionResult< int>> GetCabinCountByFillter(Fillter_Cabin Fillter)
        {
            int count = await Cabin.GetBookingCountByStatus(Fillter);
            return Ok(count);
        }

        [HttpGet("GetCabinCount")]
        public async Task<ActionResult<int>> GetCabinCount()
        {
            int count = await Cabin.GetCabinsCount();
            return Ok(count);
        }



    }
}
