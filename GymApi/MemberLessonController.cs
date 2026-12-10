using Edzoterem.DTOs;
using Edzoterem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Edzoterem;

[ApiController]
public class MemberLessonController : ControllerBase
{
    private readonly GymdbContext _context;

    public MemberLessonController(GymdbContext context)
    {
        _context = context;
    }

    [HttpPost("/memberlesson/assignLesson")]
    public async Task<IActionResult> AssignLesson(AssignLessonDto dto)
    {
        try
        {
            if (dto == null || dto.MemberId == null || dto.LessonId == null)
            {
                return BadRequest(new { message = "Hiányzó vagy hibás azonosító", result = (object?)null });
            }

            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == dto.MemberId);
            if (member == null)
                return NotFound(new { message = "Nincs ilyen azonosítójú tag", result = (object?)null });

            var lesson = await _context.Lessons.FindAsync(dto.LessonId);
            if (lesson == null)
                return NotFound(new { message = "Nincs ilyen azonosítójú óra", result = (object?)null });

            if (member.Lessons.Any(l => l.Id == lesson.Id))
                return Conflict(new { message = "A tag már fel van véve erre az órára", result = (object?)null });

            member.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                message = "A tag sikeresen hozzárendelve az órához",
                result = new { memberId = member.Id, lessonId = lesson.Id }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }

    [HttpDelete("/memberlesson/deleteLesson")]
    public async Task<IActionResult> DeleteLesson(AssignLessonDto dto)
    {
        try
        {
            if (dto == null || dto.MemberId == null || dto.LessonId == null)
                return BadRequest(new { message = "Hiányzó vagy hibás azonosító", result = (object?)null });

            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == dto.MemberId);
            if (member == null)
                return NotFound(new { message = "Nincs ilyen azonosítójú tag", result = (object?)null });

            var lesson = await _context.Lessons.FindAsync(dto.LessonId);
            if (lesson == null)
                return NotFound(new { message = "Nincs ilyen azonosítójú óra", result = (object?)null });

            if (!member.Lessons.Any(l => l.Id == lesson.Id))
                return Conflict(new { message = "Nem létező összerendelés", result = (object?)null });

            member.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "A tag sikeresen eltávolítva az óráról",
                result = new { memberId = member.Id, lessonId = lesson.Id }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }

    [HttpGet("/memberlesson/allMembersAllLessons")]
    public async Task<IActionResult> GetAllMembersAllLessons()
    {
        try
        {
            var members = await _context.Members.Include(m => m.Lessons).ToListAsync();

            return Ok(new { message = "Sikeres lekérdezés", result = members });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }

    [HttpGet("/memberlesson/memberAndLessons")]
    public async Task<IActionResult> GetMemberAndLessons([FromQuery] Guid? id)
    {
        try
        {
            if (id == null)
                return BadRequest(new { message = "Hiányzó vagy hibás azonosító", result = (object?)null });

            var member = await _context.Members.Include(m => m.Lessons).Where(m => m.Id == id).FirstOrDefaultAsync();
            if (member == null)
                return NotFound(new{ message = "Nincs ilyen azonosítójú tag", result = (object?)null });

            return Ok(new
            {
                message = "Sikeres lekérdezés", result = member
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
        }
    }
}
