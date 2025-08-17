using Shared.Domain.Attributes;

namespace Shared.Domain.Models;

[DatabaseName("verification")]
[ContainerName("api-keys")]
public class ApiKey : IBaseModel
{
    public string Id { get; set; }
    public string OrganizationId { get; set; }
    public string Description { get; set; }
    public string CreatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDateTime { get; set; }
    public string UpdatedBy { get; set; }
    public DateTime UpdatedDateTime { get; set; }
}
