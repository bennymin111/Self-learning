using System.Reflection;
using EmployeeDashboard.Domain;

namespace EmployeeDashboard.Services;

/// <summary>
/// Demonstrates Reflection.
///
/// Reflection lets code inspect and interact with types, properties, and
/// methods at runtime — without knowing them at compile time.
/// System.Reflection.PropertyInfo represents a property slot on a type.
/// </summary>
public class ReflectionService
{
    /// <summary>
    /// Inspect a live Employee instance — reads every property's name, CLR type,
    /// and current value using reflection, with no hardcoded property names.
    /// </summary>
    public object Inspect(Employee employee)
    {
        // GetType() returns the runtime Type descriptor — the entry point to reflection
        var type = employee.GetType();

        // GetProperties() returns PropertyInfo[] — metadata about every public property
        var properties = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(prop => new
            {
                name     = prop.Name,
                clrType  = prop.PropertyType.Name,
                value    = prop.GetValue(employee),   // reads the live value via reflection
                canWrite = prop.CanWrite,
            })
            .ToList();

        return new
        {
            typeName      = type.Name,
            fullTypeName  = type.FullName,
            assembly      = type.Assembly.GetName().Name,
            propertyCount = properties.Count,
            properties,
        };
    }

    /// <summary>
    /// Describe the Employee type itself — no instance needed.
    /// typeof() gives us the Type descriptor at compile time.
    /// Useful for building dynamic forms, validators, or documentation.
    /// </summary>
    public object GetSchema()
    {
        var type  = typeof(Employee);   // compile-time type access
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        return new
        {
            typeName      = type.Name,
            @namespace    = type.Namespace,
            propertyCount = props.Length,
            properties    = props.Select(p => new
            {
                name         = p.Name,
                clrType      = p.PropertyType.Name,
                canRead      = p.CanRead,
                canWrite     = p.CanWrite,
                isCollection = typeof(System.Collections.IEnumerable)
                                   .IsAssignableFrom(p.PropertyType)
                               && p.PropertyType != typeof(string),
            }),
        };
    }
}
