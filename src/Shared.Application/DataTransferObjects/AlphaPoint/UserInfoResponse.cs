namespace Shared.Application.DataTransferObjects.AlphaPoint;

public class UserInfoResponse
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public bool EmailVerified { get; set; }
    public int AccountId { get; set; }
}
