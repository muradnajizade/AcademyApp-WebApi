using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.DTOs.TeacherDTOs;
using Task.Models;
using Task.Services.Interfaces;

namespace Task.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TeacherService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public TeacherGetDto Create(TeacherCreateDto dto)
        {
            Teacher teacher = _mapper.Map<Teacher>(dto);

            _context.Teachers.Add(teacher);
            _context.SaveChanges();

            return _mapper.Map<TeacherGetDto>(teacher);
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

            return _mapper.Map<TeacherGetDto>(teacher);
        }

        public List<TeacherGetDto> GetAll()
        {
            List<Teacher> teachers = _context.Teachers
                .Include(t => t.Groups)
                .ToList();

            return _mapper.Map<List<TeacherGetDto>>(teachers);
        }

        public List<TeacherGetDto> Search(string text)
        {
            List<Teacher> teachers = _context.Teachers
                .Include(t => t.Groups)
                .Where(t => t.FullName.Contains(text) || t.Email.Contains(text))
                .ToList();

            return _mapper.Map<List<TeacherGetDto>>(teachers);
        }

        public TeacherGetDto? Update(int id, TeacherUpdateDto dto)
        {
            Teacher? teacher = _context.Teachers.Find(id);
            if (teacher == null)
            {
                return null;
            }

            _mapper.Map(dto, teacher);
            _context.SaveChanges();

            return GetById(id);
        }
    }
}