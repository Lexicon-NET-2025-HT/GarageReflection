using System.Reflection;
using GarageDI.Attributes;
using GarageDI.Entities;

namespace GarageDI.Extensions;

/// <summary>
/// Generic utility methods for vehicle-related operations.
/// </summary>
internal static class PropertyService
{
    /// <summary>
    /// Caches property arrays for types to improve performance when reflecting properties.
    /// </summary>
    private static readonly Dictionary<Type, PropertyInfo[]> _propertyCache = new();

    /// <summary>
    /// Gets all public properties that are not marked with <see cref="Exclude"/> attribute.
    /// Properties are ordered by their <see cref="Order"/> attribute value (default 100 if not set).
    /// </summary>
    /// <param name="type">The type to reflect on.</param>
    /// <returns>
    /// An array of <see cref="PropertyInfo"/> objects representing the properties that should be included.
    /// </returns>
    public static PropertyInfo[] GetProperties(Type type)
    {
        if (_propertyCache.TryGetValue(type, out var cachedProperties))
            return cachedProperties;

        var properties = type
            .GetProperties()
            .Where(p => !p.IsDefined(typeof(Exclude), true)) 
            .OrderBy(p => p.GetCustomAttribute<Order>()?.Value ?? 100)
            .ToArray();

        _propertyCache[type] = properties;
        return properties;
    }

    /// <summary>
    /// Gets all public properties that are not marked with <see cref="Exclude"/> attribute for a generic vehicle type.
    /// </summary>
    /// <typeparam name="T">The vehicle type implementing <see cref="IVehicle"/>.</typeparam>
    /// <returns>
    /// An array of <see cref="PropertyInfo"/> objects representing the properties that should be included.
    /// </returns>
    public static PropertyInfo[] GetProperties<T>() where T : IVehicle
        => GetProperties(typeof(T));

}
