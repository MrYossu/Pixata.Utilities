using System;

namespace Pixata.Blazor.Sample.Pages;

public partial class CarouselSample {
  // A simple landscape (a sky, a sun or moon, hills behind and the ground in front) as an SVG data URL, so the sample
  // doesn't need any picture files
  private static string Picture(string skyTop, string skyBottom, string sun, string hills, string ground) {
    string svg = $"""
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 800 400" preserveAspectRatio="xMidYMid slice">
        <defs><linearGradient id="sky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{skyTop}"/><stop offset="1" stop-color="{skyBottom}"/></linearGradient></defs>
        <rect width="800" height="400" fill="url(#sky)"/>
        <circle cx="610" cy="110" r="46" fill="{sun}"/>
        <path d="M0 290L140 175L260 255L390 140L540 265L660 190L800 275V400H0Z" fill="{hills}"/>
        <path d="M0 340Q200 285 400 330T800 320V400H0Z" fill="{ground}"/>
      </svg>
      """;
    return $"data:image/svg+xml,{Uri.EscapeDataString(svg)}";
  }
}
