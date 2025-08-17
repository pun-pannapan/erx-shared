using Microsoft.Extensions.Options;
using Shared.Application.DataTransferObjects.AlphaPoint;
using Shared.Application.Interfaces;
using Shared.Domain.DataTransferObjects;
using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;
using Shared.Domain.Enums;
using Shared.Domain.Models;
using Shared.Domain.Models.MySql;
using Shared.Infrastructure.Options;

namespace Shared.Infrastructure.Services;

internal class MySqlCacheRepository : IMySqlRepository
{
    private readonly IMySqlRepository _repository;
    private readonly ICache _cache;
    private readonly IOptions<RedisCacheOptions> _options;

    public MySqlCacheRepository(IMySqlRepository repository, ICache cache, IOptions<RedisCacheOptions> options)
    {
        _repository = repository;
        _cache = cache;
        _options = options;
    }

    public async Task<ApexUser> GetUserByEmailAsync(string email)
    {
        var key = $"{nameof(GetUserByEmailAsync)}.{email}";

        if (await _cache.KeyExistsAsync(key))
        {
            return await _cache.GetRecordAsync<ApexUser>(key);
        }

        var result = await _repository.GetUserByEmailAsync(email);
        await _cache.SetRecordAsync(key, result, _options.Value.DefaultTimeSpan ?? TimeSpan.FromMinutes(10));
        return result;
    }

    public async Task<List<ApexProduct>> GetProductsAsync()
    {
        const string key = $"{nameof(GetProductsAsync)}";

        if (await _cache.KeyExistsAsync(key))
        {
            return await _cache.GetRecordAsync<List<ApexProduct>>(key);
        }

        var result = await _repository.GetProductsAsync();
        await _cache.SetRecordAsync(key, result, _options.Value.DefaultTimeSpan ?? TimeSpan.FromMinutes(10));
        return result;
    }

    public async Task<List<ApexInstrument>> GetInstrumentsAsync()
    {
        const string key = $"{nameof(GetInstrumentsAsync)}";

        if (await _cache.KeyExistsAsync(key))
        {
            return await _cache.GetRecordAsync<List<ApexInstrument>>(key);
        }

        var result = await _repository.GetInstrumentsAsync();
        await _cache.SetRecordAsync(key, result, _options.Value.DefaultTimeSpan ?? TimeSpan.FromMinutes(10));
        return result;
    }

    public async Task<Dictionary<int, ApexInstrument>> GetInstrumentsDictionaryAsync()
    {
        var result = (await GetInstrumentsAsync()).ToDictionary(k => k.Id);
        return result;
    }

    public async Task<ApexInstrument> GetInstrumentByIdAsync(int id)
    {
        var instruments = await GetInstrumentsAsync();
        return instruments?.FirstOrDefault(e => e.Id == id);
    }

    public async Task<ApexProduct> GetProductByIdAsync(int id)
    {
        var products = await GetProductsAsync();
        return products?.FirstOrDefault(e => e.Id == id);
    }

    public async Task<ApexProduct> GetProductBySymbolAsync(string symbol)
    {
        var products = await GetProductsAsync();
        return products?.FirstOrDefault(e => e.Symbol == symbol);
    }

    public async Task<int?> GetAccountIdAsync(string oktaId)
    {
        var key = $"{nameof(MySqlCacheRepository)}.{nameof(GetAccountIdAsync)}.{oktaId}";
        if (await _cache.KeyExistsAsync(key))
        {
            var cached = await _cache.GetRecordAsync<int>(key);
            return cached;
        }

        var value = await _repository.GetAccountIdAsync(oktaId);
        if (value is null) return default;

        await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
        return value;
    }

    public async Task<Dictionary<int, string>> GetAccountIdUserNameDictionaryAsync()
    {
        const string key = $"{nameof(MySqlCacheRepository)}.{nameof(GetAccountIdUserNameDictionaryAsync)}";
        if (await _cache.KeyExistsAsync(key))
        {
            var cached = await _cache.GetRecordAsync<Dictionary<int, string>>(key);
            return cached;
        }

        var value = await _repository.GetAccountIdUserNameDictionaryAsync();
        if (!value.Any()) return value;

        await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
        return value;
    }

    public async Task<Dictionary<string, int>> GetAccountIdsDictionaryAsync()
    {
        const string key = $"{nameof(MySqlCacheRepository)}.{nameof(GetAccountIdsDictionaryAsync)}";
        if (await _cache.KeyExistsAsync(key))
        {
            var cached = await _cache.GetRecordAsync<Dictionary<string, int>>(key);
            return cached;
        }

        var value = await _repository.GetAccountIdsDictionaryAsync();
        if (!value.Any()) return value;

        await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
        return value;
    }

