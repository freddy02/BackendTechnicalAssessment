using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;
using FluentValidation.Results;
using Carglass.TechnicalAssessment.Backend.UnitTests.Builders;
using NSubstitute;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Clients;

public class ClientAppServiceTests
{
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly IValidator<ClientDto> _clientValidator = Substitute.For<IValidator<ClientDto>>();
    private readonly IDomainEventPublisher _events = Substitute.For<IDomainEventPublisher>();
    private readonly ClientAppService _clientAppService;

    public ClientAppServiceTests()
    {
        _clientValidator.Validate(Arg.Any<ClientDto>()).Returns(new ValidationResult());
        _clientAppService = new ClientAppService(
            _clientRepository, TestMapper.Create(), _clientValidator, _events);
    }

    [Fact]
    public void GetAll_ReturnsEveryClientMapped()
    {
        _clientRepository.GetAll().Returns(new[]
        {
            new ClientBuilder().WithId(1).BuildEntity(),
            new ClientBuilder().WithId(2).BuildEntity()
        });

        var clients = _clientAppService.GetAll();

        Assert.Equal(new[] { 1, 2 }, clients.Select(x => x.Id));
    }

    [Fact]
    public void GetById_WhenClientExists_ReturnsItMapped()
    {
        _clientRepository.GetById(1).Returns(new ClientBuilder().WithId(1).BuildEntity());

        var client = _clientAppService.GetById(1);

        Assert.Equivalent(new ClientBuilder().WithId(1).BuildDto(), client, strict: true);
    }

    [Fact]
    public void GetById_WhenClientDoesNotExist_ThrowsNotFound()
    {
        Assert.Throws<EntityNotFoundException>(() => _clientAppService.GetById(1));
    }

    [Fact]
    public void Create_WhenClientIsValid_StoresIt()
    {
        _clientAppService.Create(new ClientBuilder().WithId(7).WithDocNum("87654321X").BuildDto());

        _clientRepository.Received(1).Create(Arg.Is<Client>(x => x.Id == 7 && x.DocNum == "87654321X"));
        _events.Received(1).Publish(Arg.Is<EntityCreated<Client>>(x => x.Entity.Id == 7));
    }

    [Fact]
    public void Create_WhenIdExists_ThrowsConflictAndDoesNotStore()
    {
        _clientRepository.GetById(1).Returns(new ClientBuilder().WithId(1).BuildEntity());

        var exception = Assert.Throws<EntityConflictException>(() => _clientAppService.Create(new ClientBuilder().WithId(1).BuildDto()));

        Assert.Equal("Ya existe un cliente con este Id", exception.Message);
        _clientRepository.DidNotReceive().Create(Arg.Any<Client>());
        Assert.Empty(_events.ReceivedCalls());
    }

    [Fact]
    public void Create_WhenDocNumBelongsToAnotherClient_ThrowsConflictAndDoesNotStore()
    {
        _clientRepository.GetByDocNum("12345678Z").Returns(new ClientBuilder().WithId(1).BuildEntity());

        Assert.Throws<EntityConflictException>(() => _clientAppService.Create(new ClientBuilder().WithId(2).BuildDto()));

        _clientRepository.DidNotReceive().Create(Arg.Any<Client>());
    }

    [Fact]
    public void Create_WhenValidationFails_ThrowsWithErrorsAndDoesNotTouchTheRepository()
    {
        RejectValidation();

        var exception = Assert.Throws<EntityValidationException>(() => _clientAppService.Create(new ClientBuilder().BuildDto()));

        Assert.Equal(new[] { "invalid" }, exception.Errors["Email"]);
        Assert.Empty(_clientRepository.ReceivedCalls());
    }

    [Fact]
    public void Update_WhenClientKeepsItsOwnDocNum_StoresIt()
    {
        _clientRepository.GetById(1).Returns(new ClientBuilder().WithId(1).BuildEntity());
        _clientRepository.GetByDocNum("12345678Z").Returns(new ClientBuilder().WithId(1).BuildEntity());

        _clientAppService.Update(new ClientBuilder().WithId(1).WithEmail("new@sample.com").BuildDto());

        _clientRepository.Received(1).Update(Arg.Is<Client>(x => x.Id == 1 && x.Email == "new@sample.com"));
        _events.Received(1).Publish(Arg.Is<EntityUpdated<Client>>(x => x.Entity.Email == "new@sample.com"));
    }

    [Fact]
    public void Update_WhenDocNumBelongsToAnotherClient_ThrowsConflictAndDoesNotStore()
    {
        _clientRepository.GetById(1).Returns(new ClientBuilder().WithId(1).BuildEntity());
        _clientRepository.GetByDocNum("12345678Z").Returns(new ClientBuilder().WithId(2).BuildEntity());

        Assert.Throws<EntityConflictException>(() => _clientAppService.Update(new ClientBuilder().WithId(1).BuildDto()));

        _clientRepository.DidNotReceive().Update(Arg.Any<Client>());
        Assert.Empty(_events.ReceivedCalls());
    }

    [Fact]
    public void Update_WhenClientDoesNotExist_ThrowsNotFoundAndDoesNotStore()
    {
        Assert.Throws<EntityNotFoundException>(() => _clientAppService.Update(new ClientBuilder().BuildDto()));

        _clientRepository.DidNotReceive().Update(Arg.Any<Client>());
    }

    [Fact]
    public void Update_WhenValidationFails_DoesNotTouchTheRepository()
    {
        RejectValidation();

        Assert.Throws<EntityValidationException>(() => _clientAppService.Update(new ClientBuilder().BuildDto()));

        Assert.Empty(_clientRepository.ReceivedCalls());
    }

    [Fact]
    public void Delete_WhenClientExists_RemovesItWithoutValidatingTheRestOfTheFields()
    {
        RejectValidation();
        _clientRepository.GetById(1).Returns(new ClientBuilder().WithId(1).BuildEntity());

        _clientAppService.Delete(new ClientDto { Id = 1 });

        _clientRepository.Received(1).Delete(Arg.Is<Client>(x => x.Id == 1));
        _events.Received(1).Publish(Arg.Is<EntityDeleted<Client>>(x => x.Entity.Id == 1));
    }

    [Fact]
    public void Delete_WhenClientDoesNotExist_ThrowsNotFound()
    {
        Assert.Throws<EntityNotFoundException>(() => _clientAppService.Delete(new ClientBuilder().BuildDto()));

        _clientRepository.DidNotReceive().Delete(Arg.Any<Client>());
        Assert.Empty(_events.ReceivedCalls());
    }

    private void RejectValidation()
    {
        _clientValidator.Validate(Arg.Any<ClientDto>())
            .Returns(new ValidationResult(new[] { new ValidationFailure("Email", "invalid") }));
    }
}
