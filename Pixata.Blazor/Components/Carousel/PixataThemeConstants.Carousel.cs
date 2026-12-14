namespace Pixata.Blazor.Components;

public static partial class PixataThemeConstants {
  /// <summary>
  /// The values for <see cref="PixataCarousel{TItem}.ThemeColor"/>
  /// </summary>
  public static class Carousel {
    public static class ThemeColor {
      /// <summary>
      /// Light arrows, pager and pause button, which show up on dark items, such as most photos. The default
      /// </summary>
      public const string Light = "light";

      /// <summary>
      /// Dark arrows, pager and pause button, which show up on light items
      /// </summary>
      public const string Dark = "dark";
    }
  }
}
