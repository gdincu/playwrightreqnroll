using CSharpPlaywrightReqnroll.Drivers;
using CSharpPlaywrightReqnroll.Utils;
using Microsoft.Playwright;
using Newtonsoft.Json;
using NUnit.Framework;
using Reqnroll;

namespace CSharpPlaywrightReqnroll.Hooks
{
    [Binding]
    public sealed class Hook
    {
        private static IBrowser? _browser;
        private static IBrowserContext? _context;
        public static IPage? Page;
        public static Config? Config;

        [BeforeTestRun]
        public static Task BeforeAll()
        {
            string projectRoot = Path.Combine(Directory.GetCurrentDirectory(), "../../../");
            string filePath = Path.Combine(projectRoot, "config.json");
            string jsonContent = File.ReadAllText(filePath);
            Config = JsonConvert.DeserializeObject<Config>(jsonContent)!;
            _browser = new Driver(Config.browser!, Config.isHeadless, Config.slowMo).Browser;
            return Task.CompletedTask;
        }

        [BeforeFeature(Order = 1), Scope(Tag = "featureRequiresBrowser")]
        public static async Task SetupBrowserForFeature()
        {
            if (_browser != null)
            {
                _context = await _browser.NewContextAsync(new BrowserNewContextOptions
                {
                    ViewportSize = ViewportSize.NoViewport
                });
                Page = await _context.NewPageAsync();
            }
            else
            {
                throw new NullReferenceException("The browser is not initialized.");
            }
        }

        [BeforeScenario(Order = 4), Scope(Tag = "featureRequiresANewBrowserForEachScenario")]
        public static async Task BeforeScenarioBrowser()
        {
            if (_browser != null)
            {
                _context = await _browser.NewContextAsync(new BrowserNewContextOptions
                {
                    ViewportSize = ViewportSize.NoViewport
                });
                Page = await _context.NewPageAsync();
            }
            else
            {
                throw new NullReferenceException("The browser is not initialized.");
            }
        }

        [BeforeScenario(Order = 5), Scope(Tag = "featureRequiresTracing")]
        public async Task BeforeScenarioFeatureHooks(ScenarioContext context)
        {
            if (_context != null)
            {
                // Start tracing before creating / navigating a page.
                await _context.Tracing.StartAsync(new TracingStartOptions
                {
                    Screenshots = true,
                    Snapshots = true,
                    Sources = true
                });
            }
            else
            {
                throw new NullReferenceException("The browser is not initialized.");
            }
        }

        [AfterFeature, Scope(Tag = "featureRequiresBrowser")]
        public static async Task TeardownBrowserForFeature()
        {
            if (Page != null)
            {
                await Page.CloseAsync();
            }
            else
            {
                throw new NullReferenceException("The page is not initialized.");
            }
            if (_context != null)
            {
                await _context.CloseAsync();
            }
            else
            {
                throw new NullReferenceException("The context is not initialized.");
            }
        }

        [AfterScenario, Scope(Tag = "featureRequiresTracing")]
        public async Task AfterScenarioFeatureHooks()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status != NUnit.Framework.Interfaces.TestStatus.Passed)
            {
                var uniqueId = Guid.NewGuid().ToString();
                var fileName = $"{TestContext.CurrentContext.Test.MethodName}_{uniqueId}.zip";
                await _context.Tracing.StopAsync(new TracingStopOptions
                {
                    Path = fileName
                });
            }
            else
            {
                await _context.Tracing.StopAsync();
            }
        }

        [AfterScenario, Scope(Tag = "featureRequiresANewBrowserForEachScenario")]
        public async Task AfterScenario(ScenarioContext context)
        {
            if (Page != null)
            {
                await Page.CloseAsync();
            }
            else
            {
                throw new NullReferenceException("The page is not initialized.");
            }

            if (_context != null)
            {
                await _context.CloseAsync();
            }
            else
            {
                throw new NullReferenceException("The context is not initialized.");
            }
        }

        [AfterTestRun]
        public static async Task AfterAll()
        {
            if (_browser != null)
            {
                await _browser.CloseAsync();
            }
            else
            {
                throw new NullReferenceException("The browser is not initialized.");
            }
        }
    }
}
