using EmployeesMangement.Data;
using EmployeesMangement.Data.Entities;
using EmployeesMangement.Data.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesMangement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {

        public readonly ICountry _country;
        public CountriesController(ICountry country)
        {
            _country = country;
        }

        [HttpGet]
        public IActionResult GetCountries()
        {
            return Ok(_country.GetAllCountry());
        }

        [HttpGet("{id}")]
        public IActionResult GetCountryById(int id)
        {
            
            return Ok(_country.GetCountryById(id));
        }

        [HttpPost]
        public IActionResult AddCountry(Country country)
        {

            _country.AddCountry(country);
            return Ok("Added Country Succesfully");
        }

        [HttpPut]
        public IActionResult UpdateCountry(Country country)
        {
            _country.UpdateCountry(country);
            return Ok("Updated Country Succesfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCountryById(int id)
        {
            _country.DeleteCountry(id);
            return Ok("Deleted Succesfully");
        }
    }
}
