using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightTests.Pages;
using PlaywrightTests.Utilities;

namespace PlaywrightTests.Tests;

[Parallelizable(ParallelScope.Self)]
public class SidebarNavigationTests : PageTest
{
    private LoginPage _loginPage = null!;
    private SidebarPage _sidebarPage = null!;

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

        await Page.GotoAsync($"{Config.BaseUrl}/web/index.php/auth/login", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        _loginPage = new LoginPage(Page);
        await _loginPage.Login(Config.AdminUser, Config.AdminPassword);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" })).ToBeVisibleAsync();
        _sidebarPage = new SidebarPage(Page);
    }

    [TearDown]
    public async Task TearDown()
    {
        string tracePath = Path.Combine(TraceDir, $"{TestContext.CurrentContext.Test.Name}.zip");
        await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
    }

    [Test]
    public async Task SidebarNavigation_ShouldNavigateToEachMenuItem()
    {
        var expectedRoutes = new List<(string MenuName, string ExpectedPath, bool UseContains)>
        {
            ("Admin", "/web/index.php/admin/viewSystemUsers", false),
            ("PIM", "/web/index.php/pim/viewEmployeeList", false),
            ("Leave", "/web/index.php/leave/viewLeaveList", false),
            ("Time", "/web/index.php/time/viewEmployeeTimesheet", false),
            ("Recruitment", "/web/index.php/recruitment/viewCandidates", false),
            ("My Info", "/web/index.php/pim/viewPersonalDetails/empNumber/", true),
            ("Performance", "/web/index.php/performance/searchEvaluatePerformanceReview", false),
            ("Dashboard", "/web/index.php/dashboard/index", false),
            ("Directory", "/web/index.php/directory/viewDirectory", false),
            ("Maintenance", "/web/index.php/maintenance/purgeEmployee", false),
            ("Claim", "/web/index.php/claim/viewAssignClaim", false),
            ("Buzz", "/web/index.php/buzz/viewBuzz", false)
        };

        foreach (var expectedRoute in expectedRoutes)
        {
            await _sidebarPage.ClickMenuItem(expectedRoute.MenuName);
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var actualUrl = _sidebarPage.CurrentUrl;

            if (expectedRoute.MenuName == "Maintenance")
            {
                if (expectedRoute.UseContains)
                {
                    Assert.That(actualUrl, Does.Contain(expectedRoute.ExpectedPath), $"The URL for '{expectedRoute.MenuName}' should contain '{expectedRoute.ExpectedPath}'.");
                }
                else
                {
                    var expectedUrl = $"{Config.BaseUrl}{expectedRoute.ExpectedPath}";
                    Assert.That(actualUrl, Is.EqualTo(expectedUrl), $"The URL for '{expectedRoute.MenuName}' should be '{expectedUrl}'.");
                }

                await Page.GoBackAsync();
                await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Expect(Page.Locator(".oxd-sidepanel-body")).ToBeVisibleAsync();
                continue;
            }

            if (expectedRoute.UseContains)
            {
                Assert.That(actualUrl, Does.Contain(expectedRoute.ExpectedPath), $"The URL for '{expectedRoute.MenuName}' should contain '{expectedRoute.ExpectedPath}'.");
            }
            else
            {
                var expectedUrl = $"{Config.BaseUrl}{expectedRoute.ExpectedPath}";
                Assert.That(actualUrl, Is.EqualTo(expectedUrl), $"The URL for '{expectedRoute.MenuName}' should be '{expectedUrl}'.");
            }
        }
    }
}
