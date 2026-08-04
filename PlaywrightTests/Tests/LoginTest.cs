using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightTests.Pages;
using PlaywrightTests.Utilities;
using System.IO;

namespace PlaywrightTests.Tests;

[Parallelizable(ParallelScope.Self)]
public class LoginTests : BaseAdminTest
{
    private LoginPage _loginPage = null!;
    private string TraceDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "..", "..", "..", "traces");
    
    [SetUp]
    public async Task SetUp()
    {
    
        Directory.CreateDirectory(TraceDir);

        await Context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });

        //await Page.GotoAsync(Config.BaseUrl);
        _loginPage = new LoginPage(Page);
    }

    [TearDown]
    public async Task TearDown()
    {
        string tracePath = Path.Combine(TraceDir, $"{TestContext.CurrentContext.Test.Name}.zip");
        await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
    }

    [Test]
    public async Task SuccessfulLogin()
    {
        await Page.GotoAsync(Config.BaseUrl + "/web/index.php/dashboard/index");
        //await _loginPage.Login(Config.AdminUser, Config.AdminPassword);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" })).ToBeVisibleAsync();
    }

    [Test]
    public async Task FailedLogin()
    {
        await Page.GotoAsync(Config.BaseUrl);
        await _loginPage.Login("wrong", "wrong");
        await Expect(Page.GetByText("Invalid credentials")).ToBeVisibleAsync();
    }

    [Test]
    public async Task BasicLogin()
    {
        await Page.GotoAsync(url:"https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" }).FillAsync("Admin");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("admin123");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
    }
}