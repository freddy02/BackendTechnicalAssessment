namespace Carglass.TechnicalAssessment.Backend.BL;

public interface IDomainEventHandler<in TEvent>
    where TEvent : IDomainEvent
{
    void Handle(TEvent domainEvent);
}
