namespace Hotel.Infrastructure.Models;

public class RoomModel : IEntityModel
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; } = true;

    public List<BookingModel> Bookings { get; set; } = new();
}
