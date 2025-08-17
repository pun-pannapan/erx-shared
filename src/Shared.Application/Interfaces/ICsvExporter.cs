using System.Text;

namespace Shared.Application.Interfaces;

public interface ICsvExporter
{
    Task<byte[]> ExportAsync(IEnumerable<object> data, bool hasHeaderRecord = true, Encoding encoding = default, CancellationToken cancellationToken = default);
    Task<byte[]> ExportAsync(IEnumerable<object> data, string delimeter, bool hasHeaderRecord = true, Encoding encoding = default, CancellationToken cancellationToken = default);
}
