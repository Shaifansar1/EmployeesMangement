using EmployeesMangement.Data.Entities;
using EmployeesMangement.Data.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesMangement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistictsController : ControllerBase
    {
        private readonly IDistrict _distict;

        public DistictsController(IDistrict distict)
        {
            _distict = distict;
        }

        [HttpGet]
        public IActionResult GetDisticts()
        {
            return Ok(_distict.GetAllDistricts());
        }
        [HttpGet("{id}")]
        public IActionResult GetAllDistricts()
        {
            return Ok(_distict.GetAllDistricts());
        }

        [HttpPost]
        public IActionResult AddDistict(District district)
        {
            return Ok(_distict.AddDistrict(district));
        }

        [HttpPut]
        public IActionResult UpdateDistrict(District district)
        {
            return Ok(_distict.UpdateDistrict(district));
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDistrict(int id)
        {
            return Ok(_distict.DeleteDistrict(id));
        }
    }
}
