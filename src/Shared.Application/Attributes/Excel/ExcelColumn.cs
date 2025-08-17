namespace Shared.Application.Attributes.Excel;

[AttributeUsage(AttributeTargets.Property)]
public class ExcelColumnAttribute : Attribute
{
    public string ColumnName { get; }

    public ExcelColumnAttribute() { }

    public ExcelColumnAttribute(string columnName)
    {
        ColumnName = columnName;
    }
}
