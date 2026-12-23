using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.Blazor.Components;

namespace Pixata.Blazor.Tests;

[TestClass]
public class PixataHebrewDatePicker_Tests {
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

  // The cell of a day in the month shown, found by its date in full, which is its tooltip unless the day has one of its own
  private static IElement Day<TComponent>(IRenderedComponent<TComponent> cut, int day) where TComponent : IComponent =>
    cut.FindAll("td.pixata-blazor-calendar-td:not(.pixata-blazor-calendar-other-month)")
      .First(td => td.QuerySelector(".pixata-blazor-calendar-day-text, .pixata-blazor-calendar-link")!.TextContent.Trim().StartsWith(day.ToString(CultureInfo.InvariantCulture))
                   && (td.QuerySelector(".pixata-blazor-calendar-day-text")?.TextContent.Trim() ?? td.TextContent.Trim()) == day.ToString(CultureInfo.InvariantCulture));

  // ---------- PixataHebrewDates ----------

  [TestMethod]
  public void HebrewDates_MonthName_CountsFromTishreiAndNamesBothAdarsInALeapYear() {
    // 5786 is not a leap year, 5784 is
    Assert.AreEqual("תשרי", PixataHebrewDates.MonthName(5786, 1));
    Assert.AreEqual("אדר", PixataHebrewDates.MonthName(5786, 6));
    Assert.AreEqual("ניסן", PixataHebrewDates.MonthName(5786, 7));
    Assert.AreEqual("אדר א", PixataHebrewDates.MonthName(5784, 6));
    Assert.AreEqual("אדר ב", PixataHebrewDates.MonthName(5784, 7));
    Assert.AreEqual("ניסן", PixataHebrewDates.MonthName(5784, 8));
    Assert.AreEqual("אלול", PixataHebrewDates.MonthName(5784, 13));
  }

  [TestMethod]
  public void HebrewDates_Format_GivesTheDayMonthAndYear() {
    // Rosh Hashana 5787
    Assert.AreEqual("\u200E1\u200E תשרי \u200E5787\u200E", PixataHebrewDates.Format(new(2026, 9, 12)));
    Assert.AreEqual("א׳", PixataHebrewDates.DayInLetters(new(2026, 9, 12)));
    Assert.AreEqual("", PixataHebrewDates.Format(new(1, 1, 1)));
  }

  [TestMethod]
  public void HebrewDates_TryParse_ReadsWhatFormatWrites() {
    // Three years, the first two of them leap years, so both Adars are in there
    for (DateTime date = new(2024, 1, 1); date < new DateTime(2027, 1, 1); date = date.AddDays(1)) {
      Assert.IsTrue(PixataHebrewDates.TryParse(PixataHebrewDates.Format(date), out DateTime parsed), PixataHebrewDates.Format(date));
      Assert.AreEqual(date, parsed);
    }
  }

  [TestMethod]
  public void HebrewDates_TryParse_ReadsLettersAndOtherSpellings() {
    DateTime chanukah = new(2026, 12, 5);
    Assert.AreEqual((5787, 3, 25), PixataHebrewDates.ToHebrewDate(chanukah));
    foreach (string text in new[] { "כ״ה כסלו תשפ״ז", "כה כסליו ה׳תשפ״ז", "25 בכסלו 787", "כ\"ה כסלו, תשפ\"ז", " 25  כסלו  5787 " }) {
      Assert.IsTrue(PixataHebrewDates.TryParse(text, out DateTime parsed), text);
      Assert.AreEqual(chanukah, parsed, text);
    }
    Assert.IsTrue(PixataHebrewDates.TryParse("ט״ו שבט 5786", out DateTime tuBishvat));
    Assert.AreEqual(new DateTime(2026, 2, 2), tuBishvat);
    Assert.IsTrue(PixataHebrewDates.TryParse("1 מרחשוון 5787", out DateTime cheshvan));
    Assert.AreEqual(new DateTime(2026, 10, 12), cheshvan);
  }

  [TestMethod]
  public void HebrewDates_TryParse_KnowsWhichAdar() {
    // Purim, and Purim Katan, in 5784, a leap year
    Assert.IsTrue(PixataHebrewDates.TryParse("14 אדר ב 5784", out DateTime purim));
    Assert.AreEqual(new DateTime(2024, 3, 24), purim);
    Assert.IsTrue(PixataHebrewDates.TryParse("14 אדר שני 5784", out purim));
    Assert.AreEqual(new DateTime(2024, 3, 24), purim);
    Assert.IsTrue(PixataHebrewDates.TryParse("14 אדר א׳ 5784", out DateTime purimKatan));
    Assert.AreEqual(new DateTime(2024, 2, 23), purimKatan);
    Assert.IsTrue(PixataHebrewDates.TryParse("14 אדר 5784", out purimKatan));
    Assert.AreEqual(new DateTime(2024, 2, 23), purimKatan);
    // 5786 isn't a leap year, so they're all the one Adar
    Assert.IsTrue(PixataHebrewDates.TryParse("14 אדר 5786", out DateTime purim5786));
    Assert.AreEqual(new DateTime(2026, 3, 3), purim5786);
    Assert.IsTrue(PixataHebrewDates.TryParse("14 אדר ב 5786", out purim5786));
    Assert.AreEqual(new DateTime(2026, 3, 3), purim5786);
    Assert.IsTrue(PixataHebrewDates.TryParse("1 ניסן 5784", out DateTime nissan));
    Assert.AreEqual(new DateTime(2024, 4, 9), nissan);
  }

