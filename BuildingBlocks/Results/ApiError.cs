namespace BuildingBlocks.Results;

/// <summary>The one error shape every service returns, so the frontend handles errors the same way.</summary>
public record ApiError(string Code, string Message);
