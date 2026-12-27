# Date picker, date range picker, time picker, Hebrew date picker, date input and calendar

>Part of [Pixata.Blazor](Readme.md)

`PixataDatePicker`, `PixataDateRangePicker`, `PixataTimePicker`, `PixataHebrewDatePicker`, `PixataDateInput` and `PixataCalendar` are a date picker (an input with a calendar popup), a date range picker (start and end inputs with a calendar popup that picks both), a time picker (an input with a list of times), a date picker that shows Hebrew dates and shades Shabbos, Yom Tov and bank holidays, a date input on its own, and a calendar on its own. They render on the client or the server, so they can be used in WASM as well as Blazor Server apps. The [date picker sample page](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor.Sample/Pages/PixataDatePickerSample.razor), [date range picker sample page](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor.Sample/Pages/PixataDateRangePickerSample.razor) [time picker sample page](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor.Sample/Pages/PixataTimePickerSample.razor) and [Hebrew date picker sample page](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor.Sample/Pages/PixataHebrewDatePickerSample.razor) show each one.

They are in the `Pixata.Blazor.Components` namespace, and need [the stylesheet](Readme.Styling.md). They use a small JavaScript module (`_content/Pixata.Blazor/pixata-blazor.js`), which they load themselves, so there's nothing to add to your page.

```razor
<PixataDatePicker @bind-Value="_order.Due" Min="DateTime.Today" />

<PixataDateRangePicker @bind-StartValue="_booking.From" @bind-EndValue="_booking.To" />

<PixataTimePicker @bind-Value="_settings.DayStarts" Format="HH:mm" />

<PixataHebrewDatePicker @bind-Value="_booking.Date" ShowSecondaryDates="true" IncludeShabbosOrYomTov="true" />

<PixataDateInput @bind-Value="_dateOfBirth" Format="dd/MM/yyyy" />

<PixataCalendar @bind-Value="_holiday" ShowWeekNumbers="true" />
```

## Date formats

The date picker and the date range picker show dates as `10 April 2026`, as `10/04/2026` could be 10th April or 4th October. To show them differently, set `Format` to one of the formats in `PixataDateFormats`...

```razor
<PixataDatePicker @bind-Value="_order.Due" Format="@PixataDateFormats.DayMonthYear" />

<PixataDateRangePicker @bind-StartValue="_from" @bind-EndValue="_to" Format="@PixataDateFormats.MonthDayShortYear" />
```

