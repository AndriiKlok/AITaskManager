using AITaskManager.Application.DTOs;
using AITaskManager.Core.Entities;
using AITaskManager.Core.Enums;
using AutoMapper;

namespace AITaskManager.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<TaskItem, TaskDto>()
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()));

        CreateMap<UpdateTaskRequest, TaskItem>()
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => Enum.Parse<TaskPriority>(src.Priority, true)));
    }
}
