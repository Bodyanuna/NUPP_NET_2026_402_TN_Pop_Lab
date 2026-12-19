namespace Hotel.Infrastructure.Models;

public interface IEntityModel
{
    int Id { get; set; }
    Guid ExternalId { get; set; }
}
