using System.Text;
using System.Text.Json;
using Hotel.Infrastructure;
using Hotel.Infrastructure.Models;
using Hotel.Nosql;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Система бронювання готелю (Лаб 3: EF Core + SQLite + LiteDB) ===");

await using var db = new HotelContext();
await db.Database.MigrateAsync();

// Очищаємо старі тестові дані, щоб повторний запуск давав чистий результат
db.Bookings.RemoveRange(db.Bookings);
db.Services.RemoveRange(db.Services);
db.GuestCards.RemoveRange(db.GuestCards);
db.Guests.RemoveRange(db.Guests);
db.Rooms.RemoveRange(db.Rooms);
await db.SaveChangesAsync();

var roomRepo = new Repository<StandardRoomModel>(db);
var roomService = new DbCrudServiceAsync<StandardRoomModel>(roomRepo, db);

var std1 = new StandardRoomModel { Number = 101, PricePerNight = 1400, Capacity = 2, HasBalcony = true, BedType = "двоспальне", Floor = 1 };
var std2 = new StandardRoomModel { Number = 102, PricePerNight = 1200, Capacity = 2, HasBalcony = false, BedType = "два односпальні", Floor = 1 };
var stdTemp = new StandardRoomModel { Number = 103, PricePerNight = 1100, Capacity = 1, HasBalcony = false, BedType = "односпальне", Floor = 1 };
var suite1 = new SuiteRoomModel { Number = 301, PricePerNight = 3200, Capacity = 4, HasJacuzzi = true, RoomsCount = 2, LoungeArea = 28.5 };

await roomService.CreateAsync(std1);
await roomService.CreateAsync(std2);
await roomService.CreateAsync(stdTemp);
db.SuiteRooms.Add(suite1);
await roomService.SaveAsync();

// 1:1 гості та картки лояльності
var guest1 = new GuestModel
{
    FullName = "Олег Коваленко",
    Phone = "+380501112233",
    Email = "oleg@example.com",
    LoyaltyCard = new GuestCardModel { CardNumber = "HTL-1001", DiscountPercent = 10 }
};
var guest2 = new GuestModel
{
    FullName = "Ірина Бондар",
    Phone = "+380672223344",
    Email = "iryna@example.com",
    LoyaltyCard = new GuestCardModel { CardNumber = "HTL-1002", DiscountPercent = 5 }
};
db.Guests.AddRange(guest1, guest2);

// M:N послуги
var srvBreakfast = new ServiceModel { Name = "Сніданок", Price = 250 };
var srvSpa = new ServiceModel { Name = "SPA", Price = 700 };
var srvTransfer = new ServiceModel { Name = "Трансфер", Price = 450 };
db.Services.AddRange(srvBreakfast, srvSpa, srvTransfer);
await db.SaveChangesAsync();

// 1:N бронювання (Room -> Bookings, Guest -> Bookings) + M:N послуги
var booking1 = new BookingModel
{
    RoomId = std1.Id,
    GuestId = guest1.Id,
    Nights = 3,
    TotalPrice = 4950,
    Services = new List<ServiceModel> { srvBreakfast, srvTransfer }
};
var booking2 = new BookingModel
{
    RoomId = suite1.Id,
    GuestId = guest2.Id,
    Nights = 2,
    TotalPrice = 7350,
    Services = new List<ServiceModel> { srvBreakfast, srvSpa }
};
db.Bookings.AddRange(booking1, booking2);
await db.SaveChangesAsync();

Console.WriteLine("\n--- Робота DbCrudServiceAsync (SQLite) ---");
var allStd = (await roomService.ReadAllAsync()).ToList();
Console.WriteLine($"Стандартних номерів у БД: {allStd.Count}");

var foundStd = await roomService.ReadAsync(std1.ExternalId);
Console.WriteLine($"ReadAsync за Guid: номер {foundStd.Number}, ціна {foundStd.PricePerNight:F2} грн");

