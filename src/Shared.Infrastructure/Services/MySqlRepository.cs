using Dapper;
using Shared.Application.DataTransferObjects.AlphaPoint;
using Shared.Application.Interfaces;
using Shared.Domain.DataTransferObjects;
using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;
using Shared.Domain.Enums;
using Shared.Domain.Models;
using Shared.Domain.Models.MySql;
using Shared.Infrastructure.DataTransferObjects.AlphaPoint;
using System.Data;
using System.Globalization;
using System.Net;
using System.Text;

namespace Shared.Infrastructure.Services;

internal class MySqlRepository : IMySqlRepository
{
    private readonly IDbConnection _connection;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IJsonSerializer _jsonSerializer;

    public MySqlRepository(IDbConnection connection, IDateTimeProvider dateTimeProvider, IJsonSerializer jsonSerializer)
    {
        _connection = connection;
        _dateTimeProvider = dateTimeProvider;
        _jsonSerializer = jsonSerializer;
    }

    public async Task<ApexUser> GetUserByEmailAsync(string email)
    {
        const string query =
            @"select
                 u.user_id
                ,u.username
                ,u.email_address
                ,u.email_verified
                ,u.account_id
                ,u.created_ticks
            from users u
            where u.email_address = @email;";

        var queryResult = await _connection.QueryAsync(query, new { email });
        var result = queryResult.Select(e => new ApexUser
        {
            Id = (int)e.user_id,
            EmailAddress = e.email_address,
            CreatedDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.created_ticks),
            AccountId = (int)e.account_id,
            IsEmailVerified = e.email_verified.ToString() == "1",
            UserName = e.username
        }).FirstOrDefault();
        return result;
    }

    public async Task<List<ApexProduct>> GetProductsAsync()
    {
        const string query =
            @"select
                 p.product_id
                ,p.full_name
                ,p.symbol
                ,p.type
                ,p.is_disabled
                ,p.deposit_enabled
                ,p.withdraw_enabled
                ,p.tick_size
            from products p;";
        var queryResult = await _connection.QueryAsync(query);
        var result = queryResult.Select(e => new ApexProduct
        {
            Id = (int)e.product_id,
            IsDepositEnabled = e.deposit_enabled.ToString() == "1",
            IsDisabled = e.is_disabled.ToString() == "1",
            IsWithdrawEnabled = e.withdraw_enabled.ToString() == "1",
            Name = e.full_name,
            ProductType = (ProductType)e.type,
            Symbol = e.symbol,
            DecimalPlaces = GetDecimalPlacesFromTickSize((decimal)e.tick_size),
            TickSize = (decimal)e.tick_size
        });
        return result.ToList();
    }

    public async Task<List<ApexInstrument>> GetInstrumentsAsync()
    {
        const string query =
            @"select
	             i.instrument_id
                ,i.symbol
                ,p1.product_id as 'product_1_id'
                ,p1.symbol as 'product_1_symbol'
                ,p2.product_id as 'product_2_id'
                ,p2.symbol as 'product_2_symbol'
                ,i.is_disabled
            from instruments i
            inner join products p1 on i.product_1_id = p1.product_id
            inner join products p2 on i.product_2_id = p2.product_id;";
        var queryResult = await _connection.QueryAsync(query);
        var results = (from t in queryResult
                       select new ApexInstrument
                       {
                           Id = (int)t.instrument_id,
                           Symbol = t.symbol,
                           Product1Id = (int)t.product_1_id,
                           Product1Symbol = t.product_1_symbol,
                           Product2Id = (int)t.product_2_id,
                           Product2Symbol = t.product_2_symbol,
                           IsDisabled = Convert.ToBoolean(t.is_disabled)
                       }).ToList();
        return results;
    }

    public async Task<List<ApexAccountBalance>> GetCurrentBalanceByAccountIdAsync(int accountId)
    {
        const string query =
            @"select
                 t.product_id
                ,p.symbol
                ,sum(t.credit_amount) - sum(t.debit_amount) amount
            from account_transactions t
            inner join products p on t.product_id = p.product_id
            where t.time_stamp < @ticks and t.account_id = @accountId
            group by t.account_id, t.product_id
            order by t.product_id;";
        var queryResult = await _connection.QueryAsync(query, new { ticks = _dateTimeProvider.UtcNow.Ticks, accountId });
        var result = queryResult.Select(e => new ApexAccountBalance
        {
            ProductId = (int)e.product_id,
            Symbol = e.symbol,
            Amount = DecimalFormat(e.amount)
        });
        return result.ToList();
    }

    public async Task<int?> GetAccountIdAsync(string oktaId)
    {
        const string query =
            @"select 
	             u.account_id
                ,u.username
            from users u
            where u.username = @id;";
        var queryResult = await _connection.QueryAsync(query, new { id = oktaId });

        return queryResult.Select(e => new
        {
            Id = (int)e.account_id,
            AccountName = (string)e.username
        }).FirstOrDefault()?.Id;
    }

    public async Task<Dictionary<int, string>> GetAccountIdUserNameDictionaryAsync()
    {
        const string query =
            @"select
                u.username
                ,a.account_id
                ,a.account_name
            from users u
            inner join accounts a on u.account_id = a.account_id;";
        var queryResult = await _connection.QueryAsync(query);

        var results = queryResult.Select(e => new
        {
            AccountId = (int)e.account_id,
            UserName = (string)e.username
        });

        var dict = new Dictionary<int, string>();
        foreach (var result in results)
        {
            dict.TryAdd(result.AccountId, result.UserName);
        }

        return dict;
    }

    public async Task<Dictionary<string, int>> GetAccountIdsDictionaryAsync()
    {
        const string query =
            @"SELECT 
	                 u.account_id
                    ,u.username
                FROM users u;";
        var queryResult = await _connection.QueryAsync(query);
        return queryResult.Select(e => new
        {
            Id = (int)e.account_id,
            AccountName = (string)e.username
        }).ToDictionary(k => k.AccountName, v => v.Id);
    }

    public async Task<PaginationResponse<DepositTicketResponse>> GetDepositTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, params ApexDepositTicketStatus[] statuses)
    {
        var whereClause = new StringBuilder("FROM deposit_tickets t " +
                                            "WHERE t.account_id = @id " +
                                            "AND t.updated_on_ticks >= @fromDateTime " +
                                            "AND t.updated_on_ticks < @toDateTime");
        if (!statuses.Any())
        {
            statuses = new[]
            {
                ApexDepositTicketStatus.FullyProcessed,
                ApexDepositTicketStatus.Rejected,
                ApexDepositTicketStatus.New,
                ApexDepositTicketStatus.Pending,
                ApexDepositTicketStatus.Failed
            };
        }
        whereClause.Append($" AND ({string.Join(" OR ", statuses.Select(e => $"t.status = {(int)e}"))})");

        if (assetId.HasValue)
        {
            whereClause.AppendLine(" AND t.asset_id = @assetId");
        }
        var parameters = new
        {
            id = accountId,
            size = request?.PageSize,
            fromRecord = (request?.Page - 1) * request?.PageSize,
            fromDateTime = fromDateTime.Ticks,
            toDateTime = toDateTime.Ticks,
            assetId
        };
        var queryCount = $@"SELECT COUNT(*) {whereClause}";

        var page = request is null ? string.Empty : "LIMIT @size OFFSET @fromRecord";
        var query =
            $@"SELECT
                 t.updated_on_ticks
	            ,t.request_code
                ,t.asset_id
                ,t.status
                ,t.amount
                ,t.deposit_info
                ,t.deposit_ticket_id
            {whereClause}
            ORDER BY t.updated_on_ticks DESC
            {page};";
        var count = await _connection.ExecuteScalarAsync<int>(queryCount, parameters);
        var totalPages = request is null ? 1 : Convert.ToInt32(Math.Ceiling(count / (double)request.PageSize));
        var queryResult = await _connection.QueryAsync(query, parameters);
        var result = new PaginationResponse<DepositTicketResponse>
        {
            CurrentPage = request?.Page ?? 1,
            PageSize = request?.PageSize ?? count,
            TotalCount = count,
            TotalPages = totalPages,
            Data = from e in queryResult
                   let info = _jsonSerializer.TryDeserialize<ApexDepositInfo>(e.deposit_info, out ApexDepositInfo r) ? r : default
                   select new DepositTicketResponse
                   {
                       Amount = DecimalFormat(e.amount),
                       Status = (ApexDepositTicketStatus)e.status,
                       LastUpdateDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.updated_on_ticks),
                       RequestCode = e.request_code,
                       AssetId = (int)e.asset_id,
                       FromAddress = info?.FromAddress,
                       ToAddress = info?.ToAddress,
                       TicketNumber = (long)e.deposit_ticket_id
                   }
        };

        return result;
    }

    public async Task<PaginationResponse<TradeTicketResponse>> GetTradeTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? instrumentId = default, Side? side = default)
    {
        var whereClause = new StringBuilder("FROM oms_trades t WHERE t.account_id = @id AND t.trade_time >= @fromDateTime AND t.trade_time < @toDateTime");
        if (instrumentId.HasValue)
        {
            whereClause.AppendLine(" AND t.instrument_id = @instrumentId");
        }

        if (side.HasValue)
        {
            whereClause.AppendLine(" AND t.side = @side");
        }

        var parameters = new
        {
            id = accountId,
            size = request?.PageSize,
            fromRecord = (request?.Page - 1) * request?.PageSize,
            fromDateTime = fromDateTime.Ticks,
            toDateTime = toDateTime.Ticks,
            instrumentId,
            side
        };
        var queryCount = $@"SELECT COUNT(*) {whereClause}";
        var count = await _connection.ExecuteScalarAsync<int>(queryCount, parameters);
        var page = request is null ? string.Empty : "LIMIT @size OFFSET @fromRecord";
        var query =
            $@"SELECT
                 t.trade_time
                ,t.side
                ,t.instrument_id
                ,t.price
	            ,t.quantity
                ,t.fee
                ,t.fee_product_id
                ,t.execution_id
            {whereClause}
            ORDER BY t.trade_time DESC
            {page};";
        var queryResult = await _connection.QueryAsync(query, parameters);
        var totalPages = request is null ? 1 : Convert.ToInt32(Math.Ceiling(count / (double)request.PageSize));
        var result = new PaginationResponse<TradeTicketResponse>
        {
            CurrentPage = request?.Page ?? 1,
            PageSize = request?.PageSize ?? count,
            TotalCount = count,
            TotalPages = totalPages,
            Data = from e in queryResult
                   select new TradeTicketResponse
                   {
                       ExecutionId = (int)e.execution_id,
                       TradeTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.trade_time),
                       Side = (Side)e.side,
                       InstrumentId = (int)e.instrument_id,
                       Price = DecimalFormat(e.price),
                       Quantity = DecimalFormat(e.quantity),
                       Fee = DecimalFormat(e.fee),
                       FeeProductId = (int)e.fee_product_id
                   }
        };

        return result;
    }

    public async Task<PaginationResponse<WithdrawTicketResponse>> GetWithdrawTransactionsAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, params ApexWithdrawTicketStatus[] statuses)
    {
        var whereClause = new StringBuilder("FROM withdraw_tickets t " +
                                            "INNER JOIN accounts a on t.account_id = a.account_id " +
                                            "INNER JOIN products p on t.asset_id = p.product_id " +
                                            "WHERE t.account_id = @id " +
                                            "AND t.last_updated_ticks >= @fromDateTime " +
                                            "AND t.last_updated_ticks < @toDateTime");
        var statusClause = new StringBuilder();
        if (!statuses.Any())
        {
            statuses = new[]
            {
                ApexWithdrawTicketStatus.Pending2Fa,
                ApexWithdrawTicketStatus.New,
                ApexWithdrawTicketStatus.Pending,
                ApexWithdrawTicketStatus.UserCancelled,
                ApexWithdrawTicketStatus.Rejected,
                ApexWithdrawTicketStatus.FullyProcessed,
                ApexWithdrawTicketStatus.Failed,
                ApexWithdrawTicketStatus.AdminCancelled
            };
        }

        statusClause.Append(string.Join(" OR ", statuses.Select(e => $"t.status = {(int)e}")));
        whereClause.AppendLine($" AND ({statusClause})");
        if (assetId.HasValue)
        {
            whereClause.AppendLine(" AND t.asset_id = @assetId");
        }
        var parameters = new
        {
            id = accountId,
            size = request?.PageSize,
            fromRecord = (request?.Page - 1) * request?.PageSize,
            fromDateTime = fromDateTime.Ticks,
            toDateTime = toDateTime.Ticks,
            assetId
        };
        var queryCount = $@"SELECT COUNT(*) {whereClause}";
        var count = await _connection.ExecuteScalarAsync<int>(queryCount, parameters);
        var page = request is null ? string.Empty : "LIMIT @size OFFSET @fromRecord";
        var query =
            $@"SELECT
	             t.last_updated_ticks
	            ,t.request_code
                ,t.asset_id
                ,t.status
                ,t.withdraw_transaction_details
                ,t.fee_amount
                ,t.amount
                ,t.withdraw_ticket_id
                ,t.account_id
                ,a.account_name
                ,p.symbol
            {whereClause}
            ORDER BY t.last_updated_ticks DESC
            {page};";
        var queryResult = await _connection.QueryAsync(query, parameters);
        var totalPages = request is null ? 1 : Convert.ToInt32(Math.Ceiling(count / (double)request.PageSize));
        var result = new PaginationResponse<WithdrawTicketResponse>
        {
            CurrentPage = request?.Page ?? 1,
            PageSize = request?.PageSize ?? count,
            TotalCount = count,
            TotalPages = totalPages,
            Data = from e in queryResult
                   let info = _jsonSerializer.TryDeserialize<ApexWithdrawInfo>(e.withdraw_transaction_details, out ApexWithdrawInfo r) ? r : default
                   select new WithdrawTicketResponse
                   {
                       LastUpdateDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.last_updated_ticks),
                       RequestCode = e.request_code,
                       AssetId = (int)e.asset_id,
                       Status = (ApexWithdrawTicketStatus)e.status,
                       FeeAmt = DecimalFormat(e.fee_amount),
                       Amount = DecimalFormat(e.amount),
                       TicketNumber = (long)e.withdraw_ticket_id,
                       AccountId = (int)e.account_id,
                       AccountName = e.account_name,
                       AssetName = e.symbol,
                       ToAddress = info?.ExternalAddress
                   }
        };

        return result;
    }

    public async Task<PaginationResponse<TransferTicketResponse>> GetTransferHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, IPaginationRequest request = default, int? assetId = default, ApexTransferState? state = default, ApexTransferType? type = default)
    {
        var whereClause = new StringBuilder("FROM transfers t " +
                                            "INNER JOIN products p on t.product_id = p.product_id " +
                                            "WHERE t.last_updated_time_ticks >= @fromDateTime " +
                                            "AND t.last_updated_time_ticks < @toDateTime");

        whereClause.AppendLine(state.HasValue
            ? " AND t.transfer_state = @state"
            : $" AND (t.transfer_state = {(int)ApexTransferState.Accepted} OR t.transfer_state = {(int)ApexTransferState.Rejected})");

        switch (type)
        {
            case ApexTransferType.In:
                whereClause.AppendLine(" AND t.receiver_account_id = @id");
                break;
            case ApexTransferType.Out:
                whereClause.AppendLine(" AND t.sender_account_id = @id");
                break;
            case null:
                whereClause.AppendLine(" AND (t.sender_account_id = @id OR t.receiver_account_id = @id)");
                break;
            default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }

        if (assetId.HasValue)
        {
            whereClause.AppendLine(" AND t.product_id = @assetId");
        }

        var parameters = new
        {
            id = accountId,
            size = request?.PageSize,
            fromRecord = (request?.Page - 1) * request?.PageSize,
            fromDateTime = fromDateTime.Ticks,
            toDateTime = toDateTime.Ticks,
            state,
            assetId
        };
        var queryCount = $@"SELECT COUNT(*) {whereClause}";
        var count = await _connection.ExecuteScalarAsync<int>(queryCount, parameters);
        var page = request is null ? string.Empty : "LIMIT @size OFFSET @fromRecord";
        var query =
            $@"SELECT
                 t.last_updated_time_ticks
                ,t.transfer_id
                ,t.product_id
                ,t.transfer_state
                ,t.sender_username
                ,t.receiver_username
                ,t.amount
                ,p.symbol
            {whereClause}
            ORDER BY t.last_updated_time_ticks DESC
            {page};";
        var queryResult = await _connection.QueryAsync(query, parameters);
        var totalPages = request is null ? 1 : Convert.ToInt32(Math.Ceiling(count / (double)request.PageSize));
        var result = new PaginationResponse<TransferTicketResponse>
        {
            CurrentPage = request?.Page ?? 1,
            PageSize = request?.PageSize ?? count,
            TotalCount = count,
            TotalPages = totalPages,
            Data = from e in queryResult
                   select new TransferTicketResponse
                   {
                       LastUpdatedDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.last_updated_time_ticks),
                       TransferId = (int)e.transfer_id,
                       ProductId = (int)e.product_id,
                       TransferState = (ApexTransferState)e.transfer_state,
                       SenderUserName = e.sender_username,
                       ReceiverUserName = e.receiver_username,
                       Amount = DecimalFormat(e.amount),
                       Symbol = e.symbol
                   }
        };

        return result;
    }

    public async Task<List<ApexTradeVolume>> GetTradeVolumeByUtcDateAsync(DateTime fromDateUtc, DateTime toDateUtc)
    {
        const string query =
            @"SELECT 
                 t.instrument_id
	            ,i.venue_symbol
                ,p1.product_id p1id
                ,p1.symbol p1symbol
                ,p2.product_id p2id
                ,p2.symbol p2symbol
                ,t.side
                ,sum(t.quantity) total
            FROM apex.oms_trades t
            inner join apex.instruments i on t.instrument_id = i.instrument_id
            inner join apex.products p1 on i.product_1_id = p1.product_id
            inner join apex.products p2 on i.product_2_id = p2.product_id
            where t.time_stamp between @from and @to
            group by 
	            t.instrument_id
	            ,i.venue_symbol
                ,p1.product_id
                ,p1.symbol
                ,p2.product_id
                ,p2.symbol
                ,t.side";
        var queryResult = await _connection.QueryAsync(query, new { from = fromDateUtc.Ticks, to = toDateUtc.Ticks });
        var result = queryResult.Select(e => new ApexTradeVolume
        {
            Side = (Side)e.side,
            Total = (decimal)e.total,
            InstrumentId = (int)e.instrument_id,
            InstrumentSymbol = e.venue_symbol,
            Product1Id = (int)e.p1id,
            Product1Symbol = e.p1symbol,
            Product2Id = (int)e.p2id,
            Product2Symbol = e.p2symbol
        }).ToList();
        return result;
    }

    public async Task<List<ApexPosition>> GetAccountPositionsAsync(DateTime? utcDateTime = default, int? commandTimeout = default)
    {
        var query =
            @"select 
	             t.account_id
	            ,a.account_name
                ,t.product_id
                ,p.symbol
                ,sum(t.credit_amount) credit
                ,sum(t.debit_amount) debit
                ,sum(t.credit_amount) - sum(t.debit_amount) amount
            from apex.account_transactions t
            inner join apex.products p on t.product_id = p.product_id
            inner join apex.accounts a on t.account_id = a.account_id 
            ";

        query += utcDateTime.HasValue
            ? @"where t.time_stamp < @datetime
                group by account_id, account_name, product_id
                order by account_id"

            : @"group by account_id, account_name, product_id
                order by account_id";
        var queryResult = utcDateTime.HasValue
            ? await _connection.QueryAsync(query, new { datetime = utcDateTime.Value.Ticks }, commandTimeout: commandTimeout)
            : await _connection.QueryAsync(query, commandTimeout: commandTimeout);
        var result = queryResult.Select(e => new ApexPosition
        {
            AccountId = (int)e.account_id,
            AccountName = e.account_name,
            ProductId = (int)e.product_id,
            Symbol = e.symbol,
            CreditAmount = DecimalFormat(e.credit),
            DebitAmount = DecimalFormat(e.debit),
            Amount = DecimalFormat(e.amount)
        }).ToList();
        return result;
    }

    public async Task<IEnumerable<ApexTrade>> GetDailyTradesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
    {
        const string query =
            @"SELECT 
	             t.trade_id
                ,t.account_id
                ,t.counter_party_account_id
                ,t.instrument_id
                ,t.quantity
                ,t.value
                ,t.side
                ,t.trade_time
            FROM oms_trades t
            where t.trade_time >= @from and t.trade_time < @to;";
        var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
        var results = queryResults.Select(e => new ApexTrade
        {
            TradeId = (int)e.trade_id,
            AccountId = (int)e.account_id,
            CounterPartyAccountId = (int)e.counter_party_account_id,
            InstrumentId = (int)e.instrument_id,
            Value = (decimal)e.value,
            Quantity = (decimal)e.quantity,
            Side = (Side)e.side,
            TradeDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.trade_time)
        });

        return results;
    }

    public async Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync()
    {
        const string query =
            @"SELECT 
	             u.account_id
                ,u.username
            FROM users u;";
        var queryResult = await _connection.QueryAsync(query);
        var result = queryResult.Select(e => new
        {
            Id = (int)e.account_id,
            AccountName = (string)e.username
        }).ToList();

        var dictionary = new Dictionary<int, string>();
        foreach (var r in result.Where(r => !dictionary.ContainsKey(r.Id)))
        {
            dictionary.Add(r.Id, r.AccountName);
        }
        return dictionary;
    }

    public async Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync(params int[] accountIds)
    {
        const string query = "SELECT DISTINCT account_id, account_name FROM accounts WHERE account_id IN @ids;";
        var queryResult = await _connection.QueryAsync(query, new { ids = accountIds });
        var dictionary = new Dictionary<int, string>();
        foreach (var result in queryResult.Select(e => new
        {
            Id = (int)e.account_id,
            AccountName = (string)e.account_name
        }))
        {
            dictionary.TryAdd(result.Id, result.AccountName);
        }
        return dictionary;
    }

    public async Task<ApexLatestTradePrice> GetLatestTradePrice(int instrumentId, DateTime utcDateTime)
    {
        const string query =
            @"select
	             t.instrument_id
                ,t.price
                ,t.trade_time
                ,t.time_stamp
            from oms_trades t
            where t.time_stamp < @time_stamp and t.instrument_id = @instrument_id
            order by t.time_stamp desc
            limit 5;";
        var queryResult = await _connection.QueryAsync(query, new { time_stamp = utcDateTime.Ticks, instrument_id = instrumentId });
        var result = (from t in queryResult
                      select new ApexLatestTradePrice
                      {
                          InstrumentId = (int)t.instrument_id,
                          Price = (decimal)t.price,
                          TimestampTicks = (long)t.time_stamp,
                          TradeTimeTicks = (long)t.trade_time
                      }).FirstOrDefault();
        return result;
    }

    public async Task<List<ApexDailyReconciliationReport>> GetDailyCashReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId)
    {
        const string query =
            @"select
                 u.username
                ,u.email_address
                ,u.account_id
                ,sum(if(t.time_stamp < @fromDateTime, t.credit_amount, 0)) - sum(if(t.time_stamp < @fromDateTime, t.debit_amount, 0)) balance
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 2 and t.transaction_type = 3, t.credit_amount, 0)) deposit
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 3 and t.transaction_type = 3, t.debit_amount, 0)) withdraw
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 3 and t.transaction_type = 1, t.debit_amount, 0)) withdrawal_fee
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 2, t.debit_amount, 0)) buy
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 2, t.credit_amount, 0)) sell
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 1, t.debit_amount, 0)) fee
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 4 and t.transaction_type = 3, t.debit_amount, 0)) transfer_out
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 4 and t.transaction_type = 3, t.credit_amount, 0)) transfer_in
                ,sum(if(t.time_stamp < @fromDateTime, t.credit_amount, 0)) - sum(if(t.time_stamp < @fromDateTime, t.debit_amount, 0)) # current balance
                  +sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 2 and t.transaction_type = 3, t.credit_amount, 0)) # deposit
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 3 and t.transaction_type = 3, t.debit_amount, 0)) # withdraw
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 3 and t.transaction_type = 1, t.debit_amount, 0)) # withdrawal fee
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 2, t.debit_amount, 0)) # buy amount
                  +sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 2, t.credit_amount, 0)) # sell
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 1, t.debit_amount, 0)) # fee
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 4 and t.transaction_type = 3, t.debit_amount, 0)) # transfer_out
                  +sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 4 and t.transaction_type = 3, t.credit_amount, 0)) # transfer_in
                  current_balance
            from users u
            left join account_transactions t on t.account_id = u.account_id and t.product_id = @productId
            group by 
                u.username
                ,t.product_id
                ,u.email_address
                ,u.account_id
            order by u.username";
        var queryResult = await _connection.QueryAsync(query, new { fromDateTime = utcFromDateTime.Ticks, toDateTime = utcToDateTime.Ticks, productId });
        var result = queryResult.Select(e => new ApexDailyReconciliationReport
        {
            OktaId = e.username,
            EmailAddress = e.email_address,
            AccountId = (int)e.account_id,
            PreviousBalance = (decimal)e.balance,
            Deposit = (decimal)e.deposit,
            Withdraw = (decimal)e.withdraw,
            WithdrawalFee = (decimal)e.withdrawal_fee,
            Buy = (decimal)e.buy,
            Sell = (decimal)e.sell,
            Fee = (decimal)e.fee,
            CurrentBalance = (decimal)e.current_balance,
            TransferIn = (decimal)e.transfer_in,
            TransferOut = (decimal)e.transfer_out
        }).ToList();
        return result;
    }

    public async Task<List<ApexDailyReconciliationReport>> GetDailyTokenReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId)
    {
        const string query =
            @"select
                 u.username
                ,u.email_address
                ,u.account_id
                ,sum(if(t.time_stamp < @fromDateTime, t.credit_amount, 0)) - sum(if(t.time_stamp < @fromDateTime, t.debit_amount, 0)) balance
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 2 and t.transaction_type = 3, t.credit_amount, 0)) deposit
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 3 and t.transaction_type = 3, t.debit_amount, 0)) withdraw
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 3 and t.transaction_type = 1, t.debit_amount, 0)) withdrawal_fee
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 2, t.debit_amount, 0)) sell
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 2, t.credit_amount, 0)) buy
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 1, t.debit_amount, 0)) fee
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 4 and t.transaction_type = 3, t.debit_amount, 0)) transfer_out
                ,sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 4 and t.transaction_type = 3, t.credit_amount, 0)) transfer_in
                ,sum(if(t.time_stamp < @fromDateTime, t.credit_amount, 0)) - sum(if(t.time_stamp < @fromDateTime, t.debit_amount, 0)) # current balance
                  +sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 2 and t.transaction_type = 3, t.credit_amount, 0)) # deposit
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 3 and t.transaction_type = 3, t.debit_amount, 0)) # withdraw
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 3 and t.transaction_type = 1, t.debit_amount, 0)) # withdrawal fee
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 2, t.debit_amount, 0)) # buy amount
                  +sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 2, t.credit_amount, 0)) # sell
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 1 and t.transaction_type = 1, t.debit_amount, 0)) # fee
                  -sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 4 and t.transaction_type = 3, t.debit_amount, 0)) # transfer_out
                  +sum(if(t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime and t.transaction_reference_type = 4 and t.transaction_type = 3, t.credit_amount, 0)) # transfer_in
                  current_balance
            from users u
            left join account_transactions t on t.account_id = u.account_id and t.product_id = @productId
            group by 
                u.username
                ,t.product_id
                ,u.email_address
                ,u.account_id
            order by u.username";
        var queryResult = await _connection.QueryAsync(query, new { fromDateTime = utcFromDateTime.Ticks, toDateTime = utcToDateTime.Ticks, productId });
        var result = queryResult.Select(e => new ApexDailyReconciliationReport
        {
            OktaId = e.username,
            EmailAddress = e.email_address,
            AccountId = (int)e.account_id,
            PreviousBalance = (decimal)e.balance,
            Deposit = (decimal)e.deposit,
            Withdraw = (decimal)e.withdraw,
            WithdrawalFee = (decimal)e.withdrawal_fee,
            Buy = (decimal)e.buy,
            Sell = (decimal)e.sell,
            Fee = (decimal)e.fee,
            CurrentBalance = (decimal)e.current_balance,
            TransferIn = (decimal)e.transfer_in,
            TransferOut = (decimal)e.transfer_out
        }).ToList();
        return result;
    }

    public async Task<List<TaxInvoice>> GetTradingFeeTaxInvoiceAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int accountId)
    {
        const string query =
            @"select
                 t.account_id
                ,p1.symbol
                ,t.side
                ,t.execution_id
                ,t.quantity
                ,t.price
                ,t.quantity * t.price as amount
                ,t.fee_product_id
                ,t.fee
                ,(t.fee * 7) / 107 as fee_vat
            from oms_trades t 
            inner join instruments i on i.instrument_id = t.instrument_id
            inner join products p1 on p1.product_id = i.product_1_id
            where t.time_stamp >= @fromDateTime and t.time_stamp < @toDateTime
            order by t.time_stamp desc";
        var queryResult = await _connection.QueryAsync(query, new { fromDateTime = utcFromDateTime.Ticks, toDateTime = utcToDateTime.Ticks });
        var results = (from t in queryResult
                       let fee = (decimal)t.fee
                       let feeVat = Math.Round((decimal)t.fee_vat, 2)
                       let feeExcludeVat = fee - feeVat
                       let netAmount = (Side)t.side == Side.Buy
                           ? (decimal)t.amount + feeExcludeVat + feeVat
                           : (decimal)t.amount - feeExcludeVat - feeVat
                       select new TaxInvoice
                       {
                           AccountId = (int)t.account_id,
                           Amount = (decimal)t.amount,
                           ExecutionId = (int)t.execution_id,
                           Fee = (decimal)t.fee,
                           FeeExcludeVat = feeExcludeVat,
                           FeeProductId = (int)t.fee_product_id,
                           FeeVat = feeVat,
                           NetAmount = netAmount,
                           Price = (decimal)t.price,
                           Quantity = (decimal)t.quantity,
                           Side = (Side)t.side,
                           Symbol = t.symbol
                       }).ToList();

        return results;
    }

    public async Task<IEnumerable<ApexWithdrawTransaction>> GetDailyWithdrawTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
    {
        const string query =
            @"SELECT 
	             d.withdraw_ticket_id
                ,d.account_id
                ,d.asset_id
                ,d.request_code
                ,d.amount
                ,d.fee_amount
                ,d.last_updated_ticks
                ,d.withdraw_transaction_details
                ,d.template_form
            FROM withdraw_tickets d
            where d.last_updated_ticks >= @from and d.last_updated_ticks < @to and d.status = 5;";
        var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
        var results = queryResults.Select(e => new ApexWithdrawTransaction
        {
            WithdrawTicketId = (int)e.withdraw_ticket_id,
            AccountId = (int)e.account_id,
            ProductId = (int)e.asset_id,
            RequestCode = (string)e.request_code,
            Amount = (decimal)e.amount,
            FeeAmount = (decimal)e.fee_amount,
            Tick = (long)e.last_updated_ticks,
            WithdrawTransactionDetail =
                _jsonSerializer.TryDeserialize<WithdrawTransactionDetail>(e.withdraw_transaction_details, out WithdrawTransactionDetail r)
                    ? r : default,
            WithdrawTemplateForm =
                _jsonSerializer.TryDeserialize<WithdrawTemplateForm>(e.template_form, out WithdrawTemplateForm f)
                    ? f : default
        });

        return results;
    }

    public async Task<ApexTradeHistory> GetTradeHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? instrumentId = default, Side? side = default)
    {
        var whereClause = new StringBuilder("FROM oms_trades t WHERE t.account_id = @id AND t.trade_time >= @fromDateTime AND t.trade_time < @toDateTime");

        if (instrumentId.HasValue)
        {
            whereClause.AppendLine(" AND t.instrument_id = @instrumentId");
        }

        if (side.HasValue)
        {
            whereClause.AppendLine(" AND t.side = @side");
        }

        var parameters = new
        {
            id = accountId,
            size,
            fromRecord,
            fromDateTime = fromDateTime.Ticks,
            toDateTime = toDateTime.Ticks,
            instrumentId,
            side
        };
        var queryCount = $@"SELECT COUNT(*) {whereClause}";
        var count = await _connection.ExecuteScalarAsync<int>(queryCount, parameters);
        var result = new ApexTradeHistory
        {
            TotalRecords = count,
            Tickets = new List<ApexTradeTicket>()
        };
        if (fromRecord > count)
        {
            return result;
        }

        var page = size.HasValue && fromRecord.HasValue ? "LIMIT @size OFFSET @fromRecord" : string.Empty;
        var query =
            $@"SELECT
                 t.trade_time
                ,t.side
                ,t.instrument_id
                ,t.price
	            ,t.quantity
                ,t.fee
                ,t.fee_product_id
                ,t.execution_id
            {whereClause}
            ORDER BY t.trade_time DESC
            {page};";
        var queryResults = await _connection.QueryAsync(query, parameters);
        result.Tickets = queryResults.Select(e => new ApexTradeTicket
        {
            ExecutionId = (int)e.execution_id,
            TradeTime = (long)e.trade_time,
            Side = ((Side)e.side).ToString(),
            InstrumentId = (int)e.instrument_id,
            Price = (decimal)e.price,
            Quantity = (decimal)e.quantity,
            Fee = (decimal)e.fee,
            FeeProductId = (int)e.fee_product_id
        }).ToList();
        return result;
    }

    public async Task<ApexDepositHistory> GetDepositHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params DepositTicketStatus[] statuses)
    {
        var whereClause = new StringBuilder("FROM deposit_tickets t WHERE t.account_id = @id AND t.updated_on_ticks >= @fromDateTime AND t.updated_on_ticks < @toDateTime");

        var statusClause = new StringBuilder();
        if (!statuses.Any())
        {
            statuses = new[]
            {
                    DepositTicketStatus.FullyProcessed,
                    DepositTicketStatus.Rejected,
                    DepositTicketStatus.New,
                    DepositTicketStatus.Pending,
                    DepositTicketStatus.Failed
                };
        }

        statusClause.Append(string.Join(" OR ", statuses.Select(e => $"t.status = {(int)e}")));
        whereClause.AppendLine($" AND ({statusClause})");

        if (assetId.HasValue)
        {
            whereClause.AppendLine(" AND t.asset_id = @assetId");
        }

        var parameters = new
        {
            id = accountId,
            size,
            fromRecord,
            fromDateTime = fromDateTime.Ticks,
            toDateTime = toDateTime.Ticks,
            assetId
        };
        var queryCount = $@"SELECT COUNT(*) {whereClause}";
        var count = await _connection.ExecuteScalarAsync<int>(queryCount, parameters);
        var result = new ApexDepositHistory
        {
            TotalRecords = count,
            Tickets = new List<ApexDepositTicket>()
        };
        if (fromRecord > count)
        {
            return result;
        }

        var page = size.HasValue && fromRecord.HasValue ? "LIMIT @size OFFSET @fromRecord" : string.Empty;
        var query =
            $@"SELECT
                 t.updated_on_ticks
	            ,t.request_code
                ,t.asset_id
                ,t.status
                ,t.amount
                ,t.deposit_info
            {whereClause}
            ORDER BY t.updated_on_ticks DESC
            {page};";
        var queryResults = await _connection.QueryAsync(query, parameters);
        result.Tickets = queryResults.Select(e => new ApexDepositTicket
        {
            LastUpdateTimeStampTick = (long)e.updated_on_ticks,
            RequestCode = e.request_code,
            AssetId = (int)e.asset_id,
            Status = ((DepositTicketStatus)e.status).ToString(),
            Amount = (decimal)e.amount,
            DepositInfo = e.deposit_info,
            DepositInfoObject = string.IsNullOrWhiteSpace(e.deposit_info)
                ? null
                : _jsonSerializer.TryDeserialize<ApexDepositInfo>(e.deposit_info, out ApexDepositInfo r)
                    ? r
                    : null
        }).ToList();
        return result;
    }

    public async Task<ApexWithdrawHistory> GetWithdrawHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params WithdrawTicketStatus[] statuses)
    {
        var whereClause = new StringBuilder("FROM withdraw_tickets t WHERE t.account_id = @id AND t.last_updated_ticks >= @fromDateTime AND t.last_updated_ticks < @toDateTime");
        var statusClause = new StringBuilder();
        if (!statuses.Any())
        {
            statuses = new[]
            {
                    WithdrawTicketStatus.Pending2Fa,
                    WithdrawTicketStatus.New,
                    WithdrawTicketStatus.Pending,
                    WithdrawTicketStatus.UserCanceled,
                    WithdrawTicketStatus.Rejected,
                    WithdrawTicketStatus.FullyProcessed,
                    WithdrawTicketStatus.Failed,
                    WithdrawTicketStatus.AdminCanceled
                };
        }

        statusClause.Append(string.Join(" OR ", statuses.Select(e => $"t.status = {(int)e}")));
        whereClause.AppendLine($" AND ({statusClause})");

        if (assetId.HasValue)
        {
            whereClause.AppendLine(" AND t.asset_id = @assetId");
        }

        var parameters = new
        {
            id = accountId,
            size,
            fromRecord,
            fromDateTime = fromDateTime.Ticks,
            toDateTime = toDateTime.Ticks,
            assetId
        };
        var queryCount = $@"SELECT COUNT(*) {whereClause}";
        var count = await _connection.ExecuteScalarAsync<int>(queryCount, parameters);
        var result = new ApexWithdrawHistory
        {
            TotalRecords = count,
            Tickets = new List<ApexWithdrawTicket>()
        };
        if (fromRecord > count)
        {
            return result;
        }

        var page = size.HasValue && fromRecord.HasValue ? "LIMIT @size OFFSET @fromRecord" : string.Empty;
        var query =
            $@"SELECT
	             t.last_updated_ticks
	            ,t.request_code
                ,t.asset_id
                ,t.status
                ,t.withdraw_transaction_details
                ,t.fee_amount
                ,t.amount
            {whereClause}
            ORDER BY t.last_updated_ticks DESC
            {page};";
        var queryResults = await _connection.QueryAsync(query, parameters);
        result.Tickets = queryResults.Select(e => new ApexWithdrawTicket
        {
            LastUpdateTimestampTick = (long)e.last_updated_ticks,
            RequestCode = e.request_code,
            AssetId = (int)e.asset_id,
            Status = ((WithdrawTicketStatus)e.status).ToString(),
            WithdrawTransactionDetails = e.withdraw_transaction_details,
            FeeAmt = (decimal)e.fee_amount,
            Amount = (decimal)e.amount
        }).ToList();
        return result;
    }

    public async Task<ApexTransferHistory> GetTransferHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, TransferState? state = default, TransferType? type = default)
    {
        var whereClause = new StringBuilder("FROM transfers t WHERE t.last_updated_time_ticks >= @fromDateTime AND t.last_updated_time_ticks < @toDateTime");

        whereClause.AppendLine(state.HasValue
            ? " AND t.transfer_state = @state"
            : $" AND (t.transfer_state = {(int)TransferState.Accepted} OR t.transfer_state = {(int)TransferState.Rejected})");

        switch (type)
        {
            case TransferType.In:
                whereClause.AppendLine(" AND t.receiver_account_id = @id");
                break;
            case TransferType.Out:
                whereClause.AppendLine(" AND t.sender_account_id = @id");
                break;
            case null:
                whereClause.AppendLine(" AND (t.sender_account_id = @id OR t.receiver_account_id = @id)");
                break;
        }

        if (assetId.HasValue)
        {
            whereClause.AppendLine(" AND t.product_id = @assetId");
        }

        var parameters = new
        {
            id = accountId,
            size,
            fromRecord,
            fromDateTime = fromDateTime.Ticks,
            toDateTime = toDateTime.Ticks,
            state,
            assetId
        };
        var queryCount = $@"SELECT COUNT(*) {whereClause}";
        var count = await _connection.ExecuteScalarAsync<int>(queryCount, parameters);
        var result = new ApexTransferHistory
        {
            TotalRecords = count,
            Tickets = new List<ApexTransferTicket>()
        };
        if (fromRecord > count)
        {
            return result;
        }

        var page = size.HasValue && fromRecord.HasValue ? "LIMIT @size OFFSET @fromRecord" : string.Empty;
        var query =
            $@"SELECT
                 t.last_updated_time_ticks
                ,t.transfer_id
                ,t.product_id
                ,t.transfer_state
                ,t.sender_username
                ,t.receiver_username
                ,t.amount
            {whereClause}
            ORDER BY t.last_updated_time_ticks DESC
            {page};";
        var queryResults = await _connection.QueryAsync(query, parameters);
        result.Tickets = queryResults.Select(e => new ApexTransferTicket
        {
            LastUpdatedTimeInTicks = (long)e.last_updated_time_ticks,
            TransferId = (int)e.transfer_id,
            ProductId = (int)e.product_id,
            TransferState = ((TransferState)e.transfer_state).ToString(),
            SenderUserName = e.sender_username,
            ReceiverUserName = e.receiver_username,
            Amount = (decimal)e.amount
        }).ToList();
        return result;
    }

    public async Task<IEnumerable<DailyTradeWithOrder>> GetDailyTradesWithOrderAsync(DateTime utcFromDateTime, DateTime utcToDateTime)
    {
        const string query =
            @"SELECT 
	             t.trade_id
                ,t.instrument_id
                ,o.order_id
                ,t.account_id
                ,t.counter_party_account_id
                ,t.fee_product_id
                ,t.side
                ,t.trade_time
                ,t.quantity
                ,t.value
                ,t.price
                ,t.fee
                ,o.receive_time_tick 'order_receive_time_tick'
            FROM oms_trades t
            INNER JOIN oms_orders o on t.order_id = o.order_id
            WHERE t.trade_time >= @from and t.trade_time < @to;";
        var queryResults = await _connection.QueryAsync(query, new { from = utcFromDateTime.Ticks, to = utcToDateTime.Ticks });

        var results = queryResults.Select(e => new DailyTradeWithOrder
        {
            TradeId = (int)e.trade_id,
            InstrumentId = (int)e.instrument_id,
            OrderId = (int)e.order_id,
            AccountId = (int)e.account_id,
            CounterPartyAccountId = (int)e.counter_party_account_id,
            FeeProductId = (int)e.fee_product_id,
            Side = (Side)e.side,
            TradeDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.trade_time),
            Quantity = (decimal)e.quantity,
            Value = (decimal)e.value,
            Price = (decimal)e.price,
            Fee = (decimal)e.fee,
            OrderReceiveDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.order_receive_time_tick)
        });
        return results;
    }

    public async Task<InstrumentFee> GetFeeByInstrumentAsync(int instrumentId, int accountId = 0)
    {
        const string query =
            @"select
	            f.account_id,
                f.instrument_id,
                f.fee_amount
            from fees f
            where f.instrument_id = @instrumentId
            and f.is_active = 1;";
        var queryResult = await _connection.QueryAsync(query, new { instrumentId, accountId });
        var result = queryResult.Select(e => new InstrumentFee
        {
            AccountId = e.account_id,
            FeePercentage = (decimal)e.fee_amount / 100,
            InstrumentId = (int)e.instrument_id
        }).ToList();
        return result.FirstOrDefault(e => e.AccountId == accountId) ?? result.FirstOrDefault(e => e.AccountId == 0);
    }

    public async Task<LoyaltyFeeProduct> GetLoyaltyFeeAsync()
    {
        const string query =
            @"select
	            c.loyalty_product_id
               ,c.loyalty_discount
               ,p.full_name
               ,p.symbol
            from operator_loyalty_configs c
            inner join products p on c.loyalty_product_id = p.product_id
            where c.oms_id = 1";
        var queryResult = await _connection.QueryAsync(query);
        var result = queryResult.Select(e => new LoyaltyFeeProduct
        {
            FullName = e.full_name,
            DiscountPercentage = (decimal)e.loyalty_discount,
            ProductId = (int)e.loyalty_product_id,
            Symbol = e.symbol
        });
        return result.FirstOrDefault();
    }

    public async IAsyncEnumerable<List<AssetManagerAccountState>> GetDepositKeysAsync(int size)
    {
        var index = 0;
        bool shouldContinue;
        do
        {
            const string query = "SELECT * FROM asset_manager_account_states ORDER BY account_id LIMIT @index, @size;";
            var queryResult = await _connection.QueryAsync(query, new { index = index, size = size });
            var results = queryResult
                .Where(e => e.asset_states != null)
                .Select(e => new AssetManagerAccountState
                {
                    AccountId = (int)e.account_id,
                    AssetManagerAccountStateInfo = _jsonSerializer.TryDeserialize<List<AssetManagerAccountStateInfo>>(e.asset_states, out List<AssetManagerAccountStateInfo> r) ? r : default
                })
                .ToList();
            yield return results;
            shouldContinue = results.Count == size;
            index += size;
        } while (shouldContinue);
    }

    public async Task<IEnumerable<DepositTransaction>> GetDailyDepositTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
    {
        const string query =
            @"SELECT 
	             d.deposit_ticket_id
                ,d.account_id
                ,d.asset_id
                ,d.request_code
                ,d.amount
                ,d.fee_amount
                ,d.updated_on_ticks
                ,d.deposit_info
            FROM deposit_tickets d
            where d.updated_on_ticks >= @from and d.updated_on_ticks < @to and d.status = 5;";
        var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
        var results = queryResults.Select(e => new DepositTransaction
        {
            DepositTicketId = (int)e.deposit_ticket_id,
            AccountId = (int)e.account_id,
            ProductId = (int)e.asset_id,
            RequestCode = e.request_code,
            Amount = (decimal)e.amount,
            FeeAmount = (decimal)e.fee_amount,
            Tick = (long)e.updated_on_ticks,
            DepositInfo = _jsonSerializer.TryDeserialize<ApexDepositInfo>(e.deposit_info, out ApexDepositInfo r)
                ? r : default
        });

        return results;
    }

    public async Task<IEnumerable<TransferTransaction>> GetDailyTransferTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
    {
        const string query =
            @"SELECT 
                 t.transfer_id
                ,t.sender_account_id
                ,t.receiver_account_id
                ,t.product_id
                ,t.amount
                ,t.last_updated_time_ticks
            FROM transfers t
            where t.last_updated_time_ticks >= @from and t.last_updated_time_ticks < @to;";
        var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
        var results = queryResults.Select(e => new TransferTransaction
        {
            TransferId = (int)e.transfer_id,
            SenderAccountId = (int)e.sender_account_id,
            ReceiverAccountId = (int)e.receiver_account_id,
            ProductId = (int)e.product_id,
            Amount = (decimal)e.amount,
            Tick = (long)e.last_updated_time_ticks
        });

        return results;
    }

    public async Task<IEnumerable<OrderByState>> GetOrderStatesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
    {
        const string query =
            @"select
                 o.account_id
	            ,o.order_id
                ,o.instrument_id
                ,o.state
                ,o.state_changed_reason
                ,o.order_type
                ,o.side
                ,o.original_quantity
                ,o.executed_quantity
                ,o.display_quantity
                ,o.price
                ,o.stop_price
                ,o.last_trade_price
                ,o.receive_time_tick
                ,o.time_stamp
                ,o.last_updated_time_ticks
                ,o.ipv4_address
            from oms_orders_states o
            where o.last_updated_time_ticks >= @from and o.last_updated_time_ticks < @to;";
        var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
        var results = queryResults.Select(e => new OrderByState
        {
            AccountId = (int)e.account_id,
            OrderId = (int)e.order_id,
            InstrumentId = (int)e.instrument_id,
            OrderState = (State)e.state,
            StateChangedReason = (ChangeReason)e.state_changed_reason,
            OrderType = (OrderType)e.order_type,
            Side = (Side)e.side,
            OriginalQuantity = (decimal)e.original_quantity,
            ExecutedQuantity = (decimal)e.executed_quantity,
            DisplayQuantity = (decimal)e.display_quantity,
            Price = (decimal)e.price,
            StopPrice = (decimal)e.stop_price,
            LastTradePrice = (decimal)e.last_trade_price,
            ReceiveDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.receive_time_tick),
            TimeStamp = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.time_stamp),
            LastUpdatedDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.last_updated_time_ticks),
            IpAddress = TryGetIpAddress(e.ipv4_address, out string ip) ? ip : "0.0.0.0"
        });

        return results;
    }

    public async Task<IEnumerable<DailyTradeConfirmation>> GetDailyTradeConfirmationAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
    {
        const string query =
            @"SELECT
	                 t.trade_id
                    ,t.fee
                    ,t.price
                    ,t.quantity
                    ,t.price * t.quantity 'total'
                    ,t.trade_time
                    ,t.side
                    ,t.execution_id
                    ,u.username
                    ,i.symbol 'instrument'
                    ,p1.symbol 'symbol1'
                    ,p2.symbol 'symbol2'
                FROM oms_trades t
                INNER JOIN user_account_map m ON t.account_id = m.account_id
                INNER JOIN users u ON m.user_id = u.user_id
                INNER JOIN instruments i ON t.instrument_id = i.instrument_id
                INNER JOIN products p1 ON i.product_1_id = p1.product_id
                INNER JOIN products p2 ON i.product_2_id = p2.product_id
                WHERE t.trade_time >= @from and t.trade_time < @to
                ORDER BY t.trade_time DESC;";
        var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
        var results = queryResults.Select(e => new DailyTradeConfirmation
        {
            ExecutionId = (int)e.execution_id,
            Fee = (decimal)e.fee,
            InstrumentSymbol = e.instrument,
            Price = (decimal)e.price,
            Quantity = (decimal)e.quantity,
            Side = (Side)e.side,
            Symbol1 = e.symbol1,
            Symbol2 = e.symbol2,
            Total = (decimal)e.total,
            TradeDateTimeUtc = _dateTimeProvider.ConvertTimestampToUtcDateTime((long)e.trade_time),
            TradeId = (int)e.trade_id,
            Username = e.username
        });

        return results;
    }

    public Task<ApexProduct> GetProductByIdAsync(int id) => throw new NotImplementedException();
    public Task<ApexProduct> GetProductBySymbolAsync(string symbol) => throw new NotImplementedException();
    public Task<ApexInstrument> GetInstrumentByIdAsync(int id) => throw new NotImplementedException();
    public Task<Dictionary<int, ApexInstrument>> GetInstrumentsDictionaryAsync() => throw new NotImplementedException();

    private static decimal DecimalFormat(dynamic number) => decimal.Parse(number.ToString("0,0.########################################", CultureInfo.InvariantCulture));
    private static int GetDecimalPlacesFromTickSize(decimal tickSize)
    {
        if (tickSize is 0 or 1) return 0;

        var str = tickSize.ToString(CultureInfo.InvariantCulture)[2..];
        var lastIndex = str.IndexOf("1", StringComparison.Ordinal);
        return lastIndex + 1;
    }
    private static bool TryGetIpAddress(long orderIpAddress, out string ipAddress)
    {
        try
        {
            ipAddress = IPAddress.Parse(orderIpAddress.ToString()).ToString();
            return true;
        }
        catch (Exception)
        {
            ipAddress = "0.0.0.0";
            return false;
        }
    }
}
