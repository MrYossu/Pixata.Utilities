# Carousel

>Part of [Pixata.Blazor](Readme.md)

`PixataCarousel` shows a set of items one at a time, such as pictures, announcements or quotes. The user moves between them with the arrows, the pager's dots, a sideways swipe on a touch screen, or the arrow keys, and by default the carousel moves on by itself every five seconds, sliding the next item in. It has the same parameters as Telerik's Carousel, so markup moves across by changing the component's name.

See the [live demo](https://test.pixata.co.uk/CarouselSample) for how it looks, and the [source for that page](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor.Sample/Pages/CarouselSample.razor) for the code.

## Setup

There is nothing to register. Add the stylesheet to your host page if you haven't already (see [Styling](Readme.Styling.md))...

```xml
<link rel="stylesheet" href="_content/Pixata.Blazor/pixata.css" />
```

...and add `@using Pixata.Blazor.Components` to your `_Imports.razor`. The carousel uses the package's shared script, which it loads itself.

## Basic use

Give it the items in `Data`, and a `Template` to draw each one. The template's `context` is the item...

```razor
<PixataCarousel Data="_photos" Height="300px" AriaLabel="Our latest projects">
  <Template>
    <img src="@context.Url" alt="@context.Description" />
  </Template>
</PixataCarousel>

@code {
  private record Photo(string Url, string Description);

  private readonly List<Photo> _photos = [
    new("/images/kitchen.jpg", "A fitted kitchen"),
    new("/images/garden.jpg", "A landscaped garden")
  ];
}
```

A picture on its own (an `<img>` that is the template's only element) fills the item, cropped to fit, so it works without any CSS of your own. Anything else is laid out as you'd expect inside a block of the carousel's width.

With a `Height`, every item is that tall, and its content should fill it (`height: 100%`). Without one, the carousel is as tall as the item being shown, so it changes height if the items do. Unlike Telerik's, it isn't zero pixels high without a `Height`. It's as wide as its container, unless you give it a `Width`.

Only the item being shown is rendered, so pictures further on aren't loaded until they're needed. The item it replaced is kept, hidden, until the next move, so that it can slide out as the new one slides in.

## Moving between the items

`Page` is the item shown, counting from 1, and `@bind-Page` keeps a field up to date as the carousel moves, whether the user moved it or it moved by itself...

```razor
<PixataCarousel Data="_photos" Height="300px" @bind-Page="_page">
  ...
</PixataCarousel>

<p>Showing @_page of @_photos.Count</p>

@code {
  private int _page = 1;
}
```

Setting `Page` moves the carousel to that item. A page past either end shows the first or last item.

| Input | What it does |
| --- | --- |
| The arrows | Show the previous or next item |
| The pager's dots | Show that item |
| Swipe left or right | Shows the next or previous item (the other way round in a right-to-left page). Swiping up and down still scrolls the page |
| Left and Right arrow keys, when one of the carousel's buttons has the focus | Show the previous or next item (the other way round in a right-to-left page) |
| Home and End, when one of the carousel's buttons has the focus | Show the first or last item |

With `LoopPages` (true by default), moving on from the last item goes back to the first, and moving back from the first goes to the last. Without it, the arrows are disabled at the ends.

The page can also move the carousel itself, with a reference to it...

```razor
<PixataCarousel @ref="_carousel" Data="_photos" Height="300px" Arrows="false">
  ...
</PixataCarousel>

<PixataButton OnClick="@(() => _carousel.Previous())">Back</PixataButton>
<PixataButton OnClick="@(() => _carousel.Next())">On</PixataButton>

@code {
  private PixataCarousel<Photo> _carousel = null!;
}
```

| Method | What it does |
| --- | --- |
| `Next()` | Shows the next item, as the next arrow does |
| `Previous()` | Shows the previous item, as the previous arrow does |
| `Pause()` | Stops the carousel moving by itself, as the pause button does |
| `Play()` | Starts it moving by itself again |
| `Rebind()` | Reads `Data` again, for when you've added items to or removed them from the same collection, rather than giving it a new one |

## Moving by itself

With `AutomaticPageChange` (true by default), the carousel moves on to the next item every `AutomaticPageChangeInterval` milliseconds (5000 by default). Without `LoopPages`, it stops at the last item. It only starts once the page is interactive, so a prerendered page shows the first item until then.

It pauses...

- while the pointer is over it, so the user can read an item without it going
- while the keyboard focus is in it (after tabbing to one of its buttons, or to something in an item), so it doesn't change under someone using the keyboard or a screen reader
- when the user clicks the pause button, until they click it again (it then shows a play icon)

Each time it starts again, and each time the user moves it, the item shown gets the full interval.

The pause button is in the bottom left-hand corner (right-hand in a right-to-left page). People who can't take things in quickly, or who are distracted by movement, need a way to stop it, so it's shown by default. Set `ShowPauseButton="false"` to leave it out, such as when the items move slowly enough, or the page has a pause button of its own that calls `Pause()` and `Play()`.

The items slide for `--pixata-blazor-carousel-duration` (`.4s`). For people who have asked their system for reduced motion, they change without sliding.

## Right to left

In a right-to-left page (or inside an element with `dir="rtl"`), the next item comes in from the left, the previous arrow is on the right, the arrows point the other way, the dots run from right to left, and swipes and the arrow keys go the other way, so moving towards the end of the line always means the next item.

## Accessibility

The carousel follows the [WAI-ARIA carousel pattern](https://www.w3.org/WAI/ARIA/apg/patterns/carousel/). It's a region with `aria-roledescription="carousel"`, so give it an `AriaLabel` that says what's in it. The item shown is a group with `aria-roledescription="slide"`, labelled "2 of 5" (see `SlideLabel`), and the item sliding out is hidden from screen readers and can't be tabbed into. The pause button comes first, before the arrows and the items, so it's the first thing the keyboard reaches. Screen readers are told about each new item when the user moves the carousel, but not when it moves by itself, as that would interrupt whatever they were reading.

## Parameters

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Data` | `IEnumerable<TItem>` | | The items |
| `Template` | `RenderFragment<TItem>` | | Draws an item. Without one, the item's `ToString()` is shown |
| `Page` | `int` | `1` | The item shown, counting from 1. Use `@bind-Page` for two-way binding |
| `PageChanged` | `EventCallback<int>` | | Raised with the new page when the carousel moves. Set for you by `@bind-Page` |
| `Arrows` | `bool` | `true` | Whether to show the previous and next arrows |
| `Pageable` | `bool` | `true` | Whether to show the pager, a dot for each item, over the bottom of the carousel |
| `LoopPages` | `bool` | `true` | Whether to go round from the last item to the first, and from the first to the last |
| `AutomaticPageChange` | `bool` | `true` | Whether to move on to the next item by itself |
| `AutomaticPageChangeInterval` | `int` | `5000` | How long each item is shown for, in milliseconds, when moving by itself |
| `ShowPauseButton` | `bool` | `true` | Whether to show the pause button when the carousel moves by itself |
| `Width` | `string` | | The width, as a CSS length (eg `"600px"`). As wide as its container by default |
| `Height` | `string` | | The height, as a CSS length (eg `"300px"`). As tall as the item shown by default |
| `ThemeColor` | `string` | `"light"` | The colour of the arrows, the dots and the pause button: `"light"`, which shows up on dark items such as most photos, or `"dark"`, which shows up on light ones. The values are in `PixataThemeConstants.Carousel.ThemeColor` |
| `Id` | `string` | | The `id` of the outer element |
| `Class` | `string` | | Extra CSS classes for the outer element |
| `AriaLabel` | `string` | | The carousel's accessible name, eg `"Latest news"` |
| `PreviousButtonLabel` | `string` | `"Previous"` | The tooltip and accessible name of the previous arrow |
| `NextButtonLabel` | `string` | `"Next"` | The tooltip and accessible name of the next arrow |
| `PauseButtonLabel` | `string` | `"Pause"` | The tooltip and accessible name of the pause button while the carousel is moving by itself |
| `PlayButtonLabel` | `string` | `"Play"` | The tooltip and accessible name of the pause button once the user has paused it |
| `PageButtonLabel` | `string` | `"Page {0}"` | The tooltip and accessible name of each dot, where `{0}` is its page and `{1}` the number of pages |
| `SlideLabel` | `string` | `"{0} of {1}"` | What screen readers call the item shown, where `{0}` is its page and `{1}` the number of pages |

Any other attributes are rendered on the outer element.

The five labels are there so you can translate them...

```razor
<PixataCarousel Data="_items" PreviousButtonLabel="הקודם" NextButtonLabel="הבא" PauseButtonLabel="השהה" PlayButtonLabel="הפעל"
                PageButtonLabel="עמוד {0}" SlideLabel="{0} מתוך {1}">
  ...
</PixataCarousel>
```

## Styling

The carousel is styled by these custom properties, which you can set on `:root` or on a particular carousel...

| Property | Default |
| --- | --- |
| `--pixata-blazor-carousel-bg` | `transparent`, the background behind the items |
| `--pixata-blazor-carousel-border-radius` | `--pixata-blazor-border-radius` |
| `--pixata-blazor-carousel-duration` | `.4s`, how long an item takes to slide in |
| `--pixata-blazor-carousel-easing` | `ease-in-out` |
| `--pixata-blazor-carousel-control-size` | `--pixata-blazor-touch-target` (`2.5rem`), the size of the arrows and the pause button |
| `--pixata-blazor-carousel-control-offset` | `.5rem`, how far the arrows, the pause button and the dots are from the edges |
| `--pixata-blazor-carousel-dot-size` | `.625rem` |
| `--pixata-blazor-carousel-light-color`, `--pixata-blazor-carousel-light-bg`, `--pixata-blazor-carousel-light-hover-bg` | The icon colour and the background of the buttons with the light `ThemeColor`: dark grey on translucent white |
| `--pixata-blazor-carousel-light-dot`, `--pixata-blazor-carousel-light-dot-active`, `--pixata-blazor-carousel-light-dot-ring` | The dots with the light `ThemeColor`: translucent white, white when current, with a thin dark ring |
| `--pixata-blazor-carousel-dark-color`, `--pixata-blazor-carousel-dark-bg`, `--pixata-blazor-carousel-dark-hover-bg` | The same with the dark `ThemeColor`: white on translucent black |
| `--pixata-blazor-carousel-dark-dot`, `--pixata-blazor-carousel-dark-dot-active`, `--pixata-blazor-carousel-dark-dot-ring` | The dots with the dark `ThemeColor`: translucent black, nearly black when current, with a thin light ring |

The elements have these classes...

| Class | Element |
| --- | --- |
| `pixata-blazor-carousel`, with `pixata-blazor-carousel-light` or `pixata-blazor-carousel-dark` | The outer element |
| `pixata-blazor-carousel-viewport` | The box the items slide in |
| `pixata-blazor-carousel-item`, with `pixata-blazor-carousel-item-active` or `pixata-blazor-carousel-item-leaving` | An item: the one shown, or the one it replaced. While they slide, they also have `pixata-blazor-carousel-enter-next` or `pixata-blazor-carousel-enter-previous`, and `pixata-blazor-carousel-leave-next` or `pixata-blazor-carousel-leave-previous` |
| `pixata-blazor-carousel-control` | All of the buttons |
| `pixata-blazor-carousel-arrow`, with `pixata-blazor-carousel-prev` or `pixata-blazor-carousel-next` | The arrows |
| `pixata-blazor-carousel-pause` | The pause button |
| `pixata-blazor-carousel-pager` | The row of dots |
| `pixata-blazor-carousel-pager-item`, with `pixata-blazor-active` on the current one | A dot. The dot itself is drawn by its `::before` |
