namespace Carglass.TechnicalAssessment.Backend.BL;

public interface IDomainEventPublisher
{
    void Publish<TEvent>(TEvent domainEvent)
        where TEvent : IDomainEvent;
}
