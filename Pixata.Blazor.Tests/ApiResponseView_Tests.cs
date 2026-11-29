using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.Blazor.Containers;
using Pixata.Blazor.Notifications;
using Pixata.Extensions;

namespace Pixata.Blazor.Tests;

[TestClass]
public class ApiResponseView_Tests {
  private const string Key = "people";

  private BunitContext _ctx = null!;
  private PersistentComponentStateHarness _harness = null!;
  private int _loads;

  [TestInitialize]
  public void Initialise() {
    _ctx = new();
    _loads = 0;
  }

  [TestCleanup]
  public void Cleanup() {
    _ctx.Dispose();
    ApiResponseViewConfig.PersistState = true;
    ApiResponseViewConfig.MaxPersistedBytes = null;
    ApiResponseViewConfig.PersistRenderMode = null;
  }

  // A page that was prerendered with "From the prerender" as the data, or a prerender if there's no state
  private void Setup(bool prerendered) {
    _harness = new(prerendered ? new Dictionary<string, byte[]> { [Key] = Encoding.UTF8.GetBytes("""{"state":1,"data":"From the prerender"}""") } : null);
    _ctx.Services.AddSingleton(_harness.State);
    _ctx.Services.AddScoped<NotificationHelper>();
  }

  private IRenderedComponent<ApiResponseView<string>> Render(Action<ComponentParameterCollectionBuilder<ApiResponseView<string>>>? more = null) =>
    _ctx.Render<ApiResponseView<string>>(p => {
      p.Add(v => v.Key, Key)
        .Add(v => v.LoadApiResponse, () => {
          _loads++;
          return Task.FromResult(new ApiResponse<string>(ApiResponseStates.Success, "Loaded"));
        })
        .Add(v => v.Success, data => b => b.AddContent(0, data));
      more?.Invoke(p);
    });

  [TestMethod]
  public void PrerenderedData_IsUsed_WithoutLoadingItAgain() {
    Setup(prerendered: true);

    IRenderedComponent<ApiResponseView<string>> view = Render();

    Assert.AreEqual(0, _loads);
    StringAssert.Contains(view.Markup, "From the prerender");
  }

  [TestMethod]
  public void PersistStateFalse_LoadsTheDataAgain() {
    Setup(prerendered: true);

    IRenderedComponent<ApiResponseView<string>> view = Render(p => p.Add(v => v.PersistState, false));

    Assert.AreEqual(1, _loads);
    StringAssert.Contains(view.Markup, "Loaded");
  }

  [TestMethod]
  public void ConfigPersistStateFalse_LoadsTheDataAgain() {
    ApiResponseViewConfig.PersistState = false;
    Setup(prerendered: true);

    IRenderedComponent<ApiResponseView<string>> view = Render();

    Assert.AreEqual(1, _loads);
    StringAssert.Contains(view.Markup, "Loaded");
  }

  [TestMethod]
  public void ConfigPersistStateFalse_CanBeOverriddenForOneView() {
    ApiResponseViewConfig.PersistState = false;
    Setup(prerendered: true);

    IRenderedComponent<ApiResponseView<string>> view = Render(p => p.Add(v => v.PersistState, true));

    Assert.AreEqual(0, _loads);
    StringAssert.Contains(view.Markup, "From the prerender");
  }

  [TestMethod]
  public async Task Prerendering_PersistsTheData() {
    Setup(prerendered: false);
    Render();

    await _harness.RunPersistCallbacks();

    Assert.IsTrue(_harness.Persisted.ContainsKey(Key));
  }

  [TestMethod]
  public async Task Prerendering_WithPersistStateFalse_PersistsNothing() {
    Setup(prerendered: false);
    Render(p => p.Add(v => v.PersistState, false));

    await _harness.RunPersistCallbacks();

    Assert.IsFalse(_harness.Persisted.ContainsKey(Key));
  }

  [TestMethod]
  public async Task Prerendering_DataBiggerThanMaxPersistedBytes_IsNotPersisted_AndAWarningIsLogged() {
    ApiResponseViewConfig.MaxPersistedBytes = 10;
    ListLoggerFactory loggers = new();
    _ctx.Services.AddSingleton<ILoggerFactory>(loggers);
    Setup(prerendered: false);
    Render();

    await _harness.RunPersistCallbacks();

    Assert.IsFalse(_harness.Persisted.ContainsKey(Key));
    Assert.AreEqual(1, loggers.Warnings.Count);
    StringAssert.Contains(loggers.Warnings[0], "people");
    StringAssert.Contains(loggers.Warnings[0], "MaxPersistedBytes");
  }

  [TestMethod]
  public async Task Prerendering_DataWithinMaxPersistedBytes_IsPersisted() {
    ApiResponseViewConfig.MaxPersistedBytes = 1000;
    Setup(prerendered: false);
    Render();

    await _harness.RunPersistCallbacks();

    Assert.IsTrue(_harness.Persisted.ContainsKey(Key));
  }

  #region Persist render mode

