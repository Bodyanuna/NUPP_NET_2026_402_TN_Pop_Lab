namespace Hotel.Infrastructure.Models;

public class StandardRoomModel : RoomModel
{
    public bool HasBalcony { get; set; }
    public string BedType { get; set; } = string.Empty;
    public int Floor { get; set; }
}
