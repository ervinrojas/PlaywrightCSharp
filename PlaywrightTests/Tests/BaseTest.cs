using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightTests.Utilities;
using System.IO;

namespace PlaywrightTests.Tests;

// Ponlo como 'abstract' porque nadie instanciará BaseTest directamente, solo se hereda
[TestFixture]
public abstract class BaseTest : PageTest
{
    private bool _tracingStarted = false;

    // Este SetUp corre ANTES que el SetUp de BaseAdminTest o BaseEmployeeTest
    [SetUp]
    public async Task SetUpBaseTracing()
    {
        // LÓGICA DINÁMICA: Solo trazeamos si estamos en QA-Local
        if (Config.CurrentEnvironment == "QA-Local")
        {
            string TraceDir = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.WorkDirectory, "..", "..", "..", "traces"));
            Directory.CreateDirectory(TraceDir);

            await Context.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });

            _tracingStarted = true;
        }
    }

    // Este TearDown corre DESPUÉS que el TearDown de BaseAdminTest o BaseEmployeeTest
    [TearDown]
    public async Task TearDownBaseTracing()
    {
        if (_tracingStarted)
        {
            string TraceDir = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.WorkDirectory, "..", "..", "..", "traces"));
            string tracePath = Path.Combine(TraceDir, $"{TestContext.CurrentContext.Test.Name}.zip");
            
            await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
        }
    }
}