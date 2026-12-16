using System.Collections.Concurrent;
using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories;

public abstract class InMemoryRepository<TEntity> : ICrudRepository<TEntity>
    where TEntity : class, IEntity
{
    private readonly ConcurrentDictionary<int, TEntity> _entities;

    protected InMemoryRepository(params TEntity[] seed)
    {
        _entities = new ConcurrentDictionary<int, TEntity>(seed.ToDictionary(x => x.Id));
    }

    public IEnumerable<TEntity> GetAll()
    {
        return _entities.Values.OrderBy(x => x.Id).ToList();
    }

    public TEntity? GetById(params object[] keyValues)
    {
        if (keyValues.Length != 1 || keyValues[0] is not int id)
        {
            throw new ArgumentException($"{typeof(TEntity).Name} is identified by a single integer key.", nameof(keyValues));
        }

        return _entities.GetValueOrDefault(id);
    }

    public void Create(TEntity item)
    {
        if (!_entities.TryAdd(item.Id, item))
        {
            throw new InvalidOperationException($"{typeof(TEntity).Name} {item.Id} already exists.");
        }
    }

    public void Update(TEntity item)
    {
        if (!_entities.TryGetValue(item.Id, out var current) || !_entities.TryUpdate(item.Id, item, current))
        {
            throw new InvalidOperationException($"{typeof(TEntity).Name} {item.Id} does not exist or was modified concurrently.");
        }
    }

    public void Delete(TEntity item)
    {
        if (!_entities.TryRemove(item.Id, out _))
        {
            throw new InvalidOperationException($"{typeof(TEntity).Name} {item.Id} does not exist.");
        }
    }
}
