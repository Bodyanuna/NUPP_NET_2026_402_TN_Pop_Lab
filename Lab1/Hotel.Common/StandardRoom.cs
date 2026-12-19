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

    // метод
    public override string GetInfo()
    {
        string balcony = HasBalcony ? "є балкон" : "без балкона";
        return $"[Стандарт] {base.GetInfo()} | ліжко: {BedType} | {Floor} поверх | {balcony}";
    }
}
