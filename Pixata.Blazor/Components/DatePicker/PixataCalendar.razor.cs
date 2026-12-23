using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Pixata.Blazor.Components;

/// <summary>
/// A calendar that looks and behaves like Telerik's. It shows a month of days, and the user can go up to a year of months, a
/// decade of years and a century of decades by clicking the title. It can pick a single date or a range, and can show more
/// than one month (or year, decade or century) side by side
/// </summary>
public partial class PixataCalendar : IAsyncDisposable {
  [Inject]
  private IJSRuntime Js { get; set; } = null!;

  /// <summary>
  /// The selected date. Can be two-way bound. Not used when <see cref="SelectionMode"/> is
  /// <see cref="PixataCalendarSelectionMode.Range"/>
  /// </summary>
  [Parameter]
  public DateTime? Value { get; set; }

  [Parameter]
  public EventCallback<DateTime> ValueChanged { get; set; }

  /// <summary>
  /// Whether clicking a cell picks a single date (the default) or one end of a range
  /// </summary>
  [Parameter]
  public PixataCalendarSelectionMode SelectionMode { get; set; } = PixataCalendarSelectionMode.Single;

  /// <summary>
  /// The start of the selected range, when <see cref="SelectionMode"/> is <see cref="PixataCalendarSelectionMode.Range"/>.
  /// Can be two-way bound
  /// </summary>
  [Parameter]
  public DateTime? RangeStart { get; set; }

  /// <summary>
  /// The end of the selected range, when <see cref="SelectionMode"/> is <see cref="PixataCalendarSelectionMode.Range"/>.
  /// Can be two-way bound
  /// </summary>
  [Parameter]
  public DateTime? RangeEnd { get; set; }

  [Parameter]
  public EventCallback<DateTime?> RangeStartChanged { get; set; }

  [Parameter]
  public EventCallback<DateTime?> RangeEndChanged { get; set; }

  /// <summary>
  /// Fires when the user picks either end of the range
  /// </summary>
  [Parameter]
  public EventCallback<PixataCalendarRangeChangeEventArgs> RangeChanged { get; set; }

  /// <summary>
  /// In range mode, whether the next date picked is the end of the range (true) or the start (false). It changes as the user
  /// picks dates, and can be two-way bound
  /// </summary>
  [Parameter]
  public bool SelectingRangeEnd { get; set; }

  [Parameter]
  public EventCallback<bool> SelectingRangeEndChanged { get; set; }

  /// <summary>
  /// In range mode, whether picking an end date before the start swaps them round. When false (the default), it starts a new
  /// range from that date instead
  /// </summary>
  [Parameter]
  public bool AllowReverse { get; set; }

  /// <summary>
  /// How many months (or years, decades or centuries) are shown side by side. Defaults to 1. On a narrow screen, such as a
  /// phone, only the first is shown
  /// </summary>
  [Parameter]
  public int Views { get; set; } = 1;

  /// <summary>
  /// The date the calendar is showing (and has the keyboard focus on). Defaults to the value, or today. Can be two-way bound
  /// </summary>
  [Parameter]
  public DateTime? Date { get; set; }

  [Parameter]
  public EventCallback<DateTime> DateChanged { get; set; }

  /// <summary>
  /// The view being shown. Can be two-way bound
  /// </summary>
  [Parameter]
  public PixataCalendarView View { get; set; } = PixataCalendarView.Month;

  [Parameter]
  public EventCallback<PixataCalendarView> ViewChanged { get; set; }

  /// <summary>
  /// The most detailed view, in which clicking a cell selects it. Defaults to <see cref="PixataCalendarView.Month"/>, so
  /// the user picks a day. Set it to <see cref="PixataCalendarView.Year"/> to pick a month
  /// </summary>
  [Parameter]
  public PixataCalendarView BottomView { get; set; } = PixataCalendarView.Month;

  /// <summary>
  /// The least detailed view the user can go up to. Defaults to <see cref="PixataCalendarView.Century"/>
  /// </summary>
  [Parameter]
  public PixataCalendarView TopView { get; set; } = PixataCalendarView.Century;

  [Parameter]
  public DateTime Min { get; set; } = new(1900, 1, 1);

  [Parameter]
  public DateTime Max { get; set; } = new(2099, 12, 31);

  /// <summary>
  /// Dates the user can't pick
  /// </summary>
  [Parameter]
  public List<DateTime>? DisabledDates { get; set; }

