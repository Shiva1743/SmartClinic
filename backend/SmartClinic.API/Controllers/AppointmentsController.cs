using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinic.API.Data;
using SmartClinic.API.DTOs;
using SmartClinic.API.Models;
using System.Security.Claims;

namespace SmartClinic.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        public AppointmentsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("slots")]
        public async Task<IActionResult> Slots(int doctorId, string sdate)
        {
            if (!DateOnly.TryParse(sdate, out var d))
            {
                return BadRequest(new { message = "Date format should be yyyy-MM-dd " });
            }
            return Ok(await GetSlots(doctorId, d));
        }

        [Authorize(Roles = "Patient")]
        [HttpPost]
        public async Task<IActionResult> BookAppointment(BookAppointmentDto dto)
        {
            if (!DateOnly.TryParse(dto.Date, out var date) || !TimeOnly.TryParse(dto.StartTime, out var start))
            {
                return BadRequest(new { message = "Invalid date or time" });
            }
            var patient = await _db.Patients.FirstOrDefaultAsync(p => p.UserId == UserId);
            if (patient == null)
            {
                return BadRequest(new { message = "Patient profile not found" });
            }
            var isSlotAvailable = (await GetSlots(dto.DoctorId, date)).FirstOrDefault(s => s.SlotStart == start);

            if (isSlotAvailable == null || !isSlotAvailable.IsAvailable)
            {
                return BadRequest(new { message = "slot not available" });
            }
            var appt = new Appointment
            {
                DoctorId = dto.DoctorId,
                PatientId = patient.Id,
                AppointmentDate = date,
                StartTime = isSlotAvailable.SlotStart,
                EndTime = isSlotAvailable.SlotEnd,
                Symptoms = dto.Symptoms,
                AiSuggestion = dto.AiSuggestion
            };
            _db.Appointments.Add(appt);
            try{
                await _db.SaveChangesAsync();
            } catch (DbUpdateException)
            {
                return Conflict(new { message = "Slot just bookd ,Please select another slot." });
            }
            return Ok(new { id = appt.Id, message = "Appointment booked" });
        }

        [Authorize(Roles = "Patient")]
        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> cancel(int id)
        {
            var appt =  _db.Appointments.FirstOrDefault(a => a.Id == id && a.Patient.UserId == UserId);
            if (appt == null)
            {
                return NotFound();
            }
            if (appt.Status != AppointmentStatus.Booked)
            {
                return BadRequest(new { message = "ONly booked appointment can be cancelled" });
            }
            appt.Status = AppointmentStatus.Cancelled;
            await _db.SaveChangesAsync();

            return Ok(new { message = "Cancelled" });
        }

        //List of doctor's appointments
        [Authorize(Roles = "Doctor")]
        [HttpGet("today")]
        public async Task<IActionResult> Today()
        {
            var date = DateOnly.FromDateTime(DateTime.Today);
            var list = await _db.Appointments.AsNoTracking()
                        .Where(a => a.Doctor.UserId  == UserId && a.AppointmentDate == date && a.Status != AppointmentStatus.Cancelled)
                        .OrderBy(a => a.StartTime)
                        .Select(a => new AppointmentDto(
                            a.Id,a.DoctorId,a.Doctor.User.FullName, a.Doctor.Department.Name, a.Patient.User.FullName,
                            a.Symptoms,
                             a.AppointmentDate, a.StartTime, a.Status,
                             _db.Prescriptions.Any(p => p.AppointmentId == a.Id))
                            )
                        .ToListAsync();
            return Ok(list);
        }

        // patient's all appointments
        [Authorize(Roles = "Patient")]
        [HttpGet("my")]
        public async Task<IActionResult> My()
        {
            var list = await _db.Appointments.AsNoTracking()
            .Where(a => a.Patient.UserId == UserId)
            .OrderByDescending(a => a.AppointmentDate).ThenByDescending(a =>
           a.StartTime)
            .Select(a => new AppointmentDto(a.Id, a.DoctorId,
           a.Doctor.User.FullName,
            a.Doctor.Department.Name, a.Patient.User.FullName,
           a.Symptoms,
            a.AppointmentDate, a.StartTime, a.Status,
            _db.Prescriptions.Any(p => p.AppointmentId == a.Id)))
            .ToListAsync();
            return Ok(list);

        }


        // Stored Procedure call using EF Cores
        [HttpGet("slots")]
        private Task<List<SlotDto>> GetSlots(int doctorId, DateOnly sdate)
        {
            var d = sdate.ToDateTime(TimeOnly.MinValue);
            return _db.Slots.FromSqlInterpolated($"EXEC sp_GetAvailableSlots {doctorId} , {d}").ToListAsync();
        }
    }
}
