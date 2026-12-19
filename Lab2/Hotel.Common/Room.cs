namespace Hotel.Common;

// делегат
public delegate void RoomStatusHandler(Room room, bool isAvailable);

public class Room : IEntity
{
    // статичне поле
    public static int TotalRoomsCreated;

    // подія
    public event RoomStatusHandler? StatusChanged;

    public Guid Id { get; set; }
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; } = true;

    // статичний конструктор
    static Room()
    {
        TotalRoomsCreated = 0;
    }

    // конструктор
    public Room()
    {
        Id = Guid.NewGuid();
    }

    // конструктор
    public Room(int number, double pricePerNight, int capacity, bool isAvailable = true)
    {
        Id = Guid.NewGuid();
        Number = number;
        PricePerNight = pricePerNight;
        Capacity = capacity;
        IsAvailable = isAvailable;
        Interlocked.Increment(ref TotalRoomsCreated);
    }

    // метод
    public virtual string GetInfo()
    {
        string status = IsAvailable ? "вільний" : "зайнятий";
        return $"Номер {Number} | {Capacity} місць | {PricePerNight:F2} грн/ніч | {status}";
    }

    // метод
    public void SetAvailability(bool available)
    {
        IsAvailable = available;
        StatusChanged?.Invoke(this, available);
    }

    // статичний метод
    public static double CalculateStayPrice(double pricePerNight, int nights)
    {
        return pricePerNight * nights;
    }
}
