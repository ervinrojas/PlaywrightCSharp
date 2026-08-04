using Microsoft.Playwright;
using System.IO;
using System.Threading.Tasks;
using PlaywrightTests.Pages;

namespace PlaywrightTests.Utilities;

public static class AuthSetup
{
    public static async Task ValidateSession(String username, String password, string authFilePath)
    {
        bool sessionIsValid = false;

        if (File.Exists(authFilePath))
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                StorageStatePath = authFilePath
            });
            var page = await context.NewPageAsync();
            await page.GotoAsync($"{Config.BaseUrl}/web/index.php/dashboard/index", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            
            if (!page.Url.Contains("/auth/login"))
            {
                sessionIsValid = true;
            }
        }

        if (!sessionIsValid)
        {
            if (File.Exists(authFilePath)) File.Delete(authFilePath);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            await using var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            await page.GotoAsync($"{Config.BaseUrl}/web/index.php/auth/login");
            var loginPage = new LoginPage(page);
            await loginPage.Login(username, password);
            await page.WaitForURLAsync("**/dashboard/**", new()
            { 
                WaitUntil = WaitUntilState.NetworkIdle 
            });
        
        Directory.CreateDirectory(Path.GetDirectoryName(authFilePath)!);
        await context.StorageStateAsync(new BrowserContextStorageStateOptions { Path = authFilePath });
        }
    }
}
