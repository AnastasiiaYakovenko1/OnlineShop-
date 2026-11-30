using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using Reviews.Domain.Entities;
using Reviews.Domain.ValueObjects;

namespace Reviews.Infrastructure.Persistence;

public static class MongoMappings
{
    private static readonly object Sync = new();
    private static bool _registered;

    public static void Register()
    {
        lock (Sync)
        {
            if (_registered) return;

            ConventionRegistry.Register("OnlineShopCamelCase", new ConventionPack
            {
                new CamelCaseElementNameConvention(),
                new IgnoreExtraElementsConvention(true)
            }, _ => true);

            Map<Review>(cm => { cm.AutoMap(); cm.UnmapMember(x => x.Comments); cm.MapField("_comments").SetElementName("comments"); });
            Map<ProductSnapshot>(cm => { cm.AutoMap(); cm.MapCreator(x => new ProductSnapshot(x.Name, x.PriceAtReview, x.Category)); });
            Map<ReviewComment>(cm => { cm.AutoMap(); cm.MapCreator(x => new ReviewComment(x.AuthorId, x.Text, x.CreatedAt)); });
            Map<Discussion>(cm => { cm.AutoMap(); cm.UnmapMember(x => x.Messages); cm.MapField("_messages").SetElementName("messages"); });
            Map<DiscussionMessage>(cm => { cm.AutoMap(); cm.UnmapMember(x => x.Replies); cm.MapField("_replies").SetElementName("replies"); });
            Map<DiscussionReply>(cm => cm.AutoMap());
            Map<Rating>(cm => cm.AutoMap());
            _registered = true;
        }
    }

    private static void Map<T>(Action<BsonClassMap<T>> configure) where T : class
    {
        if (!BsonClassMap.IsClassMapRegistered(typeof(T)))
            BsonClassMap.RegisterClassMap(configure);
    }
}
