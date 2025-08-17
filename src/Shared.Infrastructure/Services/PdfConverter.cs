using Shared.Application.Interfaces;
using System.Text;

namespace Shared.Infrastructure.Services;

internal class PdfConverter : IPdfConverter
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly IJsonSerializer _jsonSerializer;

    public PdfConverter(
        IHttpClientFactory clientFactory,
        IJsonSerializer jsonSerializer)
    {
        _clientFactory = clientFactory;
        _jsonSerializer = jsonSerializer;
    }

    public async Task<Stream> GetPdfStreamAsync(string templateUrl, object data, string password = default, string headerUrl = default)
    {
        using var client = _clientFactory.CreateClient("PdfService");
        var parameters = new
        {
            url = templateUrl,
            json = _jsonSerializer.Serialize(data),
            password = password,
            headerUrl = headerUrl
        };
        var json = _jsonSerializer.Serialize(parameters);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync("/pdf", content);
        if (!response.IsSuccessStatusCode) throw new Exception(await response.Content.ReadAsStringAsync());
        var stream = await response.Content.ReadAsStreamAsync();
        return stream;
    }
}
