using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.DTOs.CourseDTOs;
using Task.Models;
using Task.Services.Interfaces;

namespace Task.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CourseService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public CourseGetDto Create(CourseCreateDto dto)
        {
            Course course = _mapper.Map<Course>(dto);

            _context.Courses.Add(course);
            _context.SaveChanges();

            return _mapper.Map<CourseGetDto>(course);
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
                    .ThenInclude(g => g.Teacher)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return null;
            }

            return _mapper.Map<CourseGetDto>(course);
        }

        public List<CourseGetDto> GetAll()
        {
            List<Course> courses = _context.Courses
                .Include(c => c.Groups)
                    .ThenInclude(g => g.Teacher)
                .ToList();

            return _mapper.Map<List<CourseGetDto>>(courses);
        }

        public List<CourseGetDto> Search(string text)
        {
            List<Course> courses = _context.Courses
                .Include(c => c.Groups)
                    .ThenInclude(g => g.Teacher)
                .Where(c => c.Name.Contains(text))
                .ToList();

            return _mapper.Map<List<CourseGetDto>>(courses);
        }

        public CourseGetDto? Update(int id, CourseUpdateDto dto)
        {
            Course? course = _context.Courses.Find(id);
            if (course == null)
            {
                return null;
            }

            _mapper.Map(dto, course);
            _context.SaveChanges();

            return GetById(id);
        }
    }
}