namespace Shared.Domain.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class DatabaseNameAttribute : Attribute
{
    public string Name { get; set; }

    public DatabaseNameAttribute(string name)
    {
        Name = name;
    }
}