| Format | Shows | 10th April 2026 |
| --- | --- | --- |
| `PixataDateFormats.Long` (the default) | The month's name, in the culture's language | `10 April 2026` |
| `PixataDateFormats.Medium` | The month's short name | `10 Apr 2026` |
| `PixataDateFormats.MediumShortYear` | The month's short name and a two-digit year | `10 Apr '26` |
| `PixataDateFormats.DayMonthYear` | DD/MM/YYYY | `10/04/2026` |
| `PixataDateFormats.DayMonthShortYear` | DD/MM/YY | `10/04/26` |
| `PixataDateFormats.MonthDayYear` | MM/DD/YYYY | `04/10/2026` |
| `PixataDateFormats.MonthDayShortYear` | MM/DD/YY | `04/10/26` |

These look the same whatever the culture, apart from the language of the month's name. `PixataDateFormats.All` lists them, for giving the user a choice.

`Format` takes any other .NET date format too, such as `ddd d MMM yyyy`, or `d` for the culture's short date. In your own formats, .NET replaces a `/` with the culture's separator (a dot in German, say), so quote it (`dd'/'MM'/'yyyy`) to always have a slash.

`PixataDateInput` on its own takes the same formats, but defaults to `d`, the culture's short date.

## Typing a date

The date input (and the input in the date picker) works a part at a time. Clicking in the input selects the part (day, month, year and so on) under the mouse, and then...

- Typing digits fills in the selected part. It moves on to the next part when another digit couldn't follow, so typing 3 in the day waits for a second digit (it could be 30 or 31), but typing 4 moves on to the month. Turn this off with `AutoSwitchParts="false"`
- A digit that would make an impossible date is ignored, so with a day of 31, the month can't be set to November
- Typing a separator, such as `/`, moves to the next part, so you can type `1/2/2026`. A separator typed just after a part has filled and moved on by itself is ignored, so `01/10/2026` works too
- For a month shown by name (`MMM` or `MMMM`), typing letters picks the month. Typing the same letter again moves through the months starting with it, so J, J, J gives January, June and then July
- Up and Down change the selected part. On a complete date, they work like adding a day, month or year, so the 31st plus a day is the 1st of the next month, and 31st January plus a month is 28th February. On an empty part, they start from today
- Left and Right (and Home and End) move between the parts
- Backspace and Delete clear the selected part. An empty part shows its format, such as `MMM`
- Pasting a whole date works, as long as it's in the input's format or one the culture recognises

The value only changes when the input holds a complete date between `Min` and `Max`. Until then, the input is shown as invalid (with a red border). A nullable value becomes `null` while the date is incomplete.

A two-digit year (`yy`) is in the 2000s up to `TwoDigitYearMax` (68 by default), and in the 1900s above it.

On a phone, the input asks for a numeric keyboard when the format only has numbers in it. The pickers' default format has the month's name in it, so they ask for the full keyboard, although the month can be typed as a number too. Set `InputMode="numeric"` to change that.

## Parameters

These apply to both `PixataDateInput` and `PixataDatePicker`. `TValue` can be `DateTime`, `DateOnly`, or a nullable version of either.

| Parameter | Type | What it does |
| --- | --- | --- |
| `Value` | `TValue` | The date. Can be two-way bound |
| `Format` | `string` | How the date is shown, as one of `PixataDateFormats` or any .NET date format. Defaults to `PixataDateFormats.Long` (`10 April 2026`) in `PixataDatePicker`, and `d` (the culture's short date) in `PixataDateInput`. See [date formats](#date-formats) |
| `Min`, `Max` | `DateTime` | The range allowed. Default to 1st January 1900 and 31st December 2099 |
| `Placeholder` | `string` | Shown when the value is null and the input doesn't have focus |
| `ShowClearButton` | `bool` | Shows an x that clears the value. Only for nullable types |
| `Enabled`, `ReadOnly` | `bool` | As you'd expect |
| `AutoSwitchParts` | `bool` | Whether the selection moves on once a part is complete. Defaults to true |
| `TwoDigitYearMax` | `int` | See above. Defaults to 68 |
| `Size` | `string` | `sm`, `md` (the default) or `lg`. See `PixataThemeConstants.Size` |
| `Width`, `Class`, `Id`, `TabIndex`, `InputMode` | | Passed to the component's elements |
| `OnChange` | `EventCallback<object?>` | Fires when the user has finished changing the value: when they press Enter, leave the input, or pick a date from the calendar. Unlike `ValueChanged`, it doesn't fire on every key |
| `OnBlur` | `EventCallback` | Fires when the input loses focus |

The date picker also has...

| Parameter | Type | What it does |
| --- | --- | --- |
| `View`, `BottomView` | `PixataCalendarView` | The view the calendar opens in, and the most detailed one. Set `BottomView` to `Year` to pick a month |
| `DisabledDates` | `List<DateTime>` | Dates the user can't pick from the calendar |
| `DayInfo` | `Func<DateTime, PixataCalendarDayInfo?>` | Shades days, gives them tooltips or puts a second line of text under them. See [shading days](#shading-days) |
| `ShowWeekNumbers`, `ShowOtherMonthDays` | `bool` | Passed to the calendar |
| `ShowYearDropdown` | `bool` | Shows the month's name and a list of years in the calendar's header, so the year can be changed in one step. See [the calendar's header and footer](#the-calendars-header-and-footer). Defaults to false |
| `TodayPosition` | `PixataCalendarTodayPosition` | Where the calendar's Today button goes: `Header` (the default), `Footer` or `None`. See [the calendar's header and footer](#the-calendars-header-and-footer) |
| `OpenOnFocus` | `bool` | Opens the calendar when the input gets the focus, as well as from the button. Defaults to false |
| `PopupClass` | `string` | A CSS class for the popup |
| `OnOpen`, `OnClose` | `EventCallback` | Fire when the calendar opens and closes |
| `ShowTime` | `bool` | Lets the user pick a time as well. See below. Defaults to false |
| `TimeStep` | `int` | With `ShowTime`, the gap in minutes between the times in the minutes list. Defaults to 1 |
| `SetText`, `CancelText` | `string` | With `ShowTime`, the text of the popup's buttons, for translating. Default to "Set" and "Cancel" |
| `HoursText`, `MinutesText`, `SecondsText`, `AmPmText` | `string` | With `ShowTime`, the accessible names of the time lists, for translating |

and `Open()` and `Close()` methods. Both components have `FocusAsync()`.

The calendar opens from the button, or with Alt+Down in the input. It closes when a date is picked, on Escape or Alt+Up, or when the user clicks somewhere else.

With `OpenOnFocus="true"`, the calendar also opens when the input gets the focus, whether from a click or from Tab. The focus stays in the input, so the user can still type the date, and Alt+Down moves it into the calendar. Tab closes the calendar and goes on to the next field, as it does whenever the calendar is open and the focus is in the input. It's positioned with fixed positioning, so it isn't cut off by a container with hidden overflow (such as a grid cell), and it stays inside the window.

### Date and time

`ShowTime="true"` lets the user pick a time as well as a date...

```razor
<PixataDatePicker @bind-Value="_appointment" ShowTime="true" TimeStep="15" />
```

The format then defaults to the date followed by the culture's short time, such as `13 October 2026 14:30` in the UK, unless you set `Format`. The formats in `PixataDateFormats` don't have a time, so add one, as in `Format="@($"{PixataDateFormats.DayMonthYear} HH:mm")"`. The popup has lists of hours and minutes next to the calendar, plus seconds if the format has them, and AM and PM if it uses a 12-hour clock. Picking a day keeps the time, and nothing changes until the user clicks Set. Cancel, Escape or clicking elsewhere closes the popup without changing the value. `Min` and `Max` include the time, so a time outside them is brought back to the nearest one allowed.

The time can also be typed into the input, as with the date, whatever the `TimeStep`.

`ShowTime` only works with `DateTime` and `DateTime?` values. Using it with a `DateOnly` throws an `InvalidOperationException`, as a `DateOnly` has nowhere to keep the time.

Without `ShowTime`, picking a day from the calendar sets the value to that day at midnight, as it always has, even if the value had a time.

### Shading days

`DayInfo` is a function that the calendar calls for each day it shows. It returns a `PixataCalendarDayInfo` to shade the day, give it a tooltip or put a second line of text under its number, or null to show the day as usual. The day can still be picked; use `DisabledDates` for days that can't...

```razor
<PixataDatePicker @bind-Value="_order.Due" DayInfo="ShadeDays" />

