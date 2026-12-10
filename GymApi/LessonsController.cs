using Edzoterem.DTOs;
using Edzoterem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Edzoterem;

[ApiController]
public class LessonsController : ControllerBase
{
    private readonly GymdbContext _context;

    public LessonsController(GymdbContext context)
    {
        _context = context;
    }

    [HttpPost("/lessons/newLesson")]
    public async Task<IActionResult> NewLesson(NewLessonDto dto)
    {
        try
        {
            if (dto == null
                || string.IsNullOrWhiteSpace(dto.Name)
                || string.IsNullOrWhiteSpace(dto.Trainer)
                || dto.DurationMinutes <= 0
                || dto.Level <= 0)
            {
                return BadRequest(new { message = "Hiányzó vagy hibás adatok", result = (object?)null });
            }

            if (await _context.Lessons.AnyAsync(l => l.Name == dto.Name))
                return Conflict(new { message = "Már van ilyen óra", result = (object?)null });

            var lesson = new Lesson
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Trainer = dto.Trainer,
                DurationMinutes = dto.DurationMinutes,
                Level = dto.Level,
                RegTime = DateTime.Now
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                message = "Az óra sikeresen létrehozva",
                result = new
                {
                    lesson.Id,
                    lesson.Name,
                    lesson.Trainer,
                    lesson.DurationMinutes,
                    lesson.Level,
                    lesson.RegTime
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }

    [HttpGet("/lessons/allLesson")]
    public async Task<IActionResult> AllLessons()
    {
        try
        {
            var lessons = await _context.Lessons
                .OrderBy(l => l.Name)
                .Select(l => new
                {
                    l.Id,
                    l.Name,
                    l.Trainer,
                    l.DurationMinutes,
                    l.Level,
                    l.RegTime
                })
                .ToListAsync();

            if (lessons.Count == 0)
                return NotFound(new { message = "Nincs egyetlen óra sem", result = (object?)null });

            return Ok(new { message = "Sikeres lekérdezés", result = lessons });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }

    [HttpGet("/lessons/byId")]
    public async Task<IActionResult> LessonById([FromQuery] Guid? id)
    {
        try
        {
            if (id == null)
                return BadRequest(new { message = "Hiányzó vagy hibás azonosító", result = (object?)null });

            var lesson = await _context.Lessons
                .Where(l => l.Id == id)
                .Select(l => new
                {
                    l.Id,
                    l.Name,
                    l.Trainer,
                    l.DurationMinutes,
                    l.Level,
                    l.RegTime
                })
                .FirstOrDefaultAsync();

            if (lesson == null)
                return NotFound(new { message = "Nincs ilyen azonosítójú óra", result = (object?)null });

            return Ok(new { message = "Sikeres lekérdezés", result = lesson });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }

    [HttpPut("/lessons/update")]
    public async Task<IActionResult> UpdateLessonById([FromQuery] Guid? id, NewLessonDto newLessonDto)
    {
        try
        {
            if (id == null
                || newLessonDto == null
                || string.IsNullOrWhiteSpace(newLessonDto.Name)
                || string.IsNullOrWhiteSpace(newLessonDto.Trainer)
                || newLessonDto.DurationMinutes <= 0
                || newLessonDto.Level <= 0)
            {
                return BadRequest(new { message = "Hiányzó vagy hibás adatok", result = (object?)null });
            }
            
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null)
                return NotFound(new { message = "Nincs ilyen azonosítójú óra", result = (object?)null });
            
            if (await _context.Lessons.AnyAsync(l => l.Name == newLessonDto.Name && l.Id != id))
                return Conflict(new { message = "Már van ilyen nevű óra", result = (object?)null });
            
            lesson.Name = newLessonDto.Name;
            lesson.Trainer = newLessonDto.Trainer;
            lesson.DurationMinutes = newLessonDto.DurationMinutes;
            lesson.Level = newLessonDto.Level;
            
            await _context.SaveChangesAsync();
            
            return Ok(new
            {
                message = "Az óra sikeresen módosítva",
                result = new { lesson.Id, lesson.Name, lesson.Trainer, lesson.DurationMinutes, lesson.Level, lesson.RegTime }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }

    [HttpDelete("/lessons/deleteLesson")]
    public async Task<IActionResult> DeleteLessonById([FromQuery] Guid? id)
    {
        try
        {
            if (id == null)
            {
                return BadRequest(new { message = "Hiányzó vagy hibás azonosító", result = (object?)null });
            }

            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null)
            {
                return NotFound(new { message = "Nincs ilyen azonosítójú óra", result = (object?)null });
            }

            _context.Lessons.Remove(lesson);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Az óra sikeresen törölve",
                result = new { lesson.Id, lesson.Name, lesson.Trainer, lesson.DurationMinutes, lesson.Level, lesson.RegTime }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }
}
