using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinic.API.Data;
using SmartClinic.API.DTOs;
using SmartClinic.API.Models;

namespace SmartClinic.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchedulesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SchedulesController(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        [HttpGet]
        public async Task<IActionResult> Get(int doctorId)
        {
            var list = await _context.DoctorSchedules.AsNoTracking()
                .Where(d => d.DoctorId == doctorId && d.IsActive)
                .OrderBy(s => s.DayOfWeek).ThenBy(d => d.StartTime)
                .Select(s => new { s.Id, s.DoctorId, DayOfWeek = (int)s.DayOfWeek, StartTime = s.StartTime.ToString("HH:mm"), EndTime = s.EndTime.ToString("HH:mm"), s.SlotDurationMinutes, s.IsActive })
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ScheduleSaveDto ds)
        {
            if (!TimeOnly.TryParse(ds.StartTime, out var start) || !TimeOnly.TryParse(ds.EndTime, out var end))
            {
                return BadRequest(new { message = "Time Formate should be 'HH:mm' " });
            }
            if (end <= start)
            {
                return BadRequest(new { message = "End Time Should be > Start Time" });
            }
            if (!await _context.Doctors.AnyAsync(d => d.Id == ds.DoctorId))
            {
                return BadRequest(new { message = "Doctor not found." });
            }
            var day = ds.DayOfWeek;
            var overlap = await _context.DoctorSchedules.AnyAsync(s => s.Id == ds.DoctorId && s.IsActive && s.DayOfWeek == ds.DayOfWeek && s.StartTime < end && start < s.EndTime);
            if (overlap)
            {
                return BadRequest(new { message = "Schedule Timing is overlapping" });
            }
            _context.DoctorSchedules.Add(new DoctorSchedule
            {
                DoctorId = ds.DoctorId,
                DayOfWeek = day,
                StartTime = start, EndTime = end,
                SlotDurationMinutes = ds.SlotDurationMinutes,
            });
            await _context.SaveChangesAsync();
            return Ok(new { message = "Schedule added." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var schedule = await _context.DoctorSchedules.FindAsync(id);
            if (schedule == null)
            {
                return NotFound();
            }
            schedule.IsActive = false; // soft Delete
            await _context.SaveChangesAsync();
            return Ok(new {message = "Removed"});
        }

    }
}
