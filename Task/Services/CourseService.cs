using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.DTOs;
using Task.Mappings;
using Task.Models;
using Task.Services.Interfaces;

namespace Task.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }

        public CourseGetDto Create(CourseCreateDto dto)
        {
            Course course = CourseMapping.ToEntity(dto);

            _context.Courses.Add(course);
            _context.SaveChanges();

            return CourseMapping.ToGetDto(course);
        }

        public bool Delete(int id)
        {
            Course? course = _context.Courses.Find(id);
            if (course == null)
            {
                return false;
            }

            bool hasGroups = _context.Groups.Any(g => g.CourseId == id);
            if (hasGroups)
            {
                return false;
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();
            return true;
        }

        public CourseGetDto? GetById(int id)
        {
            Course? course = _context.Courses
                .Include(c => c.Groups)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return null;
            }

            return CourseMapping.ToGetDto(course);
        }

        public List<CourseGetDto> GetAll()
        {
            List<Course> courses = _context.Courses
                .Include(c => c.Groups)
                .ToList();

            return courses.Select(c => CourseMapping.ToGetDto(c)).ToList();
        }

        public List<CourseGetDto> Search(string text)
        {
            List<Course> courses = _context.Courses
                .Include(c => c.Groups)
                .Where(c => c.Name.Contains(text))
                .ToList();

            return courses.Select(c => CourseMapping.ToGetDto(c)).ToList();
        }
        public CourseGetDto? Update(int id, CourseUpdateDto dto)
        {
            Course? course = _context.Courses.Find(id);
            if (course == null)
            {
                return null;
            }

            CourseMapping.UpdateEntity(course, dto);
            _context.SaveChanges();

            return GetById(id);
        }
    }
}