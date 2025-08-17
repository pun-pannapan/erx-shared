namespace Shared.Domain.Models.MySql;

public class ApexTradeHistory
{
    public int TotalRecords { get; set; }
    public List<ApexTradeTicket> Tickets { get; set; }
}

public class ApexTradeTicket
{
    public int OMSId { get; set; }
    public int ExecutionId { get; set; }
    public int TradeId { get; set; }
    public int OrderId { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; }
    public int SubAccountId { get; set; }
    public int ClientOrderId { get; set; }
    public int InstrumentId { get; set; }
    public string Side { get; set; }
    public string OrderType { get; set; }
    public decimal Quantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public decimal Price { get; set; }
    public decimal Value { get; set; }
    public string CounterParty { get; set; }
    public int OrderTradeRevision { get; set; }
    public string Direction { get; set; }
    public bool IsBlockTrade { get; set; }
    public decimal Fee { get; set; }
    public int FeeProductId { get; set; }
    public int OrderOriginator { get; set; }
    public string UserName { get; set; }
    public long TradeTimeMS { get; set; }
    public string MakerTaker { get; set; }
    public int AdapterTradeId { get; set; }
    public decimal InsideBid { get; set; }
    public decimal InsideBidSize { get; set; }
    public decimal InsideAsk { get; set; }
    public decimal InsideAskSize { get; set; }
    public bool IsQuote { get; set; }
    public int CounterPartyClientUserId { get; set; }
    public int NotionalProductId { get; set; }
    public decimal NotionalRate { get; set; }
    public decimal NotionalValue { get; set; }
    public decimal NotionalHoldAmount { get; set; }
    public long TradeTime { get; set; }
}