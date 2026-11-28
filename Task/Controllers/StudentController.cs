using Microsoft.AspNetCore.Mvc;
using Task.DTOs;
using Task.Services.Interfaces;

namespace Task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_studentService.GetAll());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            StudentGetDto? student = _studentService.GetById(id);
            if (student == null)
            {
                return NotFound("Student tapılmadı");
            }

            return Ok(student);
        }

        [HttpGet("search")]
        public IActionResult Search(string text)
        {
            return Ok(_studentService.Search(text));
        }

        [HttpPost]
        public IActionResult Create(StudentCreateDto dto)
        {
            StudentGetDto? student = _studentService.Create(dto);
            if (student == null)
            {
                return BadRequest("Belə qrup yoxdur");
            }

            return Ok(student);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _studentService.Delete(id);
            if (!deleted)
            {
                return NotFound("Student tapılmadı");
            }

            return NoContent();
        }
    }
}