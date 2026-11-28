using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.DTOs.GroupDTOs;
using Task.Models;
using Task.Services.Interfaces;

namespace Task.Services
{
    public class GroupService : IGroupService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GroupService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public GroupGetDto? Create(GroupCreateDto dto)
        {
            bool courseExists = _context.Courses.Any(c => c.Id == dto.CourseId);
            bool teacherExists = _context.Teachers.Any(t => t.Id == dto.TeacherId);

            if (!courseExists || !teacherExists)
            {
                return null;
            }

            Group group = _mapper.Map<Group>(dto);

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

            return _mapper.Map<GroupGetDto>(group);
        }

        public List<GroupGetDto> GetAll()
        {
            List<Group> groups = _context.Groups
                .Include(g => g.Course)
                .Include(g => g.Teacher)
                .Include(g => g.Students)
                .ToList();

            return _mapper.Map<List<GroupGetDto>>(groups);
        }

        public List<GroupGetDto> Search(string text)
        {
            List<Group> groups = _context.Groups
                .Include(g => g.Course)
                .Include(g => g.Teacher)
                .Include(g => g.Students)
                .Where(g => g.Name.Contains(text))
                .ToList();

            return _mapper.Map<List<GroupGetDto>>(groups);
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

            _mapper.Map(dto, group);
            _context.SaveChanges();

            return GetById(id);
        }
    }
}