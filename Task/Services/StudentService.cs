using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.DTOs;
using Task.Mappings;
using Task.Models;
using Task.Services.Interfaces;

namespace Task.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public StudentGetDto? Create(StudentCreateDto dto)
        {
            bool groupExists = _context.Groups.Any(g => g.Id == dto.GroupId);
            if (!groupExists)
            {
                return null;
            }

            Student student = StudentMapping.ToEntity(dto);

            _context.Students.Add(student);
            _context.SaveChanges();

            return GetById(student.Id);
        }

        public bool Delete(int id)
        {
            Student? student = _context.Students.Find(id);
            if (student == null)
            {
                return false;
            }

            _context.Students.Remove(student);
            _context.SaveChanges();
            return true;
        }

        public StudentGetDto? GetById(int id)
        {
            Student? student = _context.Students
                .Include(s => s.Group)
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return null;
            }

            return StudentMapping.ToGetDto(student);
        }

        public List<StudentGetDto> GetAll()
        {
            List<Student> students = _context.Students
                .Include(s => s.Group)
                .ToList();

            return students.Select(s => StudentMapping.ToGetDto(s)).ToList();
        }

        public List<StudentGetDto> Search(string text)
        {
            List<Student> students = _context.Students
                .Include(s => s.Group)
                .Where(s => s.FullName.Contains(text) || s.Email.Contains(text))
                .ToList();

            return students.Select(s => StudentMapping.ToGetDto(s)).ToList();
        }
        public StudentGetDto? Update(int id, StudentUpdateDto dto)
        {
            Student? student = _context.Students.Find(id);
            if (student == null)
            {
                return null;
            }

            bool groupExists = _context.Groups.Any(g => g.Id == dto.GroupId);
            if (!groupExists)
            {
                return null;
            }

            StudentMapping.UpdateEntity(student, dto);
            _context.SaveChanges();

            return GetById(id);
        }

        public List<StudentGetDto> SortByAge(bool descending)
        {
            List<Student> students;

            if (descending)
            {
                students = _context.Students
                    .Include(s => s.Group)
                    .OrderByDescending(s => s.Age)
                    .ToList();
            }
            else
            {
                students = _context.Students
                    .Include(s => s.Group)
                    .OrderBy(s => s.Age)
                    .ToList();
            }

            return students.Select(s => StudentMapping.ToGetDto(s)).ToList();
        }
    }
}