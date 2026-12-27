using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.Blazor.Components;

namespace Pixata.Blazor.Tests;

[TestClass]
public class PixataDateFormats_Tests {
  private static readonly DateTime Date = new(2026, 4, 10);
  private BunitContext _ctx = null!;
  private CultureInfo _culture = null!;

  [TestInitialize]
  public void Initialise() {
    _ctx = new();
    _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
    _culture = CultureInfo.CurrentCulture;
    CultureInfo.CurrentCulture = new("en-GB", useUserOverride: false);
  }

  [TestCleanup]
  public void Cleanup() {
    _ctx.Dispose();
    CultureInfo.CurrentCulture = _culture;
  }

  [TestMethod]
  [DataRow("en-GB")]
  [DataRow("en-US")]
  public void Pickers_DefaultToTheMonthsName_WhateverTheCulture(string culture) {
    CultureInfo.CurrentCulture = new(culture, useUserOverride: false);
    IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p.Add(c => c.Value, Date));
    IRenderedComponent<PixataDateRangePicker<DateTime>> range = _ctx.Render<PixataDateRangePicker<DateTime>>(p => p
      .Add(c => c.StartValue, Date)
      .Add(c => c.EndValue, Date.AddDays(1)));

    Assert.AreEqual("10 April 2026", picker.Find("input").GetAttribute("value"));
    CollectionAssert.AreEqual(new[] { "10 April 2026", "11 April 2026" }, range.FindAll("input").Select(i => i.GetAttribute("value")).ToArray());
  }

  // German has dots between the parts of a date, but the formats always have slashes
  [TestMethod]
  [DataRow(PixataDateFormats.Long, "10 April 2026")]
  [DataRow(PixataDateFormats.Medium, "10 Apr 2026")]
  [DataRow(PixataDateFormats.MediumShortYear, "10 Apr '26")]
  [DataRow(PixataDateFormats.DayMonthYear, "10/04/2026")]
  [DataRow(PixataDateFormats.DayMonthShortYear, "10/04/26")]
  [DataRow(PixataDateFormats.MonthDayYear, "04/10/2026")]
  [DataRow(PixataDateFormats.MonthDayShortYear, "04/10/26")]
  public void Formats_ShowTheDate_WhateverTheCulture(string format, string expected) {
    foreach (string culture in new[] { "en-GB", "en-US", "de-DE" }) {
      CultureInfo.CurrentCulture = new(culture, useUserOverride: false);
      IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p.Add(c => c.Value, Date).Add(c => c.Format, format));
      IRenderedComponent<PixataDateRangePicker<DateTime>> range = _ctx.Render<PixataDateRangePicker<DateTime>>(p => p
        .Add(c => c.StartValue, Date)
        .Add(c => c.EndValue, Date)
        .Add(c => c.Format, format));

      Assert.AreEqual(expected, picker.Find("input").GetAttribute("value"), culture);
      Assert.IsTrue(range.FindAll("input").All(i => i.GetAttribute("value") == expected), culture);
      // .NET adds a dot to a short month name in a German date ("10 Apr. 2026")
      if (culture != "de-DE") {
        Assert.AreEqual(expected, Date.ToString(format, CultureInfo.CurrentCulture), culture);
      }
    }
  }

  [TestMethod]
  [DataRow(PixataDateFormats.Long, "10/4/2026")]
  [DataRow(PixataDateFormats.Medium, "10 Apr 2026")]
  [DataRow(PixataDateFormats.MediumShortYear, "10 Apr '26")]
  [DataRow(PixataDateFormats.MediumShortYear, "10/4/26")]
  [DataRow(PixataDateFormats.DayMonthYear, "10/04/2026")]
  [DataRow(PixataDateFormats.DayMonthShortYear, "10/04/26")]
  [DataRow(PixataDateFormats.MonthDayYear, "04/10/2026")]
  [DataRow(PixataDateFormats.MonthDayShortYear, "04/10/26")]
  public async Task Formats_CanBeTypedAndPasted(string format, string text) {
    DateTime? value = null;
    IRenderedComponent<PixataDatePicker<DateTime?>> picker = _ctx.Render<PixataDatePicker<DateTime?>>(p => p
      .Add(c => c.Format, format)
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime?>(this, d => value = d)));

    await picker.InvokeAsync(() => picker.Instance.OnInputFocus());
    foreach (char c in text) {
      await picker.InvokeAsync(() => picker.Instance.OnKey(c.ToString()));
    }
    Assert.AreEqual(Date, value);

    await picker.InvokeAsync(() => picker.Instance.OnPaste("01/01/2020"));
    await picker.InvokeAsync(() => picker.Instance.OnPaste(text));
    Assert.AreEqual(Date, value);
  }

  [TestMethod]
  public void ChangingTheFormat_KeepsTheValue() {
    DateTime? changed = null;
    IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p
      .Add(c => c.Value, Date)
      .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateTime>(this, d => changed = d)));

    foreach (string format in PixataDateFormats.All) {
      picker.Render(p => p.Add(c => c.Format, format));
      DateInputState state = picker.InvokeAsync(() => picker.Instance.OnCaret(0)).Result;
      Assert.AreEqual(Date.ToString(format, CultureInfo.CurrentCulture), state.Text);
    }
    Assert.IsNull(changed);
  }
}
