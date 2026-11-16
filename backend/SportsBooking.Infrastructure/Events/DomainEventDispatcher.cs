using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Domain.Common;

namespace SportsBooking.Infrastructure.Events;

public class DomainEventDispatcher(IServiceProvider serviceProvider) : IDomainEventDispatcher
{
    private static readonly ConcurrentDictionary<Type, (Type HandlerType, MethodInfo Method)> Cache = new();

    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            var (handlerType, method) = Cache.GetOrAdd(domainEvent.GetType(), ResolveHandler);

            foreach (var handler in serviceProvider.GetServices(handlerType))
            {
                if (handler is null)
                {
                    continue;
                }

                await (Task)method.Invoke(handler, [domainEvent, cancellationToken])!;
            }
        }
    }

    private static (Type, MethodInfo) ResolveHandler(Type eventType)
    {
        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
        var method = handlerType.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.HandleAsync))!;
        return (handlerType, method);
    }
}
