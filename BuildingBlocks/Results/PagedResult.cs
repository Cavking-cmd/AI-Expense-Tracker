namespace BuildingBlocks.Results;

/// <summary>One page of a long list, such as page 2 of a user's transactions.</summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int PageNumber, int PageSize);
