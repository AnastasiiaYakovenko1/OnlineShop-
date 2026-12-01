using System.Diagnostics;

namespace Platform.Messaging;

public static class MessagingDiagnostics
{
    public static readonly ActivitySource ActivitySource =
        new("Platform.Messaging", "1.0.0");
}