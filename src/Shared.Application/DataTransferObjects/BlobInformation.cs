namespace Shared.Application.DataTransferObjects;

public class BlobInformation
{
    public string FileName { get; set; }
    public string FileDisplayName { get; set; }
    public string Type { get; set; }
    public DateTime UploadedDateTime { get; set; }
    public IDictionary<string, string> Tags { get; set; }
}
