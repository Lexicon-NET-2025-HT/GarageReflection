#nullable disable

namespace GarageDI.DTOs;

/// <summary>
/// Data transfer object for garage information.
/// </summary>
public class GarageDTO
{
    /// <summary>
    /// Gets or sets the name of the garage.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets the capacity of the garage.
    /// </summary>
    public int Capacity { get; set; }
    /// <summary>
    /// Gets or sets the collection of vehicles in the garage.
    /// </summary>
    public IEnumerable<IVehicle> Vehicles { get; set; } = new List<IVehicle>();
}


