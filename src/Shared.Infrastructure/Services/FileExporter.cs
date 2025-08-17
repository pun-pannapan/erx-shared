using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;
using Shared.Application.Attributes.Excel;
using Shared.Application.Interfaces;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace Shared.Infrastructure.Services;

internal class FileExporter : ICsvExporter, IExcelExporter
{
    public Task<byte[]> ExportAsync(IEnumerable<object> data, bool hasHeaderRecord = true, Encoding encoding = default, CancellationToken cancellationToken = default) =>
        ExportAsync(data, null, hasHeaderRecord, encoding, cancellationToken);

    public async Task<byte[]> ExportAsync(IEnumerable<object> data, string delimeter, bool hasHeaderRecord = true, Encoding encoding = default, CancellationToken cancellationToken = default)
    {
        var enumerable = data.ToList();
        if (!enumerable.Any()) return default;

        delimeter = string.IsNullOrWhiteSpace(delimeter) ? "," : delimeter;
        encoding ??= Encoding.UTF8;
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = delimeter,
            Encoding = encoding,
            HasHeaderRecord = hasHeaderRecord
        };

        await using var memoryStream = new MemoryStream();
        await using var stream = new StreamWriter(memoryStream, encoding);
        await using var csv = new CsvWriter(stream, config);
        await csv.WriteRecordsAsync(enumerable, cancellationToken);
        await csv.FlushAsync();
        await stream.FlushAsync();
        await memoryStream.FlushAsync(cancellationToken);
        return memoryStream.ToArray();
    }

    public async Task<byte[]> ExportAsync<T>(string sheetName, List<T> data)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(sheetName);

        var columnProps = typeof(T).GetProperties().ToList();
        var columnIndex = new Dictionary<string, int>();
        var col = 0;
        for (var i = 0; i < columnProps.Count; i++)
        {
            var ignore = (ExcelIgnore)columnProps[i].GetCustomAttribute(typeof(ExcelIgnore), true);
            if (ignore is not null) continue;

            var p = (ExcelColumnAttribute)columnProps[i].GetCustomAttribute(typeof(ExcelColumnAttribute), true);
            var columnName = string.IsNullOrEmpty(p?.ColumnName) ? columnProps[i].Name : p.ColumnName;
            col += 1;
            worksheet.Cell(1, col).Value = columnName;
            columnIndex.Add(columnProps[i].Name, col);
        }

        var row = 2;
        foreach (var d in data)
        {
            var props = d.GetType().GetProperties().ToList();
            foreach (var prop in props)
            {
                if (!columnIndex.TryGetValue(prop.Name, out var c)) continue;
                worksheet.Cell(row, c).Value = prop.GetValue(d)?.ToString();
            }
            row++;
        }

        await using var memoryStream = new MemoryStream();
        workbook.SaveAs(memoryStream);
        await memoryStream.FlushAsync();
        return memoryStream.ToArray();
    }
}
