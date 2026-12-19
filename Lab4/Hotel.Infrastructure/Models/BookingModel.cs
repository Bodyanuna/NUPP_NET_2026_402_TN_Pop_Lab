namespace Hotel.Infrastructure.Models;

public class BookingModel : IEntityModel
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public int RoomId { get; set; }
    public int GuestId { get; set; }
    public int Nights { get; set; }
    public double TotalPrice { get; set; }

    public RoomModel? Room { get; set; }
    public GuestModel? Guest { get; set; }
    public List<ServiceModel> Services { get; set; } = new();
}
