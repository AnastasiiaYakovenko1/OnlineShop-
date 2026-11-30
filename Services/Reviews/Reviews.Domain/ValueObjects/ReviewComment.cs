using Reviews.Domain.Common; using Reviews.Domain.Exceptions;
namespace Reviews.Domain.ValueObjects;
public sealed class ReviewComment:ValueObject
{
 public string AuthorId {get;} public string Text {get;} public DateTime CreatedAt {get;}
 private ReviewComment(){AuthorId="";Text="";}
 public ReviewComment(string authorId,string text,DateTime? createdAt=null)
 {if(string.IsNullOrWhiteSpace(authorId)||string.IsNullOrWhiteSpace(text))throw new DomainException("Comment author and text are required");AuthorId=authorId;Text=text;CreatedAt=createdAt??DateTime.UtcNow;}
 protected override IEnumerable<object?> GetEqualityComponents(){yield return AuthorId;yield return Text;yield return CreatedAt;}
}
