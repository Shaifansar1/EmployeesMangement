using EmployeesMangement.Data.Entities;
using EmployeesMangement.Data.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesMangement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchesController : ControllerBase
    {

        private readonly IBranch _branch;
        public BranchesController(IBranch branch)
        {
            _branch = branch;
        }

        [HttpGet]
        public IActionResult GetBranches()
        {
            return Ok(_branch.GetAllBranches());
        }

        [HttpGet("{id}")]

        public IActionResult getBranchById(int id)
        {
            return Ok(_branch.GetBranchById(id));
        }


        [HttpPost]

        public IActionResult AddBranch(Branch branch)
        {
            return Ok(_branch.AddBranch(branch));
        }

        [HttpPut]
        public IActionResult UpdateBranch(Branch branch)
        {
            return Ok(_branch.UpdateBranch(branch));
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBranch(int id)
        {
            return Ok(_branch.DeleteBranch(id));
        }
    }
}
