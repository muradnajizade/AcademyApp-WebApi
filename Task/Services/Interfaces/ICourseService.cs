using Task.DTOs.CourseDTOs;

namespace Task.Services.Interfaces
{
    public interface ICourseService
    {
        CourseGetDto Create(CourseCreateDto dto);
        bool Delete(int id);
        CourseGetDto? GetById(int id);
        List<CourseGetDto> GetAll();
        List<CourseGetDto> Search(string text);
        CourseGetDto? Update(int id, CourseUpdateDto dto);
    }
}