  [TestMethod]
  public void HebrewDates_TryParse_RejectsWhatIsntAHebrewDate() {
    foreach (string? text in new[] { null, "", "13/12/2026", "12 כסלו", "31 תשרי 5787", "0 תשרי 5787", "12 Kislev 5787", "12 כסלו 9999", "יב כסלו abc" }) {
      Assert.IsFalse(PixataHebrewDates.TryParse(text, out _), text ?? "null");
    }
  }

  [TestMethod]
  public void HebrewDates_MonthsOf_NamesTheHebrewMonthsAGregorianMonthSpans() {
    Assert.AreEqual("אלול 5786 / תשרי 5787", PixataHebrewDates.MonthsOf(2026, 9));
  }

  [TestMethod]
  public void HebrewDates_YomTovName_NamesTheDaysOfYomTov() {
    Assert.AreEqual("First day Rosh Hashana", PixataHebrewDates.YomTovName(new(2026, 9, 12)));
    Assert.AreEqual("Yom Kippur", PixataHebrewDates.YomTovName(new(2026, 9, 21)));
    Assert.AreEqual("First day Pesach", PixataHebrewDates.YomTovName(new(2026, 4, 2)));
    Assert.AreEqual("Second day Shavuos", PixataHebrewDates.YomTovName(new(2026, 5, 23)));
    // Pesach in a leap year, when Nissan is the eighth month
    Assert.AreEqual("First day Pesach", PixataHebrewDates.YomTovName(new(2024, 4, 23)));
    Assert.IsNull(PixataHebrewDates.YomTovName(new(2026, 9, 14)));
  }

  [TestMethod]
  public void HebrewDates_OtherNonWorkDayName_NamesCholHamoedTishaBavAndPurim() {
    Assert.AreEqual("Chol Hamoed Pesach", PixataHebrewDates.OtherNonWorkDayName(new(2026, 4, 5)));
    Assert.AreEqual("Chol Hamoed Succos", PixataHebrewDates.OtherNonWorkDayName(new(2026, 9, 28)));
    Assert.AreEqual("Purim", PixataHebrewDates.OtherNonWorkDayName(new(2026, 3, 3)));
    // Purim in a leap year is in Adar II
    Assert.AreEqual("Purim", PixataHebrewDates.OtherNonWorkDayName(new(2024, 3, 24)));
    Assert.AreEqual("Tisha B'Av", PixataHebrewDates.OtherNonWorkDayName(new(2026, 7, 23)));
    // In 5785, 9 Av was Shabbos, so the fast was on the Sunday
    Assert.AreEqual("Tisha B'Av", PixataHebrewDates.OtherNonWorkDayName(new(2025, 8, 3)));
    Assert.IsNull(PixataHebrewDates.OtherNonWorkDayName(new(2026, 7, 24)));
  }

  [TestMethod]
  public void HebrewDates_BankHolidayName_NamesTheBankHolidaysOfEnglandAndWales() {
    Assert.AreEqual("Good Friday", PixataHebrewDates.BankHolidayName(new(2026, 4, 3)));
    Assert.AreEqual("Easter Monday", PixataHebrewDates.BankHolidayName(new(2026, 4, 6)));
    Assert.AreEqual("Early May Bank Holiday", PixataHebrewDates.BankHolidayName(new(2026, 5, 4)));
    Assert.AreEqual("Spring Bank Holiday", PixataHebrewDates.BankHolidayName(new(2026, 5, 25)));
    Assert.AreEqual("Summer Bank Holiday", PixataHebrewDates.BankHolidayName(new(2026, 8, 31)));
    // New Year's Day 2022 was a Saturday
    Assert.AreEqual("New Year's Day", PixataHebrewDates.BankHolidayName(new(2022, 1, 3)));
    // Christmas Day 2021 was a Saturday, so the substitutes were Monday and Tuesday
    Assert.AreEqual("Christmas Day", PixataHebrewDates.BankHolidayName(new(2021, 12, 27)));
    Assert.AreEqual("Boxing Day", PixataHebrewDates.BankHolidayName(new(2021, 12, 28)));
    // Christmas Day 2022 was a Sunday, so Boxing Day was the Monday and Christmas Day's substitute the Tuesday
    Assert.AreEqual("Boxing Day", PixataHebrewDates.BankHolidayName(new(2022, 12, 26)));
    Assert.AreEqual("Christmas Day", PixataHebrewDates.BankHolidayName(new(2022, 12, 27)));
    Assert.IsNull(PixataHebrewDates.BankHolidayName(new(2021, 12, 25)));
  }

