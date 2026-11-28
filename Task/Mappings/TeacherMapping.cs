using Task.DTOs;
using Task.Models;

namespace Task.Mappings
{
    public static class TeacherMapping
    {
        public static Teacher ToEntity(TeacherCreateDto dto)
        {
            return new Teacher
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Salary = dto.Salary
            };
        }

        public static TeacherGetDto ToGetDto(Teacher teacher)
        {
            return new TeacherGetDto
            {
                Id = teacher.Id,
                FullName = teacher.FullName,
                Email = teacher.Email,
                Salary = teacher.Salary,
                GroupCount = teacher.Groups.Count
            };
        }
        public static void UpdateEntity(Teacher teacher, TeacherUpdateDto dto)
        {
            teacher.FullName = dto.FullName;
            teacher.Email = dto.Email;
            teacher.Salary = dto.Salary;
        }
    }
}