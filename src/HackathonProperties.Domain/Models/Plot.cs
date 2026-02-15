using HackathonProperties.Domain.Enums;

namespace HackathonProperties.Domain.Models;

public sealed class Plot : Entity
{
    public Plot() { }
    
    public Plot(string name, Crop crop, Guid propertyId)
    {
        Name = name;
        Crop = crop;
        PropertyId = propertyId;
    }

    public string Name { get; set; } = string.Empty;
    public Crop Crop { get; set; } = Crop.None;
    public Guid PropertyId { get; init; } = Guid.Empty;
    public Property Property { get; init; } = null!;
    
    public void Update(string name, Crop crop)
    {
        Name = name;
        Crop = crop;
    }
    
}