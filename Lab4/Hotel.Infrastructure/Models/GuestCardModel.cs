namespace Hotel.Infrastructure.Models;

public class GuestCardModel
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }

    public int GuestId { get; set; }
    public GuestModel? Guest { get; set; }
}
