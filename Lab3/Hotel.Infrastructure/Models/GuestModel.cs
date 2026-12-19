namespace Hotel.Infrastructure.Models;

public class GuestModel : IEntityModel
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public GuestCardModel? LoyaltyCard { get; set; }
    public List<BookingModel> Bookings { get; set; } = new();
}
