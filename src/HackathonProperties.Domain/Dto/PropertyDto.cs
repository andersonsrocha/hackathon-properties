namespace HackathonProperties.Domain.Dto;

public record PropertyDto(Guid Id, string Name, double Size, Guid OwnerId, ICollection<PlotDto> Plots);