using Task.DTOs.TeacherDTOs;

namespace Task.Services.Interfaces
{
    public interface ITeacherService
    {
        TeacherGetDto Create(TeacherCreateDto dto);
        bool Delete(int id);
        TeacherGetDto? GetById(int id);
        List<TeacherGetDto> GetAll();
        List<TeacherGetDto> Search(string text);
        TeacherGetDto? Update(int id, TeacherUpdateDto dto);
    }
}