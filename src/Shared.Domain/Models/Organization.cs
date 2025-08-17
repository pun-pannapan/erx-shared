using Shared.Domain.Attributes;

namespace Shared.Domain.Models;

[DatabaseName("verification")]
[ContainerName("organizations")]
public class Organization : IBaseModel
{
    public string Id { get; set; }
    public string NameThai { get; set; }
    public string NameEnglish { get; set; }
    public string Description { get; set; }
    public bool IsDeleted { get; set; }
    public string EmailAddress { get; set; }
    public string WebHookUrl { get; set; }
    public string InitializationVector { get; set; }
    public string OrganizationSecret { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedDateTime { get; set; }
    public string UpdatedBy { get; set; }
    public DateTime UpdatedDateTime { get; set; }
}
