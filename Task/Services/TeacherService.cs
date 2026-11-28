using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.DTOs;
using Task.Mappings;
using Task.Models;
using Task.Services.Interfaces;

namespace Task.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _context;

        public TeacherService(AppDbContext context)
        {
            _context = context;
        }

        public TeacherGetDto Create(TeacherCreateDto dto)
        {
            Teacher teacher = TeacherMapping.ToEntity(dto);

            _context.Teachers.Add(teacher);
            _context.SaveChanges();

            return TeacherMapping.ToGetDto(teacher);
        }

        public bool Delete(int id)
        {
            Teacher? teacher = _context.Teachers.Find(id);
            if (teacher == null)
            {
                return false;
            }

            bool hasGroups = _context.Groups.Any(g => g.TeacherId == id);
            if (hasGroups)
            {
                return false;
            }

            _context.Teachers.Remove(teacher);
            _context.SaveChanges();
            return true;
        }

        public TeacherGetDto? GetById(int id)
        {
            Teacher? teacher = _context.Teachers
                .Include(t => t.Groups)
                .FirstOrDefault(t => t.Id == id);

            if (teacher == null)
            {
                return null;
            }

            return TeacherMapping.ToGetDto(teacher);
        }

        public List<TeacherGetDto> GetAll()
        {
            List<Teacher> teachers = _context.Teachers
                .Include(t => t.Groups)
                .ToList();

            return teachers.Select(t => TeacherMapping.ToGetDto(t)).ToList();
        }

        public List<TeacherGetDto> Search(string text)
        {
            List<Teacher> teachers = _context.Teachers
                .Include(t => t.Groups)
                .Where(t => t.FullName.Contains(text) || t.Email.Contains(text))
                .ToList();

            return teachers.Select(t => TeacherMapping.ToGetDto(t)).ToList();
        }
        public TeacherGetDto? Update(int id, TeacherUpdateDto dto)
        {
            Teacher? teacher = _context.Teachers.Find(id);
            if (teacher == null)
            {
                return null;
            }

            TeacherMapping.UpdateEntity(teacher, dto);
            _context.SaveChanges();

            return GetById(id);
        }
    }
}