    public Task<PaginationResponse<DepositTicketResponse>> GetDepositTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, params ApexDepositTicketStatus[] statuses) =>
        _repository.GetDepositTransactionsAsync(accountId, fromDateTime, toDateTime, request, assetId, statuses);

    public Task<PaginationResponse<TradeTicketResponse>> GetTradeTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? instrumentId = default, Side? side = default) =>
        _repository.GetTradeTransactionsAsync(accountId, fromDateTime, toDateTime, request, instrumentId, side);

    public Task<PaginationResponse<WithdrawTicketResponse>> GetWithdrawTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, params ApexWithdrawTicketStatus[] statuses) =>
        _repository.GetWithdrawTransactionsAsync(accountId, fromDateTime, toDateTime, request, assetId, statuses);

    public Task<PaginationResponse<TransferTicketResponse>> GetTransferHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, ApexTransferState? state = default, ApexTransferType? type = default) =>
        _repository.GetTransferHistoryAsync(accountId, fromDateTime, toDateTime, request, assetId, state, type);

    public Task<List<ApexTradeVolume>> GetTradeVolumeByUtcDateAsync(DateTime fromDateUtc, DateTime toDateUtc) =>
        _repository.GetTradeVolumeByUtcDateAsync(fromDateUtc, toDateUtc);

    public Task<List<ApexPosition>> GetAccountPositionsAsync(DateTime? utcDateTime = default, int? CommanTimeoutInSecond = default) =>
        _repository.GetAccountPositionsAsync(utcDateTime, CommanTimeoutInSecond);

    public Task<IEnumerable<ApexTrade>> GetDailyTradesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
        _repository.GetDailyTradesAsync(fromDateTimeUtc, toDateTimeUtc);

    public Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync() =>
        _repository.GetAccountNamesDictionaryAsync();

    public Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync(params int[] accountIds) =>
        _repository.GetAccountNamesDictionaryAsync(accountIds);

    public Task<ApexLatestTradePrice> GetLatestTradePrice(int instrumentId, DateTime utcDateTime) =>
        _repository.GetLatestTradePrice(instrumentId, utcDateTime);

    public Task<List<ApexDailyReconciliationReport>> GetDailyCashReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId) =>
        _repository.GetDailyCashReconciliationReportAsync(utcFromDateTime, utcToDateTime, productId);

    public Task<List<ApexDailyReconciliationReport>> GetDailyTokenReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId) =>
        _repository.GetDailyTokenReconciliationReportAsync(utcFromDateTime, utcToDateTime, productId);

    public Task<List<TaxInvoice>> GetTradingFeeTaxInvoiceAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int accountId) =>
        _repository.GetTradingFeeTaxInvoiceAsync(utcFromDateTime, utcToDateTime, accountId);

    public Task<IEnumerable<ApexWithdrawTransaction>> GetDailyWithdrawTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
        _repository.GetDailyWithdrawTransactionsAsync(fromDateTimeUtc, toDateTimeUtc);

    public Task<IEnumerable<DepositTransaction>> GetDailyDepositTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
        _repository.GetDailyDepositTransactionsAsync(fromDateTimeUtc, toDateTimeUtc);

    public Task<IEnumerable<TransferTransaction>> GetDailyTransferTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
        _repository.GetDailyTransferTransactionsAsync(fromDateTimeUtc, toDateTimeUtc);

    public Task<IEnumerable<OrderByState>> GetOrderStatesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
        _repository.GetOrderStatesAsync(fromDateTimeUtc, toDateTimeUtc);

    public Task<IEnumerable<DailyTradeConfirmation>> GetDailyTradeConfirmationAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
        _repository.GetDailyTradeConfirmationAsync(fromDateTimeUtc, toDateTimeUtc);

    public Task<ApexTradeHistory> GetTradeHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? instrumentId = default, Side? side = default) =>
        _repository.GetTradeHistoryAsync(accountId, fromDateTime, toDateTime, size, fromRecord, instrumentId, side);

    public Task<ApexDepositHistory> GetDepositHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params DepositTicketStatus[] statuses) =>
        _repository.GetDepositHistoryAsync(accountId, fromDateTime, toDateTime, size, fromRecord, assetId, statuses);

    public Task<ApexWithdrawHistory> GetWithdrawHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params WithdrawTicketStatus[] statuses) =>
        _repository.GetWithdrawHistoryAsync(accountId, fromDateTime, toDateTime, size, fromRecord, assetId, statuses);

    public Task<ApexTransferHistory> GetTransferHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, TransferState? state = default, TransferType? type = default) =>
        _repository.GetTransferHistoryAsync(accountId, fromDateTime, toDateTime, size, fromRecord, assetId, state, type);

    public Task<IEnumerable<DailyTradeWithOrder>> GetDailyTradesWithOrderAsync(DateTime utcFromDateTime, DateTime utcToDateTime) =>
        _repository.GetDailyTradesWithOrderAsync(utcFromDateTime, utcToDateTime);

    public Task<InstrumentFee> GetFeeByInstrumentAsync(int instrumentId, int accountId = 0) =>
        _repository.GetFeeByInstrumentAsync(instrumentId, accountId);

    public Task<LoyaltyFeeProduct> GetLoyaltyFeeAsync() =>
        _repository.GetLoyaltyFeeAsync();

    public IAsyncEnumerable<List<AssetManagerAccountState>> GetDepositKeysAsync(int size) =>
        _repository.GetDepositKeysAsync(size);

    public Task<List<ApexAccountBalance>> GetCurrentBalanceByAccountIdAsync(int accountId) =>
        _repository.GetCurrentBalanceByAccountIdAsync(accountId);
}