  [TestMethod]
  public void HebrewDates_DayType_FollowsTheClashPriority() {
    // Easter Monday 2026 was Chol Hamoed Pesach
    DateTime easterMonday = new(2026, 4, 6);
    Assert.AreEqual(PixataHebrewDayType.OtherNonWorkDay, PixataHebrewDates.DayType(easterMonday, true, true, true));
    Assert.AreEqual(PixataHebrewDayType.BankHoliday, PixataHebrewDates.DayType(easterMonday, true, true, true, PixataBankHolidayClashPriority.BankHolidayFirst));
    Assert.AreEqual(PixataHebrewDayType.BankHoliday, PixataHebrewDates.DayType(easterMonday, true, false, true));
    Assert.AreEqual(PixataHebrewDayType.None, PixataHebrewDates.DayType(easterMonday, true, false, false));
    // Good Friday 2026 was the second day of Pesach
    Assert.AreEqual(PixataHebrewDayType.ShabbosOrYomTov, PixataHebrewDates.DayType(new(2026, 4, 3), true, true, true));
    Assert.AreEqual(PixataHebrewDayType.ShabbosOrYomTov, PixataHebrewDates.DayType(new(2026, 4, 4), true, true, true));
    Assert.AreEqual("Chol Hamoed Pesach / Easter Monday", PixataHebrewDates.DayNames(easterMonday, true, true, true));
    Assert.AreEqual("Easter Monday / Chol Hamoed Pesach", PixataHebrewDates.DayNames(easterMonday, true, true, true, PixataBankHolidayClashPriority.BankHolidayFirst));
    Assert.AreEqual("Shabbos / Chol Hamoed Pesach", PixataHebrewDates.DayNames(new(2026, 4, 4), true, true, true));
  }

  // ---------- PixataCalendar's DayInfo ----------

