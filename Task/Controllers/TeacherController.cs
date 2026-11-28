using Microsoft.AspNetCore.Mvc;
using Task.DTOs.TeacherDTOs;
using Task.Services.Interfaces;

namespace Task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;

        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_teacherService.GetAll());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            TeacherGetDto? teacher = _teacherService.GetById(id);
            if (teacher == null)
            {
                return NotFound("Müəllim tapılmadı");
            }

            return Ok(teacher);
        }

        [HttpGet("search")]
        public IActionResult Search(string text)
        {
            return Ok(_teacherService.Search(text));
        }

        [HttpPost]
        public IActionResult Create(TeacherCreateDto dto)
        {
            return Ok(_teacherService.Create(dto));
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _teacherService.Delete(id);
            if (!deleted)
            {
                return BadRequest("Müəllim tapılmadı və ya onun qrupları var");
            }

            return NoContent();
        }
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, TeacherUpdateDto dto)
        {
            TeacherGetDto? teacher = _teacherService.Update(id, dto);
            if (teacher == null)
            {
                return NotFound("Müəllim tapılmadı");
            }

            return Ok(teacher);
        }
    }
}