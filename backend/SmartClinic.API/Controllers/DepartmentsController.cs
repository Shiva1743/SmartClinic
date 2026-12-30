using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinic.API.Data;
using SmartClinic.API.DTOs;
using SmartClinic.API.Models;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _context;
    public DepartmentsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Department
    [HttpGet]
    public async Task<ActionResult> GetDepartment()
    {
        var list = await _context.Departments.OrderBy(d => d.Id).Select(d => new DepartmentDto(
           d.Id, d.Name, d.Description, d.IsActive, d.Doctors.Count)).ToListAsync();
        return Ok(list);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult> Create(Department department)
    {
        var departmentexists = await _context.Departments.AnyAsync(d => d.Name == department.Name);
        if (departmentexists)
        {
            return BadRequest(new { message = "Department already exists." });
        }
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return Ok(department);
    }
    
    // PUT: api/Department/5
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int? id, Department department)
    {
        if (id != department.Id)
        {
            return BadRequest();
        }
        var depart = await _context.Departments.FindAsync(id);
        if(depart == null) return NotFound();

        depart.Name = department.Name;
        depart.Description = department.Description;
        depart.IsActive = department.IsActive;

        await _context.SaveChangesAsync();

        return Ok(new {message = "Updated"});
    }

    // DELETE: api/Department/5
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int? id)
    {
        var department = await _context.Departments.Include(d => d.Doctors).FirstOrDefaultAsync(d => d.Id == id);
        if (department == null)
        {
            return NotFound();
        }
        if (department.Doctors.Count > 0)
        {
            return BadRequest(new {message = "Department has doctors, please delete first."});
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return Ok(new {message = "Department Deleted."});
    }

    /*
    // GET: api/Department/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Department>> GetDepartment(int id)
    {
        var department = await _context.Departments.FindAsync(id);

        if (department == null)
        {
            return NotFound();
        }

        return department;
    }
    */

    private bool DepartmentExists(int? id)
    {
        return _context.Departments.Any(e => e.Id == id);
    }
}
