namespace HackathonProperties.Domain.Dto;

public record PlotDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public NameIdDto Crop { get; set; } = null!;
    public Guid PropertyId { get; set; } = Guid.Empty;
};