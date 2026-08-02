using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace PlaywrightTests.Tests;

[Parallelizable(ParallelScope.Self)]
public class BasicLogin : PageTest
{
    [Test]
    public async Task BasicLoginTest()
    {
        await Page.GotoAsync(url:"https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" }).FillAsync("Admin");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("admin123");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Admin" })).ToBeVisibleAsync();
        await Page.ScreenshotAsync(new() { Path = "screenshot.png" });
    }
}