using AutoMapper;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Enums;
using HackathonProperties.Domain.Models;

namespace HackathonProperties.Application;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Property, PropertyDto>();
        CreateMap<Plot, PlotDto>()
            .ForMember(dest => dest.Crop, opt => opt.MapFrom(src => new NameIdDto((int)src.Crop, src.Crop.GetDescription())));
        CreateMap<Crop, NameIdDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => (int)src))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.GetDescription()));
    }
}