namespace sadnerd.io.ATAS.ProjectXApiClient;

public interface IProjectXClient
{
    Task<List<Account>> GetActiveAccounts(CancellationToken cancellationToken);
    Task<List<Contract>> GetContracts(string searchText, CancellationToken cancellationToken);
    Task<long?> CreateLimitOrder(long accountId, string contractId, bool isLong, decimal orderPrice, int orderQuantity,
        CancellationToken cancellationToken = default);
    Task<long?> CreateMarketOrder(long accountId, string contractId, bool isLong, int contractMultiplier,
        CancellationToken cancellationToken = default);
    Task<long?> CreateStopOrder(long accountId, string contractId, bool isLong, decimal stopPrice, int orderQuantity,
        CancellationToken cancellationToken = default);
    Task CloseContract(long accountId, string contractId, CancellationToken cancellationToken = default);
    Task<List<Order>> GetOpenOrders(long accountId, CancellationToken cancellationToken = default);
    Task CancelOrder(long accountId, long orderId, CancellationToken cancellationToken = default);

    Task SetStoploss(long positionId, decimal? stoploss, decimal? takeProfit,
        CancellationToken cancellationToken = default);

    Task<List<Position>> GetPositions(long accountId, CancellationToken cancellationToken = default);
}