using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Common;

namespace SportsBooking.Application.Catalog.Admin;

internal static class ReferenceGuard
{
    public static async Task<T> RequireAsync<T>(IRepository<T> repository, Guid id, string field, CancellationToken cancellationToken)
        where T : Entity =>
        await repository.GetByIdAsync(id, cancellationToken)
        ?? throw new ValidationException(field, $"{typeof(T).Name} '{id}' does not exist.");

    public static async Task EnsureExistsAsync<T>(IRepository<T> repository, Guid id, string field, CancellationToken cancellationToken)
        where T : Entity
    {
        if (!await repository.ExistsAsync(e => e.Id == id, cancellationToken))
        {
            throw new ValidationException(field, $"{typeof(T).Name} '{id}' does not exist.");
        }
    }

    public static async Task<T> FindAsync<T>(IRepository<T> repository, Guid id, CancellationToken cancellationToken)
        where T : Entity =>
        await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(typeof(T).Name, id);
}
