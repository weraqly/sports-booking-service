using Microsoft.EntityFrameworkCore;
using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Common;

namespace SportsBooking.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext context, IDomainEventDispatcher dispatcher) : IUnitOfWork
{
    private const int MaxDispatchRounds = 5;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var total = 0;

        for (var round = 0; round < MaxDispatchRounds; round++)
        {
            var domainEvents = CollectDomainEvents();
            total += await SaveAsync(cancellationToken);

            if (domainEvents.Count == 0)
            {
                return total;
            }

            await dispatcher.DispatchAsync(domainEvents, cancellationToken);

            if (!context.ChangeTracker.HasChanges())
            {
                return total;
            }
        }

        return total + await SaveAsync(cancellationToken);
    }

    private List<IDomainEvent> CollectDomainEvents()
    {
        var aggregates = context.ChangeTracker
            .Entries<AggregateRoot>()
            .Select(entry => entry.Entity)
            .Where(aggregate => aggregate.DomainEvents.Count > 0)
            .ToList();

        var domainEvents = aggregates.SelectMany(aggregate => aggregate.DomainEvents).ToList();
        aggregates.ForEach(aggregate => aggregate.ClearDomainEvents());
        return domainEvents;
    }

    private async Task<int> SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException("The data was changed by another request. Please try again.", exception);
        }
    }
}