@code {
  private static PixataCalendarDayInfo? ShadeDays(DateTime date) =>
    date.Day == 1 ? new() { BackgroundColour = "#fff3b0", Title = $"The first of {date:MMMM}", SecondaryText = "*" }
    : date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? new() { BackgroundColour = "#e4e6eb" }
    : null;
}
```

| Property | What it does |
| --- | --- |
| `BackgroundColour` | A CSS colour to shade the day with. The selected day shows as selected instead |
| `Class` | A CSS class added to the day's cell, for shading it (or anything else) in your own CSS |
| `Title` | The day's tooltip, in place of the date in full. Use `\n` for more than one line |
| `SecondaryText` | A second, smaller line of text under the day's number, such as the date in another calendar |

The date range picker and the calendar on its own have `DayInfo` too. [`PixataHebrewDatePicker`](#hebrew-date-picker) uses it to show the Hebrew dates and shade Shabbos, Yom Tov and bank holidays.

### Forms

Both work inside an `EditForm`. Bind with `@bind-Value`, and they tell the form when the value changes, and show as invalid when the field has validation errors...

```razor
<EditForm Model="_order">
  <DataAnnotationsValidator />
  <PixataDatePicker @bind-Value="_order.Due" />
  <ValidationMessage For="() => _order.Due" />
</EditForm>
```

### Reloading when the date changes

The page's handler for a new date can take the picker off the page, as one that shows "Loading..." in place of its filters while it reloads does...

```razor
@if (_loading) {
  <p>Loading...</p>
} else {
  <PixataDatePicker @bind-Value="_from" @bind-Value:after="Reload" />
}
```

The picker stops closing its popup and moving the focus back to its input once it has gone, so this is safe with a date picked from the calendar as well as one typed. The same goes for `PixataDateRangePicker`, `PixataDateInput` and `PixataCalendar`.

## Date range picker

`PixataDateRangePicker` has two date inputs, labelled "Start" and "End", for the start and end of a range. Clicking (or tapping) either input opens a calendar that shows two months side by side, or one on a phone. The first date picked is the start of the range, and the second is the end. Once the end is picked, the calendar closes. The days between the start and end are shaded.

```razor
<PixataDateRangePicker @bind-StartValue="_from" @bind-EndValue="_to" Min="DateTime.Today" />

@code {
  private DateTime _from = DateTime.Today;
  private DateTime _to = DateTime.Today.AddDays(7);
}
```

Clicking the start input opens the calendar ready to pick the start, and clicking the end input opens it ready to pick just the end (if there's already a start). Picking a new start keeps the end if it's still after the new start, and clears it if not. Picking an end before the start begins a new range from that date, unless `AllowReverse` is set, when the two are swapped round.

The focus stays in the input when the calendar is opened by clicking, so you can still type a date as described above. A date picked in the calendar shows in its input straight away. Alt+Down opens the calendar and moves the focus into it, so the arrow keys move around it. Escape or Alt+Up closes it, as does clicking anywhere else.

`TValue` can be `DateTime`, `DateOnly`, or a nullable version of either. A non-nullable end can't be cleared, so when a later start is picked, the end keeps its old value until a new end is picked.

### Parameters

| Parameter | Type | What it does |
| --- | --- | --- |
| `StartValue`, `EndValue` | `TValue` | The start and end of the range. Can be two-way bound |
| `Format` | `string` | How the dates are shown in both inputs, as one of `PixataDateFormats` or any .NET date format. Defaults to `PixataDateFormats.Long` (`10 April 2026`). See [date formats](#date-formats) |
| `Min`, `Max` | `DateTime` | The range of dates allowed. Default to 1st January 1900 and 31st December 2099 |
| `DisabledDates` | `List<DateTime>` | Dates the user can't pick from the calendar |
| `DayInfo` | `Func<DateTime, PixataCalendarDayInfo?>` | Shades days, gives them tooltips or puts a second line of text under them. See [shading days](#shading-days) |
| `AllowReverse` | `bool` | Whether picking an end before the start swaps them round, rather than starting again. Defaults to false |
| `ShowWeekNumbers` | `bool` | Shows ISO-8601 week numbers in the calendar |
| `View`, `BottomView` | `PixataCalendarView` | The view the calendar opens in, and the most detailed one. Set `BottomView` to `Year` to pick a range of months |
| `StartLabel`, `EndLabel` | `string` | The labels above the inputs. Default to "Start" and "End". Set them to `null` or `""` for no labels |
| `StartPlaceholder`, `EndPlaceholder` | `string` | Shown in an empty input that doesn't have focus |
| `StartId`, `EndId` | `string` | The ids of the inputs. If you don't set them, ids are generated so that the labels work |
| `AllowTyping` | `bool` | Lets a date be typed into the text box. Defaults to true. See [typing a Hebrew or Gregorian date](#typing-a-hebrew-or-gregorian-date) |
| `InvalidDateText` | `string` | The validation message for a typed date that can't be read or picked, where `{0}` is what was typed. Defaults to "{0} isn't a date that can be chosen" |
| `Enabled`, `ReadOnly` | `bool` | As you'd expect. Neither opens the calendar |
| `ShowClearButton` | `bool` | Shows an x in each input that clears it. Only for nullable types |
| `Size` | `string` | The size of both inputs: `sm`, `md` (the default) or `lg`. See `PixataThemeConstants.Size` |
| `Width`, `Class`, `PopupClass` | `string` | The width and class of the whole component, and a class for the popup |

### Events

| Event | Type | When it fires |
| --- | --- | --- |
| `StartValueChanged`, `EndValueChanged` | `EventCallback<TValue>` | When either end changes, whether typed or picked |
| `OnChange` | `EventCallback<PixataDateRangePickerChangeEventArgs>` | When the user has finished changing the range: when they pick the end in the calendar, close the calendar, or press Enter in or leave an input, having changed something. The arguments have `StartValue` and `EndValue` properties (as `object`, holding values of type `TValue`) |
| `OnOpen`, `OnClose` | `EventCallback` | When the calendar opens and closes |

### Methods

`Open()` opens the calendar, ready to pick the start, and `Close()` closes it. `FocusStartAsync()` and `FocusEndAsync()` move the focus to the start and end inputs.

### Forms

The range picker works inside an `EditForm`. Bind with `@bind-StartValue` and `@bind-EndValue`, and each input tells the form when its value changes, and shows as invalid when its field has validation errors...

```razor
<EditForm Model="_booking">
  <DataAnnotationsValidator />
  <PixataDateRangePicker @bind-StartValue="_booking.From" @bind-EndValue="_booking.To" StartLabel="From" EndLabel="To" />
  <ValidationMessage For="() => _booking.From" />
  <ValidationMessage For="() => _booking.To" />
