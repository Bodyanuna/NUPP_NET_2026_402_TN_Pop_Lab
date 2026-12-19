namespace Hotel.Common;

public class StandardRoom : Room
{
    public bool HasBalcony { get; set; }
    public string BedType { get; set; } = string.Empty;
    public int Floor { get; set; }

    // конструктор
    public StandardRoom() : base()
    {
    }

    // конструктор
    public StandardRoom(int number, double pricePerNight, int capacity, bool hasBalcony, string bedType, int floor)
        : base(number, pricePerNight, capacity)
    {
        HasBalcony = hasBalcony;
        BedType = bedType;
        Floor = floor;
    }

    // статичний метод створення з випадковими даними
    public static StandardRoom CreateNew()
    {
        string[] beds = { "односпальне", "два односпальні", "двоспальне" };
        int floor = Random.Shared.Next(1, 10);
        int number = floor * 100 + Random.Shared.Next(1, 50);
        double price = Math.Round(Random.Shared.NextDouble() * 1400 + 800, 2);
        int capacity = Random.Shared.Next(1, 4);
        bool hasBalcony = Random.Shared.Next(0, 2) == 1;
        string bedType = beds[Random.Shared.Next(beds.Length)];
        return new StandardRoom(number, price, capacity, hasBalcony, bedType, floor);
    }

    // метод
    public override string GetInfo()
    {
        string balcony = HasBalcony ? "є балкон" : "без балкона";
        return $"[Стандарт] {base.GetInfo()} | ліжко: {BedType} | {Floor} поверх | {balcony}";
    }
}
