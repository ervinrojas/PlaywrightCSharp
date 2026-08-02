using Microsoft.Playwright;

namespace PlaywrightTests;

public static class PlaywrightConfig
{
    public static BrowserTypeLaunchOptions ChromeOptions => new()
    {
        Headless = false,
        SlowMo = 0
    };

    public static BrowserNewContextOptions ContextOptions => new()
    {
        ViewportSize = new ViewportSize { Width = 1280, Height = 720 },
        RecordVideoDir = "videos/"
    };
}