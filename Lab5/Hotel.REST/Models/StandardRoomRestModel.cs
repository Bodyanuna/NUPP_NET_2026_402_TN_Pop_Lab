namespace Hotel.REST.Models;

public class StandardRoomDto
{
    public Guid ExternalId { get; set; }
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; }
    public bool HasBalcony { get; set; }
    public string BedType { get; set; } = string.Empty;
    public int Floor { get; set; }
}

public class SaveStandardRoomDto
{
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool HasBalcony { get; set; }
    public string BedType { get; set; } = string.Empty;
    public int Floor { get; set; }
}
