using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentHW.Interfaces;
using StudentHW.Models;

namespace StudentHW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _service.GetById(id);
            if(student == null)
            {
                return NotFound("Student with this Id can not found");
            }
            return Ok(student);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            try
            {
                var newStudent = _service.Add(student);
                return Ok(newStudent);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteStudentById(int id)
        {
            var deleted = _service.DeleteById(id);
           if(deleted)
            {
               return NoContent();
            }
            return NotFound();
                   
        }

    }
}
