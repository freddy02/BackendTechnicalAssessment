using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Builders;

internal sealed class ProductBuilder
{
    public static readonly DateTime DefaultSoldAt = new(2019, 1, 9, 14, 26, 17);

    private int _id = 1;
    private string? _productName = "Luna";
    private int _productType = 25;
    private int _numTerminal = 933933933;
    private DateTime _soldAt = DefaultSoldAt;

    public ProductBuilder WithId(int id)
    {
        _id = id;
        return this;
    }

    public ProductBuilder WithProductName(string? productName)
    {
        _productName = productName;
        return this;
    }

    public ProductBuilder WithProductType(int productType)
    {
        _productType = productType;
        return this;
    }

    public ProductBuilder WithNumTerminal(int numTerminal)
    {
        _numTerminal = numTerminal;
        return this;
    }

    public ProductBuilder WithSoldAt(DateTime soldAt)
    {
        _soldAt = soldAt;
        return this;
    }

    public ProductDto BuildDto() => new()
    {
        Id = _id,
        ProductName = _productName,
        ProductType = _productType,
        NumTerminal = _numTerminal,
        SoldAt = _soldAt
    };

    public Product BuildEntity() => new()
    {
        Id = _id,
        ProductName = _productName,
        ProductType = _productType,
        NumTerminal = _numTerminal,
        SoldAt = _soldAt
    };
}
