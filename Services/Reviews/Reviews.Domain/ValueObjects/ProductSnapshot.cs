using Reviews.Domain.Common; using Reviews.Domain.Exceptions;
namespace Reviews.Domain.ValueObjects;
public sealed class ProductSnapshot:ValueObject
{
 public string Name {get;} public decimal PriceAtReview {get;} public string Category {get;}
 private ProductSnapshot(){Name="";Category="";}
 public ProductSnapshot(string name,decimal priceAtReview,string category)
 {if(string.IsNullOrWhiteSpace(name)||string.IsNullOrWhiteSpace(category)||priceAtReview<0)throw new DomainException("Invalid product snapshot");Name=name.Trim();PriceAtReview=priceAtReview;Category=category.Trim();}
 protected override IEnumerable<object?> GetEqualityComponents(){yield return Name;yield return PriceAtReview;yield return Category;}
}
