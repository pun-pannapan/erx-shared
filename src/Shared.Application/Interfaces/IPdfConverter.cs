namespace Shared.Application.Interfaces;

public interface IPdfConverter
{
    Task<Stream> GetPdfStreamAsync(string templateUrl, object data, string password = default, string headerUrl = default);
}
