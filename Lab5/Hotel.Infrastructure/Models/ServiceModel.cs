namespace Hotel.Infrastructure.Models;

public class ServiceModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }

    public List<BookingModel> Bookings { get; set; } = new();
}
