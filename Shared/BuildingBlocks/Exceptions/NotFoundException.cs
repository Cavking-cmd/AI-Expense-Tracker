namespace BuildingBlocks.Exceptions;

/// <summary>Thrown when something the caller asked for does not exist.</summary>
public class NotFoundException(string message) : Exception(message);
