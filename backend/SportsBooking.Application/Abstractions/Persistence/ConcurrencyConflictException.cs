namespace SportsBooking.Application.Abstractions.Persistence;

public class ConcurrencyConflictException(string message, Exception innerException) : Exception(message, innerException);
