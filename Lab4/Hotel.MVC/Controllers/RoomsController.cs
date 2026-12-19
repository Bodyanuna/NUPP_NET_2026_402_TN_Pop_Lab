using Hotel.Infrastructure;
using Hotel.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.MVC.Controllers;

public class RoomsController : Controller
{
    private readonly HotelContext _context;

    public RoomsController(HotelContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var rooms = await _context.StandardRooms.OrderBy(r => r.Number).ToListAsync();
        return View(rooms);
    }

    public IActionResult Create()
    {
        return View(new StandardRoomModel { IsAvailable = true, Capacity = 2, Floor = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StandardRoomModel room)
    {
        if (!ModelState.IsValid)
        {
            return View(room);
        }

        room.ExternalId = Guid.NewGuid();
        _context.StandardRooms.Add(room);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var room = await _context.StandardRooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }
        return View(room);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StandardRoomModel room)
    {
        var existing = await _context.StandardRooms.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(room);
        }

        existing.Number = room.Number;
        existing.PricePerNight = room.PricePerNight;
        existing.Capacity = room.Capacity;
        existing.IsAvailable = room.IsAvailable;
        existing.HasBalcony = room.HasBalcony;
        existing.BedType = room.BedType;
        existing.Floor = room.Floor;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var room = await _context.StandardRooms.FindAsync(id);
        if (room != null)
        {
            _context.StandardRooms.Remove(room);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
