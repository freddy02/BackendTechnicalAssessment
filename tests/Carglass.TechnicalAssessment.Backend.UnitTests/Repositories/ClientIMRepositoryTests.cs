using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.UnitTests.Clients;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Repositories;

public class ClientIMRepositoryTests
{
    private readonly ClientIMRepository _repository = new();

    [Fact]
    public void Create_AddsClient()
    {
        var client = ClientBuilder.Entity(2);

        _repository.Create(client);

        Assert.Same(client, _repository.GetById(2));
        Assert.Equal(new[] { 1, 2 }, _repository.GetAll().Select(x => x.Id));
    }

    [Fact]
    public void Create_WhenIdExists_KeepsTheStoredClient()
    {
        Assert.Throws<InvalidOperationException>(() => _repository.Create(ClientBuilder.Entity(1)));

        Assert.Equal("Enriqueta", _repository.GetById(1)!.GivenName);
    }

    [Fact]
    public void Update_ReplacesClient()
    {
        _repository.Update(ClientBuilder.Entity(1));

        Assert.Equal("Ada", _repository.GetById(1)!.GivenName);
    }

    [Fact]
    public void Update_WhenClientDoesNotExist_DoesNotCreateIt()
    {
        Assert.Throws<InvalidOperationException>(() => _repository.Update(ClientBuilder.Entity(99)));

        Assert.Null(_repository.GetById(99));
    }

    [Fact]
    public void Delete_RemovesClient()
    {
        _repository.Delete(ClientBuilder.Entity(1));

        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void Delete_WhenClientDoesNotExist_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => _repository.Delete(ClientBuilder.Entity(99)));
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

        _repository.Create(ClientBuilder.Entity(2));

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
        Parallel.For(2, 1002, id => _repository.Create(ClientBuilder.Entity(id)));

        Assert.Equal(1001, _repository.GetAll().Count());
    }
}
