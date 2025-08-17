namespace Shared.Application.DataTransferObjects;

public class ExportExcelResult
{
    public string FileName { get; set; }
    public string ContentType { get; set; }
    public byte[] Content { get; set; }
}
