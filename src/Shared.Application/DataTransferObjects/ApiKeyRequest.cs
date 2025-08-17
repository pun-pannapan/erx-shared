namespace Shared.Application.DataTransferObjects;

public interface IApiKeyRequest
{
    string ApiKey { get; set; }
    string OrganizationId { get; set; }
    string InitializationVector { get; set; }
}
