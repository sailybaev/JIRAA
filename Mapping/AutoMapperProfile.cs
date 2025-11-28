using AutoMapper;
using TaskManager.Api.Models;

namespace TaskManager.Api.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Project, TaskManager.Api.DTOs.ProjectDto>();
    }
}
