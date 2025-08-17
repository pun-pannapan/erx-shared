using Shared.Application.DataTransferObjects.AlphaPoint;
using Shared.Domain.DataTransferObjects;
using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;
using Shared.Domain.Enums;
using Shared.Domain.Models;
using Shared.Domain.Models.MySql;

namespace Shared.Application.Interfaces;

public interface IMySqlRepository
{
    Task<ApexUser> GetUserByEmailAsync(string email);
    Task<List<ApexProduct>> GetProductsAsync();
    Task<List<ApexInstrument>> GetInstrumentsAsync();
    Task<Dictionary<int, ApexInstrument>> GetInstrumentsDictionaryAsync();
    Task<ApexInstrument> GetInstrumentByIdAsync(int id);
    Task<ApexProduct> GetProductByIdAsync(int id);
    Task<ApexProduct> GetProductBySymbolAsync(string symbol);
    Task<List<ApexAccountBalance>> GetCurrentBalanceByAccountIdAsync(int accountId);
    Task<int?> GetAccountIdAsync(string oktaId);
    Task<Dictionary<int, string>> GetAccountIdUserNameDictionaryAsync();
    Task<Dictionary<string, int>> GetAccountIdsDictionaryAsync();
    Task<PaginationResponse<DepositTicketResponse>> GetDepositTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, params ApexDepositTicketStatus[] statuses);
    Task<PaginationResponse<TradeTicketResponse>> GetTradeTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? instrumentId = default, Side? side = default);
    Task<PaginationResponse<WithdrawTicketResponse>> GetWithdrawTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, params ApexWithdrawTicketStatus[] statuses);
    Task<PaginationResponse<TransferTicketResponse>> GetTransferHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, ApexTransferState? state = default, ApexTransferType? type = default);
    Task<List<ApexTradeVolume>> GetTradeVolumeByUtcDateAsync(DateTime fromDateUtc, DateTime toDateUtc);
    Task<List<ApexPosition>> GetAccountPositionsAsync(DateTime? utcDateTime = default, int? commandTimeout = default);
    Task<IEnumerable<ApexTrade>> GetDailyTradesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
    Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync();
    Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync(params int[] accountIds);
    Task<ApexLatestTradePrice> GetLatestTradePrice(int instrumentId, DateTime utcDateTime);
    Task<List<ApexDailyReconciliationReport>> GetDailyCashReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId);
    Task<List<ApexDailyReconciliationReport>> GetDailyTokenReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId);
    Task<List<TaxInvoice>> GetTradingFeeTaxInvoiceAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int accountId);
    Task<ApexTradeHistory> GetTradeHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? instrumentId = default, Side? side = default);
    Task<ApexDepositHistory> GetDepositHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params DepositTicketStatus[] statuses);
    Task<ApexWithdrawHistory> GetWithdrawHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params WithdrawTicketStatus[] statuses);
    Task<ApexTransferHistory> GetTransferHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, TransferState? state = default, TransferType? type = default);
    Task<IEnumerable<DailyTradeWithOrder>> GetDailyTradesWithOrderAsync(DateTime utcFromDateTime, DateTime utcToDateTime);
    Task<InstrumentFee> GetFeeByInstrumentAsync(int instrumentId, int accountId = 0);
    Task<LoyaltyFeeProduct> GetLoyaltyFeeAsync();
    IAsyncEnumerable<List<AssetManagerAccountState>> GetDepositKeysAsync(int size);
    Task<IEnumerable<ApexWithdrawTransaction>> GetDailyWithdrawTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
    Task<IEnumerable<DepositTransaction>> GetDailyDepositTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
    Task<IEnumerable<TransferTransaction>> GetDailyTransferTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
    Task<IEnumerable<OrderByState>> GetOrderStatesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
    Task<IEnumerable<DailyTradeConfirmation>> GetDailyTradeConfirmationAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
}
