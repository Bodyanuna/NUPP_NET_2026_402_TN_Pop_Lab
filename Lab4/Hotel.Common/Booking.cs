namespace Hotel.Common;

public class Booking : IEntity
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public Guid GuestId { get; set; }
    public int Nights { get; set; }
    public double TotalPrice { get; set; }

    // конструктор
    public Booking()
    {
        Id = Guid.NewGuid();
    }

    // конструктор
    public Booking(Guid roomId, Guid guestId, int nights, double totalPrice)
    {
        Id = Guid.NewGuid();
        RoomId = roomId;
        GuestId = guestId;
        Nights = nights;
        TotalPrice = totalPrice;
    }

    // статичний метод створення з випадковими даними
    public static Booking CreateNew()
    {
        int nights = Random.Shared.Next(1, 14);
        double totalPrice = Math.Round(nights * (Random.Shared.NextDouble() * 2000 + 900), 2);
        return new Booking(Guid.NewGuid(), Guid.NewGuid(), nights, totalPrice);
    }

    // метод
    public string GetInfo()
    {
        return $"Бронювання {Id.ToString()[..8]} | ночей: {Nights} | сума: {TotalPrice:F2} грн";
    }
}
