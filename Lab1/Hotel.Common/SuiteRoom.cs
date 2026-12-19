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

    // метод
    public override string GetInfo()
    {
        string jacuzzi = HasJacuzzi ? "є джакузі" : "без джакузі";
        return $"[Люкс] {base.GetInfo()} | кімнат: {RoomsCount} | вітальня: {LoungeArea:F1} м2 | {jacuzzi}";
    }
}