  // Which render mode the data is persisted for decides where Blazor writes it. In an app with both interactive render modes,
  // InteractiveAuto writes it into the plain WebAssembly state as well as the server's encrypted one, so a Server page's data
  // could be read in its source (#224)

  [TestMethod]
  public void PersistRenderMode_NotSet_PersistsForAuto() {
    // The tests run in .NET 8, where Blazor doesn't say what render mode a view runs in
    Setup(prerendered: false);
    Render();

    Assert.AreEqual(1, _harness.RenderModes.Count);
    Assert.IsInstanceOfType<InteractiveAutoRenderMode>(_harness.RenderModes[0]);
  }

  [TestMethod]
  public async Task PersistRenderMode_Server_PersistsForServerOnly() {
    Setup(prerendered: false);
    Render(p => p.Add(v => v.PersistRenderMode, RenderMode.InteractiveServer));

    await _harness.RunPersistCallbacks();

    Assert.AreEqual(1, _harness.RenderModes.Count);
    Assert.IsInstanceOfType<InteractiveServerRenderMode>(_harness.RenderModes[0]);
    Assert.IsTrue(_harness.Persisted.ContainsKey(Key));
  }

  [TestMethod]
  public void ConfigPersistRenderMode_IsUsed() {
    ApiResponseViewConfig.PersistRenderMode = RenderMode.InteractiveServer;
    Setup(prerendered: false);
    Render();

    Assert.IsInstanceOfType<InteractiveServerRenderMode>(_harness.RenderModes[0]);
  }

  [TestMethod]
  public void ConfigPersistRenderMode_CanBeOverriddenForOneView() {
    ApiResponseViewConfig.PersistRenderMode = RenderMode.InteractiveServer;
    Setup(prerendered: false);
    Render(p => p.Add(v => v.PersistRenderMode, RenderMode.InteractiveWebAssembly));

    Assert.IsInstanceOfType<InteractiveWebAssemblyRenderMode>(_harness.RenderModes[0]);
  }

  [TestMethod]
  public void PersistRenderMode_Server_StillUsesThePrerenderedData() {
    // The render mode only says where the data is written. Reading it back once the page is interactive is the same
    Setup(prerendered: true);

    IRenderedComponent<ApiResponseView<string>> view = Render(p => p.Add(v => v.PersistRenderMode, RenderMode.InteractiveServer));

    Assert.AreEqual(0, _loads);
    StringAssert.Contains(view.Markup, "From the prerender");
  }

  [TestMethod]
  public void PersistRenderModeFor_AModeAskedFor_IsUsed() =>
    Assert.IsInstanceOfType<InteractiveWebAssemblyRenderMode>(ApiResponseViewConfig.PersistRenderModeFor(RenderMode.InteractiveWebAssembly, RenderMode.InteractiveServer));

  [TestMethod]
  public void PersistRenderModeFor_NoneAskedFor_UsesTheViewsRenderMode() {
    Assert.IsInstanceOfType<InteractiveServerRenderMode>(ApiResponseViewConfig.PersistRenderModeFor(null, RenderMode.InteractiveServer));
    Assert.IsInstanceOfType<InteractiveWebAssemblyRenderMode>(ApiResponseViewConfig.PersistRenderModeFor(null, RenderMode.InteractiveWebAssembly));
    Assert.IsInstanceOfType<InteractiveAutoRenderMode>(ApiResponseViewConfig.PersistRenderModeFor(null, RenderMode.InteractiveAuto));
    // A render mode that doesn't prerender is still the one the view runs in
    Assert.IsInstanceOfType<InteractiveServerRenderMode>(ApiResponseViewConfig.PersistRenderModeFor(null, new InteractiveServerRenderMode(prerender: false)));
  }

  [TestMethod]
  public void PersistRenderModeFor_NoneKnown_UsesAuto() {
    Assert.IsInstanceOfType<InteractiveAutoRenderMode>(ApiResponseViewConfig.PersistRenderModeFor(null, null));
    // Blazor's state stores only take its own render modes, so one of an app's own would mean the data wasn't persisted at all
    Assert.IsInstanceOfType<InteractiveAutoRenderMode>(ApiResponseViewConfig.PersistRenderModeFor(null, new CustomRenderMode()));
  }

  private sealed class CustomRenderMode : IComponentRenderMode {
  }

  #endregion

  private sealed class ListLoggerFactory : ILoggerFactory {
    public List<string> Warnings { get; } = [];

    public ILogger CreateLogger(string categoryName) =>
      new ListLogger(this);

    public void AddProvider(ILoggerProvider provider) {
    }

    public void Dispose() {
    }

    private sealed class ListLogger(ListLoggerFactory factory) : ILogger {
      public IDisposable? BeginScope<TState>(TState state) where TState : notnull =>
        null;

      public bool IsEnabled(LogLevel logLevel) =>
        true;

      public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) {
        if (logLevel == LogLevel.Warning) {
          factory.Warnings.Add(formatter(state, exception));
        }
      }
    }
  }
}
