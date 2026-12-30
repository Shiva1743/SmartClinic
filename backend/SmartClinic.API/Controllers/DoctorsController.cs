using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinic.API.Data;
using SmartClinic.API.DTOs;
using SmartClinic.API.Models;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    public DoctorsController(AppDbContext context,UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: api/Doctor
    [HttpGet]
    public async Task<ActionResult> GetAllDoctor(int? departmentId)
    {
        var q =  _context.Doctors.AsNoTracking().AsQueryable();
        if (departmentId.HasValue)
        {
            q = q.Where(d => d.DepartmentId == departmentId);
        }
        var list = await q.OrderBy(x => x.User.FullName)
                .Select(d => new DoctorDto(d.Id,d.User.FullName,d.User.Email!,d.User.PhoneNumber,
                d.DepartmentId,d.Department.Name,d.Qualification,d.ExperienceYears,d.ConsultationFees))
                .ToListAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult> Create(CreateDoctorDto dto)
    {
        if (!await _context.Departments.AnyAsync(x => x.Id == dto.DepartmentId && x.IsActive))
        {
            return BadRequest(new { message = "Department not found or inactive" });
        }
        await using var tx = _context.Database.BeginTransaction();
        var user = new ApplicationUser
        {
            UserName = dto.FullName,
            Email= dto.Email,
            FullName = dto.FullName,
            PhoneNumber =dto.Phone,
            EmailConfirmed= true,
        };
        var result = await _userManager.CreateAsync(user,dto.Password);
        if (!result.Succeeded) {
            return BadRequest(new {errors = result.Errors.Select(e => e.Description)});
        }
        await _userManager.AddToRoleAsync(user, "Doctor");
        _context.Doctors.Add(new Doctor
        {
              UserId=user.Id,
              DepartmentId=dto.DepartmentId,
              Qualification=dto.Qualification,
              ExperienceYears=dto.ExperienceYears,
              ConsultationFees=dto.ConsultationFees,
        });
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return Ok(new {message="Doctor Created"});
    }
    /*
        // DELETE: api/Doctor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int? id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
   
    // GET: api/Doctor/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Doctor>> GetDoctor(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);

        if (doctor == null)
        {
            return NotFound();
        }

        return doctor;
    }
    // PUT: api/Doctor/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutDoctor(int? id, Doctor doctor)
    {
        if (id != doctor.Id)
        {
            return BadRequest();
        }

        _context.Entry(doctor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!DoctorExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }


    private bool DoctorExists(int? id)
    {
        return _context.Doctors.Any(e => e.Id == id);
    }*/
}
