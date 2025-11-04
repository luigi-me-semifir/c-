using AutoMapper;
using ProjectTracker.Application.DTOs;
using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjectTracker.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Project
        CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.Status, opt =>
                opt.MapFrom(src => src.Status.ToString()))
            .ReverseMap();

        CreateMap<CreateProjectDto, Project>();

        // Task
        CreateMap<TaskItem, TaskDto>()
            .ForMember(dest => dest.Status, opt =>
                opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Priority, opt =>
                opt.MapFrom(src => src.Priority.ToString()))
            .ReverseMap();

        CreateMap<CreateTaskDto, TaskItem>()
            .ForMember(dest => dest.Priority, opt =>
                opt.MapFrom(src => Enum.Parse<TaskPriority>(src.Priority)));

        CreateMap<UpdateTaskStatusDto, TaskItem>();
    }
}