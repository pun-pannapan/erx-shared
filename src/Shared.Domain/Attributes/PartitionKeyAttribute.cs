namespace Shared.Domain.Attributes;

[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public class PartitionKeyAttribute : Attribute
{
}
