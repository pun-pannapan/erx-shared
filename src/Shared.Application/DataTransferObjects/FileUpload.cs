using Microsoft.AspNetCore.Http;

namespace Shared.Application.DataTransferObjects;

public class FileUpload
{
    public IFormFile File { get; set; }
    public string Type { get; set; }
}
