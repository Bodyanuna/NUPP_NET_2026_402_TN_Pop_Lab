namespace Hotel.Common;

public class SuiteRoom : Room
{
    public bool HasJacuzzi { get; set; }
    public int RoomsCount { get; set; }
    public double LoungeArea { get; set; }

    // конструктор
    public SuiteRoom() : base()
    {
    }

    // конструктор
    public SuiteRoom(int number, double pricePerNight, int capacity, bool hasJacuzzi, int roomsCount, double loungeArea)
        : base(number, pricePerNight, capacity)
    {
        HasJacuzzi = hasJacuzzi;
        RoomsCount = roomsCount;
        LoungeArea = loungeArea;
    }

    // статичний метод створення з випадковими даними
    public static SuiteRoom CreateNew()
    {
        int floor = Random.Shared.Next(5, 12);
        int number = floor * 100 + Random.Shared.Next(1, 20);
        double price = Math.Round(Random.Shared.NextDouble() * 3500 + 2500, 2);
        int capacity = Random.Shared.Next(2, 6);
        bool hasJacuzzi = Random.Shared.Next(0, 2) == 1;
        int roomsCount = Random.Shared.Next(2, 5);
        double loungeArea = Math.Round(Random.Shared.NextDouble() * 25 + 18, 1);
        return new SuiteRoom(number, price, capacity, hasJacuzzi, roomsCount, loungeArea);
    }

    // метод
    public override string GetInfo()
    {
        string jacuzzi = HasJacuzzi ? "є джакузі" : "без джакузі";
        return $"[Люкс] {base.GetInfo()} | кімнат: {RoomsCount} | вітальня: {LoungeArea:F1} м2 | {jacuzzi}";
    }
}
