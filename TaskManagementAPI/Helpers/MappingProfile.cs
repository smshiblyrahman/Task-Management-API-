using AutoMapper;
using TaskManagementAPI.DTOs.Project;
using TaskManagementAPI.DTOs.Task;
using TaskManagementAPI.DTOs.User;
using TaskManagementAPI.Entities;

namespace TaskManagementAPI.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>()
                .ForMember(d => d.Role, opt => opt.MapFrom(s => s.Role.ToString()));

            // Project mappings
            CreateMap<Project, ProjectDto>()
                .ForMember(d => d.OwnerName, opt => opt.MapFrom(s => s.Owner.FullName))
                .ForMember(d => d.TaskCount, opt => opt.MapFrom(s => s.Tasks.Count))
                .ForMember(d => d.CompletedTaskCount, opt => opt.MapFrom(
                    s => s.Tasks.Count(t => t.Status == Enums.TaskItemStatus.Completed)));

            CreateMap<Project, ProjectDetailDto>()
                .ForMember(d => d.OwnerName, opt => opt.MapFrom(s => s.Owner.FullName))
                .ForMember(d => d.TaskCount, opt => opt.MapFrom(s => s.Tasks.Count))
                .ForMember(d => d.CompletedTaskCount, opt => opt.MapFrom(
                    s => s.Tasks.Count(t => t.Status == Enums.TaskItemStatus.Completed)))
                .ForMember(d => d.Members, opt => opt.MapFrom(s => s.Members))
                .ForMember(d => d.Tasks, opt => opt.MapFrom(s => s.Tasks));

            // Task mappings
            CreateMap<TaskItem, TaskDto>()
                .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.Priority, opt => opt.MapFrom(s => s.Priority.ToString()))
                .ForMember(d => d.ProjectName, opt => opt.MapFrom(s => s.Project.Name))
                .ForMember(d => d.AssigneeName, opt => opt.MapFrom(s => s.Assignee != null ? s.Assignee.FullName : null))
                .ForMember(d => d.CreatedByName, opt => opt.MapFrom(s => s.CreatedBy.FullName));
        }
    }
}
