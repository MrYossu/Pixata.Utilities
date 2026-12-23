using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Pixata.Extensions;

namespace Pixata.Blazor.Components;

/// <summary>
/// What <see cref="PixataHebrewDatePicker{TValue}"/> shows in its text box: the Hebrew date, the Gregorian date, or both
/// </summary>
public enum PixataDateInputDisplay {
  Hebrew,
  Gregorian,
  Both
}

/// <summary>
/// Which shading <see cref="PixataHebrewDatePicker{TValue}"/> uses for a day that is both a bank holiday and a Jewish one
/// (and which comes first in its tooltip)
/// </summary>
public enum PixataBankHolidayClashPriority {
  HebrewFirst,
  BankHolidayFirst
}

/// <summary>
/// The kinds of day <see cref="PixataHebrewDatePicker{TValue}"/> can shade
/// </summary>
public enum PixataHebrewDayType {
  None,
  ShabbosOrYomTov,
  OtherNonWorkDay,
  BankHoliday
}

/// <summary>
/// Hebrew dates, and the days that <see cref="PixataHebrewDatePicker{TValue}"/> shades: Shabbos and Yom Tov (as kept outside
/// Israel), the other days that usually aren't worked (Chol Hamoed, Tisha B'Av and Purim), and the bank holidays of England
/// and Wales. Use them in a <see cref="PixataCalendar"/>'s or <see cref="PixataDatePicker{TValue}"/>'s <c>DayInfo</c> for a
/// picker of your own. Dates outside the range the Hebrew calendar supports (1583 to 2239) have no Hebrew date or holidays
/// </summary>
public static class PixataHebrewDates {
  private const char LeftToRightMark = '\u200E';
  private static readonly HebrewCalendar Calendar = new();

  /// <summary>
  /// The first date that has a Hebrew date
  /// </summary>
  public static DateTime MinSupportedDate =>
    Calendar.MinSupportedDateTime.Date;

  /// <summary>
  /// The last date that has a Hebrew date
  /// </summary>
  public static DateTime MaxSupportedDate =>
    Calendar.MaxSupportedDateTime.Date;

  /// <summary>
  /// Whether the date has a Hebrew date
  /// </summary>
  public static bool IsSupported(DateTime date) =>
    date >= Calendar.MinSupportedDateTime && date <= Calendar.MaxSupportedDateTime;

  /// <summary>
  /// The Hebrew year, month (counted from Tishrei, so Nissan is 7, or 8 in a leap year) and day of a date
  /// </summary>
  public static (int Year, int Month, int Day) ToHebrewDate(DateTime date) =>
    (Calendar.GetYear(date), Calendar.GetMonth(date), Calendar.GetDayOfMonth(date));

  /// <summary>
  /// The name of a Hebrew month, in Hebrew, such as תשרי. In a leap year, months 6 and 7 are אדר א and אדר ב
  /// </summary>
  public static string MonthName(int year, int month) {
    if (Calendar.GetMonthsInYear(year) == 13) {
      switch (month) {
        case 6:
          return "אדר א";
        case 7:
          return "אדר ב";
        case > 7:
          month--;
          break;
      }
    }
    return month switch {
      1 => "תשרי",
      2 => "חשון",
      3 => "כסלו",
      4 => "טבת",
      5 => "שבט",
      6 => "אדר",
      7 => "ניסן",
      8 => "אייר",
      9 => "סיון",
      10 => "תמוז",
      11 => "אב",
      12 => "אלול",
      _ => $"חודש {month}"
    };
  }

  /// <summary>
  /// The Hebrew date, such as <c>12 כסלו 5787</c>, with marks that keep the numbers in order in right-to-left text. Empty
  /// for a date the Hebrew calendar doesn't support
  /// </summary>
  public static string Format(DateTime date) {
    if (!IsSupported(date)) {
      return "";
    }
    (int year, int month, int day) = ToHebrewDate(date);
    return $"{LeftToRightMark}{day}{LeftToRightMark} {MonthName(year, month)} {LeftToRightMark}{year}{LeftToRightMark}";
  }

