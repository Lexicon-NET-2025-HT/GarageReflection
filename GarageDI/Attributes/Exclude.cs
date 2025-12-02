namespace GarageDI.Attributes;

/// <summary>
/// Marks a property to be excluded from user input/display operations.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
class Exclude : Attribute
{
}
