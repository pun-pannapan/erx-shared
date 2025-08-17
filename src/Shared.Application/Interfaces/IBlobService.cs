using Shared.Application.DataTransferObjects;
using Blob = Shared.Application.DataTransferObjects.Blob;

namespace Shared.Application.Interfaces;

public interface IBlobService
{
    Task<UploadFileResponse> UploadAsync(UploadFileRequest request);
    Task<Blob> GetBlobAsync(string fileName);
    Uri GetDocumentUri(string blobName, int sasExpirationInMinutes = 10);
    Task<List<BlobInformation>> GetAllFilesAsync(string investorId);
    Task DeleteAsync(string fileName, CancellationToken token);
}
