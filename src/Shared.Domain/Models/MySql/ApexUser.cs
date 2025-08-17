namespace Shared.Domain.Models.MySql;

public class ApexUser
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string EmailAddress { get; set; }
    public bool IsEmailVerified { get; set; }
    public int AccountId { get; set; }
    public DateTime CreatedDateTime { get; set; }
}
