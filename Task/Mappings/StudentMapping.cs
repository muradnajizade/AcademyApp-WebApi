using Task.DTOs;
using Task.Models;

namespace Task.Mappings
{
    public static class StudentMapping
    {
        public static Student ToEntity(StudentCreateDto dto)
        {
            return new Student
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Age = dto.Age,
                GroupId = dto.GroupId
            };
        }

        public static StudentGetDto ToGetDto(Student student)
        {
            return new StudentGetDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Age = student.Age,
                GroupName = student.Group.Name
            };
        }
    }
}