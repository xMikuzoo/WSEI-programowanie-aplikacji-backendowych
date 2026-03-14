namespace AppCore.Models;

public abstract class EntityBase
{
    public Guid Id { get; init; } = Guid.NewGuid();
}
