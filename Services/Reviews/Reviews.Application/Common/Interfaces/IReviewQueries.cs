using Reviews.Application.Common.Models;using Reviews.Application.Reviews.Queries;
namespace Reviews.Application.Common.Interfaces;public interface IReviewQueries{Task<ReviewDto?> GetByIdAsync(string id,CancellationToken ct);Task<PagedResult<ReviewDto>> GetListAsync(string? productId,int page,int pageSize,CancellationToken ct);}
