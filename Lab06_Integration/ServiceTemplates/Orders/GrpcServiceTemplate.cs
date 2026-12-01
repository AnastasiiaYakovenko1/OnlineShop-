// Адаптуйте тип Order та виклик до фактичного Orders.Bll/Orders.Dal.
using Grpc.Core;
using OnlineShop.Grpc.Orders;

namespace Orders.Api.Grpc;

public sealed class OrdersGrpcService : OrdersGrpc.OrdersGrpcBase
{
    private readonly ILogger<OrdersGrpcService> _logger;
    // TODO: inject ваш IOrderService з ЛР №02.
    public OrdersGrpcService(ILogger<OrdersGrpcService> logger) => _logger = logger;

    public override Task<OrderReply> GetOrder(GetOrderRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.Id))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Order id is required"));

        // TODO: отримати замовлення через наявний BLL і замапити його в OrderReply.
        _logger.LogInformation("gRPC GetOrder called for {OrderId}", request.Id);
        throw new RpcException(new Status(StatusCode.NotFound,
            "Replace template with the existing Orders BLL lookup"));
    }
}
