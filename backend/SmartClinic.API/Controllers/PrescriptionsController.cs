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
    [ApiController]
    [Authorize]
    public class PrescriptionsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PrescriptionsController(AppDbContext db) => _db = db;

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [Authorize(Roles = "Doctor")]
        [HttpPost]
        public async Task<IActionResult> Create(CreatePrescriptionDto dto)
        {
            var appt = _db.Appointments.FirstOrDefault(a => a.Id == dto.AppointmentId && a.Doctor.UserId == UserId && a.Status != AppointmentStatus.Cancelled);
            if (appt == null)
            { return NotFound(new { message = "Appointment not found" }); }

            if (await _db.Prescriptions.AnyAsync(p => p.AppointmentId == dto.AppointmentId))
                return BadRequest(new {message = "Prescription alredy exists" });

            var p = new Prescription
            {
                AppointmentId = dto.AppointmentId,
                Diagnosis = dto.Diagnosis,
                Notes = dto.Notes,
                Items = dto.Items.Select(i => new PrescriptionItem
                {
                    MedicineName = i.MedicineName,
                    Dosage = i.Dosage,
                    Frequency = i.Frequency,
                    Duration = i.Duration
                }).ToList()
            };
            _db.Prescriptions.Add(p);
            appt.Status = AppointmentStatus.Completed;
            await _db.SaveChangesAsync();
            return Ok(new { message = "Prescription saved" });

        }
    }
}
