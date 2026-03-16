namespace EmployeeDashboard.Domain;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = [];
    public decimal Salary { get; set; }
    public DateTime JoinedAt { get; set; }
    public string AvatarColor { get; set; } = "#4f46e5";
}
