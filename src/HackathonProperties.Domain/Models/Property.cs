namespace HackathonProperties.Domain.Models;

public sealed class Property : Entity
{
    public Property() { }
    
    public Property(string name, double size, Guid ownerId, ICollection<Plot> plots)
    {
        Name = name;
        Size = size;
        OwnerId = ownerId;
        Plots = plots;
    }

    public string Name { get; set; } = string.Empty;
    public Guid OwnerId { get; init; } = Guid.Empty;
    public double Size { get; set; } = 0.0;
    public ICollection<Plot> Plots { get; init; } = new List<Plot>();

    public void Update(string name, double size)
    {
        Name = name;
        Size = size;
    }
}