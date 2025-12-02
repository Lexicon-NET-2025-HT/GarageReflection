using GarageDI.DTOs;
using System.Diagnostics.CodeAnalysis;

namespace GarageDI.Garage;

/// <summary>
/// Handles garage operations such as parking, unparking, searching, and loading vehicles.
/// </summary>
class GarageHandler : IGarageHandler
{
    private IGarage<IVehicle> garage;
    private readonly IUtil util;
    private readonly IGaragePersistenceService persitiance;

    public GarageHandler(IGarage<IVehicle> garage, IUtil util, IGaragePersistenceService persitiance)
    {
        this.garage = garage;
        this.util = util;
        this.persitiance = persitiance;
    }

    /// <summary>
    /// Returns true if the garage is full.
    /// </summary>
    public bool IsGarageFull => garage.IsFull;

    /// <summary>
    /// Gets all vehicles information currently parked in the garage.
    /// </summary>
    /// <returns>List of strings of all parked vehicles Info.</returns>
    public IEnumerable<string> GetVehicleInfo()
    {
        return garage.Select(v => v.GetInfo()).ToList();
    }

    /// <summary>
    /// Gets the count of vehicles by type.
    /// </summary>
    /// <returns>List of vehicle counts by type.</returns>
    public List<VehicleCountDTO> GetByType()
    {
        return garage.GroupBy(v => v.GetType().Name)
                     .Select(v => new VehicleCountDTO(v.Key, v.Count()))
                     .ToList();
    }

    /// <summary>
    /// Creates a vehicle instance from a DTO.
    /// </summary>
    /// <param name="dto">The vehicle DTO.</param>
    /// <returns>The created vehicle.</returns>
    public IVehicle GetVehicle(IVehicle vehicle)
    {
        PropertyInfo[] propertiesToAskFor = PropertyService.GetProperties(vehicle.GetType());

        foreach (var prop in propertiesToAskFor)
        {
            switch (Type.GetTypeCode(prop.PropertyType))
            {
                case TypeCode.Int32:
                    prop.SetValue(vehicle, util.AskForInt(prop.GetDisplayText()));
                    break;
                case TypeCode.String:
                    string value;
                   
                    if (prop.Name == nameof(IVehicle.RegNo))
                    {
                        do
                        {
                            value = util.AskForString(prop.GetDisplayText());
                            vehicle[prop.Name] = value;
                        } while (string.IsNullOrEmpty(vehicle.RegNo)); 
                    }
                    else
                    {
                        value = util.AskForString(prop.GetDisplayText());
                        vehicle[prop.Name] = value;
                    }
                    break;
            }
        }

        return vehicle;
    }

    /// <summary>
    /// Searches for vehicles matching the given VehicleTypeInfo.
    /// </summary>
    /// <param name="VehicleTypeInfo">The vehicle DTO with search criteria.</param>
    /// <returns>Enumerable of matching vehicles.</returns>
    public IEnumerable<IVehicle> SearchVehicle(VehicleTypeInfo? typeInfo)
    {
        var properties = typeInfo is null ? PropertyService.GetProperties<Vehicle>() : 
                                            PropertyService.GetProperties(typeInfo.Type);

        var result = typeInfo is null ?     garage :
                                            garage.Where(v => v.GetType() == typeInfo.Type);

        
        foreach (var prop in properties)
        {
            var searchWord = util.AskForString(prop.GetDisplayText()).ToUpper();

            if(searchWord != "X") 
                result = result.Where(v => v[prop.Name].ToString() == searchWord);
        }

        return result.ToList();
    }

  
    /// <summary>
    /// Parks a vehicle in the garage.
    /// </summary>
    /// <param name="v">The vehicle to park.</param>
    /// <returns>True if parked successfully, otherwise false.</returns>
    public bool Park(IVehicle v)
    {
        return garage.Park(v);
    }

    /// <summary>
    /// Gets a vehicle by registration number.
    /// </summary>
    /// <param name="regNo">The registration number.</param>
    /// <returns>The vehicle if found, otherwise null.</returns>
    public IVehicle? Get(string regNo)
    {
        return garage.FirstOrDefault(v => v.RegNo == regNo);
    }

    /// <summary>
    /// Unparks a vehicle by registration number.
    /// </summary>
    /// <param name="regNo">The registration number.</param>
    /// <returns>True if unparked successfully, otherwise false.</returns>
    public bool Leave(string regNo)
    {
        var match = Get(regNo);
        return match is not null && garage.Leave(match);
    }
    
    /// <summary>
    /// Loads a garage from persistent storage and populates it with vehicles.
    /// </summary>
    public void Load()
    {
        var dto = persitiance.LoadGarage(garage.Name); //ToDo: Get GarageName as parameter 
        garage = new InMemoryGarage<IVehicle>(new Settings { Name = dto.Name, Size = dto.Capacity}, persitiance);
        foreach (var vehicle in dto.Vehicles) 
                        garage.Park(vehicle);
    }

    /// <summary>
    /// Seeds the garage with sample vehicles for testing/demo purposes.
    /// </summary>
    public void Seed()
    {
        Park(new Buss() { RegNo = "A", Seats = 1, Color = "RED" });
        Park(new Buss() { RegNo = "AA", Seats = 2, Color = "RED" });
        Park(new Buss() { RegNo = "AAA", Seats = 3, Color = "BLUE" });
        Park(new Buss() { RegNo = "B", Seats = 1, Color = "BLUE" });
        Park(new Buss() { RegNo = "BB", Seats = 2, Color = "RED" });
        Park(new Buss() { RegNo = "BBB", Seats = 3, Color = "BLUE" });
        Park(new Car() { RegNo = "BBBB", Color = "BLUE" });
        Park(new Car() { RegNo = "BBBBB", Color = "RED" });
    }

}