  /// <summary>
  /// Called for each day shown in the month view, to shade it, give it a tooltip or put a second line of text under its
  /// number. Return null to show the day as usual. See <see cref="PixataCalendarDayInfo"/>
  /// </summary>
  [Parameter]
  public Func<DateTime, PixataCalendarDayInfo?>? DayInfo { get; set; }

  /// <summary>
  /// Shows Hebrew months, years and decades instead of Gregorian ones, with the days in Hebrew letters and the weeks running
  /// right to left from Sunday. The dates are still <see cref="DateTime"/>s, and are kept inside the range the Hebrew calendar
  /// supports (see <see cref="PixataHebrewDates"/>). Defaults to false
  /// </summary>
  [Parameter]
  public bool HebrewMonths { get; set; }

  /// <summary>
  /// Shows the ISO-8601 week number at the start of each week
  /// </summary>
  [Parameter]
  public bool ShowWeekNumbers { get; set; }

  /// <summary>
  /// Shows the days from the previous and next months that fill the first and last weeks. Defaults to true. They are never
  /// shown when there is more than one view, so no date appears twice
  /// </summary>
  [Parameter]
  public bool ShowOtherMonthDays { get; set; } = true;

  /// <summary>
  /// In the month view, shows the month's name and a list of years in the header, in place of the title, so the year can be
  /// changed in one step, as in the header of Pixata.Blazor.TelerikComponents' <c>TelerikHebrewDatePicker</c>. Choosing a
  /// year stays on the same month. The years run from <see cref="Min"/> to <see cref="Max"/>, and the month's name still goes
  /// up to the year view. Only used when <see cref="Views"/> is 1. Defaults to false
  /// </summary>
  [Parameter]
  public bool ShowYearDropdown { get; set; }

  /// <summary>
  /// Where the Today button goes: in the header between the previous and next buttons (the default), in a footer under the
  /// days, or nowhere
  /// </summary>
  [Parameter]
  public PixataCalendarTodayPosition TodayPosition { get; set; } = PixataCalendarTodayPosition.Header;

  [Parameter]
  public string? Class { get; set; }

  [Parameter]
  public string? Id { get; set; }

  /// <summary>
  /// Fires when the user presses Escape, so a date picker can close its popup
  /// </summary>
  [Parameter]
  public EventCallback OnEscape { get; set; }

  private ElementReference _viewsElement;
  private ElementReference[] _tables = new ElementReference[1];
  private IJSObjectReference? _module;
  private DateTime _focused = DateTime.Today;
  // The start of the period shown in the first view
  private DateTime _anchor = DateTime.Today;
  private PixataCalendarView _view = PixataCalendarView.Month;
  private DateTime? _lastDateParameter;
  private bool _initialised;
  private PixataCalendarView? _lastViewParameter;
  private bool _lastHebrewMonthsParameter;
  private bool? _lastSelectingRangeEndParameter;
  private bool _selectingEnd;
  private bool _tableHasFocus;
  private bool _disposed;

  private static DateTimeFormatInfo Info =>
    CultureInfo.CurrentCulture.DateTimeFormat;

  private bool IsRange =>
    SelectionMode == PixataCalendarSelectionMode.Range;

  protected override void OnParametersSet() {
    Views = Math.Max(1, Views);
    if (_tables.Length != Views) {
      _tables = new ElementReference[Views];
    }
    bool viewChanged = View != _lastViewParameter;
    if (viewChanged) {
      _lastViewParameter = View;
      _view = (PixataCalendarView)Math.Clamp((int)View, (int)BottomView, (int)TopView);
    }
    // The period shown starts on a different date in the other calendar
    bool calendarChanged = HebrewMonths != _lastHebrewMonthsParameter;
    _lastHebrewMonthsParameter = HebrewMonths;
    if (!_initialised || Date != _lastDateParameter) {
      _initialised = true;
      _lastDateParameter = Date;
      _focused = Clamp((Date ?? (IsRange ? RangeStart : Value) ?? DateTime.Today).Date);
      _anchor = PeriodStart(_focused);
    } else if (viewChanged || calendarChanged) {
      _focused = Clamp(_focused);
      _anchor = PeriodStart(_focused);
    }
    if (SelectingRangeEnd != _lastSelectingRangeEndParameter) {
      _lastSelectingRangeEndParameter = SelectingRangeEnd;
      _selectingEnd = SelectingRangeEnd;
    }
  }

