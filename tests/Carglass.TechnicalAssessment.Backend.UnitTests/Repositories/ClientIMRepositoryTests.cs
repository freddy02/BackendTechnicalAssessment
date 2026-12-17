using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.UnitTests.Builders;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Repositories;

public class ClientIMRepositoryTests
{
    private readonly ClientIMRepository _repository = new();

    [Fact]
    public void Create_AddsClient()
    {
        var client = new ClientBuilder().WithId(2).BuildEntity();

        _repository.Create(client);

        Assert.Same(client, _repository.GetById(2));
        Assert.Equal(new[] { 1, 2 }, _repository.GetAll().Select(x => x.Id));
    }

    [Fact]
    public void Create_WhenIdExists_KeepsTheStoredClient()
    {
        Assert.Throws<InvalidOperationException>(() => _repository.Create(new ClientBuilder().WithId(1).BuildEntity()));

        Assert.Equal("Enriqueta", _repository.GetById(1)!.GivenName);
    }

    [Fact]
    public void Update_ReplacesClient()
    {
        _repository.Update(new ClientBuilder().WithId(1).BuildEntity());

        Assert.Equal("Ada", _repository.GetById(1)!.GivenName);
    }

    [Fact]
    public void Update_WhenClientDoesNotExist_DoesNotCreateIt()
    {
        Assert.Throws<InvalidOperationException>(() => _repository.Update(new ClientBuilder().WithId(99).BuildEntity()));

        Assert.Null(_repository.GetById(99));
    }

    [Fact]
    public void Delete_RemovesClient()
    {
        _repository.Delete(new ClientBuilder().WithId(1).BuildEntity());

        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void Delete_WhenClientDoesNotExist_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => _repository.Delete(new ClientBuilder().WithId(99).BuildEntity()));
    }

    [Theory]
    [InlineData("11223344E", true)]
    [InlineData("11223344e", true)]
    [InlineData("00000000T", false)]
    public void GetByDocNum_IgnoresCase(string docNum, bool exists)
    {
        Assert.Equal(exists, _repository.GetByDocNum(docNum) is not null);
    }

    [Fact]
    public void GetAll_ReturnsSnapshotUnaffectedByLaterChanges()
    {
        var clients = _repository.GetAll();

        _repository.Create(new ClientBuilder().WithId(2).BuildEntity());

        Assert.Single(clients);
    }

    [Fact]
    public void GetById_WhenKeyIsNotASingleInteger_Throws()
    {
        Assert.Throws<ArgumentException>(() => _repository.GetById("1"));
        Assert.Throws<ArgumentException>(() => _repository.GetById());
        Assert.Throws<ArgumentException>(() => _repository.GetById(1, 2));
    }

    [Fact]
    public void Create_WhenCalledConcurrently_KeepsEveryClient()
    {
        Parallel.For(2, 1002, id => _repository.Create(new ClientBuilder().WithId(id).BuildEntity()));

        Assert.Equal(1001, _repository.GetAll().Count());
    }
}
