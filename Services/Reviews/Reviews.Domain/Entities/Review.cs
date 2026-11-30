using Reviews.Domain.Common;using Reviews.Domain.Exceptions;using Reviews.Domain.ValueObjects;
namespace Reviews.Domain.Entities;
public sealed class Review:BaseEntity
{
 private readonly List<ReviewComment> _comments=new();
 public string ProductId {get;private set;}=""; public string CustomerId {get;private set;}="";
 public int Rating {get;private set;} public string Text {get;private set;}="";
 public ProductSnapshot ProductSnapshot {get;private set;}=null!;
 public IReadOnlyCollection<ReviewComment> Comments=>_comments.AsReadOnly();
 public int HelpfulVotes {get;private set;} public bool IsPublished {get;private set;}
 private Review(){}
 public Review(string productId,string customerId,int rating,string text,ProductSnapshot snapshot)
 {if(string.IsNullOrWhiteSpace(productId)||string.IsNullOrWhiteSpace(customerId))throw new DomainException("ProductId and CustomerId are required");if(rating is <1 or >5)throw new DomainException("Rating must be between 1 and 5");if(string.IsNullOrWhiteSpace(text)||text.Length>3000)throw new DomainException("Review text is required and max length is 3000");ProductId=productId;CustomerId=customerId;Rating=rating;Text=text.Trim();ProductSnapshot=snapshot??throw new DomainException("Product snapshot required");IsPublished=true;}
 public void Update(int rating,string text){if(rating is <1 or >5||string.IsNullOrWhiteSpace(text)||text.Length>3000)throw new DomainException("Invalid review data");Rating=rating;Text=text.Trim();Touch();}
 public void AddComment(string authorId,string text){_comments.Add(new ReviewComment(authorId,text));Touch();}
 public void AddHelpfulVote(){HelpfulVotes++;Touch();}
}
