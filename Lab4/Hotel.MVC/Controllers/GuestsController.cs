using Hotel.Infrastructure;
using Hotel.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.MVC.Controllers;

public class GuestsController : Controller
{
    private readonly HotelContext _context;

    public GuestsController(HotelContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var guests = await _context.Guests.OrderBy(g => g.FullName).ToListAsync();
        return View(guests);
    }

    public IActionResult Create()
    {
        return View(new GuestModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GuestModel guest)
    {
        if (!ModelState.IsValid)
        {
            return View(guest);
        }

        guest.ExternalId = Guid.NewGuid();
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }
        return View(guest);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GuestModel guest)
    {
        var existing = await _context.Guests.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(guest);
        }

        existing.FullName = guest.FullName;
        existing.Phone = guest.Phone;
        existing.Email = guest.Email;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest != null)
        {
            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
