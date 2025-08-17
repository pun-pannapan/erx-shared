using Serilog;
using Shared.Application.DataTransferObjects.AlphaPoint;
using Shared.Application.Interfaces;
using Shared.Domain.DataTransferObjects.AlphaPoint.Enums;
using Shared.Domain.Exceptions;
using Shared.Domain.Models.MySql;
using Shared.Infrastructure.DataTransferObjects.AlphaPoint;
using System.Text;
using System.Text.Json;

namespace Shared.Infrastructure.Services;

internal class AlphaPointService : IAlphaPointService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IJsonSerializer _jsonSerializer;
    private readonly IMySqlRepository _mySqlRepository;
    private readonly ILogger _logger;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AlphaPointService(
        IHttpClientFactory httpClientFactory,
        IJsonSerializer jsonSerializer,
        IMySqlRepository mySqlRepository,
        ILogger logger,
        IDateTimeProvider dateTimeProvider)
    {
        _httpClientFactory = httpClientFactory;
        _jsonSerializer = jsonSerializer;
        _mySqlRepository = mySqlRepository;
        _logger = logger;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<List<ApexProduct>> GetProductsAsync()
    {
        var products = await _mySqlRepository.GetProductsAsync();
        return products;
    }

    public async Task<ApexProduct> GetProductByIdAsync(int productId)
    {
        var products = await _mySqlRepository.GetProductsAsync();
        var result = products.FirstOrDefault(e => e.Id == productId);
        return result;
    }

    public async Task<bool> ConfirmWithdrawAsync(string code, int id, CancellationToken cancellationToken)
    {
        var request = new
        {
            VerifyCode = code,
            UserId = id
        };
        var jsonRequest = _jsonSerializer.Serialize(request);
        using var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
        using var client = _httpClientFactory.CreateClient("WithdrawConfirmation");
        using var response = await client.PostAsync("confirmWithdraw", stringContent, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        ApexConfirmWithdrawResponse v = default;
        var result = response.IsSuccessStatusCode &&
               _jsonSerializer.TryDeserialize(json, out v) &&
               v.Result;

        _logger
            .ForContext("Request", request, true)
            .ForContext("Response", v, true)
            .Information("Confirm withdrawal");

        return result;
    }

    public async Task<TransferFundsResponse> TransferFundsAsync(TransferFundsRequest request, CancellationToken cancellationToken = default)
    {
        var products = await GetProductsAsync();
        var product = products.FirstOrDefault(e => e.Symbol == request.Token)!;
        var model = new
        {
            OmsId = 1,
            ProductId = product.Id,
            ReceiverAccountId = request.ReceiverAccountId,
            SenderAccountId = request.SenderAccountId,
            Amount = request.Amount,
            Notes = request.Notes
        };
        var response = await ApexBaseRequestAsync<ApexTransferFundsResponse>("TransferFunds", model, cancellationToken);
        if (response is null)
        {
            throw new GenericException();
        }

        return new TransferFundsResponse
        {
            Id = response.Data.TransferId
        };
    }

    public async Task<UserInfoResponse> GetUserInfoAsync(string oktaId, CancellationToken cancellationToken = default)
    {
        var response = await ApexRequestAsync<ApexUserInfoResponse>("GetUserInfo", new
        {
            UserName = oktaId,
            OMSId = 1
        }, cancellationToken);
        if (response is null)
        {
            throw new GenericException();
        }

        return new UserInfoResponse
        {
            AccountId = response.AccountId,
            Email = response.Email,
            EmailVerified = response.EmailVerified,
            UserId = response.UserId,
            UserName = response.UserName
        };
    }

    public async Task<CreateDepositTicketResponse> CreateDepositTicketAsync(CreateDepositTicketRequest request, CancellationToken cancellationToken = default)
    {
        var products = await _mySqlRepository.GetProductsAsync();
        var product = products.FirstOrDefault(e => e.Symbol == request.AssetName);
        ArgumentNullException.ThrowIfNull(product);

        var user = await GetUserInfoAsync(request.OktaId, cancellationToken);
        ArgumentNullException.ThrowIfNull(user);

        var model = new
        {
            AssetManagerId = 1,
            OperatorId = 1,
            OMSId = 1,
            AccountId = user.AccountId,
            AssetId = product.Id,
            AssetName = product.Name,
            Amount = request.Amount,
            requestUserName = user.UserName,
            updatedByUser = user.AccountId,
            updatedByUserName = user.UserName
        };

        var response = await ApexRequestAsync<ApexCreateDepositTicketResponse>("CreateDepositTicket", model, cancellationToken);
        if (response is null || !response.Success)
        {
            throw new GenericException();
        }

        return new CreateDepositTicketResponse
        {
            RequestCode = response.RequestCode,
            ReferenceId = response.ReferenceId,
            TicketNumber = response.TicketNumber
        };
    }

    public async Task<bool> UpdateDepositTicketStatusAsync(int accountId, long ticketId, decimal paidAmount, bool isCompleted)
    {
        var ticket = await GetDepositTicketAsync(accountId, ticketId);
        var datetime = _dateTimeProvider.UtcNow;
        ticket.Amount = paidAmount;
        ticket.Status = isCompleted ? ApexDepositTicketStatus.Accepted.ToString() : ApexDepositTicketStatus.Rejected.ToString();
        ticket.LastUpdateTimeStamp = datetime;
        ticket.LastUpdateTimeStampTick = datetime.Ticks;
        var result = await ApexRequestAsync<ApexUpdateTicketResponse>("UpdateDepositTicket", ticket);

        if (result.Result) return result.Result;

        throw new UpdateTicketException(result.ErrorCode.ToString())
        {
            Details = new List<string> { result.ErrorMsg }
        };
    }

    public async Task<DepositTicketResponse> GetDepositTicketAsync(string oktaId, long ticketNumber, CancellationToken cancellationToken = default)
    {
        var user = await GetUserInfoAsync(oktaId, cancellationToken);
        ArgumentNullException.ThrowIfNull(user);
        var ticket = await GetDepositTicketAsync(user.AccountId, ticketNumber);
        ArgumentNullException.ThrowIfNull(ticket);

        return new DepositTicketResponse
        {
            Status = Enum.Parse<ApexDepositTicketStatus>(ticket.Status, true),
            Amount = ticket.Amount,
            ToAddress = ticket.DepositInfoObject?.ToAddress,
            RequestCode = ticket.RequestCode,
            AssetId = ticket.AssetId,
            FromAddress = ticket.DepositInfoObject?.FromAddress,
            LastUpdateDateTime = ticket.LastUpdateTimeStamp,
            TicketNumber = ticket.TicketNumber
        };
    }

    public async Task<CreateWithdrawTicketResponse> CreateWithdrawTicketAsync(CreateWithdrawTicketRequest request, CancellationToken cancellationToken = default)
    {
        var products = await _mySqlRepository.GetProductsAsync();
        var product = products.FirstOrDefault(e => e.Id == request.ProductId);
        ArgumentNullException.ThrowIfNull(product);

        var user = await GetUserInfoAsync(request.OktaId, cancellationToken);
        ArgumentNullException.ThrowIfNull(user);

        var result = await ApexRequestAsync<ApexCreateWithdrawTicketResponse>("CreateWithdrawTicket", new
        {
            AccountId = user.AccountId,
            ProductId = product.Id,
            Amount = request.Amount,
            OMSId = 1
        }, cancellationToken);

        if (!result.Result)
        {
            throw new CreateTicketException(result.ErrorCode.ToString())
            {
                Details = new List<string> { result.ErrorMsg }
            };
        }

        await UpdateWithdrawTicketAsync(new UpdateWithdrawTicketRequest
        {
            AccountId = user.AccountId,
            FeeAmount = request.FeeAmount,
            RequestCode = result.Detail
        }, cancellationToken);

        var ticket = await GetWithdrawTicketAsync(user.AccountId, result.Detail, cancellationToken);

        return new CreateWithdrawTicketResponse
        {
            RequestCode = ticket.RequestCode,
            TicketNumber = ticket.TicketNumber,
            AccountId = ticket.AccountId,
            Amount = ticket.Amount,
            FeeAmount = ticket.FeeAmt,
            CreatedDateTime = ticket.CreatedTimestamp!.Value,
            Status = ticket.Status
        };
    }

    public async Task<bool> UpdateWithdrawTicketAsync(UpdateWithdrawTicketRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await GetWithdrawTicketAsync(request.AccountId, request.RequestCode, cancellationToken);
        ArgumentNullException.ThrowIfNull(ticket);

        ticket.FeeAmt = request.FeeAmount.HasValue && ticket.FeeAmt != request.FeeAmount.Value ? request.FeeAmount.Value : ticket.FeeAmt;
        ticket.Status = request.Status.HasValue ? request.Status.ToString() : ticket.Status;
        var result = await ApexRequestAsync<ApexUpdateTicketResponse>("UpdateWithdrawTicket", ticket, cancellationToken);

        if (result.Result) return result.Result;

        throw new UpdateTicketException(result.ErrorCode.ToString())
        {
            Details = new List<string> { result.ErrorMsg }
        };
    }

    public async Task<WithdrawTicketResponse> GetWithdrawTicketAsync(string oktaId, string requestCode, CancellationToken cancellationToken = default)
    {
        var user = await GetUserInfoAsync(oktaId, cancellationToken);
        ArgumentNullException.ThrowIfNull(user);
        var ticket = await GetWithdrawTicketAsync(user.AccountId, requestCode, cancellationToken);
        ArgumentNullException.ThrowIfNull(ticket);

        return new WithdrawTicketResponse
        {
            Status = Enum.Parse<ApexWithdrawTicketStatus>(ticket.Status, true),
            Amount = ticket.Amount,
            FeeAmt = ticket.FeeAmt,
            AccountId = ticket.AccountId,
            RequestCode = ticket.RequestCode,
            TicketNumber = ticket.TicketNumber,
            AccountName = ticket.AccountName,
            AssetName = ticket.AssetName,
            AssetId = ticket.AssetId
        };
    }

    public async Task<List<NegativeBalanceResponse>> GetNegativeBalancesAsync()
    {
        var balances = await ApexRequestAsync<List<ApexNegativeBalance>>("GetAllNegativeBalances", new
        {
            OMSId = 1
        });

        return balances is null
            ? new List<NegativeBalanceResponse>()
            : balances.Select(e => new NegativeBalanceResponse
            {
                AccountId = e.AccountId,
                Symbol = e.Symbol,
                AccountName = e.AccountName,
                Available = e.Available,
                Balance = e.Balance,
                Hold = e.Hold,
                ProductId = e.ProductId,
                UsdValue = e.USDValue
            }).ToList();
    }

    private async Task<ApexDepositTicket> GetDepositTicketAsync(int accountId, long ticketId)
    {
        var result = await ApexRequestAsync<ApexDepositTicket>("GetDepositTicket",
            new
            {
                OMSId = 1,
                AccountId = accountId,
                TicketId = ticketId
            });
        return result;
    }

    private async Task<ApexWithdrawTicketResponse> GetWithdrawTicketAsync(int accountId, string requestCode, CancellationToken cancellationToken = default)
    {
        var result = await ApexRequestAsync<ApexWithdrawTicketResponse>("GetWithdrawTicket",
            new
            {
                OMSId = 1,
                AccountId = accountId,
                RequestCode = requestCode
            }, cancellationToken);

        return result;
    }

    private async Task<T> ApexRequestAsync<T>(string function, object request, CancellationToken cancellationToken = default)
    {
        var json = await SendRequestAsync(function, request, cancellationToken);
        if (string.IsNullOrWhiteSpace(json) || json.ToLowerInvariant().Contains("endpoint not found"))
        {
            return default;
        }
        return _jsonSerializer.TryDeserialize<T>(json, out var r, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ? r : default;
    }

    private async Task<BaseAlphaPointResponse<T>> ApexBaseRequestAsync<T>(string function, object request, CancellationToken cancellationToken = default)
    {
        var json = await SendRequestAsync(function, request, cancellationToken);
        if (string.IsNullOrWhiteSpace(json) || json.ToLowerInvariant().Contains("endpoint not found"))
        {
            return default;
        }
        var result = _jsonSerializer.Deserialize<BaseAlphaPointResponse<T>>(json);
        if (!result.Result)
        {
            throw new ApWsConnectionException(result.Detail);
        }

        result.Data = _jsonSerializer.TryDeserialize<T>(result.Detail, out var r, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ? r : default;
        return result;
    }

    private async Task<string> SendRequestAsync(string function, object request, CancellationToken cancellationToken = default)
    {
        var jsonRequest = _jsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        using var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
        using var client = _httpClientFactory.CreateClient("ApexService");
        using var response = await client.PostAsync(function, stringContent, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode || json.ToLowerInvariant().Contains("endpoint not found"))
        {
            _logger
                .ForContext("Content", json)
                .Error("AlphaPoint error");
            throw new ApWsConnectionException("Unable to connect to server");
        }

        return json;
    }

    public async Task<ApexAccount> GetApexAccountByIdAsync(int accountId)
    {
        var content = new { OMSId = 1, AccountId = accountId };
        var account = await ApexRequestAsync<ApexAccount>("GetAccountInfo", content);
        return account;
    }

    public async Task<string> GetApexAccountNameByIdAsync(int accountId)
    {
        var dictionary = await _mySqlRepository.GetAccountIdUserNameDictionaryAsync();
        return dictionary.TryGetValue(accountId, out var id) ? id : default;
    }

    public async Task<List<AccountProviderInfo>> GetAccountProviderListAsync()
    {
        var response = await ApexRequestAsync<AccountProviderResponse>(
            "AM_GetAccountProvidersInfoList", new
            {
                OMSId = 1,
                AssetManagerId = 1
            });

        var result = response?.AccountProviderInfos == null || !response.AccountProviderInfos.Any()
            ? null
            : response.AccountProviderInfos;
        return result;
    }
}
