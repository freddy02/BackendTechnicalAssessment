namespace Carglass.TechnicalAssessment.Backend.BL;

internal abstract class CrudAppServiceCacheDecorator<TDto> : ICrudAppService<TDto>
{
    private const string AllKey = "all";

    private readonly ICrudAppService<TDto> _inner;
    private readonly EntityCache<TDto> _cache;

    protected CrudAppServiceCacheDecorator(ICrudAppService<TDto> inner, EntityCache<TDto> cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public IEnumerable<TDto> GetAll()
    {
        return _cache.GetOrAdd(AllKey, () => _inner.GetAll());
    }

    public TDto GetById(params object[] keyValues)
    {
        return _cache.GetOrAdd($"id:{string.Join('|', keyValues)}", () => _inner.GetById(keyValues));
    }

    public void Create(TDto item)
    {
        _inner.Create(item);
        _cache.Invalidate();
    }

    public void Update(TDto item)
    {
        _inner.Update(item);
        _cache.Invalidate();
    }

    public void Delete(TDto item)
    {
        _inner.Delete(item);
        _cache.Invalidate();
    }
}
