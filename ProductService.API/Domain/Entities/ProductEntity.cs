using ProductService.Api.Domain.Enums;

namespace ProductService.Api.Domain.Entities;

public class ProductEntity : BaseEntity
{
    public long PharmacyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Stock { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public ProductType ProductType { get; set; }
    public long CategoryEntityId { get; set; }
    public CategoryEntity CategoryEntity { get; set; } = null!;
    public CountryEnum Country { get; set; }
    public List<ProductBatch> ProductBatches { get; set; } = [];
}