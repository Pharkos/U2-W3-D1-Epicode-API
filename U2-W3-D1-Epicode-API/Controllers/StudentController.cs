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
            try
            {

                return Ok(await this._studentService.GetsAsNotTracking());

            }
            catch (Exception ex)
            {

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
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError);

            }



        }

        [HttpDelete("{Idd : Guid}")]

        public async Task<IActionResult> Delete(Guid id)
        {

            try {
                if (Guid.Empty == id)
                {
                    return BadRequest();
                }

                bool result = await this._studentService.Delete(id);
                return result ? Ok() : BadRequest();

            }
            catch (Exception ex) {

                return StatusCode(StatusCodes.Status500InternalServerError);
            }


        }


        [HttpPut] 
        public async Task<IActionResult> Update(Student student)
        
        
        
        {
            try
            {
                if (student is not null && student.Id != Guid.Empty)
                {

                    Student FromDB = await this._studentService.GetByID(student.Id);

                    if (FromDB != null)
                    {
                        FromDB.Email = student.Email;

                        await this._studentService.Save();

                        return Ok();
                    }
                }
                return BadRequest();
            }


            catch


            { return StatusCode(StatusCodes.Status500InternalServerError); }



        }
    } 

         

        


    }
