using GarageDI.Attributes;
namespace GarageDI.Entities;

/// <summary>
/// Base class for all vehicle types in the garage system.
/// </summary>
public abstract class Vehicle : IVehicle
{
    private string regNo = string.Empty;
    private string color = string.Empty;

    /// <summary>
    /// Gets or sets the registration number of the vehicle.
    /// </summary>
    [Exclude]
    public static Predicate<string>? CheckNumber { get; internal set; } 

    [Exclude]
    public string Name { get; }


    public Vehicle()
    {
        Name = GetType().Name;
    }


    [Beautify("Registration number")]
    [Order(1)]
    /// <summary>
    /// Gets or sets the registration number of the vehicle.
    /// </summary>
    public string RegNo
    {
        get => regNo;
        set 
        {
            if (CheckNumber is not null && CheckNumber(value.ToUpper()))
                regNo = value.ToUpper();
        }
    }


    /// <summary>
    /// Gets or sets the color of the vehicle.
    /// </summary>
    public string Color
    {
        get { return color; }
        set { color = value.ToUpper(); }
    }

    [Beautify("Number of wheels")]
    public int NrOfWheeels { get; set; } //ToDo: some validation here to or change to uint :)

    /// <summary>
    /// Gets or sets a property value by name using reflection.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <returns>The value of the property.</returns>
    [Exclude]
    public virtual object this[string name]
    {
        get
        {
            PropertyInfo? prop = GetType().GetProperty(name);

            if (prop != null)
                return prop.GetValue(this)!;
            else
                throw new ArgumentNullException("Invalid property name");

        }
        set
        {
            PropertyInfo? prop = GetType().GetProperty(name);
            if (prop != null)
                prop.SetValue(this, value);
            else
                throw new ArgumentNullException("Invalid property name");
        }
    }

    /// <summary>
    /// Gets a string representation of the vehicle's information.
    /// </summary>
    /// <returns>A formatted string containing the vehicle's details.</returns>
    public virtual string GetInfo()
    {
        var builder = new StringBuilder().Append($"[{this.GetType().Name}]\t\t");

        Array.ForEach(PropertyService.GetProperties(this.GetType()),
                       p => builder.Append($" {p.GetDisplayText()}:{p.GetValue(this)}"));

        return builder.ToString();
    }
}
