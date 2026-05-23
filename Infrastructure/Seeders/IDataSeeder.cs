namespace Infrastructure.Seeders;

public interface IDataSeeder
{
    int Order { get; }
    Task SeedAsync();
}
