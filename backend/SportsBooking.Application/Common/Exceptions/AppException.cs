namespace SportsBooking.Application.Common.Exceptions;

public abstract class AppException(string message) : Exception(message);

public sealed class NotFoundException(string entity, object key) : AppException($"{entity} '{key}' was not found.");

public sealed class ConflictException(string message) : AppException(message);

public sealed class UnauthorizedException(string message) : AppException(message);

public sealed class ForbiddenException(string message) : AppException(message);

public sealed class ValidationException : AppException
{
    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public ValidationException(string field, string error)
        : this(new Dictionary<string, string[]> { [field] = [error] })
    {
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}

public sealed class BookingRejectedException(string code, string message) : AppException(message)
{
    public string Code { get; } = code;
}

public sealed class PaymentDeclinedException(string code, string message) : AppException(message)
{
    public string Code { get; } = code;
}
