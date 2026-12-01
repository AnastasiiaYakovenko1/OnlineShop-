using Grpc.Core;
using Orders.Api.Protos;
using Orders.Bll.Services;
using Orders.Bll.DTOs;

namespace Orders.Api.Grpc;

public sealed class OrdersGrpcService(IOrderService orders)
    : OrdersGrpc.OrdersGrpcBase
{
    public override async Task<OrderReply> GetOrderById(
        OrderRequest request,
        ServerCallContext context)
    {
        try
        {
            var order = await orders.GetOrderByIdAsync(
                request.OrderId, context.CancellationToken);

            return MapOrder(order);
        }
        catch (Exception ex) when (ex.GetType().Name == "OrderNotFoundException")
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Order not found"));
        }
    }

    public override async Task<OrderListReply> GetCustomerOrders(
        CustomerOrdersRequest request,
        ServerCallContext context)
    {
        var customerOrders = await orders.GetCustomerOrdersAsync(
            request.CustomerId, context.CancellationToken);

        var reply = new OrderListReply();

        foreach (var order in customerOrders)
            reply.Orders.Add(MapOrder(order));

        return reply;
    }

    private static OrderReply MapOrder(OrderDto order)
    {
        return new OrderReply
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber ?? "",
            CustomerId = order.CustomerId,
            OrderDate = order.OrderDate.ToString("O"),
            Status = order.Status ?? "",
            TotalAmount = (double)order.TotalAmount
        };
    }
}

