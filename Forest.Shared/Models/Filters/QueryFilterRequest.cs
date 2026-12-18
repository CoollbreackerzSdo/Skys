namespace Forest.Shared.Models.Filters;

public readonly record struct QueryFilterRequest(int Take = 100, int Skip = 0, Order Order = Order.Asc);