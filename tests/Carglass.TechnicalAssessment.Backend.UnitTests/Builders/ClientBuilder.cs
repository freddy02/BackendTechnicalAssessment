using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Builders;

internal sealed class ClientBuilder
{
    private int _id = 1;
    private string _docType = "nif";
    private string? _docNum = "12345678Z";
    private string? _email = "client@sample.com";
    private string _givenName = "Ada";
    private string _familyName1 = "Lovelace";
    private string _phone = "600600600";

    public ClientBuilder WithId(int id)
    {
        _id = id;
        return this;
    }

    public ClientBuilder WithDocType(string docType)
    {
        _docType = docType;
        return this;
    }

    public ClientBuilder WithDocNum(string? docNum)
    {
        _docNum = docNum;
        return this;
    }

    public ClientBuilder WithEmail(string? email)
    {
        _email = email;
        return this;
    }

    public ClientBuilder WithGivenName(string givenName)
    {
        _givenName = givenName;
        return this;
    }

    public ClientBuilder WithFamilyName1(string familyName1)
    {
        _familyName1 = familyName1;
        return this;
    }

    public ClientBuilder WithPhone(string phone)
    {
        _phone = phone;
        return this;
    }

    public ClientDto BuildDto() => new()
    {
        Id = _id,
        DocType = _docType,
        DocNum = _docNum,
        Email = _email,
        GivenName = _givenName,
        FamilyName1 = _familyName1,
        Phone = _phone
    };

    public Client BuildEntity() => new()
    {
        Id = _id,
        DocType = _docType,
        DocNum = _docNum,
        Email = _email,
        GivenName = _givenName,
        FamilyName1 = _familyName1,
        Phone = _phone
    };
}
