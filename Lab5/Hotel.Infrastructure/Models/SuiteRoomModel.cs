namespace Hotel.Infrastructure.Models;

public class SuiteRoomModel : RoomModel
{
    public bool HasJacuzzi { get; set; }
    public int RoomsCount { get; set; }
    public double LoungeArea { get; set; }
}
