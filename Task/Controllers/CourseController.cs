using Microsoft.AspNetCore.Mvc;
using Task.DTOs.CourseDTOs;
using Task.Services.Interfaces;

namespace Task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_courseService.GetAll());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            CourseGetDto? course = _courseService.GetById(id);
            if (course == null)
            {
                return NotFound("Kurs tapılmadı");
            }

            return Ok(course);
        }

        [HttpGet("search")]
        public IActionResult Search(string text)
        {
            return Ok(_courseService.Search(text));
        }

        [HttpPost]
        public IActionResult Create(CourseCreateDto dto)
        {
            return Ok(_courseService.Create(dto));
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _courseService.Delete(id);
            if (!deleted)
            {
                return BadRequest("Kurs tapılmadı və ya onun qrupları var");
            }

            return NoContent();
        }
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, CourseUpdateDto dto)
        {
            CourseGetDto? course = _courseService.Update(id, dto);
            if (course == null)
            {
                return NotFound("Kurs tapılmadı");
            }

            return Ok(course);
        }
    }
}