using AutoMapper;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal abstract class CrudAppService<TDto, TEntity> : ICrudAppService<TDto>
    where TEntity : class, IEntity
{
    private static readonly object WriteLock = new();

    private readonly ICrudRepository<TEntity> _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<TDto> _validator;
    private readonly IDomainEventPublisher _events;

    protected CrudAppService(
        ICrudRepository<TEntity> repository,
        IMapper mapper,
        IValidator<TDto> validator,
        IDomainEventPublisher events)
    {
        _repository = repository;
        _mapper = mapper;
        _validator = validator;
        _events = events;
    }

    protected abstract string EntityDisplayName { get; }

    public IEnumerable<TDto> GetAll()
    {
        return _mapper.Map<IEnumerable<TDto>>(_repository.GetAll());
    }

    public TDto GetById(params object[] keyValues)
    {
        var entity = _repository.GetById(keyValues) ?? throw NotFound();
        return _mapper.Map<TDto>(entity);
    }

    public void Create(TDto item)
    {
        ValidateDto(item);
        var entity = _mapper.Map<TEntity>(item);

        lock (WriteLock)
        {
            if (_repository.GetById(entity.Id) is not null)
            {
                throw new EntityConflictException($"Ya existe un {EntityDisplayName} con este Id");
            }

            EnsureBusinessRules(entity);
            _repository.Create(entity);
        }

        _events.Publish(new EntityCreated<TEntity>(entity));
    }

    public void Update(TDto item)
    {
        ValidateDto(item);
        var entity = _mapper.Map<TEntity>(item);

        lock (WriteLock)
        {
            EnsureExists(entity);
            EnsureBusinessRules(entity);
            _repository.Update(entity);
        }

        _events.Publish(new EntityUpdated<TEntity>(entity));
    }

    public void Delete(TDto item)
    {
        var entity = _mapper.Map<TEntity>(item);

        lock (WriteLock)
        {
            EnsureExists(entity);
            _repository.Delete(entity);
        }

        _events.Publish(new EntityDeleted<TEntity>(entity));
    }

    protected virtual void EnsureBusinessRules(TEntity entity)
    { }

    private void EnsureExists(TEntity entity)
    {
        if (_repository.GetById(entity.Id) is null)
        {
            throw NotFound();
        }
    }

    private EntityNotFoundException NotFound()
    {
        return new EntityNotFoundException($"No existe ningún {EntityDisplayName} con este Id");
    }

    private void ValidateDto(TDto item)
    {
        _validator.EnsureValid(item, $"El {EntityDisplayName} especificado no cumple los requisitos de validación.");
    }
}
