using Task.DTOs;
using Task.Models;

namespace Task.Mappings
{
    public static class CourseMapping
    {
        public static Course ToEntity(CourseCreateDto dto)
        {
            return new Course
            {
                Name = dto.Name,
                Price = dto.Price
            };
        }

        public static CourseGetDto ToGetDto(Course course)
        {
            return new CourseGetDto
            {
                Id = course.Id,
                Name = course.Name,
                Price = course.Price,
                GroupCount = course.Groups.Count
            };
        }
        public static void UpdateEntity(Course course, CourseUpdateDto dto)
        {
            course.Name = dto.Name;
            course.Price = dto.Price;
        }
    }
}