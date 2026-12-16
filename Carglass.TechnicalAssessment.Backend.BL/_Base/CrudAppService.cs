using AutoMapper;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal abstract class CrudAppService<TDto, TEntity> : ICrudAppService<TDto>
    where TEntity : class, IEntity
{
    private static readonly object WriteLock = new();

    private readonly ICrudRepository<TEntity> _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<TDto> _validator;
    private readonly ILogger _logger;

    protected CrudAppService(
        ICrudRepository<TEntity> repository,
        IMapper mapper,
        IValidator<TDto> validator,
        ILogger logger)
    {
        _repository = repository;
        _mapper = mapper;
        _validator = validator;
        _logger = logger;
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

        _logger.LogInformation("{EntityType} {EntityId} created", typeof(TEntity).Name, entity.Id);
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

        _logger.LogInformation("{EntityType} {EntityId} updated", typeof(TEntity).Name, entity.Id);
    }

    public void Delete(TDto item)
    {
        var entity = _mapper.Map<TEntity>(item);

        lock (WriteLock)
        {
            EnsureExists(entity);
            _repository.Delete(entity);
        }

        _logger.LogInformation("{EntityType} {EntityId} deleted", typeof(TEntity).Name, entity.Id);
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
        var validationResult = _validator.Validate(item);
        if (!validationResult.IsValid)
        {
            throw new EntityValidationException(
                $"El {EntityDisplayName} especificado no cumple los requisitos de validación.",
                validationResult.ToDictionary());
        }
    }
}