  [TestMethod]
  public void Calendar_DayInfo_ShadesLabelsAndAddsASecondLine() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.DayInfo, date => date.Day == 20
        ? new() { BackgroundColour = "#ffcc00", Class = "holiday", Title = "A holiday", SecondaryText = "x" }
        : null));
    IElement day = Day(calendar, 20);
    Assert.IsTrue(day.ClassList.Contains("pixata-blazor-calendar-shaded"));
    Assert.IsTrue(day.ClassList.Contains("holiday"));
    Assert.AreEqual("--pixata-blazor-calendar-day-bg: #ffcc00;", day.GetAttribute("style"));
    Assert.AreEqual("A holiday", day.GetAttribute("title"));
    Assert.AreEqual("x", day.QuerySelector(".pixata-blazor-calendar-secondary")!.TextContent);
    IElement other = Day(calendar, 21);
    Assert.IsFalse(other.ClassList.Contains("pixata-blazor-calendar-shaded"));
    Assert.IsNull(other.GetAttribute("style"));
    // The long date pattern differs between systems: Windows puts a comma after the day's name, and Linux doesn't
    Assert.AreEqual(new DateTime(2026, 10, 21).ToString("D", CultureInfo.CurrentCulture), other.GetAttribute("title"));
    Assert.IsNull(other.QuerySelector(".pixata-blazor-calendar-secondary"));
  }

  [TestMethod]
  public void DatePicker_DayInfo_IsPassedToTheCalendar() {
    IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.DayInfo, date => new() { Title = $"Day {date.Day}" }));
    picker.Find(".pixata-blazor-datepicker-button").Click();
    Assert.AreEqual("Day 20", Day(picker, 20).GetAttribute("title"));
  }

  [TestMethod]
  public async Task DatePicker_OpenOnFocus_OpensTheCalendarAndTabClosesIt() {
    IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.OpenOnFocus, true));
    await picker.Find("input").FocusAsync(new FocusEventArgs());
    Assert.AreEqual(1, picker.FindAll(".pixata-blazor-calendar").Count);
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "Tab" });
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-calendar").Count);
  }

  [TestMethod]
  public async Task DatePicker_WithoutOpenOnFocus_DoesNotOpenOnFocus() {
    IRenderedComponent<PixataDatePicker<DateTime>> picker = _ctx.Render<PixataDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13)));
    await picker.Find("input").FocusAsync(new FocusEventArgs());
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-calendar").Count);
  }

  // ---------- PixataHebrewDatePicker ----------

  [TestMethod]
  public void HebrewDatePicker_InputDisplay_ShowsTheHebrewTheGregorianOrBoth() {
    DateTime roshHashana = new(2026, 9, 12);
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p.Add(c => c.Value, roshHashana));
    Assert.AreEqual(PixataHebrewDates.Format(roshHashana), picker.Find("input").GetAttribute("value"));
    Assert.IsFalse(picker.Find("input").HasAttribute("readonly"));
    picker.Render(p => p.Add(c => c.InputDisplay, PixataDateInputDisplay.Gregorian));
    Assert.AreEqual("12 Sept 2026", picker.Find("input").GetAttribute("value")?.Replace("Sep ", "Sept "));
    picker.Render(p => p.Add(c => c.InputDisplay, PixataDateInputDisplay.Both));
    StringAssert.StartsWith(picker.Find("input").GetAttribute("value"), $"{PixataHebrewDates.Format(roshHashana)} (12 Sep");
  }

  [TestMethod]
  public void HebrewDatePicker_NoDate_ShowsThePlaceholder() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime?>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime?>>();
    Assert.AreEqual("", picker.Find("input").GetAttribute("value"));
    Assert.AreEqual("No date selected", picker.Find("input").GetAttribute("placeholder"));
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-dateinput-clear").Count);
  }

  [TestMethod]
  public void HebrewDatePicker_Calendar_ShowsTheHebrewMonthsAndDatesAndShadesTheDays() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 9, 1))
      .Add(c => c.ShowSecondaryDates, true)
      .Add(c => c.ShowTooltips, true)
      .Add(c => c.IncludeShabbosOrYomTov, true)
      .Add(c => c.IncludeOtherNonWorkDays, true)
      .Add(c => c.IncludeBankHolidays, true));
    picker.Find(".pixata-blazor-datepicker-button").Click();
    Assert.AreEqual("אלול 5786 / תשרי 5787", picker.Find(".pixata-blazor-hebrewdatepicker-months").TextContent);
    // Rosh Hashana, on a Shabbos
    IElement roshHashana = Day(picker, 12);
    Assert.AreEqual("א׳", roshHashana.QuerySelector(".pixata-blazor-calendar-secondary")!.TextContent);
    Assert.IsTrue(roshHashana.ClassList.Contains("pixata-blazor-hebrewdatepicker-shabbos-yomtov"));
    Assert.AreEqual("--pixata-blazor-calendar-day-bg: #b1c1d7;", roshHashana.GetAttribute("style"));
    StringAssert.EndsWith(roshHashana.GetAttribute("title"), "Shabbos / First day Rosh Hashana");
    // Chol Hamoed Succos
    Assert.IsTrue(Day(picker, 28).ClassList.Contains("pixata-blazor-hebrewdatepicker-other-non-work-day"));
    Assert.AreEqual("--pixata-blazor-calendar-day-bg: #d2dae3;", Day(picker, 28).GetAttribute("style"));
    // An ordinary Tuesday
    Assert.IsNull(Day(picker, 1).GetAttribute("style"));
  }

  [TestMethod]
  public void HebrewDatePicker_YearDropdownAndTodayInTheFooter_AsTheTelerikPickerHadThem() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 9, 1))
      .Add(c => c.MinDate, new DateTime(1990, 1, 1))
      .Add(c => c.MaxDate, new DateTime(2030, 12, 31))
      .Add(c => c.ShowYearDropdown, true)
      .Add(c => c.TodayPosition, PixataCalendarTodayPosition.Footer));
    picker.Find(".pixata-blazor-datepicker-button").Click();
    Assert.AreEqual("September", picker.Find(".pixata-blazor-calendar-month-name").TextContent.Trim());
    Assert.AreEqual(41, picker.FindAll(".pixata-blazor-calendar-year-select option").Count);
    Assert.AreEqual(1, picker.FindAll(".pixata-blazor-calendar-footer-today").Count);
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-calendar-nav-today").Count);

    picker.Find(".pixata-blazor-calendar-year-select").Change("2025");

    // The Hebrew months above the calendar follow the year
    Assert.AreEqual("אלול 5785 / תשרי 5786", picker.Find(".pixata-blazor-hebrewdatepicker-months").TextContent);
    Assert.AreEqual("2025", picker.Find(".pixata-blazor-calendar-year-select").GetAttribute("value"));
  }

  [TestMethod]
  public void HebrewDatePicker_BankHolidays_AreShadedInTheirOwnColour() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 8, 1))
      .Add(c => c.IncludeBankHolidays, true)
      .Add(c => c.BankHolidayBgColour, "pink"));
    picker.Find(".pixata-blazor-datepicker-button").Click();
    Assert.IsTrue(Day(picker, 31).ClassList.Contains("pixata-blazor-hebrewdatepicker-bank-holiday"));
    Assert.AreEqual("--pixata-blazor-calendar-day-bg: pink;", Day(picker, 31).GetAttribute("style"));
  }

  [TestMethod]
  public void HebrewDatePicker_PickingADay_SetsTheValueAndClosesTheCalendar() {
    DateOnly? value = null;
    object? changed = null;
    IRenderedComponent<PixataHebrewDatePicker<DateOnly?>> picker = _ctx.Render<PixataHebrewDatePicker<DateOnly?>>(p => p
      .Add(c => c.Value, new DateOnly(2026, 10, 13))
      .Add(c => c.ValueChanged, (DateOnly? v) => value = v)
      .Add(c => c.OnChange, (object? v) => changed = v));
    picker.Find(".pixata-blazor-datepicker-button").Click();
    Day(picker, 20).Click();
    Assert.AreEqual(new DateOnly(2026, 10, 20), value);
    Assert.AreEqual(new DateOnly(2026, 10, 20), changed);
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-calendar").Count);
  }

  [TestMethod]
  public async Task HebrewDatePicker_ClearButtonAndEmptyingTheBox_ClearANullableDate() {
    DateTime? value = new DateTime(2026, 10, 13);
    IRenderedComponent<PixataHebrewDatePicker<DateTime?>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime?>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateTime? v) => value = v));
    picker.Find(".pixata-blazor-dateinput-clear").Click();
    Assert.IsNull(value);
    picker.Render(p => p.Add(c => c.Value, new DateTime(2026, 10, 13)));
    value = new DateTime(2026, 10, 13);
    // Delete only edits the text now, and the date goes when the empty box is left
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "Delete" });
    Assert.IsNotNull(value);
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "" });
    await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = "" });
    Assert.IsNull(value);
    Assert.AreEqual("", picker.Find("input").GetAttribute("value"));
  }

  [TestMethod]
  public async Task HebrewDatePicker_WithoutTyping_SpaceOpensAndDeleteClears() {
    DateTime? value = new DateTime(2026, 10, 13);
    IRenderedComponent<PixataHebrewDatePicker<DateTime?>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime?>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateTime? v) => value = v)
      .Add(c => c.AllowTyping, false));
    Assert.IsTrue(picker.Find("input").HasAttribute("readonly"));
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = " " });
    Assert.AreEqual(1, picker.FindAll(".pixata-blazor-calendar").Count);
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "Delete" });
    Assert.IsNull(value);
  }

  [TestMethod]
  public async Task HebrewDatePicker_TypingAGregorianDate_SetsTheValueWhenTheBoxIsLeft() {
    DateOnly value = new(2026, 10, 13);
    object? changed = null;
    IRenderedComponent<PixataHebrewDatePicker<DateOnly>> picker = _ctx.Render<PixataHebrewDatePicker<DateOnly>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateOnly v) => value = v)
      .Add(c => c.OnChange, (object? v) => changed = v));
    IElement input = picker.Find("input");
    await input.InputAsync(new ChangeEventArgs { Value = "1/1/" });
    await input.InputAsync(new ChangeEventArgs { Value = "1/12/2026" });
    // Nothing changes while the user types
    Assert.AreEqual(new DateOnly(2026, 10, 13), value);
    await input.ChangeAsync(new ChangeEventArgs { Value = "1/12/2026" });
    Assert.AreEqual(new DateOnly(2026, 12, 1), value);
    Assert.AreEqual(new DateOnly(2026, 12, 1), changed);
    Assert.AreEqual(PixataHebrewDates.Format(new(2026, 12, 1)), picker.Find("input").GetAttribute("value"));
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "3 March 2027" });
    await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = "3 March 2027" });
    Assert.AreEqual(new DateOnly(2027, 3, 3), value);
  }

  [TestMethod]
  public async Task HebrewDatePicker_TypingAHebrewDateAndEnter_SetsTheValue() {
    DateTime value = new(2026, 10, 13);
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateTime v) => value = v));
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "כ״ה כסלו תשפ״ז" });
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
    Assert.AreEqual(new DateTime(2026, 12, 5), value);
  }

  [TestMethod]
  public async Task HebrewDatePicker_TypingTheSameDateDifferently_PutsTheDatesTextBack() {
    DateTime value = new(2026, 10, 13);
    int changes = 0;
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateTime v) => changes++)
      .Add(c => c.InputDisplay, PixataDateInputDisplay.Gregorian));
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "13/10/2026" });
    await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = "13/10/2026" });
    Assert.AreEqual(0, changes);
    Assert.AreEqual("13 Oct 2026", picker.Find("input").GetAttribute("value"));
  }

  [TestMethod]
  public async Task HebrewDatePicker_BothDates_ReadsTheOneChanged() {
    DateTime value = new(2026, 10, 13);
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateTime v) => value = v)
      .Add(c => c.InputDisplay, PixataDateInputDisplay.Both));
    string shown = picker.Find("input").GetAttribute("value")!;
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = shown.Replace("13 Oct", "20 Oct") });
    await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = shown.Replace("13 Oct", "20 Oct") });
    Assert.AreEqual(new DateTime(2026, 10, 20), value);
    shown = picker.Find("input").GetAttribute("value")!;
    (int _, int _, int day) = PixataHebrewDates.ToHebrewDate(value);
    string changed = shown.Replace($"{day}", $"{day + 1}");
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = changed });
    await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = changed });
    Assert.AreEqual(new DateTime(2026, 10, 21), value);
  }

  [TestMethod]
  public async Task HebrewDatePicker_TypingSomethingThatIsntADate_KeepsTheValueAndShowsInvalid() {
    Model model = new() { Date = new DateTime(2026, 10, 13) };
    EditContext editContext = new(model);
    IRenderedComponent<PixataHebrewDatePicker<DateTime?>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime?>>(p => p
      .AddCascadingValue(editContext)
      .Add(c => c.Value, model.Date)
      .Add(c => c.ValueChanged, (DateTime? v) => model.Date = v)
      .Add(c => c.ValueExpression, () => model.Date));
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "31/02/2026" });
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
    Assert.AreEqual(new DateTime(2026, 10, 13), model.Date);
    Assert.IsTrue(picker.Find(".pixata-blazor-hebrewdatepicker").ClassList.Contains("pixata-blazor-dateinput-invalid"));
    Assert.AreEqual("true", picker.Find("input").GetAttribute("aria-invalid"));
    CollectionAssert.AreEqual(new[] { "31/02/2026 isn't a date that can be chosen" }, editContext.GetValidationMessages(editContext.Field(nameof(Model.Date))).ToArray());
    // The form can't be submitted
    Assert.IsFalse(editContext.Validate());
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "28/02/2026" });
    await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = "28/02/2026" });
    Assert.AreEqual(new DateTime(2026, 2, 28), model.Date);
    Assert.IsFalse(picker.Find(".pixata-blazor-hebrewdatepicker").ClassList.Contains("pixata-blazor-dateinput-invalid"));
    Assert.IsFalse(editContext.GetValidationMessages().Any());
  }

  [TestMethod]
  public async Task HebrewDatePicker_TypingADateThatCantBePicked_ShowsInvalid() {
    DateTime value = new(2026, 10, 13);
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateTime v) => value = v)
      .Add(c => c.MinDate, new DateTime(2026, 1, 1))
      .Add(c => c.DisabledDates, [new DateTime(2026, 10, 20)])
      .Add(c => c.InvalidDateText, "Not {0}"));
    foreach (string text in new[] { "31/12/2025", "20/10/2026" }) {
      await picker.Find("input").InputAsync(new ChangeEventArgs { Value = text });
      await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = text });
      Assert.AreEqual(new DateTime(2026, 10, 13), value, text);
      Assert.IsTrue(picker.Find(".pixata-blazor-hebrewdatepicker").ClassList.Contains("pixata-blazor-dateinput-invalid"), text);
    }
    // Picking a date from the calendar puts things right
    picker.Find(".pixata-blazor-datepicker-button").Click();
    Day(picker, 21).Click();
    Assert.AreEqual(new DateTime(2026, 10, 21), value);
    Assert.IsFalse(picker.Find(".pixata-blazor-hebrewdatepicker").ClassList.Contains("pixata-blazor-dateinput-invalid"));
  }

  [TestMethod]
  public async Task HebrewDatePicker_EmptyingANonNullableDate_KeepsIt() {
    DateTime value = new(2026, 10, 13);
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateTime v) => value = v));
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "" });
    await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = "" });
    Assert.AreEqual(new DateTime(2026, 10, 13), value);
    Assert.AreEqual(PixataHebrewDates.Format(value), picker.Find("input").GetAttribute("value"));
    Assert.IsFalse(picker.Find(".pixata-blazor-hebrewdatepicker").ClassList.Contains("pixata-blazor-dateinput-invalid"));
  }

  [TestMethod]
  public async Task HebrewDatePicker_Down_OpensTheCalendarOnTheDateTyped() {
    DateTime value = new(2026, 10, 13);
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, (DateTime v) => value = v));
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "5/3/2027" });
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowDown" });
    Assert.AreEqual(new DateTime(2027, 3, 5), value);
    Assert.AreEqual("March 2027", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    Assert.IsTrue(Day(picker, 5).ClassList.Contains("pixata-blazor-calendar-selected"));
  }

  [TestMethod]
  public async Task HebrewDatePicker_OpenOnFocus_TypingMovesTheCalendarAndDownMovesTheFocusIntoIt() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.OpenOnFocus, true));
    await picker.Find("input").FocusAsync(new FocusEventArgs());
    Assert.AreEqual("October 2026", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "1/1/2027" });
    Assert.AreEqual("January 2027", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    int focusCalls = _ctx.JSInterop.Invocations.Count(i => i.Identifier.EndsWith("focus", StringComparison.Ordinal));
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowDown" });
    Assert.AreEqual(focusCalls + 1, _ctx.JSInterop.Invocations.Count(i => i.Identifier.EndsWith("focus", StringComparison.Ordinal)));
    Assert.AreEqual("true", picker.Find("input").GetAttribute("aria-expanded"));
  }

  [TestMethod]
  public async Task HebrewDatePicker_Removed_TakesItsMessageOutOfTheForm() {
    Model model = new() { Date = new DateTime(2026, 10, 13) };
    EditContext editContext = new(model);
    IRenderedComponent<PixataHebrewDatePicker<DateTime?>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime?>>(p => p
      .AddCascadingValue(editContext)
      .Add(c => c.Value, model.Date)
      .Add(c => c.ValueChanged, (DateTime? v) => model.Date = v)
      .Add(c => c.ValueExpression, () => model.Date));
    await picker.Find("input").InputAsync(new ChangeEventArgs { Value = "nonsense" });
    await picker.Find("input").ChangeAsync(new ChangeEventArgs { Value = "nonsense" });
    Assert.IsTrue(editContext.GetValidationMessages().Any());
    await _ctx.DisposeComponentsAsync();
    Assert.IsFalse(editContext.GetValidationMessages().Any());
  }

  [TestMethod]
  public async Task HebrewDatePicker_OpenOnFocus_OpensWhenTheTextBoxGetsTheFocus() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.OpenOnFocus, true));
    await picker.Find("input").FocusAsync(new FocusEventArgs());
    Assert.AreEqual("true", picker.Find("input").GetAttribute("aria-expanded"));
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });
    Assert.AreEqual("false", picker.Find("input").GetAttribute("aria-expanded"));
  }

  [TestMethod]
  public async Task HebrewDatePicker_Keyboard_OpensAndClosesTheCalendar() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13)));
    await picker.Find("input").FocusAsync(new FocusEventArgs());
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-calendar").Count);
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowDown", AltKey = true });
    Assert.AreEqual(1, picker.FindAll(".pixata-blazor-calendar").Count);
    await picker.Find("input").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowUp", AltKey = true });
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-calendar").Count);
  }

  [TestMethod]
  public void HebrewDatePicker_Disabled_CannotBeOpened() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime?>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime?>>(p => p
      .Add(c => c.Value, new DateTime(2026, 10, 13))
      .Add(c => c.Enabled, false));
    Assert.IsTrue(picker.Find("input").HasAttribute("disabled"));
    Assert.IsTrue(picker.Find(".pixata-blazor-datepicker-button").HasAttribute("disabled"));
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-dateinput-clear").Count);
    picker.Find("input").Click();
    Assert.AreEqual(0, picker.FindAll(".pixata-blazor-calendar").Count);
  }

  [TestMethod]
  public void HebrewDatePicker_InAnEditForm_ShowsTheInvalidState() {
    Model model = new();
    EditContext editContext = new(model);
    ValidationMessageStore messages = new(editContext);
    IRenderedComponent<PixataHebrewDatePicker<DateTime?>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime?>>(p => p
      .AddCascadingValue(editContext)
      .Add(c => c.Value, model.Date)
      .Add(c => c.ValueChanged, (DateTime? v) => model.Date = v)
      .Add(c => c.ValueExpression, () => model.Date));
    Assert.IsFalse(picker.Find(".pixata-blazor-hebrewdatepicker").ClassList.Contains("pixata-blazor-dateinput-invalid"));
    picker.InvokeAsync(() => {
      messages.Add(editContext.Field(nameof(Model.Date)), "Required");
      editContext.NotifyValidationStateChanged();
    });
    Assert.IsTrue(picker.Find(".pixata-blazor-hebrewdatepicker").ClassList.Contains("pixata-blazor-dateinput-invalid"));
    Assert.AreEqual("true", picker.Find("input").GetAttribute("aria-invalid"));
  }

  [TestMethod]
  public void HebrewDatePicker_HebrewPrimary_ShowsAHebrewMonth() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = HebrewPrimary(new(2026, 9, 14));
    Assert.AreEqual("תשרי 5787", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    Assert.AreEqual("September 2026 / October 2026", picker.Find(".pixata-blazor-hebrewdatepicker-months").TextContent);
    Assert.AreEqual("rtl", picker.Find("table").GetAttribute("dir"));
    Assert.AreEqual("אבגדהוש", string.Concat(picker.FindAll("th").Select(th => th.TextContent)));
    IElement[] days = [.. picker.FindAll("td.pixata-blazor-calendar-td:not(.pixata-blazor-calendar-other-month)")];
    Assert.AreEqual(30, days.Length);
    // Rosh Hashana, on a Shabbos, so at the end of the first week
    Assert.AreEqual("א׳", days[0].QuerySelector(".pixata-blazor-calendar-day-text")!.TextContent);
    Assert.AreEqual("12", days[0].QuerySelector(".pixata-blazor-calendar-secondary")!.TextContent);
    Assert.AreEqual(6, days[0].Index());
    Assert.AreEqual("ג׳", picker.Find(".pixata-blazor-calendar-selected .pixata-blazor-calendar-day-text").TextContent);
  }

  [TestMethod]
  public void HebrewDatePicker_HebrewPrimary_PickingADaySetsTheGregorianValue() {
    DateTime value = new(2026, 9, 14);
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = HebrewPrimary(value, v => value = v);
    picker.FindAll("td.pixata-blazor-calendar-td:not(.pixata-blazor-calendar-other-month)")[9].Click();
    // Yom Kippur
    Assert.AreEqual(new(2026, 9, 21), value);
  }

  [TestMethod]
  public void HebrewDatePicker_HebrewPrimary_NextAndPreviousMoveByHebrewMonths() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = HebrewPrimary(new(2026, 9, 14));
    picker.Find(".pixata-blazor-calendar-nav-prev").Click();
    Assert.AreEqual("אלול 5786", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    for (int i = 0; i < 6; i++) {
      picker.Find(".pixata-blazor-calendar-nav-next").Click();
    }
    Assert.AreEqual("אדר א 5787", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
  }

  [TestMethod]
  public void HebrewDatePicker_HebrewPrimary_GoesUpToTheYearAndDecade() {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = HebrewPrimary(new(2026, 9, 14));
    picker.Find(".pixata-blazor-calendar-title").Click();
    Assert.AreEqual("5787", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    Assert.AreEqual(13, picker.FindAll("td:not(.pixata-blazor-calendar-empty)").Count);
    picker.Find(".pixata-blazor-calendar-title").Click();
    Assert.AreEqual("5780 - 5789", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    picker.FindAll("td:not(.pixata-blazor-calendar-empty)")[6].Click();
    Assert.AreEqual(12, picker.FindAll("td:not(.pixata-blazor-calendar-empty)").Count);
    picker.FindAll("td:not(.pixata-blazor-calendar-empty)")[6].Click();
    Assert.AreEqual("ניסן 5786", picker.Find(".pixata-blazor-calendar-title").TextContent.Trim());
  }

  [TestMethod]
  public void HebrewDatePicker_HebrewPrimary_YearDropdownKeepsTheMonth() {
    // 15 Nissan in a leap year, when it's month 8, and then in one that isn't, when it's 7
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = HebrewPrimary(new(2027, 4, 22), yearDropdown: true);
    Assert.AreEqual("ניסן", picker.Find(".pixata-blazor-calendar-month-name").TextContent.Trim());
    Assert.AreEqual("5787", picker.Find(".pixata-blazor-calendar-year-select").GetAttribute("value"));
    picker.Find(".pixata-blazor-calendar-year-select").Change("5786");
    Assert.AreEqual("ניסן", picker.Find(".pixata-blazor-calendar-month-name").TextContent.Trim());
    Assert.AreEqual("5786", picker.Find(".pixata-blazor-calendar-year-select").GetAttribute("value"));
  }

  [TestMethod]
  public async Task HebrewDatePicker_HebrewPrimary_LeftGoesToTheNextDay() {
    DateTime value = new(2026, 9, 14);
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = HebrewPrimary(value, v => value = v);
    await picker.Find("table").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowLeft" });
    await picker.Find("table").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
    Assert.AreEqual(new(2026, 9, 15), value);
  }

  [TestMethod]
  [DataRow("1583-01-01")]
  [DataRow("2239-09-29")]
  public async Task Calendar_HebrewMonths_CanBeUsedAtTheEndsOfTheRange(string text) {
    DateTime date = DateTime.Parse(text, CultureInfo.InvariantCulture);
    foreach (PixataCalendarView view in Enum.GetValues<PixataCalendarView>()) {
      IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p
        .Add(c => c.Value, date)
        .Add(c => c.HebrewMonths, true)
        .Add(c => c.View, view)
        .Add(c => c.Views, 2)
        .Add(c => c.Min, DateTime.MinValue)
        .Add(c => c.Max, DateTime.MaxValue));
      foreach (string key in new[] { "PageUp", "PageDown", "PageDown", "PageUp", "Home", "End", "ArrowUp", "ArrowDown", "ArrowLeft", "ArrowRight" }) {
        await calendar.FindAll("table")[0].KeyDownAsync(new KeyboardEventArgs { Key = key });
      }
      Assert.AreEqual(2, calendar.FindAll("table").Count);
    }
  }

  [TestMethod]
  public void Calendar_HebrewMonthsChanged_ShowsTheOtherCalendar() {
    IRenderedComponent<PixataCalendar> calendar = _ctx.Render<PixataCalendar>(p => p.Add(c => c.Value, new DateTime(2026, 9, 14)));
    Assert.AreEqual("September 2026", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    calendar.Render(p => p.Add(c => c.HebrewMonths, true));
    Assert.AreEqual("תשרי 5787", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
    calendar.Render(p => p.Add(c => c.HebrewMonths, false));
    Assert.AreEqual("September 2026", calendar.Find(".pixata-blazor-calendar-title").TextContent.Trim());
  }

  private IRenderedComponent<PixataHebrewDatePicker<DateTime>> HebrewPrimary(DateTime value, Action<DateTime>? changed = null, bool yearDropdown = false) {
    IRenderedComponent<PixataHebrewDatePicker<DateTime>> picker = _ctx.Render<PixataHebrewDatePicker<DateTime>>(p => p
      .Add(c => c.Value, value)
      .Add(c => c.ValueChanged, v => changed?.Invoke(v))
      .Add(c => c.GregorianPrimary, false)
      .Add(c => c.ShowSecondaryDates, true)
      .Add(c => c.ShowYearDropdown, yearDropdown));
    picker.Find(".pixata-blazor-datepicker-button").Click();
    return picker;
  }

  [TestMethod]
  public void HebrewDatePicker_OtherTypes_Throw() =>
    Assert.ThrowsExactly<InvalidOperationException>(() => _ctx.Render<PixataHebrewDatePicker<string>>());

  private class Model {
    public DateTime? Date { get; set; }
  }
}
