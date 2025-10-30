using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using Service.Contract;
using System.Runtime.InteropServices;
using TEST1.ViewModel;
using Utility;

namespace TEST1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountry _country;
        public CountryController(ICountry Country)
        {
            _country = Country;
        }
        [HttpGet("")]
        public async Task<IActionResult> GetData()
        {
            var result = await _country.GetAllCountriesAsync();//calling implementation
            return Ok(result);
        }
        [HttpPost("data/{id}")]
        public async Task<IActionResult> GetDataById([FromRoute] int id)
        {
            var result = await _country.GetCountryByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("addCountry")]
        public async Task<IActionResult> AddDataAsync([FromBody] AddCountryViewModel Add)
        {
            //this is for validation of model
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = Add.ToDto<AddCountry>(); //converts addcountryviewmodel is converted to  addcountry dto
            await _country.AddCountry(model);
            return Ok("Data Added Successfully");
        }
       
        [HttpPut("updateCountry")]
        public async Task<IActionResult> UpdateDataAsync([FromBody] UpdateCountryViewModel newCountryName)
        {
            var model=newCountryName.ToDto<UpdateCountry>();
            await _country.UpdateCountry(model);
            return Ok("Updated Country Successfully");
        }
        [HttpDelete("deleteCountry/{id}")]
        public async Task<IActionResult> DeleteCountryAsync([FromRoute] int id)
        {
            await _country.DeleteCountry(id);
            return Ok("Deleted Country Successfully");
        }
    }
}
