using AutoMapper;using Reviews.Domain.Entities;using Reviews.Application.Reviews.Queries;
namespace Reviews.Application.Mapping;
public sealed class ReviewProfile:Profile{public ReviewProfile(){CreateMap<Review,ReviewDto>().ForCtorParam("Id",o=>o.MapFrom(s=>s.Id.ToString())).ForCtorParam("ProductName",o=>o.MapFrom(s=>s.ProductSnapshot.Name)).ForCtorParam("PriceAtReview",o=>o.MapFrom(s=>s.ProductSnapshot.PriceAtReview)).ForCtorParam("Category",o=>o.MapFrom(s=>s.ProductSnapshot.Category)).ForCtorParam("CommentsCount",o=>o.MapFrom(s=>s.Comments.Count));}}
