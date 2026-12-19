using Microsoft.AspNetCore.Identity;

namespace Hotel.Infrastructure.Models;

public class HotelUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string PassportCode { get; set; } = string.Empty;
}
