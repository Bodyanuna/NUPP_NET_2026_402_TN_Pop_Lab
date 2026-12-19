using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

string dbPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "hotel.db"));
builder.Services.AddDbContext<HotelContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(DbCrudServiceAsync<>));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "Bearer",
        In = ParameterLocation.Header,
        Description = "Вставте accessToken із відповіді POST /login"
    });
    options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

// ASP.NET Core Identity з Bearer-токенами та ролями
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<HotelUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<HotelContext>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HotelContext>();
    db.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<HotelUser>>();

    string[] roles = { "Guest", "Receptionist", "Admin" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    await SeedUser(userManager, "guest@hotel.local", "Guest123!", "Поп Богдан", "G-402", "Guest");
    await SeedUser(userManager, "receptionist@hotel.local", "Recept123!", "Мельник Ірина", "REC-01", "Receptionist");
    await SeedUser(userManager, "admin@hotel.local", "Admin123!", "Адміністратор Готелю", "ADM-01", "Admin");
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapIdentityApi<HotelUser>();
app.MapControllers();

app.Run();

static async Task SeedUser(UserManager<HotelUser> userManager, string email, string password, string fullName, string passportCode, string role)
{
    var user = await userManager.FindByEmailAsync(email);
    if (user == null)
    {
        user = new HotelUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            PassportCode = passportCode
        };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
    }
}