var page1 = await roomService.ReadAllAsync(1, 2);
Console.WriteLine($"Пагінація (сторінка 1, по 2): {string.Join(", ", page1.Select(r => r.Number))}");

std2.PricePerNight = 1350;
await roomService.UpdateAsync(std2);
await roomService.SaveAsync();
Console.WriteLine($"UpdateAsync: нова ціна номера {std2.Number} = {(await roomService.ReadAsync(std2.ExternalId)).PricePerNight:F2} грн");

await roomService.RemoveAsync(stdTemp);
await roomService.SaveAsync();
Console.WriteLine($"RemoveAsync: після видалення номера 103 залишилось {((await roomService.ReadAllAsync()).Count())} стандартних номерів");

Console.WriteLine("\n--- Зв'язки у SQLite ---");
var loadedBookings = await db.Bookings
    .Include(b => b.Room)
    .Include(b => b.Guest).ThenInclude(g => g!.LoyaltyCard)
    .Include(b => b.Services)
    .ToListAsync();

foreach (var b in loadedBookings)
{
    string services = string.Join(", ", b.Services.Select(s => s.Name));
    Console.WriteLine($"  Бронь #{b.Id}: {b.Guest!.FullName} (картка {b.Guest.LoyaltyCard!.CardNumber}, -{b.Guest.LoyaltyCard.DiscountPercent}%) -> номер {b.Room!.Number}, {b.Nights} ночі, послуги: {services}");
}

Console.WriteLine("\n--- Додаткове завдання: NoSQL (LiteDB) ---");
string nosqlFile = "hotel_nosql.db";
if (File.Exists(nosqlFile))
{
    File.Delete(nosqlFile);
}

using var nosqlRooms = new LiteDbRepository<StandardRoomModel>(nosqlFile);
using var nosqlGuests = new LiteDbRepository<GuestModel>(nosqlFile);

var nr1 = new StandardRoomModel { Id = 1, Number = 201, PricePerNight = 1500, Capacity = 2, HasBalcony = true, BedType = "двоспальне", Floor = 2 };
var nr2 = new StandardRoomModel { Id = 2, Number = 202, PricePerNight = 1250, Capacity = 2, HasBalcony = false, BedType = "два односпальні", Floor = 2 };
await nosqlRooms.AddAsync(nr1);
await nosqlRooms.AddAsync(nr2);

nr2.PricePerNight = 1320;
await nosqlRooms.Update(nr2);

var ng1 = new GuestModel { Id = 1, FullName = "Тарас Мельник", Phone = "+380931112244", Email = "taras@example.com" };
var ng2 = new GuestModel { Id = 2, FullName = "Олена Савченко", Phone = "+380951234567", Email = "olena@example.com" };
await nosqlGuests.AddAsync(ng1);
await nosqlGuests.AddAsync(ng2);

var savedNosqlRooms = (await nosqlRooms.GetAllAsync()).ToList();
var savedNosqlGuests = (await nosqlGuests.GetAllAsync()).ToList();
Console.WriteLine($"LiteDB ({nosqlFile}): номерів = {savedNosqlRooms.Count}, гостей = {savedNosqlGuests.Count}");
foreach (var r in savedNosqlRooms)
{
    Console.WriteLine($"  NoSQL Room #{r.Id}: номер {r.Number}, {r.PricePerNight:F2} грн, {r.BedType}, {r.Floor} поверх");
}
foreach (var g in savedNosqlGuests)
{
    Console.WriteLine($"  NoSQL Guest #{g.Id}: {g.FullName}, {g.Phone}");
}

// Зберігаємо дамп NoSQL лише якщо передано шлях аргументом (для чистого скріну у звіті)
if (args.Length > 0)
{
    var dump = new
    {
        StandardRoomModel = savedNosqlRooms,
        GuestModel = savedNosqlGuests
    };
    await File.WriteAllTextAsync(args[0], JsonSerializer.Serialize(dump, new JsonSerializerOptions { WriteIndented = true }));
}