  protected override async Task OnAfterRenderAsync(bool firstRender) {
    if (firstRender) {
      try {
        IJSObjectReference module = await Js.InvokeAsync<IJSObjectReference>("import", PixataBlazorScript.Path);
        // The calendar can be removed (eg the date picker's popup closed) while the module is being imported
        if (_disposed) {
          await module.DisposeAsync();
          return;
        }
        _module = module;
        await _module.InvokeVoidAsync("preventNavigationKeys", _viewsElement);
      } catch (JSException) {
        // The calendar has gone from the page
      } catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException) {
        // The page has gone
      }
    }
  }

  /// <summary>
  /// Moves the keyboard focus into the calendar, on the focused date
  /// </summary>
  public async ValueTask FocusAsync() {
    // Not once the calendar has gone from the page, as it has if the page's handler for the date just picked removed it
    if (_disposed) {
      return;
    }
    try {
      await _tables[FocusedViewIndex].FocusAsync();
    } catch (JSException) {
      // The calendar has gone from the page
    }
  }

  /// <summary>
  /// Shows the given date in the given view
  /// </summary>
  public async Task NavigateTo(DateTime date, PixataCalendarView view) {
    _view = (PixataCalendarView)Math.Clamp((int)view, (int)BottomView, (int)TopView);
    _anchor = PeriodStart(Clamp(date.Date));
    await SetFocused(date);
    await ViewChanged.InvokeAsync(_view);
  }

  private DateTime Clamp(DateTime date) =>
    date < FirstDate ? FirstDate : date > LastDate ? LastDate : date;

  private async Task SetFocused(DateTime date) {
    DateTime clamped = Clamp(date.Date);
    // The views move along when the focus goes past either end of them
    if (clamped < _anchor) {
      _anchor = PeriodStart(clamped);
    } else if (clamped > PeriodEnd(Next(_anchor, Views - 1))) {
      _anchor = Next(PeriodStart(clamped), 1 - Views);
    }
    if (clamped != _focused) {
      _focused = clamped;
      await DateChanged.InvokeAsync(_focused);
    }
  }

  // ---------- The Gregorian or Hebrew calendar ----------

  private static readonly (string Name, string Text)[] HebrewDayHeaders =
    [("ראשון", "א"), ("שני", "ב"), ("שלישי", "ג"), ("רביעי", "ד"), ("חמישי", "ה"), ("שישי", "ו"), ("שבת", "ש")];

  // Min and Max, inside the range the calendar supports
  private DateTime FirstDate =>
    HebrewMonths && Min < PixataHebrewDates.MinSupportedDate ? PixataHebrewDates.MinSupportedDate : Min.Date;

  private DateTime LastDate =>
    HebrewMonths && Max > PixataHebrewDates.MaxSupportedDate ? PixataHebrewDates.MaxSupportedDate : Max.Date;

  private (int Year, int Month, int Day) Parts(DateTime date) =>
    HebrewMonths ? PixataHebrewDates.ToNearestHebrewDate(date) : (date.Year, date.Month, date.Day);

  private int YearOf(DateTime date) =>
    Parts(date).Year;

  // The first year of a decade or century can be 0, which isn't a year, so it's taken as 1. A day past the end of the month is
  // taken as the last one
  private DateTime DateOf(int year, int month, int day) {
    if (HebrewMonths) {
      return PixataHebrewDates.FromHebrewDate(year, month, day);
    }
    year = Math.Max(year, 1);
    return new(year, month, Math.Min(day, DateTime.DaysInMonth(year, month)));
  }

  private DateTime AddMonths(DateTime date, int months) =>
    HebrewMonths ? PixataHebrewDates.AddMonths(date, months) : date.AddMonths(months);

  private DateTime AddYears(DateTime date, int years) =>
    HebrewMonths ? PixataHebrewDates.WithYear(date, YearOf(date) + years) : date.AddYears(years);

  // The same day and month in another year
  private DateTime WithYear(DateTime date, int year) =>
    HebrewMonths ? PixataHebrewDates.WithYear(date, year) : DateOf(year, date.Month, date.Day);

  private int MonthsInYear(int year) =>
    HebrewMonths ? PixataHebrewDates.MonthsInYear(year) : 12;

  private string MonthName(DateTime date) {
    (int year, int month, _) = Parts(date);
    return HebrewMonths ? PixataHebrewDates.MonthName(year, month) : Info.GetMonthName(month);
  }

  private DayOfWeek FirstDayOfWeek =>
    HebrewMonths ? DayOfWeek.Sunday : Info.FirstDayOfWeek;

  // Only the month view's title has Hebrew in it, as the others are just years
  private string? TitleDirection =>
    HebrewMonths && _view == PixataCalendarView.Month ? "rtl" : null;

  private string? TitleLanguage =>
    HebrewMonths && _view == PixataCalendarView.Month ? "he" : null;

  // ---------- What each view shows ----------

  private string Title =>
    Views == 1 ? PeriodTitle(_anchor) : _view switch {
      PixataCalendarView.Month => $"{PeriodTitle(_anchor)} - {PeriodTitle(Next(_anchor, Views - 1))}",
      PixataCalendarView.Year => $"{YearOf(_anchor)} - {YearOf(Next(_anchor, Views - 1))}",
      _ => $"{YearOf(PeriodStart(_anchor))} - {YearOf(PeriodEnd(Next(_anchor, Views - 1)))}"
    };

  private string PeriodTitle(DateTime date) => _view switch {
    PixataCalendarView.Month when HebrewMonths => $"{MonthName(date)} {YearOf(date)}",
    PixataCalendarView.Month => date.ToString(Info.YearMonthPattern, CultureInfo.CurrentCulture),
    PixataCalendarView.Year => YearOf(date).ToString(CultureInfo.CurrentCulture),
    PixataCalendarView.Decade => $"{DecadeStart(YearOf(date))} - {DecadeStart(YearOf(date)) + 9}",
    _ => $"{CenturyStart(YearOf(date))} - {CenturyStart(YearOf(date)) + 90}"
  };

  private bool YearDropdownShown =>
    ShowYearDropdown && _view == PixataCalendarView.Month && Views == 1;

  private string TitleTooltip => _view switch {
    PixataCalendarView.Month => "Choose a month",
    PixataCalendarView.Year => "Choose a year",
    _ => "Choose a decade"
  };

  private static int DecadeStart(int year) =>
    year / 10 * 10;

  private static int CenturyStart(int year) =>
    year / 100 * 100;

  // The view the focused date is in, which is the one the keyboard focus goes to
  private int FocusedViewIndex =>
    Enumerable.Range(0, Views).FirstOrDefault(i => _focused <= PeriodEnd(Next(_anchor, i)));

  // The cell a date falls in, in the current view: the day, or the first day of the month, year or decade
  private DateTime CellDate(DateTime date) => _view switch {
    PixataCalendarView.Month => date.Date,
    PixataCalendarView.Year => DateOf(YearOf(date), Parts(date).Month, 1),
    PixataCalendarView.Decade => DateOf(YearOf(date), 1, 1),
    _ => DateOf(DecadeStart(YearOf(date)), 1, 1)
  };

  private record Cell(DateTime Date, string Text, string Title, bool OtherPeriod, bool Disabled, bool Weekend) {
    public PixataCalendarDayInfo? Info { get; init; }
    public bool Selected { get; init; }
    public bool Today { get; init; }
    public bool Focused { get; init; }
    public bool RangeStart { get; init; }
    public bool RangeEnd { get; init; }
    public bool InRange { get; init; }
  }

  // Works out whether a cell is selected, focused, or part of the range
  private Cell Mark(Cell cell) {
    DateTime? start = RangeStart is DateTime s ? CellDate(s) : null;
    DateTime? end = RangeEnd is DateTime e ? CellDate(e) : null;
    bool rangeStart = IsRange && _view == BottomView && cell.Date == start;
    bool rangeEnd = IsRange && _view == BottomView && cell.Date == end;
    return cell with {
      Selected = IsRange ? rangeStart || rangeEnd : Value is DateTime v && CellDate(v) == cell.Date,
      Focused = CellDate(_focused) == cell.Date,
      RangeStart = rangeStart,
      RangeEnd = rangeEnd,
      InRange = IsRange && _view == BottomView && start is not null && end is not null && cell.Date > start && cell.Date < end
    };
  }

  // Six weeks, starting on the culture's first day of the week (or Sunday, for Hebrew months), so the calendar is always the same height
  private List<List<Cell?>> MonthRows(DateTime period) {
    (int year, int month, _) = Parts(period);
    DateTime first = DateOf(year, month, 1);
    int offset = ((int)first.DayOfWeek - (int)FirstDayOfWeek + 7) % 7;
    DateTime start = first.AddDays(-offset);
    bool showOther = ShowOtherMonthDays && Views == 1;
    List<List<Cell?>> rows = [];
    for (int week = 0; week < 6; week++) {
      List<Cell?> row = [];
      for (int day = 0; day < 7; day++) {
        DateTime date = start.AddDays(week * 7 + day);
        bool other = Parts(date).Month != month;
        row.Add(other && !showOther
          ? null
          : Mark(new(date, DayText(date), DayTitle(date), other, IsDisabled(date),
                     date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) { Today = date == DateTime.Today, Info = DayInfo?.Invoke(date) }));
      }
      rows.Add(row);
    }
    return rows;
  }

  private string DayText(DateTime date) =>
    HebrewMonths ? PixataHebrewDates.DayInLetters(date) : date.Day.ToString(CultureInfo.CurrentCulture);

  // The left-to-right mark stops the Gregorian date being laid out right to left after the Hebrew one
  private string DayTitle(DateTime date) {
    string gregorian = date.ToString("D", CultureInfo.CurrentCulture);
    return HebrewMonths ? $"{PixataHebrewDates.Format(date)}\n\u200E{gregorian}" : gregorian;
  }

  private IEnumerable<(string Name, string Text)> DayHeaders =>
    HebrewMonths
      ? HebrewDayHeaders
      : Enumerable.Range(0, 7).Select(i => Info.DayNames[((int)Info.FirstDayOfWeek + i) % 7]).Select(name => (name, name[..1]));

  private static string WeekNumber(List<Cell?> row) {
    // The week number comes from the Thursday, as ISO-8601 weeks do. A row with no days in it (which happens when the days
    // from the months either side aren't shown) has no week number
    int index = row.FindIndex(c => c is not null);
    if (index < 0) {
      return "";
    }
    DateTime anyDay = row[index]!.Date.AddDays(-index);
    return ISOWeek.GetWeekOfYear(anyDay.AddDays(DayOfWeek.Thursday - anyDay.DayOfWeek)).ToString(CultureInfo.CurrentCulture);
  }

  // The months of the year (13 in a Hebrew leap year), or ten years or decades, in rows of four, with at least three rows
  private List<List<Cell?>> GridRows(DateTime period) {
    int periodYear = YearOf(period);
    List<Cell?> cells = _view switch {
      PixataCalendarView.Year => [.. Enumerable.Range(1, MonthsInYear(periodYear)).Select(m => MonthCell(periodYear, m))],
      PixataCalendarView.Decade => [.. Enumerable.Range(DecadeStart(periodYear), 10).Select(y => YearsCell(y, 1))],
      _ => [.. Enumerable.Range(0, 10).Select(i => YearsCell(CenturyStart(periodYear) + i * 10, 10))]
    };
    while (cells.Count < 12 || cells.Count % 4 != 0) {
      cells.Add(null);
    }
    return [.. cells.Chunk(4).Select(c => c.ToList())];
  }

  private Cell MonthCell(int year, int month) {
    DateTime first = DateOf(year, month, 1);
    string text = HebrewMonths ? MonthName(first) : Info.GetAbbreviatedMonthName(month);
    string title = HebrewMonths ? $"{text} {year}" : first.ToString("Y", CultureInfo.CurrentCulture);
    return Mark(new(first, text, title, false, first > LastDate || DateOf(year, month, 31) < FirstDate, false));
  }

  // A year, or a decade. Null for one that is wholly outside the range the Hebrew calendar supports, as it has no dates
  private Cell? YearsCell(int year, int years) {
    int lastYear = year + years - 1;
    if (HebrewMonths && (lastYear < YearOf(PixataHebrewDates.MinSupportedDate) || year > YearOf(PixataHebrewDates.MaxSupportedDate))) {
      return null;
    }
    string text = year.ToString(CultureInfo.CurrentCulture);
    return Mark(new(DateOf(year, 1, 1), text, years == 1 ? text : $"{year} - {lastYear}", false, year > YearOf(LastDate) || lastYear < YearOf(FirstDate), false));
  }

  private bool IsDisabled(DateTime date) =>
    date < FirstDate || date > LastDate || DisabledDates?.Any(d => d.Date == date) == true;

  private bool CanGoBack =>
    _anchor > FirstDate;

  private bool CanGoForward =>
    PeriodEnd(Next(_anchor, Views - 1)) < LastDate;

  private bool TodayAvailable =>
    !IsDisabled(DateTime.Today);

  private DateTime PeriodStart(DateTime date) => _view switch {
    PixataCalendarView.Month => DateOf(YearOf(date), Parts(date).Month, 1),
    PixataCalendarView.Year => DateOf(YearOf(date), 1, 1),
    PixataCalendarView.Decade => DateOf(DecadeStart(YearOf(date)), 1, 1),
    _ => DateOf(CenturyStart(YearOf(date)), 1, 1)
  };

  private DateTime PeriodEnd(DateTime date) =>
    Next(PeriodStart(date), 1).AddDays(-1);

  private DateTime Next(DateTime date, int periods) => _view switch {
    PixataCalendarView.Month => AddMonths(date, periods),
    PixataCalendarView.Year => AddYears(date, periods),
    PixataCalendarView.Decade => AddYears(date, 10 * periods),
    _ => AddYears(date, 100 * periods)
  };

  // ---------- What the user does ----------

  private async Task GoUp() {
    if (_view < TopView) {
      _view++;
      _anchor = PeriodStart(_focused);
      await ViewChanged.InvokeAsync(_view);
    }
  }

  // The year list keeps the month and day, unless the month is outside Min and Max in that year, when it goes to the
  // nearest date allowed
  private async Task ChangeYear(ChangeEventArgs e) {
    if (!int.TryParse(e.Value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int year) || year < 1 || year > 9999) {
      return;
    }
    DateTime date = Clamp(WithYear(_focused, year));
    _anchor = PeriodStart(date);
    await SetFocused(date);
  }

  // The previous and next buttons, and Page Up and Down, move all the views along by one period
  private async Task Navigate(int periods) {
    _anchor = Next(_anchor, periods);
    await SetFocused(Next(_focused, periods));
  }

  private async Task GoToToday() {
    _view = BottomView;
    _anchor = PeriodStart(Clamp(DateTime.Today));
    await SetFocused(DateTime.Today);
    // In range mode, Today only shows today, as it can't know which end of the range to set
    if (TodayAvailable && BottomView == PixataCalendarView.Month && !IsRange) {
      await Select(DateTime.Today);
    }
  }

  private async Task CellClicked(Cell cell) {
    if (cell.Disabled) {
      return;
    }
    if (_view == BottomView) {
      await SetFocused(cell.Date);
      await Select(cell.Date);
    } else {
      // Going down keeps the day and month where possible, so going from October to the year view and back stays in October
      (int year, int month, _) = Parts(cell.Date);
      DateTime date = _view switch {
        PixataCalendarView.Year => DateOf(year, month, Parts(_focused).Day),
        PixataCalendarView.Decade => WithYear(_focused, year),
        _ => WithYear(_focused, DecadeStart(year) + YearOf(_focused) % 10)
      };
      _view--;
      _anchor = PeriodStart(Clamp(date));
      await SetFocused(date);
      await ViewChanged.InvokeAsync(_view);
    }
  }

  private async Task Select(DateTime date) {
    if (IsRange) {
      await SelectRangePart(date);
      return;
    }
    Value = date;
    await ValueChanged.InvokeAsync(date);
  }

  // The first date picked is the start, and the second the end. Picking a new start keeps the end if it's still after it.
  // An end before the start either swaps them (with AllowReverse) or starts again from there
  private async Task SelectRangePart(DateTime date) {
    DateTime? start = RangeStart?.Date;
    DateTime? end = RangeEnd?.Date;
    if (!_selectingEnd || start is null) {
      start = date;
      if (end < date) {
        end = null;
      }
      _selectingEnd = true;
    } else if (date < start) {
      if (AllowReverse) {
        (start, end) = (date, start);
        _selectingEnd = false;
      } else {
        (start, end) = (date, null);
      }
    } else {
      end = date;
      _selectingEnd = false;
    }
    bool startChanged = start != RangeStart;
    bool endChanged = end != RangeEnd;
    RangeStart = start;
    RangeEnd = end;
    await SelectingRangeEndChanged.InvokeAsync(_selectingEnd);
    if (startChanged) {
      await RangeStartChanged.InvokeAsync(start);
    }
    if (endChanged) {
      await RangeEndChanged.InvokeAsync(end);
    }
    await RangeChanged.InvokeAsync(new(start, end));
  }

  // Keyboard navigation as in Telerik's calendar. The arrows move by one cell or one row, Page Up and Down by one period,
  // Home and End to the start and end of the period, Ctrl+Up goes up a view, and Enter or Space selects (or goes down a view)
  private async Task OnKeyDown(KeyboardEventArgs e) {
    // The next day is to the left when the weeks run right to left
    int across = HebrewMonths ? -1 : 1;
    int down = _view == PixataCalendarView.Month ? 7 : 4;
    switch (e.Key) {
      case "ArrowUp" when e.CtrlKey:
        await GoUp();
        return;
      case "ArrowDown" when e.CtrlKey:
      case "Enter" or " ": {
        DateTime focusedPeriod = PeriodStart(_focused);
        Cell? cell = (_view == PixataCalendarView.Month ? MonthRows(focusedPeriod) : GridRows(focusedPeriod)).SelectMany(r => r).FirstOrDefault(c => c?.Focused == true);
        if (cell is not null && !(e.CtrlKey && _view == BottomView)) {
          await CellClicked(cell);
        }
        return;
      }
      case "Escape":
        await OnEscape.InvokeAsync();
        return;
      case "ArrowLeft":
        await Move(-across);
        return;
      case "ArrowRight":
        await Move(across);
        return;
      case "ArrowUp":
        await Move(-down);
        return;
      case "ArrowDown":
        await Move(down);
        return;
      case "PageUp":
        await Navigate(-1);
        return;
      case "PageDown":
        await Navigate(1);
        return;
      case "Home":
        await SetFocused(_view == PixataCalendarView.Month ? PeriodStart(_focused) : MoveCells(PeriodStart(_focused), 0));
        return;
      case "End":
        await SetFocused(_view == PixataCalendarView.Month ? PeriodEnd(_focused) : MoveCells(PeriodStart(_focused), _view == PixataCalendarView.Year ? MonthsInYear(YearOf(_focused)) - 1 : 9));
        return;
    }
  }

  private async Task Move(int cells) =>
    await SetFocused(MoveCells(_focused, cells));

  private DateTime MoveCells(DateTime date, int cells) => _view switch {
    PixataCalendarView.Month => date.AddDays(cells),
    PixataCalendarView.Year => AddMonths(date, cells),
    PixataCalendarView.Decade => AddYears(date, cells),
    _ => AddYears(date, 10 * cells)
  };

  private string CellClass(Cell cell) =>
    DatePickerCss.Join("pixata-blazor-calendar-td",
      cell.Selected ? "pixata-blazor-calendar-selected" : null,
      cell.RangeStart ? "pixata-blazor-calendar-range-start" : null,
      cell.RangeEnd ? "pixata-blazor-calendar-range-end" : null,
      cell.InRange ? "pixata-blazor-calendar-range-middle" : null,
      cell.Today ? "pixata-blazor-calendar-today" : null,
      cell.OtherPeriod ? "pixata-blazor-calendar-other-month" : null,
      cell.Weekend ? "pixata-blazor-calendar-weekend" : null,
      cell.Disabled ? "pixata-blazor-calendar-disabled" : null,
      cell.Focused && _tableHasFocus ? "pixata-blazor-calendar-focus" : null,
      string.IsNullOrWhiteSpace(cell.Info?.BackgroundColour) ? null : "pixata-blazor-calendar-shaded",
      cell.Info?.Class);

  private static string? CellStyle(Cell cell) =>
    string.IsNullOrWhiteSpace(cell.Info?.BackgroundColour) ? null : $"--pixata-blazor-calendar-day-bg: {cell.Info!.BackgroundColour};";

  public async ValueTask DisposeAsync() {
    _disposed = true;
    if (_module is not null) {
      try {
        await _module.InvokeVoidAsync("allowNavigationKeys", _viewsElement);
        await _module.DisposeAsync();
      } catch (JSException) {
        // The calendar has already gone
      } catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or ObjectDisposedException) {
        // The circuit has gone
      }
    }
    GC.SuppressFinalize(this);
  }
}
