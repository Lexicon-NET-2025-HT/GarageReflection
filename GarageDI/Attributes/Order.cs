namespace GarageDI.Attributes;

/// <summary>
/// Specifies the display order for a property.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
class Order : Attribute
{
    public int Value { get; }
    public Order(int value) => Value = value;
}
