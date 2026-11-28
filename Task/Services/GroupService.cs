using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.DTOs;
using Task.Mappings;
using Task.Models;
using Task.Services.Interfaces;

namespace Task.Services
{
    public class GroupService : IGroupService
    {
        private readonly AppDbContext _context;

        public GroupService(AppDbContext context)
        {
            _context = context;
        }

        public GroupGetDto? Create(GroupCreateDto dto)
        {
            bool courseExists = _context.Courses.Any(c => c.Id == dto.CourseId);
            bool teacherExists = _context.Teachers.Any(t => t.Id == dto.TeacherId);

            if (!courseExists || !teacherExists)
            {
                return null;
            }

            Group group = GroupMapping.ToEntity(dto);

            _context.Groups.Add(group);
            _context.SaveChanges();

            return GetById(group.Id);
        }

        public bool Delete(int id)
        {
            Group? group = _context.Groups.Find(id);
            if (group == null)
            {
                return false;
            }

            bool hasStudents = _context.Students.Any(s => s.GroupId == id);
            if (hasStudents)
            {
                return false;
            }

            _context.Groups.Remove(group);
            _context.SaveChanges();
            return true;
        }

        public GroupGetDto? GetById(int id)
        {
            Group? group = _context.Groups
                .Include(g => g.Course)
                .Include(g => g.Teacher)
                .Include(g => g.Students)
                .FirstOrDefault(g => g.Id == id);

            if (group == null)
            {
                return null;
            }

            return GroupMapping.ToGetDto(group);
        }

        public List<GroupGetDto> GetAll()
        {
            List<Group> groups = _context.Groups
                .Include(g => g.Course)
                .Include(g => g.Teacher)
                .Include(g => g.Students)
                .ToList();

            return groups.Select(g => GroupMapping.ToGetDto(g)).ToList();
        }

        public List<GroupGetDto> Search(string text)
        {
            List<Group> groups = _context.Groups
                .Include(g => g.Course)
                .Include(g => g.Teacher)
                .Include(g => g.Students)
                .Where(g => g.Name.Contains(text))
                .ToList();

            return groups.Select(g => GroupMapping.ToGetDto(g)).ToList();
        }
        public GroupGetDto? Update(int id, GroupUpdateDto dto)
        {
            Group? group = _context.Groups.Find(id);
            if (group == null)
            {
                return null;
            }

            bool courseExists = _context.Courses.Any(c => c.Id == dto.CourseId);
            bool teacherExists = _context.Teachers.Any(t => t.Id == dto.TeacherId);

            if (!courseExists || !teacherExists)
            {
                return null;
            }

            GroupMapping.UpdateEntity(group, dto);
            _context.SaveChanges();

            return GetById(id);
        }
    }
}