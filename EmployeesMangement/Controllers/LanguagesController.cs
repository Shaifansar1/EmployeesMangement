using EmployeesMangement.Data;
using EmployeesMangement.Data.Entities;
using EmployeesMangement.Data.Interfaces;
using Microsoft.AspNetCore.Http; 
using Microsoft.AspNetCore.Mvc;

namespace EmployeesMangement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguagesController : ControllerBase
    {

        private readonly ILanguage _language;

        public LanguagesController(ILanguage language)
        {
            _language = language;
        }

        [HttpGet]
        public IActionResult GetLanguages()
        {
            return Ok(_language.GetAllLanguage());
        }

        [HttpGet("{id}")]
        public IActionResult GetLanguageById(int id)
        {
            
            return Ok(_language.GetLanguageById(id));
        }

        [HttpPut]
        public IActionResult UpdateLanguage(Language language)
        {
            
            return Ok(_language.UpdateLanguage(language));
        }

        [HttpPost]
        public IActionResult AddLanguage( Language language)
        {
            
            return Ok(_language.AddLanguage(language));
        }

        [HttpDelete]
        public IActionResult deletelanuage(int id)
        {
            
            return Ok(_language.DeleteLanguage(id));
        }
    }
}
