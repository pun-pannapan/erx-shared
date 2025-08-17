namespace Shared.Application.Interfaces;

public interface IExcelExporter
{
    public Task<byte[]> ExportAsync<T>(string sheetName, List<T> data);
}
