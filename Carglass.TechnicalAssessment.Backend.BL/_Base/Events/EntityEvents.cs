using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.BL;

public sealed record EntityCreated<TEntity>(TEntity Entity) : IDomainEvent
    where TEntity : IEntity;

public sealed record EntityUpdated<TEntity>(TEntity Entity) : IDomainEvent
    where TEntity : IEntity;

public sealed record EntityDeleted<TEntity>(TEntity Entity) : IDomainEvent
    where TEntity : IEntity;
