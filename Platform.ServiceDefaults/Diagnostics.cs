
using System.Diagnostics;

namespace Platform.ServiceDefaults;

public static class OnlineShopDiagnostics
{
    public static readonly ActivitySource ActivitySource =
        new("OnlineShop.Business", "1.0.0");
}
