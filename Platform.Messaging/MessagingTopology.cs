namespace Platform.Messaging;

public static class MessagingTopology
{
    public const string Exchange = "onlineshop.events";

    public const string OrdersQueue = "orders.product-events";
    public const string ReviewsQueue = "reviews.product-events";

    public const string OrdersDeadLetterExchange = "onlineshop.orders.dlx";
    public const string ReviewsDeadLetterExchange = "onlineshop.reviews.dlx";

    public const string OrdersDeadLetterQueue = "orders.product-events.dlq";
    public const string ReviewsDeadLetterQueue = "reviews.product-events.dlq";

    public const string ProductPriceChanged = "product.price.changed";
    public const string ProductRenamed = "product.renamed";

    public const int MaxRetryCount = 3;
}