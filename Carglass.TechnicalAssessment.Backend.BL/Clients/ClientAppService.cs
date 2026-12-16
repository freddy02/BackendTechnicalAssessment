using AutoMapper;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal class ClientAppService : CrudAppService<ClientDto, Client>, IClientAppService
{
    private readonly IClientRepository _clientRepository;

    public ClientAppService(
        IClientRepository clientRepository,
        IMapper mapper,
        IValidator<ClientDto> clientValidator,
        ILogger<ClientAppService> logger)
        : base(clientRepository, mapper, clientValidator, logger)
    {
        _clientRepository = clientRepository;
    }

    protected override string EntityDisplayName => "cliente";

    protected override void EnsureBusinessRules(Client client)
    {
        var docNumOwner = _clientRepository.GetByDocNum(client.DocNum);
        if (docNumOwner is not null && docNumOwner.Id != client.Id)
        {
            throw new EntityConflictException("Ya existe un cliente con este número de documento");
        }
    }
}
