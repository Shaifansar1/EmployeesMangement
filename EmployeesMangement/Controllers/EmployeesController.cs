using EmployeesMangement.Data;
using EmployeesMangement.Data.Entities;
using EmployeesMangement.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeesMangement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = _context.Employees.Select(e => new
            {
                e.Id,
                e.Name,
                e.Email,
                e.Mobile,
                e.CountryId,
                e.StateId,
                e.DistrictId,
                e.GenderId,
                Languages = _context.EmployeeLanguages
                                   .Where(x => x.EmployeeId == e.Id)
                                   .Select(x => x.LanguageId)
                                   .ToList()
            }).ToList();

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            var employee = _context.Employees.Where(e => e.Id == id).Select(e => new
            {
                e.Id,
                e.Name,
                e.Email,
                e.Mobile,
                e.CountryId,
                e.StateId,
                e.DistrictId,
                e.GenderId,
                Languages = _context.EmployeeLanguages
                                   .Where(x => x.EmployeeId == id)
                                   .Select(x => x.LanguageId)
                                   .ToList()
            }).FirstOrDefault();

            if (employee == null) return NotFound();
            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee([FromBody] EmployeeDTO dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Mobile = dto.Mobile,
                CountryId = dto.CountryId,
                StateId = dto.StateId,
                DistrictId = dto.DistrictId,
                GenderId = dto.GenderId
            };

            _context.Employees.Add(employee);
            _context.SaveChanges(); // Save first to get Employee.Id

            foreach (var langId in dto.Languages)
            {
                _context.EmployeeLanguages.Add(new EmployeeLanguage
                {
                    EmployeeId = employee.Id,
                    LanguageId = langId
                });
            }
            _context.SaveChanges();

            return Ok(employee);
        }

        [HttpPut]
        public IActionResult UpdateEmployee([FromBody] EmployeeDTO dto)
        {
            var employee = _context.Employees.Find(dto.Id);
            if (employee == null) return NotFound();

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Mobile = dto.Mobile;
            employee.CountryId = dto.CountryId;
            employee.StateId = dto.StateId;
            employee.DistrictId = dto.DistrictId;
            employee.GenderId = dto.GenderId;

            _context.SaveChanges();

            // Update languages
            var existingLangs = _context.EmployeeLanguages
                                .Where(x => x.EmployeeId == dto.Id).ToList();
            _context.EmployeeLanguages.RemoveRange(existingLangs);

            foreach (var langId in dto.Languages)
            {
                _context.EmployeeLanguages.Add(new EmployeeLanguage
                {
                    EmployeeId = dto.Id,
                    LanguageId = langId
                });
            }
            _context.SaveChanges();

            return Ok("Employee updated successfully!");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null) return NotFound();

            var employeeLangs = _context.EmployeeLanguages
                                .Where(x => x.EmployeeId == id)
                                .ToList();
            _context.EmployeeLanguages.RemoveRange(employeeLangs);

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return Ok("Employee deleted successfully!");
        }
    }
}
