using EmployeeDashboard.Domain;

namespace EmployeeDashboard.Repositories;

/// <summary>
/// Demonstrates IEnumerable and yield return.
///
/// yield return turns a method into a state machine.
/// Execution pauses at each yield, resumes when the caller
/// asks for the next item — no full list is ever built in memory.
/// </summary>
public class EmployeeRepository
{
    private static readonly List<Employee> _seed =
    [
        new() { Id=1,  Name="Alice Nguyen",   Department="Engineering", Role="Senior Developer",    Skills=["C#","ASP.NET","Docker","SQL"],          Salary=95000,  JoinedAt=new(2020,3,15),  AvatarColor="#4f46e5" },
        new() { Id=2,  Name="Bob Keller",     Department="Design",      Role="UI/UX Designer",      Skills=["Figma","CSS","JavaScript","Sketch"],    Salary=78000,  JoinedAt=new(2021,7,1),   AvatarColor="#7c3aed" },
        new() { Id=3,  Name="Carol Martinez", Department="Marketing",   Role="Growth Analyst",      Skills=["SEO","SQL","Analytics","Python"],       Salary=70000,  JoinedAt=new(2019,11,20), AvatarColor="#0891b2" },
        new() { Id=4,  Name="David Osei",     Department="Engineering", Role="DevOps Engineer",     Skills=["Docker","Kubernetes","CI/CD","Python"], Salary=88000,  JoinedAt=new(2022,1,10),  AvatarColor="#059669" },
        new() { Id=5,  Name="Eva Chen",       Department="Engineering", Role="Frontend Developer",  Skills=["React","TypeScript","CSS","Testing"],   Salary=82000,  JoinedAt=new(2021,4,5),   AvatarColor="#dc2626" },
        new() { Id=6,  Name="Frank Addo",     Department="Design",      Role="Brand Designer",      Skills=["Illustrator","Figma","Motion","CSS"],   Salary=72000,  JoinedAt=new(2023,2,14),  AvatarColor="#d97706" },
        new() { Id=7,  Name="Grace Kim",      Department="Marketing",   Role="Content Strategist",  Skills=["SEO","Writing","Analytics","HubSpot"],  Salary=65000,  JoinedAt=new(2020,9,1),   AvatarColor="#7c3aed" },
        new() { Id=8,  Name="Henry Patel",    Department="Engineering", Role="Backend Developer",   Skills=["C#","SQL","Redis","RabbitMQ"],          Salary=91000,  JoinedAt=new(2018,6,30),  AvatarColor="#0891b2" },
        new() { Id=9,  Name="Iris Johnson",   Department="HR",          Role="HR Manager",          Skills=["Recruiting","Analytics","Excel","HR"],  Salary=68000,  JoinedAt=new(2019,3,22),  AvatarColor="#059669" },
        new() { Id=10, Name="Jake Torres",    Department="Engineering", Role="ML Engineer",         Skills=["Python","TensorFlow","SQL","C#"],       Salary=102000, JoinedAt=new(2021,10,8),  AvatarColor="#4f46e5" },
    ];

    /// <summary>
    /// IEnumerable + yield return — lazy, on-demand sequence.
    /// Each employee is produced only when the caller iterates.
    /// The compiler rewrites this into a hidden state-machine class.
    /// </summary>
    public IEnumerable<Employee> GetAll()
    {
        foreach (var employee in _seed)
            yield return employee;   // ← pause here, resume on next MoveNext()
    }

    /// <summary>
    /// yield return with inline filtering — still fully lazy.
    /// Employees that don't match are skipped without being returned.
    /// </summary>
    public IEnumerable<Employee> GetByDepartment(string department)
    {
        foreach (var employee in _seed)
        {
            if (employee.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
                yield return employee;
        }
    }

    public IEnumerable<string> GetDepartments()
    {
        // yield return can also build computed sequences
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in _seed)
            if (seen.Add(e.Department))
                yield return e.Department;
    }

    public Employee? GetById(int id) => _seed.FirstOrDefault(e => e.Id == id);
}
