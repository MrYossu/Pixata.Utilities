using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.Blazor.Components;

namespace Pixata.Blazor.Tests;

[TestClass]
public class PixataDatePicker_Tests {
  private BunitContext _ctx = null!;
  private CultureInfo _culture = null!;

  [TestInitialize]
  public void Initialise() {
    _ctx = new();
    // The components call JavaScript for the input's selection and the popup's position, which doesn't matter here
    _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
    _culture = CultureInfo.CurrentCulture;
    CultureInfo.CurrentCulture = new("en-GB", useUserOverride: false);
  }

  [TestCleanup]
  public void Cleanup() {
    _ctx.Dispose();
    CultureInfo.CurrentCulture = _culture;
  }

  private static IElement Day<TComponent>(IRenderedComponent<TComponent> calendar, string day) where TComponent : IComponent =>
    calendar.FindAll("td.pixata-blazor-calendar-td:not(.pixata-blazor-calendar-other-month)").First(td => td.TextContent.Trim() == day);

  // ---------- Calendar ----------

  [TestMethod]
  public void Calendar_ShowsSixWeeksStartingOnTheCulturesFirstDay() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p.Add(c => c.Value, new DateTime(2026, 10, 13)));

    Assert.AreEqual("October 2026", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    Assert.AreEqual(6, calendar.FindAll("tbody tr").Count);
    Assert.AreEqual("MTWTFSS", string.Concat(calendar.FindAll("th").Select(th => th.TextContent)));
    Assert.AreEqual("28", calendar.Find("tbody td").TextContent.Trim());
    Assert.IsTrue(calendar.Find("tbody td").ClassList.Contains("pixata-blazor-calendar-other-month"));
    Assert.IsTrue(Day(calendar, "13").ClassList.Contains("pixata-blazor-calendar-selected"));
  }

  [TestMethod]
  public void Calendar_ClickingADay_RaisesValueChanged() {
    DateTime? picked = null;
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime>(this, d => picked = d)));

    Day(calendar, "20").Click();

    Assert.AreEqual(new DateTime(2026, 10, 20), picked);
  }

  [TestMethod]
  public void Calendar_TitleGoesUpAndCellsGoBackDown() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p.Add(c => c.Value, new DateTime(2026, 10, 13)));

    calendar.Find(".pixata-blazor-calendar-title").Click();
    Assert.AreEqual("2026", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    calendar.Find(".pixata-blazor-calendar-title").Click();
    Assert.AreEqual("2020 - 2029", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    calendar.Find(".pixata-blazor-calendar-title").Click();
    Assert.AreEqual("2000 - 2090", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    Assert.IsTrue(calendar.Find(".pixata-blazor-calendar-title").HasAttribute("disabled"));

    calendar.FindAll("td").First(td => td.TextContent.Trim() == "2030").Click();
    calendar.FindAll("td").First(td => td.TextContent.Trim() == "2034").Click();
    calendar.FindAll("td").First(td => td.TextContent.Trim() == "Mar").Click();
    Assert.AreEqual("March 2034", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
  }

  [TestMethod]
  public void Calendar_DatesOutsideTheRangeOrDisabled_CantBePicked() {
    DateTime? picked = null;
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.Min, new DateTime(2026, 10, 5))
      .Add(c => c.Max, new DateTime(2026, 10, 25))
      .Add(c => c.DisabledDates, [new DateTime(2026, 10, 15)])
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime>(this, d => picked = d)));

    Day(calendar, "4").Click();
    Day(calendar, "15").Click();
    Day(calendar, "26").Click();

    Assert.IsNull(picked);
    Assert.IsTrue(Day(calendar, "15").ClassList.Contains("pixata-blazor-calendar-disabled"));
    Assert.IsTrue(calendar.Find(".pixata-blazor-calendar-nav-prev").HasAttribute("disabled"));
    Assert.IsTrue(calendar.Find(".pixata-blazor-calendar-nav-next").HasAttribute("disabled"));
  }

  [TestMethod]
  public void Calendar_Keyboard_MovesAndSelects() {
    DateTime? picked = null;
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 31))
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime>(this, d => picked = d)));
    IElement table = calendar.Find("table");

    table.KeyDown("ArrowRight");
    Assert.AreEqual("November 2026", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    table.KeyDown("ArrowDown");
    table.KeyDown("PageDown");
    table.KeyDown("Enter");

    Assert.AreEqual(new DateTime(2026, 12, 8), picked);
  }

  [TestMethod]
  public void Calendar_WeekNumbers_AreIso8601() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 1, 1))
      .Add(c => c.ShowWeekNumbers, true));

    // 1st January 2026 is a Thursday, so it's in week 1
    Assert.AreEqual("1", calendar.Find("tbody td.pixata-blazor-calendar-week-number").TextContent.Trim());
  }

  [TestMethod]
  public void Calendar_ByDefault_HasTheTitleAndTodayInTheHeader() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p.Add(c => c.Value, new DateTime(2026, 10, 13)));

    Assert.AreEqual(0, calendar.FindAll(".pixata-blazor-calendar-year-select").Count);
    Assert.AreEqual(1, calendar.FindAll(".pixata-blazor-calendar-header .pixata-blazor-calendar-nav-today").Count);
    Assert.AreEqual(0, calendar.FindAll(".pixata-blazor-calendar-footer").Count);
    Assert.IsFalse(calendar.Find(".pixata-blazor-calendar").ClassList.Contains("pixata-blazor-calendar-with-footer"));
  }

  [TestMethod]
  public void Calendar_YearDropdown_ShowsTheMonthAndTheYearsFromMinToMax() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.Min, new DateTime(2020, 3, 1))
      .Add(c => c.Max, new DateTime(2030, 6, 30))
      .Add(c => c.ShowYearDropdown, true));

    Assert.AreEqual("October", calendar.Find(".pixata-blazor-calendar-month-name").TextContent.Trim());
    IElement select = calendar.Find(".pixata-blazor-calendar-year-select");
    Assert.AreEqual("2026", select.GetAttribute("value"));
    Assert.AreEqual("Year", select.GetAttribute("aria-label"));
    CollectionAssert.AreEqual(Enumerable.Range(2020, 11).Select(y => y.ToString(CultureInfo.InvariantCulture)).ToList(),
                              select.QuerySelectorAll("option").Select(o => o.GetAttribute("value")).ToList());
    // There is no title button as well
    Assert.AreEqual(1, calendar.FindAll(".pixata-blazor-calendar-title").Count);
  }

  [TestMethod]
  public void Calendar_YearDropdown_ChoosingAYearStaysOnTheMonth() {
    DateTime? shown = null;
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2024, 2, 29))
      .Add(c => c.DateChanged, EventCallback.Factory.Create<DateTime>(this, d => shown = d))
      .Add(c => c.ShowYearDropdown, true));

    calendar.Find(".pixata-blazor-calendar-year-select").Change("2019");

    Assert.AreEqual("February", calendar.Find(".pixata-blazor-calendar-month-name").TextContent.Trim());
    Assert.AreEqual("2019", calendar.Find(".pixata-blazor-calendar-year-select").GetAttribute("value"));
    // 2019 has no 29th February, so the focus goes to the 28th
    Assert.AreEqual(new DateTime(2019, 2, 28), shown);
    Assert.AreEqual(0, calendar.FindAll(".pixata-blazor-calendar-selected").Count);
  }

  [TestMethod]
  public void Calendar_YearDropdown_KeepsInsideMinAndMax() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 2, 10))
      .Add(c => c.Min, new DateTime(2020, 6, 15))
      .Add(c => c.ShowYearDropdown, true));

    calendar.Find(".pixata-blazor-calendar-year-select").Change("2020");

    // February 2020 is before Min, so it goes to the first month allowed
    Assert.AreEqual("June", calendar.Find(".pixata-blazor-calendar-month-name").TextContent.Trim());
    Assert.AreEqual("2020", calendar.Find(".pixata-blazor-calendar-year-select").GetAttribute("value"));
  }

  [TestMethod]
  public void Calendar_YearDropdown_MonthNameGoesUpToTheYearView() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.ShowYearDropdown, true));

    calendar.Find(".pixata-blazor-calendar-month-name").Click();

    // The year view has the usual title, and no list
    Assert.AreEqual("2026", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    Assert.AreEqual(0, calendar.FindAll(".pixata-blazor-calendar-year-select").Count);
    calendar.FindAll("td").First(td => td.TextContent.Trim() == "Mar").Click();
    Assert.AreEqual("March", calendar.Find(".pixata-blazor-calendar-month-name").TextContent.Trim());
  }

  [TestMethod]
  public void Calendar_YearDropdown_NotShownWithMoreThanOneView() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.Views, 2)
      .Add(c => c.ShowYearDropdown, true));

    Assert.AreEqual(0, calendar.FindAll(".pixata-blazor-calendar-year-select").Count);
    Assert.AreEqual("October 2026 - November 2026", calendar.Find(".pixata-blazor-calendar-title-multi").TextContent.Trim());
  }

  [TestMethod]
  public void Calendar_TodayInTheFooter_PicksToday() {
    DateTime? picked = null;
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2020, 10, 13))
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime>(this, d => picked = d))
      .Add(c => c.TodayPosition, PixataCalendarTodayPosition.Footer));

    Assert.AreEqual(0, calendar.FindAll(".pixata-blazor-calendar-nav-today").Count);
    Assert.IsTrue(calendar.Find(".pixata-blazor-calendar").ClassList.Contains("pixata-blazor-calendar-with-footer"));
    // The footer comes after the days
    Assert.AreEqual("pixata-blazor-calendar-footer", calendar.Find(".pixata-blazor-calendar").LastElementChild!.ClassName);
    calendar.Find(".pixata-blazor-calendar-footer .pixata-blazor-calendar-footer-today").Click();
    Assert.AreEqual(DateTime.Today, picked);
  }

  [TestMethod]
  public void Calendar_TodayNone_HasNoTodayButton() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.TodayPosition, PixataCalendarTodayPosition.None));

    Assert.AreEqual(0, calendar.FindAll(".pixata-blazor-calendar-nav-today, .pixata-blazor-calendar-footer-today").Count);
    Assert.AreEqual(0, calendar.FindAll(".pixata-blazor-calendar-footer").Count);
    // Both arrows are still there
    Assert.AreEqual(2, calendar.FindAll(".pixata-blazor-calendar-nav button").Count);
  }

  [TestMethod]
  public void DatePicker_YearDropdownAndTodayPosition_ArePassedToTheCalendar() {
    IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.ShowYearDropdown, true)
      .Add(c => c.TodayPosition, PixataCalendarTodayPosition.Footer));

    picker.Find(".pixata-blazor-datepicker-button").Click();

    Assert.AreEqual(1, picker.FindAll(".pixata-blazor-calendar-year-select").Count);
    Assert.AreEqual(1, picker.FindAll(".pixata-blazor-calendar-footer-today").Count);
  }

  // ---------- Date input ----------

  [TestMethod]
  public void DateInput_TypingACompleteDate_RaisesValueChanged() {
    DateTime? value = null;
    IRenderedComponent<PixataDateInput<DateTime?>> input = _ctx.Render<PixataDateInput<DateTime?>>(p => p
      .Add(c => c.Format, "dd/MM/yyyy")
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime?>(this, d => value = d)));

    foreach (char c in "25122026") {
      input.InvokeAsync(() => input.Instance.OnKey(c.ToString())).Wait();
    }

    Assert.AreEqual(new DateTime(2026, 12, 25), value);
  }

  [TestMethod]
  public void DateInput_ClearingAPart_MakesANullableValueNull() {
    DateTime? value = new DateTime(2026, 3, 1);
    IRenderedComponent<PixataDateInput<DateTime?>> input = _ctx.Render<PixataDateInput<DateTime?>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime?>(this, d => value = d)));

    input.InvokeAsync(() => input.Instance.OnKey("Backspace")).Wait();

    Assert.IsNull(value);
  }

  [TestMethod]
  public void DateInput_ClearingAPart_KeepsANonNullableValueAndShowsInvalid() {
    int changes = 0;
    IRenderedComponent<PixataDateInput<DateTime>> input = _ctx.Render<PixataDateInput<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 3, 1))
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime>(this, _ => changes++)));

    DateInputState state = input.InvokeAsync(() => input.Instance.OnKey("Backspace")).Result;

    Assert.AreEqual(0, changes);
    Assert.AreEqual("dd/03/2026", state.Text);
    Assert.IsTrue(input.Find(".pixata-blazor-dateinput").ClassList.Contains("pixata-blazor-dateinput-invalid"));
  }

  [TestMethod]
  public void DateInput_DateOnly_IsSupported() {
    DateOnly value = new(2026, 3, 1);
    IRenderedComponent<PixataDateInput<DateOnly>> input = _ctx.Render<PixataDateInput<DateOnly>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateOnly>(this, d => value = d)));

    input.InvokeAsync(() => input.Instance.OnInputFocus()).Wait();
    input.InvokeAsync(() => input.Instance.OnKey("ArrowUp")).Wait();

    Assert.AreEqual(new DateOnly(2026, 3, 2), value);
    Assert.AreEqual("01/03/2026", input.Find("input").GetAttribute("value"));
  }

  [TestMethod]
  public void DateInput_DateOnly_PastingTheSameDateWithATime_IsNotAChange() {
    // The pasted time is lost in the DateOnly, so the value hasn't changed
    int changes = 0;
    IRenderedComponent<PixataDateInput<DateOnly>> input = _ctx.Render<PixataDateInput<DateOnly>>(p => p
      .Add(c => c.Value, new DateOnly(2026, 10, 13))
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateOnly>(this, _ => changes++)));

    input.InvokeAsync(() => input.Instance.OnPaste("13/10/2026 14:00")).Wait();

    Assert.AreEqual(0, changes);
  }

  [TestMethod]
  public void DateInput_OtherTypes_Throw() =>
    Assert.ThrowsException<InvalidOperationException>(() => _ctx.Render<PixataDateInput<string>>());

  [TestMethod]
  public void DateInput_OnChange_FiresOnBlurOnlyWhenTheValueChanged() {
    int changes = 0;
    DateTime value = new(2026, 3, 1);
    IRenderedComponent<PixataDateInput<DateTime>> input = _ctx.Render<PixataDateInput<DateTime>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.OnChange, EventCallback.Factory.Create<object?>(this, _ => changes++)));

    input.InvokeAsync(() => input.Instance.OnInputFocus()).Wait();
    input.InvokeAsync(() => input.Instance.OnInputBlur()).Wait();
    Assert.AreEqual(0, changes);

    input.InvokeAsync(() => input.Instance.OnInputFocus()).Wait();
    input.InvokeAsync(() => input.Instance.OnKey("ArrowUp")).Wait();
    input.InvokeAsync(() => input.Instance.OnInputBlur()).Wait();
    Assert.AreEqual(1, changes);
  }

  [TestMethod]
  public void DateInput_InAForm_NotifiesTheEditContext() {
    Model model = new() { Due = new DateTime(2026, 3, 1) };
    EditContext context = new(model);
    bool notified = false;
    context.OnFieldChanged += (_, e) => notified = e.FieldIdentifier.FieldName == nameof(Model.Due);
    IRenderedComponent<PixataDateInput<DateTime?>> input = _ctx.Render<PixataDateInput<DateTime?>>(p => p
      .AddCascadingValue(context)
      .Add(c => c.Value, model.Due)
      .Add(c => c.ValueExpression, () => model.Due)
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime?>(this, d => model.Due = d)));

    input.InvokeAsync(() => input.Instance.OnKey("ArrowUp")).Wait();

    Assert.IsTrue(notified);
    Assert.AreEqual(new DateTime(2026, 3, 2), model.Due);
  }

  [TestMethod]
  public async Task DateInput_RemovedWhileTheModuleIsLoading_DoesNotInitialiseTheInput() {
    // The import doesn't complete until the component has gone, as when the user leaves the page while it's starting up
    PendingImportRuntime js = new();
    _ctx.Services.AddSingleton<IJSRuntime>(js);
    _ctx.Render<PixataDateInput<DateTime?>>(p => p.Add(c => c.Value, new DateTime(2026, 3, 1)));
    await _ctx.DisposeComponentsAsync();

    RecordingModule module = new();
    await _ctx.Renderer.Dispatcher.InvokeAsync(() => js.Import.SetResult(module));

    CollectionAssert.DoesNotContain(module.Calls, "initDateInput");
    Assert.IsTrue(module.Disposed);
  }

  [TestMethod]
  public async Task DateInput_ValueSetWhileTheModuleIsLoading_IsShownOnceItHasLoaded() {
    // As when a grid's filter row renders before its saved state has been applied
    PendingImportRuntime js = new();
    _ctx.Services.AddSingleton<IJSRuntime>(js);
    IRenderedComponent<PixataDateInput<DateTime?>> input = _ctx.Render<PixataDateInput<DateTime?>>();
    input.Render(p => p.Add(c => c.Value, new DateTime(2026, 3, 1)));

    RecordingModule module = new();
    await _ctx.Renderer.Dispatcher.InvokeAsync(() => js.Import.SetResult(module));

    CollectionAssert.AreEqual(new[] { "initDateInput", "setDateInputState" }, module.Calls);
  }

  [TestMethod]
  public async Task DateInput_ValueUnchangedWhileTheModuleIsLoading_IsNotPushedAgain() {
    PendingImportRuntime js = new();
    _ctx.Services.AddSingleton<IJSRuntime>(js);
    _ctx.Render<PixataDateInput<DateTime?>>(p => p.Add(c => c.Value, new DateTime(2026, 3, 1)));

    RecordingModule module = new();
    await _ctx.Renderer.Dispatcher.InvokeAsync(() => js.Import.SetResult(module));

    CollectionAssert.AreEqual(new[] { "initDateInput" }, module.Calls);
  }

  private class PendingImportRuntime : IJSRuntime {
    public TaskCompletionSource<IJSObjectReference> Import { get; } = new();

    public async ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
      identifier == "import" ? (TValue)await Import.Task : default!;

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
      InvokeAsync<TValue>(identifier, args);
  }

  private class RecordingModule : IJSObjectReference {
    public List<string> Calls { get; } = [];
    public bool Disposed { get; private set; }

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) {
      Calls.Add(identifier);
      return ValueTask.FromResult(default(TValue)!);
    }

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
      InvokeAsync<TValue>(identifier, args);

    public ValueTask DisposeAsync() {
      Disposed = true;
      return ValueTask.CompletedTask;
    }
  }

  private class Model {
    public DateTime? Due { get; set; }
  }

  // ---------- Date picker ----------

  [TestMethod]
  public void DatePicker_ButtonOpensTheCalendarAndPickingADateClosesIt() {
    DateTime? value = new DateTime(2026, 10, 13);
    IRenderedComponent<PixataDatePicker<DateTime?>> picker = _ctx.Render<PixataDatePicker<DateTime?>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime?>(this, d => value = d)));

    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-datepicker-popup").Count);
    picker.Find(".pixata-blazor-datepicker-button").Click();
    Assert.AreEqual(1, picker.FindAll(".pixata-blazor-datepicker-popup").Count);

    Day(picker, "20").Click();

    Assert.AreEqual(new DateTime(2026, 10, 20), value);
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-datepicker-popup").Count);
  }

  [TestMethod]
  public async Task DatePicker_RemovedByTheHandlerForTheDatePicked_DoesNotThrow() {
    // As on a page that shows "Loading..." in place of its filters while it reloads. Closing the popup after raising the new
    // value used the disposed module, and the ObjectDisposedException ended the circuit (#193)
    RecordingJsRuntime js = new();
    _ctx.Services.AddSingleton<IJSRuntime>(js);
    TaskCompletionSource reloaded = new();
    IRenderedComponent<RemovedOnChangeHost<PixataDatePicker<DateTime>>> host = _ctx.Render<RemovedOnChangeHost<PixataDatePicker<DateTime>>>(p => p
      .Add(c => c.Reload, reloaded.Task));

    host.Find(".pixata-blazor-datepicker-button").Click();
    Task picked = Day(host, "20").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
    Assert.AreEqual(0, host.FindAll(".pixata-blazor-datepicker").Count);
    await host.InvokeAsync(() => reloaded.SetResult());
    await picked;

    Assert.AreEqual(new DateTime(2026, 10, 20), host.Instance.Value);
    Assert.IsTrue(js.Module.Disposed);
    // The renderer catches an exception from an event handler, and ends the circuit with it
    Assert.IsFalse(_ctx.Renderer.UnhandledException.IsCompleted, _ctx.Renderer.UnhandledException.IsCompleted ? _ctx.Renderer.UnhandledException.Result.ToString() : "");
  }

  [TestMethod]
  public async Task DatePicker_FocusAsync_DoesNothingOnceRemoved() {
    RecordingJsRuntime js = new();
    _ctx.Services.AddSingleton<IJSRuntime>(js);
    IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p.Add(c => c.Value, new DateTime(2026, 10, 13)));
    PixataDatePicker<DateTime> instance = picker.Instance;
    await _ctx.DisposeComponentsAsync();

    await instance.FocusAsync();
    await instance.Close();
  }

  [TestMethod]
  public void DatePicker_StatesAreNumberedInTheOrderTheyAreMade() {
    RecordingJsRuntime js = new();
    _ctx.Services.AddSingleton<IJSRuntime>(js);
    IRenderedComponent<PixataDateInput<DateTime>> input = _ctx.Render<PixataDateInput<DateTime>>(p => p.Add(c => c.Value, new DateTime(2026, 10, 13)));

    DateInputState first = input.InvokeAsync(() => input.Instance.OnInputFocus()).Result;
    DateInputState second = input.InvokeAsync(() => input.Instance.OnKey("ArrowUp")).Result;
    input.Render(p => p.Add(c => c.Value, new DateTime(2026, 1, 1)));
    DateInputState pushed = (DateInputState)js.Calls.Last(c => c.Identifier == "setDateInputState").Args[1]!;

    Assert.IsTrue(first.Version < second.Version);
    Assert.IsTrue(second.Version < pushed.Version);
    Assert.AreEqual("01/01/2026", pushed.Text);
  }

  [TestMethod]
  public void DatePicker_AltDownOpensAndEscapeCloses() {
    IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p.Add(c => c.Value, new DateTime(2026, 10, 13)));

    picker.Find("input").KeyDown(new Microsoft.AspNetCore.Components.Web.KeyboardEventArgs { Key = "ArrowDown", AltKey = true });
    Assert.AreEqual(1, picker.FindAll(".pixata-blazor-datepicker-popup").Count);

    picker.Find("table").KeyDown("Escape");
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-datepicker-popup").Count);
  }

  [TestMethod]
  public void DatePicker_ClearButton_OnlyForNullableValues() {
    IRenderedComponent<PixataDatePicker<DateTime?>> nullable = _ctx.Render<PixataDatePicker<DateTime?>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.ShowClearButton, true));
    IRenderedComponent<PixataDatePicker<DateTime>> notNullable = _ctx.Render<PixataDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.ShowClearButton, true));

    Assert.AreEqual(1, nullable.FindAll(".pixata-blazor-dateinput-clear").Count);
    Assert.AreEqual(0, notNullable.FindAll(".pixata-blazor-dateinput-clear").Count);
  }
}
