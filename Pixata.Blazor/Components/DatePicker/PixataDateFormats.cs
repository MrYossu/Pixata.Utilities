using System.Collections.Generic;

namespace Pixata.Blazor.Components;

/// <summary>
/// Ready-made values for the <c>Format</c> parameter of <see cref="PixataDatePicker{TValue}"/>,
/// <see cref="PixataDateRangePicker{TValue}"/> and <see cref="PixataDateInput{TValue}"/>. They are ordinary .NET date
/// formats, so any other format can be used instead. The slashes are quoted, as an unquoted one in a .NET format is replaced
/// with the culture's own separator, such as a dot in German
/// </summary>
public static class PixataDateFormats {
  /// <summary>
  /// 10 April 2026. The default for the date picker and the date range picker, as it can't be misread
  /// </summary>
  public const string Long = "d MMMM yyyy";

  /// <summary>
  /// 10 Apr 2026
  /// </summary>
  public const string Medium = "d MMM yyyy";

  /// <summary>
  /// 10 Apr '26
  /// </summary>
  public const string MediumShortYear = @"d MMM \'yy";

  /// <summary>
  /// DD/MM/YYYY, so 10/04/2026 for 10th April 2026
  /// </summary>
  public const string DayMonthYear = "dd'/'MM'/'yyyy";

  /// <summary>
  /// DD/MM/YY, so 10/04/26 for 10th April 2026
  /// </summary>
  public const string DayMonthShortYear = "dd'/'MM'/'yy";

  /// <summary>
  /// MM/DD/YYYY, so 04/10/2026 for 10th April 2026
  /// </summary>
  public const string MonthDayYear = "MM'/'dd'/'yyyy";

  /// <summary>
  /// MM/DD/YY, so 04/10/26 for 10th April 2026
  /// </summary>
  public const string MonthDayShortYear = "MM'/'dd'/'yy";

  /// <summary>
  /// All of the formats, for giving the user a choice of them
  /// </summary>
  public static IReadOnlyList<string> All { get; } = [Long, Medium, MediumShortYear, DayMonthYear, DayMonthShortYear, MonthDayYear, MonthDayShortYear];
}
