using Autofac;
using Microsoft.Extensions.Logging;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal sealed class DomainEventPublisher : IDomainEventPublisher
{
    private readonly ILifetimeScope _scope;
    private readonly ILogger<DomainEventPublisher> _logger;

    public DomainEventPublisher(ILifetimeScope scope, ILogger<DomainEventPublisher> logger)
    {
        _scope = scope;
        _logger = logger;
    }

    public void Publish<TEvent>(TEvent domainEvent)
        where TEvent : IDomainEvent
    {
        foreach (var handler in _scope.Resolve<IEnumerable<IDomainEventHandler<TEvent>>>())
        {
            try
            {
                handler.Handle(domainEvent);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception, "{Handler} failed to handle {Event}", handler.GetType().Name, typeof(TEvent).Name);
            }
        }
    }
}
