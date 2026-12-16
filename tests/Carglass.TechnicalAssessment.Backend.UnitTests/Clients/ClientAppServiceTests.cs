using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Clients;

public class ClientAppServiceTests
{
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly IValidator<ClientDto> _clientValidator = Substitute.For<IValidator<ClientDto>>();
    private readonly ClientAppService _clientAppService;

    public ClientAppServiceTests()
    {
        _clientValidator.Validate(Arg.Any<ClientDto>()).Returns(new ValidationResult());
        _clientAppService = new ClientAppService(
            _clientRepository, TestMapper.Create(), _clientValidator, NullLogger<ClientAppService>.Instance);
    }

    [Fact]
    public void GetAll_ReturnsEveryClientMapped()
    {
        _clientRepository.GetAll().Returns(new[] { ClientBuilder.Entity(1), ClientBuilder.Entity(2) });

        var clients = _clientAppService.GetAll();

        Assert.Equal(new[] { 1, 2 }, clients.Select(x => x.Id));
    }

    [Fact]
    public void GetById_WhenClientExists_ReturnsItMapped()
    {
        _clientRepository.GetById(1).Returns(ClientBuilder.Entity(1));

        var client = _clientAppService.GetById(1);

        Assert.Equivalent(ClientBuilder.Dto(1), client, strict: true);
    }

    [Fact]
    public void GetById_WhenClientDoesNotExist_ThrowsNotFound()
    {
        Assert.Throws<EntityNotFoundException>(() => _clientAppService.GetById(1));
    }

    [Fact]
    public void Create_WhenClientIsValid_StoresIt()
    {
        _clientAppService.Create(ClientBuilder.Dto(7, docNum: "87654321X"));

        _clientRepository.Received(1).Create(Arg.Is<Client>(x => x.Id == 7 && x.DocNum == "87654321X"));
    }

    [Fact]
    public void Create_WhenIdExists_ThrowsConflictAndDoesNotStore()
    {
        _clientRepository.GetById(1).Returns(ClientBuilder.Entity(1));

        var exception = Assert.Throws<EntityConflictException>(() => _clientAppService.Create(ClientBuilder.Dto(1)));

        Assert.Equal("Ya existe un cliente con este Id", exception.Message);
        _clientRepository.DidNotReceive().Create(Arg.Any<Client>());
    }

    [Fact]
    public void Create_WhenDocNumBelongsToAnotherClient_ThrowsConflictAndDoesNotStore()
    {
        _clientRepository.GetByDocNum("12345678Z").Returns(ClientBuilder.Entity(1));

        Assert.Throws<EntityConflictException>(() => _clientAppService.Create(ClientBuilder.Dto(2)));

        _clientRepository.DidNotReceive().Create(Arg.Any<Client>());
    }

    [Fact]
    public void Create_WhenValidationFails_ThrowsWithErrorsAndDoesNotTouchTheRepository()
    {
        RejectValidation();

        var exception = Assert.Throws<EntityValidationException>(() => _clientAppService.Create(ClientBuilder.Dto()));

        Assert.Equal(new[] { "invalid" }, exception.Errors["Email"]);
        Assert.Empty(_clientRepository.ReceivedCalls());
    }

    [Fact]
    public void Update_WhenClientKeepsItsOwnDocNum_StoresIt()
    {
        _clientRepository.GetById(1).Returns(ClientBuilder.Entity(1));
        _clientRepository.GetByDocNum("12345678Z").Returns(ClientBuilder.Entity(1));

        _clientAppService.Update(ClientBuilder.Dto(1, email: "new@sample.com"));

        _clientRepository.Received(1).Update(Arg.Is<Client>(x => x.Id == 1 && x.Email == "new@sample.com"));
    }

    [Fact]
    public void Update_WhenDocNumBelongsToAnotherClient_ThrowsConflictAndDoesNotStore()
    {
        _clientRepository.GetById(1).Returns(ClientBuilder.Entity(1));
        _clientRepository.GetByDocNum("12345678Z").Returns(ClientBuilder.Entity(2));

        Assert.Throws<EntityConflictException>(() => _clientAppService.Update(ClientBuilder.Dto(1)));

        _clientRepository.DidNotReceive().Update(Arg.Any<Client>());
    }

    [Fact]
    public void Update_WhenClientDoesNotExist_ThrowsNotFoundAndDoesNotStore()
    {
        Assert.Throws<EntityNotFoundException>(() => _clientAppService.Update(ClientBuilder.Dto()));

        _clientRepository.DidNotReceive().Update(Arg.Any<Client>());
    }

    [Fact]
    public void Update_WhenValidationFails_DoesNotTouchTheRepository()
    {
        RejectValidation();

        Assert.Throws<EntityValidationException>(() => _clientAppService.Update(ClientBuilder.Dto()));

        Assert.Empty(_clientRepository.ReceivedCalls());
    }

    [Fact]
    public void Delete_WhenClientExists_RemovesItWithoutValidatingTheRestOfTheFields()
    {
        RejectValidation();
        _clientRepository.GetById(1).Returns(ClientBuilder.Entity(1));

        _clientAppService.Delete(new ClientDto { Id = 1 });

        _clientRepository.Received(1).Delete(Arg.Is<Client>(x => x.Id == 1));
    }

    [Fact]
    public void Delete_WhenClientDoesNotExist_ThrowsNotFound()
    {
        Assert.Throws<EntityNotFoundException>(() => _clientAppService.Delete(ClientBuilder.Dto()));

        _clientRepository.DidNotReceive().Delete(Arg.Any<Client>());
    }

    private void RejectValidation()
    {
        _clientValidator.Validate(Arg.Any<ClientDto>())
            .Returns(new ValidationResult(new[] { new ValidationFailure("Email", "invalid") }));
    }
}
