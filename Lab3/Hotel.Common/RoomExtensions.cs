namespace Hotel.Common;

public static class RoomExtensions
{
    // метод розширення
    public static string GetPriceTag(this Room room)
    {
        return $"Номер {room.Number}: {room.PricePerNight:F0} грн/доба";
    }
}
