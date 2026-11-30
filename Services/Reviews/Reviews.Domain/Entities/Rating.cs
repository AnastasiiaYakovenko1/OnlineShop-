using Reviews.Domain.Common;using Reviews.Domain.Exceptions;
namespace Reviews.Domain.Entities;
public sealed class Rating:BaseEntity
{
 public string ProductId {get;private set;}="";public string CustomerId {get;private set;}="";public int Score {get;private set;}
 private Rating(){} public Rating(string productId,string customerId,int score){if(string.IsNullOrWhiteSpace(productId)||string.IsNullOrWhiteSpace(customerId)||score is <1 or >5)throw new DomainException("Invalid rating");ProductId=productId;CustomerId=customerId;Score=score;}
 public void ChangeScore(int score){if(score is <1 or >5)throw new DomainException("Score must be 1..5");Score=score;Touch();}
}