</EditForm>
```

### On a phone

Below 576 pixels wide, the calendar shows one month instead of two. On a touch screen, the inputs and the days in the calendar are bigger, so they are easier to tap.

## Time picker

`PixataTimePicker` is a time input with a button that opens a list of times. It replaces Telerik's `TimePicker`, with the same parameters where they apply, so markup moves across by renaming the tag...

```razor
<PixataTimePicker @bind-Value="_dayStarts" Format="HH:mm" Width="120px" Id="day-starts" />

@code {
  private TimeOnly _dayStarts = new(9, 0);
}
```

`TValue` can be `TimeOnly`, `DateTime`, or a nullable version of either. A `DateTime` keeps its date, so only the time changes. A `DateTime?` that was null gets today's date.

The time is typed a part at a time, as a date is (see [typing a date](#typing-a-date)), so clicking the hour and typing `9` and `30` gives 09:30. Up and Down change the selected part, and go round midnight, so 23:30 plus an hour is 00:30, and the date of a `DateTime` stays as it was. Pasting a time works too.

The list goes from `Min` to `Max`, `Step` minutes apart, so with the defaults it has every half hour from 00:00 to 23:30. It opens at the value, or the time nearest it, or the time now if there's no value. Clicking a time picks it and closes the list. Alt+Down in the input opens it, the arrow keys, Page Up, Page Down, Home and End move through it, Enter or Space picks the time, and Escape or Alt+Up closes it, as does clicking anywhere else. Any time can still be typed, whatever the `Step`.

### Parameters

| Parameter | Type | What it does |
| --- | --- | --- |
| `Value` | `TValue` | The time. Can be two-way bound |
| `Format` | `string` | A .NET time format, such as `HH:mm` or `h:mm tt`. Defaults to `t`, the culture's short time. The list uses it too |
| `Min`, `Max` | `DateTime` | The range of times allowed, as in Telerik's. Only the time counts, and the date is ignored. Default to 00:00 and 23:59:59. A `Min` later than `Max` is a range that goes over midnight, so 22:00 to 06:00 is a night shift |
| `Step` | `int` | The gap in minutes between the times in the list. Defaults to 30 |
| `Placeholder` | `string` | Shown when the value is null and the input doesn't have focus |
| `ShowClearButton` | `bool` | Shows an x that clears the value. Only for nullable types |
| `Enabled`, `ReadOnly` | `bool` | As you'd expect. Neither opens the list |
| `AutoSwitchParts` | `bool` | Whether the selection moves on once a part is complete. Defaults to true |
| `Size` | `string` | `sm`, `md` (the default) or `lg`. See `PixataThemeConstants.Size` |
| `Width`, `Class`, `Id`, `TabIndex`, `InputMode`, `PopupClass` | | Passed to the component's elements |
| `ListText` | `string` | The accessible name of the list, for translating. Defaults to "Times" |
| `OnChange` | `EventCallback<object?>` | Fires when the user has finished changing the value: when they press Enter, leave the input, or pick a time from the list |
| `OnBlur`, `OnOpen`, `OnClose` | `EventCallback` | Fire when the input loses focus, and when the list opens and closes |

It has `Open()`, `Close()` and `FocusAsync()` methods.

A time typed outside `Min` and `Max` shows the input as invalid, as a date does, and a nullable value becomes null until it's fixed. Using a `DateOnly` throws an `InvalidOperationException`, as it has no time.

It works inside an `EditForm` in the same way as the date picker (see [forms](#forms)), and inside a `<fieldset disabled>`.

## Hebrew date picker

`PixataHebrewDatePicker` is a date picker for apps that work with the Jewish calendar. It does what `TelerikHebrewDatePicker` (in Pixata.Blazor.TelerikComponents) does, without needing Telerik, and takes the same parameters, so moving to it is mostly a rename (see [below](#moving-from-telerikhebrewdatepicker)). The [sample page](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor.Sample/Pages/PixataHebrewDatePickerSample.razor) shows it.

The text box shows the Hebrew date, the Gregorian date or both, and a date can be typed into it (see [typing a Hebrew or Gregorian date](#typing-a-hebrew-or-gregorian-date)). The calendar is `PixataCalendar`, showing Gregorian months with the Hebrew months they span above it, and optionally the Hebrew day of the month under each day. With `GregorianPrimary="false"` it's the other way round: Hebrew months, laid out right to left, with the Gregorian ones above and the Gregorian day under each day. It can shade Shabbos and Yom Tov, other non-working days, and bank holidays, each in its own colour, and give each day a tooltip saying what it is...

```razor
<PixataHebrewDatePicker @bind-Value="_booking.Date"
                        InputDisplay="PixataDateInputDisplay.Both"
                        ShowSecondaryDates="true"
                        ShowTooltips="true"
                        IncludeShabbosOrYomTov="true"
                        IncludeOtherNonWorkDays="true"
                        IncludeBankHolidays="true" />
