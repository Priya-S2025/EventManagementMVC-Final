using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventManagementMVC.Data;
using EventManagementMVC.Models;

namespace EventManagementMVC.Controllers;

[Authorize]
public class EventsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EventsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var events = await _context.Events
            .OrderBy(e => e.Date)
            .ThenBy(e => e.Time)
            .ToListAsync();

        return View(events);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Event { Date = DateTime.Today, Time = new TimeSpan(18, 0, 0) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Event eventItem)
    {
        if (eventItem.Date.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(Event.Date), "Event date cannot be in the past.");
        }

        if (!ModelState.IsValid)
        {
            return View(eventItem);
        }

        _context.Events.Add(eventItem);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Event added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var eventItem = await _context.Events.FindAsync(id);
        if (eventItem == null)
        {
            return NotFound();
        }

        return View(eventItem);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Event eventItem)
    {
        if (id != eventItem.Id)
        {
            return NotFound();
        }

        if (eventItem.Date.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(Event.Date), "Event date cannot be in the past.");
        }

        if (!ModelState.IsValid)
        {
            return View(eventItem);
        }

        try
        {
            _context.Update(eventItem);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Event updated successfully.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await EventExists(eventItem.Id))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var eventItem = await _context.Events.FindAsync(id);
        if (eventItem == null)
        {
            return NotFound();
        }

        _context.Events.Remove(eventItem);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Event deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> EventExists(int id)
    {
        return await _context.Events.AnyAsync(e => e.Id == id);
    }
}
