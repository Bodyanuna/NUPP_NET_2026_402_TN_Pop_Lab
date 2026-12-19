using Hotel.Common;
using Hotel.Infrastructure.Models;
using Hotel.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.REST.Controllers;

[ApiController]
[Route("api/guests")]
[Authorize(Roles = "Receptionist,Admin")]
public class GuestsController : ControllerBase
{
    private readonly ICrudServiceAsync<GuestModel> _guestService;

    public GuestsController(ICrudServiceAsync<GuestModel> guestService)
    {
        _guestService = guestService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestDto>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        var items = (page.HasValue && amount.HasValue)
            ? await _guestService.ReadAllAsync(page.Value, amount.Value)
            : await _guestService.ReadAllAsync();

        var result = items.Select(ToDto).ToList();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GuestDto>> GetById(Guid id)
    {
        var item = await _guestService.ReadAsync(id);
        if (item == null)
        {
            return NotFound();
        }
        return Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<GuestDto>> Create([FromBody] SaveGuestDto dto)
    {
        var model = new GuestModel
        {
            ExternalId = Guid.NewGuid(),
            FullName = dto.FullName,
            Phone = dto.Phone,
            Email = dto.Email
        };

        await _guestService.CreateAsync(model);
        await _guestService.SaveAsync();

        var created = ToDto(model);
        return CreatedAtAction(nameof(GetById), new { id = created.ExternalId }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GuestDto>> Update(Guid id, [FromBody] SaveGuestDto dto)
    {
        var existing = await _guestService.ReadAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.FullName = dto.FullName;
        existing.Phone = dto.Phone;
        existing.Email = dto.Email;

        await _guestService.UpdateAsync(existing);
        await _guestService.SaveAsync();

        return Ok(ToDto(existing));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _guestService.ReadAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        await _guestService.RemoveAsync(existing);
        await _guestService.SaveAsync();
        return NoContent();
    }

    private static GuestDto ToDto(GuestModel m) => new()
    {
        ExternalId = m.ExternalId,
        FullName = m.FullName,
        Phone = m.Phone,
        Email = m.Email
    };
}