```

It binds to a `DateTime`, `DateTime?`, `DateOnly` or `DateOnly?`, and any other type throws an `InvalidOperationException`. It works inside an `EditForm` in the same way as the date picker (see [forms](#forms)), and inside a `<fieldset disabled>`.

### Parameters

| Parameter | Type | What it does |
| --- | --- | --- |
| `Value` | `TValue` | The date. Can be two-way bound |
| `InputDisplay` | `PixataDateInputDisplay` | What the text box shows: `Hebrew` (the default, such as ‎3‎ תשרי ‎5787‎), `Gregorian`, or `Both`, which is the Hebrew date with the Gregorian one after it in brackets |
| `GregorianFormat` | `string` | The .NET format of the Gregorian date in the text box. Defaults to `d MMM yyyy` |
| `GregorianPrimary` | `bool` | Whether the calendar shows Gregorian months (the default) or Hebrew ones. When false, the days are in Hebrew letters, the weeks run right to left from Sunday, and the arrows, year list and year view move by Hebrew months and years. The text box is set separately, with `InputDisplay` |
| `ShowSecondaryDates` | `bool` | Shows the day in the other calendar under each day: the Hebrew day, in letters, or the Gregorian day when `GregorianPrimary` is false. `ShowSecondaryDatesInBrackets` puts it in brackets |
| `ShowTooltips` | `bool` | Gives each day a tooltip with its Hebrew and Gregorian dates, and the names of any of the days being shaded, such as "Shabbos / Chol Hamoed Succos" |
| `IncludeShabbosOrYomTov`, `ShabbosOrYomTovBgColour` | `bool`, `string` | Shades Shabbos and Yom Tov, as kept outside Israel. The colour defaults to `#b1c1d7` |
| `IncludeOtherNonWorkDays`, `OtherNonWorkDayBgColour` | `bool`, `string` | Shades Chol Hamoed, Tisha B'Av (on the Sunday, when the 9th of Av is Shabbos) and Purim. The colour defaults to `#d2dae3` |
| `IncludeBankHolidays`, `BankHolidayBgColour` | `bool`, `string` | Shades the bank holidays of England and Wales, with the substitute days when one falls at a weekend. The colour defaults to `#d4edda` |
| `ClashPriority` | `PixataBankHolidayClashPriority` | The colour a day gets when it's a bank holiday as well as one of the others: `HebrewFirst` (the default) or `BankHolidayFirst`. It also sets which name comes first in the tooltip |
| `MinDate`, `MaxDate` | `DateTime` | The range that can be picked. Default to 1st January 1584 and 29th September 2238, and are kept inside the range .NET's `HebrewCalendar` covers |
| `DisabledDates` | `List<DateTime>` | Dates that can't be picked |
| `ShowWeekNumbers` | `bool` | Passed to the calendar |
| `ShowYearDropdown` | `bool` | Shows the month's name and a list of years in the calendar's header, as `TelerikHebrewDatePicker` did. The years run from `MinDate` to `MaxDate`. See [the calendar's header and footer](#the-calendars-header-and-footer). Defaults to false |
| `TodayPosition` | `PixataCalendarTodayPosition` | Where the calendar's Today button goes: `Header` (the default), `Footer` (at the bottom, as `TelerikHebrewDatePicker` had it) or `None` |
| `OpenOnFocus` | `bool` | Opens the calendar when the text box gets the focus. See below |
| `OpenOnRight` | `bool` | Lines the calendar up with the right-hand edge of the text box, rather than the left |
| `ShowClearButton` | `bool` | Shows an x that clears the date. Only for nullable types. Defaults to true |
| `Placeholder` | `string` | Shown when there's no date. Defaults to "No date selected" |
| `Enabled`, `ReadOnly` | `bool` | As you'd expect. Neither opens the calendar |
| `Size` | `string` | `sm`, `md` (the default) or `lg`. See `PixataThemeConstants.Size` |
| `Width` | `string` | Defaults to `320px`, as in the Telerik one |
| `Class`, `Id`, `TabIndex`, `PopupClass` | | Passed to the component's elements. Any other attributes go on the text box |
| `AriaLabel`, `ClearText`, `OpenText` | `string` | The accessible names of the text box and calendar, and of the clear and calendar buttons, for translating. Default to "Date", "Clear" and "Open" |
| `OnChange` | `EventCallback<object?>` | Fires with the new value when the user picks a different date or clears it |
| `OnOpen`, `OnClose` | `EventCallback` | Fire when the calendar opens and closes |

It has `Open()`, `Close()` and `FocusAsync()` methods.

The calendar opens when the text box or the button is clicked, or with Down (or Alt+Down) in the text box, which also moves the focus into it, so the arrow keys move around the days and Enter picks one. It closes when a day is picked, on Escape, Alt+Up or Tab, or when the user clicks somewhere else.

With `OpenOnFocus="true"`, the calendar opens as soon as the text box gets the focus, and the focus stays in the text box, so the date can still be typed. Down then moves the focus into the calendar, and Tab closes the calendar and goes on to the next field.

### Typing a Hebrew or Gregorian date

The date can be typed into the text box, whatever it shows. It becomes the value when the user presses Enter (before the form the picker is in is submitted, so the form gets the date typed), presses Down, or leaves the box...

- A Gregorian date, in any of the culture's formats (such as `13/12/2026`, `13 Dec 2026` or `13 December 2026` in the UK) or in `GregorianFormat`.
- A Hebrew date, as the day, the month and the year, such as `22 כסלו 5787` (as the box shows it), `כ״ב כסלו תשפ״ז` or `כ״ב בכסלו ה׳תשפ״ז`. The day and year can be in digits or letters, the thousands can be left off the year, and the months can have their usual other spellings, such as מרחשוון. In a leap year, `אדר א` and `אדר ב` (or `אדר ראשון` and `אדר שני`) are the two Adars, and `אדר` on its own is the first.
- With `InputDisplay="PixataDateInputDisplay.Both"`, a change to either date. If the Gregorian one in brackets has changed, that's the one read.

While the date is being typed, an open calendar moves to it as soon as it's a date that can be picked. Emptying the box clears a nullable date, and puts a date that can't be null back.

Something that isn't a date, or is a date outside `MinDate` and `MaxDate` or in `DisabledDates`, leaves the value as it was, and the picker is shown as invalid, with `InvalidDateText` in the form's validation messages, so the form can't be submitted until the date is fixed, a date is picked from the calendar, or the box is emptied. Without a form, it's just shown as invalid.

`PixataHebrewDates.TryParse(text, out date)` reads a Hebrew date in the same way, if you need it yourself.

`AllowTyping="false"` makes the text box read-only, as it was before version 5.47.0. Space in the box then opens the calendar, as Down does, and Delete or Backspace clears a nullable date.

### The Hebrew dates and holidays

The rules are in the static `PixataHebrewDates` class, which you can use yourself...

| Member | What it gives |
| --- | --- |
| `Format(date)` | The Hebrew date, such as ‎3‎ תשרי ‎5787‎, or `""` for a date outside the range .NET supports |
| `TryParse(text, out date)` | Reads a Hebrew date typed as the day, month and year, in digits or letters, such as כ״ב כסלו תשפ״ז. See [typing a Hebrew or Gregorian date](#typing-a-hebrew-or-gregorian-date) |
| `WithoutDirectionMarks(text)` | The text without the marks that keep numbers in order in right-to-left text, such as the ones `Format` adds |
| `DayInLetters(date)` | The day of the Hebrew month in letters, such as ג׳ |
| `ToHebrewDate(date)` | The Hebrew year, month and day, with the months counted from Tishrei as in .NET's `HebrewCalendar` |
| `MonthName(year, month)` | The name of a Hebrew month, with אדר א and אדר ב in a leap year |
| `MonthsOf(year, month)` | The Hebrew months a Gregorian month spans, such as אלול 5786 / תשרי 5787 |
| `GregorianMonthsOf(year, month)` | The Gregorian months a Hebrew month spans, such as September 2026 / October 2026 |
| `YomTovName(date)`, `OtherNonWorkDayName(date)`, `BankHolidayName(date)` | The name of the Yom Tov, other non-working day or bank holiday on a date, or null |
| `DayType(date, ...)`, `DayNames(date, ...)` | How the picker shades a date, and the names in its tooltip, given which kinds of day are wanted and the clash priority |
| `IsSupported(date)`, `MinSupportedDate`, `MaxSupportedDate` | The range .NET's `HebrewCalendar` covers |

### Moving from TelerikHebrewDatePicker

The parameters have the same names, so most pages only need the component's name changing. The differences are...

- The enums are `PixataDateInputDisplay` and `PixataBankHolidayClashPriority`, as Pixata.Blazor's older `HebrewDatePicker` already has a `DateInputDisplay` and a `BankHolidayClashPriority` in the same namespace.
- `GregorianPrimary` defaults to true, where the Telerik picker's defaults to false. A page that relied on that default needs `GregorianPrimary="false"` adding to keep showing Hebrew months.
- `ShowDiagnostics` and `AnimationType` aren't there.
- The calendar's header has a title that goes up to a year view, with Today between the arrows. For the Telerik picker's layout, with a list of years beside the month's name and Today at the bottom, add `ShowYearDropdown="true"` and `TodayPosition="PixataCalendarTodayPosition.Footer"`.
- It binds to `DateOnly` and `DateOnly?` as well.
- It's styled by [the stylesheet](Readme.Styling.md), like the other date pickers, and its classes all start with `pixata-blazor-` (see [styling](#styling)).
- A date can be typed into the text box, Hebrew or Gregorian. `AllowTyping="false"` turns that off.

## Calendar

| Parameter | Type | What it does |
| --- | --- | --- |
| `Value` | `DateTime?` | The selected date. Can be two-way bound |
| `Date` | `DateTime?` | The date being shown (and with the keyboard focus). Defaults to the value, or today. Can be two-way bound |
| `View` | `PixataCalendarView` | `Month`, `Year`, `Decade` or `Century`. Can be two-way bound |
| `BottomView`, `TopView` | `PixataCalendarView` | How far down and up the user can go. Clicking a cell in the bottom view selects it. Default to `Month` and `Century` |
| `Min`, `Max` | `DateTime` | The range of dates allowed |
| `DisabledDates` | `List<DateTime>` | Dates that can't be picked |
| `DayInfo` | `Func<DateTime, PixataCalendarDayInfo?>` | Called for each day in the month view, to shade it, give it a tooltip or put a second line of text under its number. See [shading days](#shading-days) |
| `HebrewMonths` | `bool` | Shows Hebrew months and years instead of Gregorian ones, with the days in Hebrew letters and the weeks running right to left from Sunday. The dates are still `DateTime`s. Defaults to false |
| `ShowWeekNumbers` | `bool` | Shows ISO-8601 week numbers |
| `ShowOtherMonthDays` | `bool` | Shows the days from the months either side that fill the first and last weeks. Defaults to true. They are never shown when `Views` is more than 1, so no day appears twice |
| `Views` | `int` | How many months (or years, decades or centuries) to show side by side. Defaults to 1. Below 576 pixels wide, only the first is shown |
| `SelectionMode` | `PixataCalendarSelectionMode` | `Single` (the default) picks one date into `Value`. `Range` picks a range into `RangeStart` and `RangeEnd` |
| `RangeStart`, `RangeEnd` | `DateTime?` | The range, in range mode. Can be two-way bound |
| `RangeChanged` | `EventCallback<PixataCalendarRangeChangeEventArgs>` | Fires in range mode when either end is picked. The arguments have `Start` and `End` properties, either of which can be null while the range is being picked |
| `SelectingRangeEnd` | `bool` | In range mode, whether the next date picked is the end (true) or the start (false). It changes as dates are picked, and can be two-way bound |
| `AllowReverse` | `bool` | In range mode, whether picking an end before the start swaps them round, rather than starting a new range. Defaults to false |
| `ShowYearDropdown` | `bool` | In the month view, shows the month's name and a list of years in place of the title. See below. Defaults to false |
| `TodayPosition` | `PixataCalendarTodayPosition` | Where the Today button goes: `Header` (the default, between the arrows), `Footer` (under the days) or `None`. See below |

It has `FocusAsync()` and `NavigateTo(date, view)` methods.

To pick a range with the calendar on its own...

```razor
<PixataCalendar SelectionMode="PixataCalendarSelectionMode.Range" @bind-RangeStart="_from" @bind-RangeEnd="_to" Views="2" />
```

The keyboard works like this: the arrow keys move by one cell or one row (going into the next view, when there is more than one, before the views move along), Page Up and Page Down by one month (or year, decade or century), Home and End go to the start and end of it, Ctrl+Up goes up a view, and Enter or Space picks the cell (or goes down a view).

The first day of the week, and the day and month names, come from the current culture.

### The calendar's header and footer

By default, the header has a title (such as "October 2026") that goes up to a view of the year's months, then a decade of years, and Today between the previous and next arrows. Two parameters change that, and the date pickers pass them on to their calendars...

```razor
<PixataHebrewDatePicker @bind-Value="_claim.DateOfBirth" ShowYearDropdown="true" TodayPosition="PixataCalendarTodayPosition.Footer" />
```

- `ShowYearDropdown="true"` puts the month's name and a list of years in the month view's header, in place of the title, so a date of birth can be moved by a few years in one step. Choosing a year stays on the same month (on the 28th, if the day was the 29th of February), unless that month is outside `Min` and `Max`, when it goes to the nearest month allowed. The years run from `Min` to `Max` (`MinDate` and `MaxDate` in the Hebrew date picker), so set those to shorten the list. The month's name still goes up to the year view, to pick a month, and the other views have their usual title. It's only shown when `Views` is 1.
- `TodayPosition="PixataCalendarTodayPosition.Footer"` puts Today in a footer under the days, at the end of the line (on the left in a right-to-left page), away from the arrows. `PixataCalendarTodayPosition.None` leaves it out. Today picks today, as it does in the header.

The new parts have their own classes, so you can style them: see [styling](#styling).

## Styling

The colours and sizes come from these custom properties, which you can override on `:root` or on any container...

| Property | Default | What it sets |
| --- | --- | --- |
| `--pixata-datepicker-font-size` | `.875rem` | The font size |
| `--pixata-datepicker-line-height` | `1.4285` | The line height |
| `--pixata-datepicker-color` | `#212529` | The text colour |
| `--pixata-datepicker-subtle-color` | `#6c757d` | Placeholders, day names, week numbers and days from other months |
| `--pixata-datepicker-bg` | `#fff` | The background |
| `--pixata-datepicker-border-color` | `rgba(0, 0, 0, .08)` | Borders |
| `--pixata-datepicker-hover-border-color` | `rgba(0, 0, 0, .16)` | The input's border on hover and focus |
| `--pixata-datepicker-invalid-border-color` | `#dc3545` | The input's border when the date is invalid |
| `--pixata-datepicker-button-bg`, `--pixata-datepicker-button-hover-bg` | `#f5f5f5`, `#ebebeb` | The calendar button |
| `--pixata-datepicker-primary`, `--pixata-datepicker-primary-hover`, `--pixata-datepicker-primary-color` | `--pixata-blazor-primary`, `--pixata-blazor-primary-hover`, `--pixata-blazor-primary-color` | The selected date, today, and the calendar title |
| `--pixata-datepicker-focus-shadow` | `0 0 0 2px rgba(13, 110, 253, .25)` | The input's focus ring |
| `--pixata-datepicker-popup-shadow` | A soft two-layer shadow | The calendar popup's shadow |
| `--pixata-datepicker-border-radius` | `4px` | Rounded corners |
| `--pixata-datepicker-range-bg` | `--pixata-datepicker-primary` at 15% | The shading of the days in a range |
| `--pixata-timepicker-list-max-height` | `16em` | The tallest the time picker's list gets before it scrolls |

All the classes start with `pixata-blazor-dateinput-`, `pixata-blazor-datepicker-`, `pixata-blazor-daterangepicker-`, `pixata-blazor-timepicker-` or `pixata-blazor-calendar-` (for example `pixata-blazor-calendar-title`, `pixata-blazor-calendar-selected` and `pixata-blazor-datepicker-popup`), so you can target any part of them in your own CSS.

The time picker has the date picker's classes (so it looks the same), and these of its own...

| Class | What it is |
| --- | --- |
| `pixata-blazor-timepicker` | The whole component |
| `pixata-blazor-timepicker-button` | The button that opens the list |
| `pixata-blazor-timepicker-popup` | The popup (which also has `pixata-blazor-datepicker-popup`) |
| `pixata-blazor-timepicker-list` | The list of times |
| `pixata-blazor-timepicker-option`, `pixata-blazor-timepicker-option-selected` | A time in the list, and the one that is the value |

The calendar's header and footer have these classes, when `ShowYearDropdown` and `TodayPosition` ask for them...

| Class | What it is |
| --- | --- |
| `pixata-blazor-calendar-month-name` | The month's name, with `ShowYearDropdown`. It also has `pixata-blazor-calendar-title` |
| `pixata-blazor-calendar-year-select` | The list of years, with `ShowYearDropdown` |
| `pixata-blazor-calendar-nav-today` | Today in the header |
| `pixata-blazor-calendar-footer`, `pixata-blazor-calendar-footer-today` | The footer, and Today in it, with `TodayPosition="PixataCalendarTodayPosition.Footer"` |
| `pixata-blazor-calendar-with-footer` | Added to the calendar when it has the footer. The view loses its padding at the bottom, as the footer keeps the last row off the edge |

`DayInfo` adds these to the days it's given something for...

| Class | What it is |
| --- | --- |
| `pixata-blazor-calendar-shaded` | A day with a `BackgroundColour`, which is in the cell's `--pixata-blazor-calendar-day-bg` custom property |
| `pixata-blazor-calendar-day-text`, `pixata-blazor-calendar-secondary` | A day's number and its `SecondaryText`, when it has one |

The Hebrew date picker has the date picker's classes, and these of its own...

| Class | What it is |
| --- | --- |
| `pixata-blazor-hebrewdatepicker` | The whole component |
| `pixata-blazor-hebrewdatepicker-input` | The text box. It has the `readonly` attribute when it can't be typed in, and the date input's `pixata-blazor-dateinput-invalid` on the whole picker when what's typed isn't a date that can be chosen |
| `pixata-blazor-hebrewdatepicker-popup` | The popup |
| `pixata-blazor-hebrewdatepicker-months` | The months of the other calendar, above the calendar |
| `pixata-blazor-calendar-hebrew` | The calendar, when it shows Hebrew months |
| `pixata-blazor-hebrewdatepicker-shabbos-yomtov`, `pixata-blazor-hebrewdatepicker-other-non-work-day`, `pixata-blazor-hebrewdatepicker-bank-holiday` | A day shaded as Shabbos or Yom Tov, another non-working day, or a bank holiday |

The date range picker's parts are...

| Class | What it is |
| --- | --- |
| `pixata-blazor-daterangepicker` | The whole component. It also has `pixata-blazor-daterangepicker-open` while the calendar is open, and `pixata-blazor-daterangepicker-disabled` when it's disabled |
| `pixata-blazor-daterangepicker-part` | The label and input for one end of the range, which also has `pixata-blazor-daterangepicker-start` or `pixata-blazor-daterangepicker-end` |
| `pixata-blazor-daterangepicker-label` | A label |
| `pixata-blazor-daterangepicker-input` | An input (which also has the date input's classes) |
| `pixata-blazor-daterangepicker-popup` | The popup (which also has `pixata-blazor-datepicker-popup`) |

and the calendar's range and multi-view parts are...

| Class | What it is |
| --- | --- |
| `pixata-blazor-calendar-range` | The calendar, in range mode. It also has `pixata-blazor-calendar-range-complete` when both ends are set |
| `pixata-blazor-calendar-range-start`, `pixata-blazor-calendar-range-end` | The days at the ends of the range (which also have `pixata-blazor-calendar-selected`) |
| `pixata-blazor-calendar-range-middle` | The days between them |
| `pixata-blazor-calendar-multiview` | The calendar, when `Views` is more than 1 |
| `pixata-blazor-calendar-view`, `pixata-blazor-calendar-view-extra` | Each view, and the views after the first, which are hidden on a phone. A view has `.25rem` of padding at the sides and the bottom, so the last row isn't against the calendar's edge |
| `pixata-blazor-calendar-caption` | The month (or year, decade or century) above each view, also hidden on a phone |
| `pixata-blazor-calendar-title-multi`, `pixata-blazor-calendar-title-single` | The title for all the views, and the one for just the first, which is shown instead on a phone |
