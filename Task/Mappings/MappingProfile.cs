using AutoMapper;
using Task.DTOs.CourseDTOs;
using Task.DTOs.GroupDTOs;
using Task.DTOs.StudentDTOs;
using Task.DTOs.TeacherDTOs;
using Task.Models;

namespace Task.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<StudentCreateDto, Student>();
            CreateMap<StudentUpdateDto, Student>();
            CreateMap<Student, StudentGetDto>()
                .ForMember(dest => dest.GroupName, opt => opt.MapFrom(src => src.Group.Name));

            CreateMap<CourseCreateDto, Course>();
            CreateMap<CourseUpdateDto, Course>();
            CreateMap<Course, CourseGetDto>()
                .ForMember(dest => dest.GroupCount, opt => opt.MapFrom(src => src.Groups.Count))
                .ForMember(dest => dest.TeacherNames, opt => opt.MapFrom(src => src.Groups
                    .Select(g => g.Teacher.FullName)
                    .Distinct()
                    .ToList()));

            CreateMap<TeacherCreateDto, Teacher>();
            CreateMap<TeacherUpdateDto, Teacher>();
            CreateMap<Teacher, TeacherGetDto>()
                .ForMember(dest => dest.GroupCount, opt => opt.MapFrom(src => src.Groups.Count));

            CreateMap<GroupCreateDto, Group>();
            CreateMap<GroupUpdateDto, Group>();
            CreateMap<Group, GroupGetDto>()
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course.Name))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.FullName))
                .ForMember(dest => dest.StudentCount, opt => opt.MapFrom(src => src.Students.Count));
        }
    }
}