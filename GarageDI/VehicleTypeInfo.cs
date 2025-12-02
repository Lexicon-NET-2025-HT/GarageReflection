namespace GarageDI;

/// <summary>
/// Represents metadata about a vehicle type discovered through reflection.
/// </summary>
public class VehicleTypeInfo
{
    //ToDo: Refactor propertInfo here? 
    private readonly Func<IVehicle> _factory;
    //private readonly PropertyInfo[] _propertyInfo;
    public string Name { get; }
    public Type Type { get; }
   // public PropertyInfo[] GetPropertyInfo => _propertyInfo;

    public VehicleTypeInfo(Type type)
    {
        Type = type;
        Name = type.Name;
        _factory = () => (IVehicle)Activator.CreateInstance(type)!;
       // _propertyInfo = PropertyService.GetProperties(type);

    }

    public IVehicle CreateInstance() => _factory();
}
