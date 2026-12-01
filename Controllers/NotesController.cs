
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;
using System.Security.Claims;

namespace NotesApi.Controllers;

[ApiController]
[Route("notes")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly NotesDbContext db;

    public NotesController(NotesDbContext db)
    {
        this.db = db;
    }

    private int OwnerId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : 0;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var notes = await db.Notes
            .Where(n => n.UserId == OwnerId)
            .Select(n => new NoteDto
            {
                Id = n.Id,
                Content = n.Content
            })
            .ToListAsync();

        return Ok(notes);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateNoteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
        {
            return BadRequest();
        }

        var note = new Note
        {
            Content = dto.Content,
            UserId = OwnerId
        };

        db.Notes.Add(note);
        await db.SaveChangesAsync();

        return StatusCode(201, new NoteDto
        {
            Id = note.Id,
            Content = note.Content
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateNoteDto dto)
    {
        if (dto.Id != id)
        {
            return BadRequest();
        }

        var note = await db.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == OwnerId);

        if (note == null)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(dto.Content))
        {
            return BadRequest();
        }

        note.Content = dto.Content;

        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await db.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == OwnerId);

        if (note == null)
        {
            return Forbid();
        }

        db.Notes.Remove(note);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
