using Task.DTOs.StudentDTOs;

namespace Task.Services.Interfaces
{
    public interface IStudentService
    {
        StudentGetDto? Create(StudentCreateDto dto);
        bool Delete(int id);
        StudentGetDto? GetById(int id);
        List<StudentGetDto> GetAll();
        List<StudentGetDto> Search(string text);
        StudentGetDto? Update(int id, StudentUpdateDto dto);
        List<StudentGetDto> SortByAge(bool descending);
    }
}