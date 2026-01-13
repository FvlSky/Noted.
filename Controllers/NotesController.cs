using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Noted.Data;
using Noted.Models;

namespace Noted.Controllers;

public class NotesController : Controller
{
    private readonly ApplicationDbContext _context;

    public NotesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // READ: List all notes
    public async Task<IActionResult> Index()
    {
        var notes = await _context.Notes.ToListAsync();
        return View(notes);
    }

    // CREATE (GET)
    public IActionResult Create() => View();

    // CREATE (POST)
    [HttpPost]
    public async Task<IActionResult> Create(Note note)
    {
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    // EDIT (GET)
    public async Task<IActionResult> Edit(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null)
        {
            return NotFound();
        }
        return View(note);
    }

    // EDIT (POST)
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Note note)
    {
        if (id != note.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(note);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Notes.Any(e => e.Id == note.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(note);
    }

    // DELETE
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note != null)
        {
            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}