using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightTests.Pages;
using PlaywrightTests.Utilities;
using System.IO;

namespace PlaywrightTests.Tests;

[Parallelizable(ParallelScope.Self)]
public class SidebarEmployeeTest : BaseEmployeeTest
{

    //private SidebarPage _sidebarPage = null!;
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

        await Page.GotoAsync($"{Config.BaseUrl}/web/index.php/dashboard/index", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        //_sidebarPage = new SidebarPage(Page);
    }

    [TearDown]
    public async Task TearDown()
    {
        string tracePath = Path.Combine(TraceDir, $"{TestContext.CurrentContext.Test.Name}.zip");
        await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
    }

    [Test]
    public async Task SidebarEmployee()
    {
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Admin" })).Not.ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "My Info" })).ToBeVisibleAsync();
    }
}