  /// <summary>
  /// Reads a Hebrew date typed as the day, the month and the year, such as <c>12 כסלו 5787</c> (as <see cref="Format"/>
  /// writes it) or <c>י״ב כסלו תשפ״ז</c>. The day and year can be in digits or letters, with or without ׳ and ״, and the year
  /// can leave out the thousands (<c>787</c> or <c>תשפ״ז</c>) or have them in letters (<c>ה׳תשפ״ז</c>). The month can be
  /// spelt as <see cref="MonthName"/> spells it, or as חשוון, מרחשוון, כסליו, איר, סיוון or מנחם אב, with or without ב in
  /// front (as in י״ב בכסלו). In a leap year, אדר א
  /// (or אדר ראשון) and אדר ב (or אדר שני) are the two Adars, and אדר on its own is אדר א. In a year that isn't a leap year,
  /// they are all אדר
  /// </summary>
  /// <returns>True, with the date, if the text is a Hebrew date in the range the Hebrew calendar supports</returns>
  public static bool TryParse(string? text, out DateTime date) {
    date = default;
    if (string.IsNullOrWhiteSpace(text)) {
      return false;
    }
    string[] parts = WithoutDirectionMarks(text).Replace(',', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    if (parts.Length < 3
        || ParseNumber(parts[0], false) is not int day
        || ParseNumber(parts[^1], true) is not int year
        || MonthIndex(string.Join(' ', parts[1..^1])) is not (int month, bool adarTwo)) {
      return false;
    }
    if (year < 1000) {
      year += 5000;
    }
    try {
      bool leap = Calendar.GetMonthsInYear(year) == 13;
      int calendarMonth = !leap || month < 6 ? month : month == 6 ? (adarTwo ? 7 : 6) : month + 1;
      if (day < 1 || day > Calendar.GetDaysInMonth(year, calendarMonth)) {
        return false;
      }
      date = Calendar.ToDateTime(year, calendarMonth, day, 0, 0, 0, 0);
      return true;
    } catch (ArgumentOutOfRangeException) {
      // A year outside the range .NET's Hebrew calendar covers
      return false;
    }
  }

  /// <summary>
  /// The text without the marks that keep numbers in order in right-to-left text, such as the ones <see cref="Format"/> adds,
  /// and without the spaces at either end
  /// </summary>
  public static string WithoutDirectionMarks(string text) =>
    new string([.. text.Where(c => c is not (LeftToRightMark or '\u200F' or (>= '\u202A' and <= '\u202E') or (>= '\u2066' and <= '\u2069')))]).Trim();

  private static readonly Dictionary<char, int> LetterValues = new() {
    ['א'] = 1, ['ב'] = 2, ['ג'] = 3, ['ד'] = 4, ['ה'] = 5, ['ו'] = 6, ['ז'] = 7, ['ח'] = 8, ['ט'] = 9, ['י'] = 10, ['כ'] = 20, ['ך'] = 20,
    ['ל'] = 30, ['מ'] = 40, ['ם'] = 40, ['נ'] = 50, ['ן'] = 50, ['ס'] = 60, ['ע'] = 70, ['פ'] = 80, ['ף'] = 80, ['צ'] = 90, ['ץ'] = 90,
    ['ק'] = 100, ['ר'] = 200, ['ש'] = 300, ['ת'] = 400
  };

  // Geresh and gershayim, and the apostrophes and quotes typed in their place
  private static bool IsNumberMark(char c) =>
    c is '׳' or '״' or '\'' or '"' or '\u2019' or '\u201D';

  // A number in digits, or in Hebrew letters. In a year, a letter followed by a geresh and more letters is the thousands,
  // as in ה׳תשפ״ז
  private static int? ParseNumber(string text, bool year) {
    if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int number)) {
      return number;
    }
    int thousands = 0;
    if (year && text.Length > 2 && LetterValues.TryGetValue(text[0], out int first) && IsNumberMark(text[1]) && LetterValues.ContainsKey(text[2])) {
      thousands = first * 1000;
      text = text[2..];
    }
    int total = 0;
    foreach (char c in text) {
      if (LetterValues.TryGetValue(c, out int value)) {
        total += value;
      } else if (!IsNumberMark(c)) {
        return null;
      }
    }
    return total == 0 ? null : thousands + total;
  }

  // The month's place in a year that isn't a leap year (so Adar is 6 and Elul 12), and whether it's Adar II. The month can
  // have ב in front, as in י״ב בכסלו
  private static (int Month, bool AdarTwo)? MonthIndex(string text) {
    string name = new([.. text.Where(c => !IsNumberMark(c))]);
    return MonthIndexOf(name) ?? (name.StartsWith('ב') ? MonthIndexOf(name[1..]) : null);
  }

  private static (int Month, bool AdarTwo)? MonthIndexOf(string name) =>
    name switch {
      "תשרי" => (1, false),
      "חשון" or "חשוון" or "מרחשון" or "מרחשוון" or "מר חשון" or "מר חשוון" => (2, false),
      "כסלו" or "כסליו" => (3, false),
      "טבת" => (4, false),
      "שבט" => (5, false),
      "אדר" or "אדר א" or "אדר ראשון" or "אדר 1" => (6, false),
      "אדר ב" or "אדר שני" or "אדר 2" => (6, true),
      "ניסן" => (7, false),
      "אייר" or "איר" => (8, false),
      "סיון" or "סיוון" => (9, false),
      "תמוז" => (10, false),
      "אב" or "מנחם אב" => (11, false),
      "אלול" => (12, false),
      _ => null
    };

  /// <summary>
  /// The Hebrew day of the month in Hebrew letters, such as י״ב, as shown under the day in the picker's calendar
  /// </summary>
  public static string DayInLetters(DateTime date) =>
    IsSupported(date) ? Calendar.GetDayOfMonth(date).ToHebrew() : "";

  /// <summary>
  /// The Hebrew month or months that a Gregorian month spans, such as <c>כסלו 5787 / טבת 5787</c>
  /// </summary>
  public static string MonthsOf(int year, int month) {
    DateTime first = new(year, month, 1);
    DateTime last = first.AddMonths(1).AddDays(-1);
    if (!IsSupported(first) || !IsSupported(last)) {
      return "";
    }
    (int firstYear, int firstMonth, _) = ToHebrewDate(first);
    (int lastYear, int lastMonth, _) = ToHebrewDate(last);
    string start = $"{MonthName(firstYear, firstMonth)} {firstYear}";
    return firstYear == lastYear && firstMonth == lastMonth ? start : $"{start} / {MonthName(lastYear, lastMonth)} {lastYear}";
  }

  /// <summary>
  /// The Gregorian month or months that a Hebrew month (counted from Tishrei) spans, such as <c>September 2026 / October
  /// 2026</c>, in the current culture
  /// </summary>
  public static string GregorianMonthsOf(int year, int month) {
    DateTime first = FromHebrewDate(year, month, 1);
    DateTime last = FromHebrewDate(year, month, 30);
    string start = first.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
    return first.Year == last.Year && first.Month == last.Month ? start : $"{start} / {last.ToString("MMMM yyyy", CultureInfo.CurrentCulture)}";
  }

  // ---------- Moving around the Hebrew calendar, for PixataCalendar ----------

  // .NET's HebrewCalendar throws for dates outside the range it covers, and its AddYears keeps the month's number, so Nissan in
  // a leap year becomes Iyar in the next. These stop at the ends of the range, and keep the month

  /// <summary>
  /// As <see cref="ToHebrewDate"/>, but a date outside the range the Hebrew calendar supports is taken as the nearest one in it
  /// </summary>
  internal static (int Year, int Month, int Day) ToNearestHebrewDate(DateTime date) =>
    ToHebrewDate(date < MinSupportedDate ? MinSupportedDate : date > MaxSupportedDate ? MaxSupportedDate : date);

  /// <summary>
  /// The date of a Hebrew date. A month or day past the end of the year or month is taken as the last one in it. Before the
  /// range the Hebrew calendar supports, gives the first date in it, and after it, the day after the last date in it (so a
  /// period that ends with the range has an end)
  /// </summary>
  internal static DateTime FromHebrewDate(int year, int month, int day) {
    (int Year, int Month, int Day) min = ToHebrewDate(MinSupportedDate);
    if (year < min.Year) {
      return MinSupportedDate;
    }
    if (year > Calendar.GetYear(MaxSupportedDate)) {
      return MaxSupportedDate.AddDays(1);
    }
    month = Math.Min(month, Calendar.GetMonthsInYear(year));
    day = Math.Min(day, Calendar.GetDaysInMonth(year, month));
    return (year, month, day).CompareTo(min) < 0 ? MinSupportedDate : Calendar.ToDateTime(year, month, day, 0, 0, 0, 0);
  }

  internal static int MonthsInYear(int year) =>
    Calendar.GetMonthsInYear(year);

  internal static DateTime AddMonths(DateTime date, int months) {
    (int year, int month, int day) = ToNearestHebrewDate(date);
    (int minYear, int maxYear) = (Calendar.GetYear(MinSupportedDate), Calendar.GetYear(MaxSupportedDate));
    month += months;
    while (month < 1 && year > minYear) {
      year--;
      month += Calendar.GetMonthsInYear(year);
    }
    while (year <= maxYear && month > Calendar.GetMonthsInYear(year)) {
      month -= Calendar.GetMonthsInYear(year);
      year++;
    }
    return month < 1 ? MinSupportedDate : FromHebrewDate(year, month, day);
  }

  /// <summary>
  /// The same day and month in another Hebrew year. Both Adars become Adar in a year that isn't a leap year, and Adar becomes
  /// Adar I in one that is, as in <see cref="TryParse"/>
  /// </summary>
  internal static DateTime WithYear(DateTime date, int newYear) {
    (int year, int month, int day) = ToNearestHebrewDate(date);
    if (newYear < Calendar.GetYear(MinSupportedDate) || newYear > Calendar.GetYear(MaxSupportedDate)) {
      return FromHebrewDate(newYear, month, day);
    }
    bool wasLeap = Calendar.GetMonthsInYear(year) == 13;
    bool isLeap = Calendar.GetMonthsInYear(newYear) == 13;
    if (month > 6 && wasLeap != isLeap) {
      month += isLeap ? 1 : -1;
    }
    return FromHebrewDate(newYear, month, day);
  }

  /// <summary>
  /// The name of the Yom Tov (as kept outside Israel) on a date, such as "Second day Pesach", or null
  /// </summary>
  public static string? YomTovName(DateTime date) {
    if (!IsSupported(date)) {
      return null;
    }
    (int year, int month, int day) = ToHebrewDate(date);
    int nissan = NissanMonth(year);
    if (month == nissan) {
      return day switch {
        15 => "First day Pesach",
        16 => "Second day Pesach",
        21 => "Seventh day Pesach",
        22 => "Eighth day Pesach",
        _ => null
      };
    }
    if (month == nissan + 2) {
      return day switch {
        6 => "First day Shavuos",
        7 => "Second day Shavuos",
        _ => null
      };
    }
    if (month == 1) {
      return day switch {
        1 => "First day Rosh Hashana",
        2 => "Second day Rosh Hashana",
        10 => "Yom Kippur",
        15 => "First day Succos",
        16 => "Second day Succos",
        22 => "Shemini Atzeres",
        23 => "Simchas Torah",
        _ => null
      };
    }
    return null;
  }

  /// <summary>
  /// The name of the other non-working day on a date (Chol Hamoed Pesach or Succos, Tisha B'Av, or Purim), or null. Tisha
  /// B'Av that falls on Shabbos is kept on the Sunday, which is named as well as the Shabbos
  /// </summary>
  public static string? OtherNonWorkDayName(DateTime date) {
    if (!IsSupported(date)) {
      return null;
    }
    (int year, int month, int day) = ToHebrewDate(date);
    int nissan = NissanMonth(year);
    if (month == nissan && day is >= 17 and <= 20) {
      return "Chol Hamoed Pesach";
    }
    if (month == 1 && day is >= 17 and <= 21) {
      return "Chol Hamoed Succos";
    }
    if (month == nissan + 4 && (day == 9 || (day == 10 && date.AddDays(-1).DayOfWeek == DayOfWeek.Saturday))) {
      return "Tisha B'Av";
    }
    int adar = Calendar.IsLeapYear(year) ? 7 : 6;
    return month == adar && day == 14 ? "Purim" : null;
  }

  /// <summary>
  /// The name of the bank holiday in England and Wales on a date, such as "Easter Monday", or null. A holiday that falls at a
  /// weekend is moved to the next weekday, as the substitute day. Holidays moved or added by proclamation (such as for a
  /// coronation) aren't included
  /// </summary>
  public static string? BankHolidayName(DateTime date) {
    date = date.Date;
    int year = date.Year;
    if (date == MondaySubstitute(new(year, 1, 1))) {
      return "New Year's Day";
    }
    DateTime easter = EasterSunday(year);
    if (date == easter.AddDays(-2)) {
      return "Good Friday";
    }
    if (date == easter.AddDays(1)) {
      return "Easter Monday";
    }
    if (date == FirstMonday(year, 5)) {
      return "Early May Bank Holiday";
    }
    if (date == LastMonday(year, 5)) {
      return "Spring Bank Holiday";
    }
    if (date == LastMonday(year, 8)) {
      return "Summer Bank Holiday";
    }
    (DateTime christmas, DateTime boxing) = ChristmasHolidays(year);
    return date == christmas ? "Christmas Day" : date == boxing ? "Boxing Day" : null;
  }

  /// <summary>
  /// Which kind of day a date is, for shading it, given which kinds are wanted and which wins when a bank holiday falls on a
  /// Jewish one
  /// </summary>
  public static PixataHebrewDayType DayType(DateTime date, bool shabbosOrYomTov, bool otherNonWorkDays, bool bankHolidays,
                                            PixataBankHolidayClashPriority clashPriority = PixataBankHolidayClashPriority.HebrewFirst) {
    bool isShabbosOrYomTov = shabbosOrYomTov && (date.DayOfWeek == DayOfWeek.Saturday || YomTovName(date) is not null);
    bool isOtherNonWorkDay = otherNonWorkDays && OtherNonWorkDayName(date) is not null;
    bool isBankHoliday = bankHolidays && BankHolidayName(date) is not null;
    if (isBankHoliday && clashPriority == PixataBankHolidayClashPriority.BankHolidayFirst) {
      return PixataHebrewDayType.BankHoliday;
    }
    return isShabbosOrYomTov ? PixataHebrewDayType.ShabbosOrYomTov
      : isOtherNonWorkDay ? PixataHebrewDayType.OtherNonWorkDay
      : isBankHoliday ? PixataHebrewDayType.BankHoliday
      : PixataHebrewDayType.None;
  }

  /// <summary>
  /// The names of the kinds of day wanted on a date, such as "Shabbos / Chol Hamoed Succos", joined with slashes, with the
  /// bank holiday first or last as <paramref name="clashPriority"/> says. Empty if there are none
  /// </summary>
  public static string DayNames(DateTime date, bool shabbosOrYomTov, bool otherNonWorkDays, bool bankHolidays,
                                PixataBankHolidayClashPriority clashPriority = PixataBankHolidayClashPriority.HebrewFirst) {
    List<string> names = [];
    if (shabbosOrYomTov && date.DayOfWeek == DayOfWeek.Saturday) {
      names.Add("Shabbos");
    }
    if (shabbosOrYomTov && YomTovName(date) is { } yomTov) {
      names.Add(yomTov);
    }
    if (otherNonWorkDays && OtherNonWorkDayName(date) is { } other) {
      names.Add(other);
    }
    if (bankHolidays && BankHolidayName(date) is { } bankHoliday) {
      names.Insert(clashPriority == PixataBankHolidayClashPriority.BankHolidayFirst ? 0 : names.Count, bankHoliday);
    }
    return string.Join(" / ", names);
  }

  private static int NissanMonth(int year) =>
    Calendar.GetMonthsInYear(year) == 13 ? 8 : 7;

  private static DateTime MondaySubstitute(DateTime date) =>
    date.DayOfWeek switch {
      DayOfWeek.Saturday => date.AddDays(2),
      DayOfWeek.Sunday => date.AddDays(1),
      _ => date
    };

  // Christmas Day and Boxing Day, each moved to the next weekday the other isn't on if it falls at a weekend
  private static (DateTime Christmas, DateTime Boxing) ChristmasHolidays(int year) {
    DateTime christmas = new(year, 12, 25);
    return christmas.DayOfWeek switch {
      DayOfWeek.Friday => (christmas, christmas.AddDays(3)),
      DayOfWeek.Saturday => (christmas.AddDays(2), christmas.AddDays(3)),
      DayOfWeek.Sunday => (christmas.AddDays(2), christmas.AddDays(1)),
      _ => (christmas, christmas.AddDays(1))
    };
  }

  private static DateTime FirstMonday(int year, int month) {
    DateTime date = new(year, month, 1);
    while (date.DayOfWeek != DayOfWeek.Monday) {
      date = date.AddDays(1);
    }
    return date;
  }

  private static DateTime LastMonday(int year, int month) {
    DateTime date = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);
    while (date.DayOfWeek != DayOfWeek.Monday) {
      date = date.AddDays(-1);
    }
    return date;
  }

  // The Gregorian date of Easter Sunday, by the anonymous Gregorian algorithm
  private static DateTime EasterSunday(int year) {
    int a = year % 19;
    int b = year / 100;
    int c = year % 100;
    int d = b / 4;
    int e = b % 4;
    int f = (b + 8) / 25;
    int g = (b - f + 1) / 3;
    int h = (19 * a + b - d - g + 15) % 30;
    int i = c / 4;
    int k = c % 4;
    int l = (32 + 2 * e + 2 * i - h - k) % 7;
    int m = (a + 11 * h + 22 * l) / 451;
    int month = (h + l - 7 * m + 114) / 31;
    int day = (h + l - 7 * m + 114) % 31 + 1;
    return new(year, month, day);
  }
}
