using System;

namespace SubscriptionLibraries.Core.Models;

[Flags]
public enum SubscriptionPlatforms
{
    None = 0,
    WindowsPc = 1,
    XboxConsole = 2,
    Cloud = 4
}

public static class SubscriptionPlatformNames
{
    public static string Format(SubscriptionPlatforms platforms) => platforms switch
    {
        SubscriptionPlatforms.Cloud => "Cloud",
        SubscriptionPlatforms.WindowsPc => "Windows PC",
        SubscriptionPlatforms.XboxConsole => "Xbox console",
        SubscriptionPlatforms.WindowsPc | SubscriptionPlatforms.XboxConsole =>
            "Windows PC + Xbox console",
        _ => string.Empty
    };
}
