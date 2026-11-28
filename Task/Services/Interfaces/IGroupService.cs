using Task.DTOs.GroupDTOs;

namespace Task.Services.Interfaces
{
    public interface IGroupService
    {
        GroupGetDto? Create(GroupCreateDto dto);
        bool Delete(int id);
        GroupGetDto? GetById(int id);
        List<GroupGetDto> GetAll();
        List<GroupGetDto> Search(string text);
        GroupGetDto? Update(int id, GroupUpdateDto dto);
    }
}