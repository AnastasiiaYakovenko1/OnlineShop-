using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace Platform.Messaging;

public sealed class RabbitMqConnection : IAsyncDisposable
{
    private readonly Lazy<Task<IConnection>> _connection;

    public RabbitMqConnection(IConfiguration configuration)
    {
        var factory = new ConnectionFactory
        {
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };

        var connectionString = configuration.GetConnectionString("messaging");

        if (!string.IsNullOrWhiteSpace(connectionString) &&
            Uri.TryCreate(connectionString, UriKind.Absolute, out var uri))
        {
            factory.Uri = uri;
        }
        else
        {
            factory.HostName =
                Environment.GetEnvironmentVariable("MESSAGING_HOST") ?? "localhost";

            factory.Port = int.TryParse(
                Environment.GetEnvironmentVariable("MESSAGING_PORT"),
                out var port) ? port : 5672;

            factory.UserName =
                Environment.GetEnvironmentVariable("MESSAGING_USERNAME") ?? "guest";

            factory.Password =
                Environment.GetEnvironmentVariable("MESSAGING_PASSWORD") ?? "guest";
        }

        _connection = new Lazy<Task<IConnection>>(
            () => factory.CreateConnectionAsync("OnlineShop"));
    }

    public Task<IConnection> GetConnectionAsync() => _connection.Value;

    public async ValueTask DisposeAsync()
    {
        if (_connection.IsValueCreated)
        {
            var connection = await _connection.Value;
            await connection.DisposeAsync();
        }
    }
}