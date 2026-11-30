
using Microsoft.Data.SqlClient;
using Orders.Dal.Abstractions;
using Orders.Dal.Context;
using Orders.Domain.Entities;
using System.Data;

namespace Orders.Dal.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly IDbSession _session;

    public PaymentRepository(IDbSession session)
    {
        _session = session;
    }

    public async Task<PaymentRecord?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.PaymentRecords
            WHERE PaymentId = @Id;
            """;

        await _session.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            sql,
            _session.Connection,
            _session.Transaction);

        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await using var reader = await command.ExecuteReaderAsync(
            cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return MapPayment(reader);
    }

    public async Task<IEnumerable<PaymentRecord>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.PaymentRecords
            ORDER BY PaymentId;
            """;

        var payments = new List<PaymentRecord>();

        await _session.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            sql,
            _session.Connection,
            _session.Transaction);

        await using var reader = await command.ExecuteReaderAsync(
            cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            payments.Add(MapPayment(reader));
        }

        return payments;
    }

    public async Task<PaymentRecord?> GetByOrderIdAsync(
        int orderId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.PaymentRecords
            WHERE OrderId = @OrderId;
            """;

        await _session.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            sql,
            _session.Connection,
            _session.Transaction);

        command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

        await using var reader = await command.ExecuteReaderAsync(
            cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return MapPayment(reader);
    }

    public async Task AddAsync(
        PaymentRecord entity,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.PaymentRecords
                (OrderId, Amount, PaymentMethod, PaymentStatus,
                 TransactionCode, PaidAt)
            VALUES
                (@OrderId, @Amount, @PaymentMethod, @PaymentStatus,
                 @TransactionCode, @PaidAt);
            """;

        await _session.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            sql,
            _session.Connection,
            _session.Transaction);

        AddPaymentParameters(command, entity);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        PaymentRecord entity,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.PaymentRecords
            SET Amount = @Amount,
                PaymentMethod = @PaymentMethod,
                PaymentStatus = @PaymentStatus,
                TransactionCode = @TransactionCode,
                PaidAt = @PaidAt
            WHERE PaymentId = @PaymentId;
            """;

        await _session.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            sql,
            _session.Connection,
            _session.Transaction);

        AddPaymentParameters(command, entity);

        command.Parameters.Add("@PaymentId", SqlDbType.Int).Value =
            entity.PaymentId;

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            DELETE FROM dbo.PaymentRecords
            WHERE PaymentId = @Id;
            """;

        await _session.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            sql,
            _session.Connection,
            _session.Transaction);

        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddPaymentParameters(
        SqlCommand command,
        PaymentRecord payment)
    {
        command.Parameters.Add("@OrderId", SqlDbType.Int).Value =
            payment.OrderId;

        command.Parameters.Add("@Amount", SqlDbType.Decimal).Value =
            payment.Amount;

        command.Parameters["@Amount"].Precision = 12;
        command.Parameters["@Amount"].Scale = 2;

        command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 100).Value =
            payment.PaymentMethod;

        command.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar, 30).Value =
            payment.PaymentStatus;

        command.Parameters.Add("@TransactionCode", SqlDbType.NVarChar, 255).Value =
            (object?)payment.TransactionCode ?? DBNull.Value;

        command.Parameters.Add("@PaidAt", SqlDbType.DateTime2).Value =
            (object?)payment.PaidAt ?? DBNull.Value;
    }

    private static PaymentRecord MapPayment(SqlDataReader reader)
    {
        return new PaymentRecord
        {
            PaymentId = reader.GetInt32(reader.GetOrdinal("PaymentId")),
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
            Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
            PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
            PaymentStatus = reader.GetString(reader.GetOrdinal("PaymentStatus")),
            TransactionCode = reader.IsDBNull(
                reader.GetOrdinal("TransactionCode"))
                ? null
                : reader.GetString(reader.GetOrdinal("TransactionCode")),
            PaidAt = reader.IsDBNull(reader.GetOrdinal("PaidAt"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("PaidAt"))
        };
    }
}
