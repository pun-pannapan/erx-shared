using Shared.Application.DataTransferObjects.AlphaPoint;
using Shared.Domain.Models.MySql;

namespace Shared.Application.Interfaces;

public interface IAlphaPointService
{
    Task<ApexProduct> GetProductByIdAsync(int productId);
    Task<bool> ConfirmWithdrawAsync(string code, int id, CancellationToken cancellationToken);
    Task<TransferFundsResponse> TransferFundsAsync(TransferFundsRequest request, CancellationToken cancellationToken = default);
    Task<UserInfoResponse> GetUserInfoAsync(string oktaId, CancellationToken cancellationToken = default);
    Task<CreateDepositTicketResponse> CreateDepositTicketAsync(CreateDepositTicketRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateDepositTicketStatusAsync(int accountId, long ticketId, decimal paidAmount, bool isCompleted);
    Task<DepositTicketResponse> GetDepositTicketAsync(string oktaId, long ticketNumber, CancellationToken cancellationToken = default);
    Task<CreateWithdrawTicketResponse> CreateWithdrawTicketAsync(CreateWithdrawTicketRequest request, CancellationToken cancellationToken = default);
    Task<WithdrawTicketResponse> GetWithdrawTicketAsync(string oktaId, string requestCode, CancellationToken cancellationToken = default);
    Task<bool> UpdateWithdrawTicketAsync(UpdateWithdrawTicketRequest request, CancellationToken cancellationToken = default);
    Task<List<NegativeBalanceResponse>> GetNegativeBalancesAsync();
    Task<ApexAccount> GetApexAccountByIdAsync(int accountId);
    Task<string> GetApexAccountNameByIdAsync(int accountId);
    Task<List<AccountProviderInfo>> GetAccountProviderListAsync();
}
