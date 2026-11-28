using Microsoft.AspNetCore.Mvc;
using Task.DTOs.GroupDTOs;
using Task.Services.Interfaces;

namespace Task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_groupService.GetAll());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            GroupGetDto? group = _groupService.GetById(id);
            if (group == null)
            {
                return NotFound("Qrup tapılmadı");
            }

            return Ok(group);
        }

        [HttpGet("search")]
        public IActionResult Search(string text)
        {
            return Ok(_groupService.Search(text));
        }

        [HttpPost]
        public IActionResult Create(GroupCreateDto dto)
        {
            GroupGetDto? group = _groupService.Create(dto);
            if (group == null)
            {
                return BadRequest("Belə kurs və ya müəllim yoxdur");
            }

            return Ok(group);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _groupService.Delete(id);
            if (!deleted)
            {
                return BadRequest("Qrup tapılmadı və ya içində tələbə var");
            }

            return NoContent();
        }
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, GroupUpdateDto dto)
        {
            GroupGetDto? group = _groupService.Update(id, dto);
            if (group == null)
            {
                return BadRequest("Qrup tapılmadı və ya belə kurs/müəllim yoxdur");
            }

            return Ok(group);
        }
    }
}