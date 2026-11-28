using Task.DTOs;
using Task.Models;

namespace Task.Mappings
{
    public static class GroupMapping
    {
        public static Group ToEntity(GroupCreateDto dto)
        {
            return new Group
            {
                Name = dto.Name,
                StartDate = dto.StartDate,
                CourseId = dto.CourseId,
                TeacherId = dto.TeacherId
            };
        }

        public static GroupGetDto ToGetDto(Group group)
        {
            return new GroupGetDto
            {
                Id = group.Id,
                Name = group.Name,
                StartDate = group.StartDate,
                CourseName = group.Course.Name,
                TeacherName = group.Teacher.FullName,
                StudentCount = group.Students.Count
            };
        }
        public static void UpdateEntity(Group group, GroupUpdateDto dto)
        {
            group.Name = dto.Name;
            group.StartDate = dto.StartDate;
            group.CourseId = dto.CourseId;
            group.TeacherId = dto.TeacherId;
        }
    }
}