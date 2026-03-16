using EmployeeDashboard.Repositories;
using EmployeeDashboard.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController(
    EmployeeRepository     repo,
    DynamicSearchService   searchService,
    ReflectionService      reflectionService) : ControllerBase
{
    // ── IEnumerable + yield return ────────────────────────────────────────────

    /// <summary>GET /api/employees — lazy sequence via yield return in the repo.</summary>
    [HttpGet]
    public IActionResult GetAll()
    {
        var employees = repo.GetAll();   // returns IEnumerable, nothing evaluated yet
        return Ok(employees);            // ASP.NET enumerates it while serializing
    }

    /// <summary>GET /api/employees/departments — distinct departments via yield return.</summary>
    [HttpGet("departments")]
    public IActionResult GetDepartments() => Ok(repo.GetDepartments());

    /// <summary>GET /api/employees/department/{dept} — filtered lazy sequence.</summary>
    [HttpGet("department/{department}")]
    public IActionResult GetByDepartment(string department) =>
        Ok(repo.GetByDepartment(department));

    // ── dynamic ───────────────────────────────────────────────────────────────

    /// <summary>GET /api/employees/search?skill=... — results shaped at runtime with dynamic.</summary>
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string skill)
    {
        if (string.IsNullOrWhiteSpace(skill))
            return BadRequest(new { error = "skill param is required" });

        var results = searchService.Search(repo.GetAll(), skill).ToList();
        return Ok(new { skill, resultCount = results.Count, results });
    }

    // ── Reflection ────────────────────────────────────────────────────────────

    /// <summary>GET /api/employees/inspect/{id} — live property values via reflection.</summary>
    [HttpGet("inspect/{id:int}")]
    public IActionResult Inspect(int id)
    {
        var employee = repo.GetById(id);
        return employee is null ? NotFound() : Ok(reflectionService.Inspect(employee));
    }

    /// <summary>GET /api/employees/schema — type metadata via reflection, no instance needed.</summary>
    [HttpGet("schema")]
    public IActionResult Schema() => Ok(reflectionService.GetSchema());
}
