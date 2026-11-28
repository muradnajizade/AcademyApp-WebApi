using Task.DTOs;

namespace Task.Services.Interfaces
{
    public interface IStudentService
    {
        StudentGetDto? Create(StudentCreateDto dto);
        bool Delete(int id);
        StudentGetDto? GetById(int id);
        List<StudentGetDto> GetAll();
        List<StudentGetDto> Search(string text);
    }
}