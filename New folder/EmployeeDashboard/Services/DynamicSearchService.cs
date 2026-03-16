using System.Dynamic;
using EmployeeDashboard.Domain;

namespace EmployeeDashboard.Services;

/// <summary>
/// Demonstrates the 'dynamic' keyword.
///
/// 'dynamic' tells the compiler to skip type-checking for that variable.
/// Resolution happens at runtime via the DLR (Dynamic Language Runtime).
/// ExpandoObject is a dynamic bag that lets us add properties at runtime —
/// something impossible with static types.
/// </summary>
public class DynamicSearchService
{
    /// <summary>
    /// Returns search results whose shape varies at runtime.
    /// A "perfect match" employee gets an extra 'badge' property — a static
    /// type could not conditionally gain or lose fields like this.
    /// </summary>
    public IEnumerable<dynamic> Search(IEnumerable<Employee> employees, string skill)
    {
        foreach (var e in employees)
        {
            var matched = e.Skills
                .Where(s => s.Contains(skill, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matched.Count == 0) continue;

            // dynamic — we build the result object's shape right here, at runtime
            dynamic result = new ExpandoObject();
            var dict = (IDictionary<string, object?>)result;

            dict["id"]             = e.Id;
            dict["name"]           = e.Name;
            dict["department"]     = e.Department;
            dict["role"]           = e.Role;
            dict["avatarColor"]    = e.AvatarColor;
            dict["matchedSkills"]  = matched;
            dict["relevanceScore"] = Math.Round((double)matched.Count / e.Skills.Count * 100, 1);

            // Conditionally add a field — impossible with a regular static class
            if (matched.Count == e.Skills.Count)
                dict["badge"] = "Perfect Match";
            else if (matched.Count >= 2)
                dict["badge"] = "Strong Match";

            yield return result;
        }
    }
}
