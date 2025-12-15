using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using U2_W3_D1_Epicode_API.Models.Entity;
using U2_W3_D1_Epicode_API.Services;

namespace U2_W3_D1_Epicode_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {

        private readonly StudentService _studentService;

        public StudentController(StudentService studentService)
        {
            _studentService = studentService;

        }

        [HttpGet]
        public async Task<IActionResult> Gets(
            )
        {
            try {

                return Ok(await this._studentService.GetsAsNotTracking());
            
            } catch(Exception ex) {
            
                // ToDo 

                return StatusCode(StatusCodes.Status500InternalServerError);    
               

            }



        }
        [HttpPost]
        public async Task<IActionResult> Create(Student student
            
            )
        {

            try
            {
                await this._studentService.Create(student);

                return Ok();

            }
            catch (Exception ex) {

                return StatusCode(StatusCodes.Status500InternalServerError);
            
            }



    }
}
