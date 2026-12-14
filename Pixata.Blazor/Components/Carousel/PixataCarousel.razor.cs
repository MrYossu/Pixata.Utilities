using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Pixata.Blazor.Components;

/// <summary>
/// Shows the items in <see cref="Data"/> one at a time, drawn by <see cref="Template"/>, such as pictures or announcements.
/// The user moves between them with the arrows, the pager, a swipe or the arrow keys, and by default they move on by
/// themselves every five seconds, pausing while the pointer is over the carousel or the keyboard is in it. It has the same
/// parameters as Telerik's Carousel
/// </summary>
public partial class PixataCarousel<TItem> {
  // How far (in CSS pixels) the pointer has to move sideways between going down and coming up to count as a swipe
  private const double SwipeDistance = 40;

  /// <summary>
  /// The items to show, one at a time
  /// </summary>
  [Parameter]
  public IEnumerable<TItem>? Data { get; set; }

  /// <summary>
  /// Draws an item. Without one, the item's <c>ToString()</c> is shown
  /// </summary>
  [Parameter]
  public RenderFragment<TItem>? Template { get; set; }

  /// <summary>
  /// The item shown, counting from 1. Use <c>@bind-Page</c> for two-way binding. A page past either end shows the first or
  /// last item
  /// </summary>
  [Parameter]
  public int Page { get; set; } = 1;

  /// <summary>
  /// Raised with the new page (counting from 1) when the carousel moves to another item, whether the user moved it or it
  /// moved by itself. Set for you by <c>@bind-Page</c>
  /// </summary>
  [Parameter]
  public EventCallback<int> PageChanged { get; set; }

  /// <summary>
  /// Whether to show the previous and next arrows. True by default
  /// </summary>
  [Parameter]
  public bool Arrows { get; set; } = true;

  /// <summary>
  /// Whether to show the pager, a dot for each item, over the bottom of the carousel. True by default
  /// </summary>
  [Parameter]
  public bool Pageable { get; set; } = true;

  /// <summary>
  /// Whether moving on from the last item goes back to the first, and moving back from the first goes to the last. True by
  /// default. When false, the arrows are disabled at the ends, and the carousel stops moving by itself at the last item
  /// </summary>
  [Parameter]
  public bool LoopPages { get; set; } = true;

  /// <summary>
  /// Whether the carousel moves on to the next item by itself, every <see cref="AutomaticPageChangeInterval"/>
  /// milliseconds. True by default. It pauses while the pointer is over it, while the keyboard focus is in it, and when the
  /// user clicks the pause button
  /// </summary>
  [Parameter]
  public bool AutomaticPageChange { get; set; } = true;

  /// <summary>
  /// How long each item is shown for, in milliseconds, when <see cref="AutomaticPageChange"/> is true. 5000 by default
  /// </summary>
  [Parameter]
  public int AutomaticPageChangeInterval { get; set; } = 5000;

  /// <summary>
  /// Whether to show a button that pauses and restarts the automatic page change, when <see cref="AutomaticPageChange"/> is
  /// true. True by default, as people who can't read or take in the items quickly need a way to stop them moving
  /// </summary>
  [Parameter]
  public bool ShowPauseButton { get; set; } = true;

  /// <summary>
  /// The width, as a CSS length (eg <c>"600px"</c>). The carousel is as wide as its container by default
  /// </summary>
  [Parameter]
  public string? Width { get; set; }

  /// <summary>
  /// The height, as a CSS length (eg <c>"300px"</c>). Without it, the carousel is as tall as the item being shown, so it
  /// changes height if the items do
  /// </summary>
  [Parameter]
  public string? Height { get; set; }

  /// <summary>
  /// The colour of the arrows, the pager and the pause button: <c>"light"</c> (the default), which shows up on dark items,
  /// or <c>"dark"</c>, which shows up on light ones. The values are in <see cref="PixataThemeConstants.Carousel.ThemeColor"/>
  /// </summary>
  [Parameter]
  public string? ThemeColor { get; set; }

  [Parameter]
  public string? Id { get; set; }

  /// <summary>
  /// Extra CSS classes for the carousel's outer element
  /// </summary>
  [Parameter]
  public string? Class { get; set; }

  /// <summary>
  /// The carousel's accessible name, eg <c>"Latest news"</c>, which screen readers announce along with "carousel"
  /// </summary>
  [Parameter]
  public string? AriaLabel { get; set; }

  /// <summary>
  /// The tooltip and accessible name of the previous arrow. <c>"Previous"</c> by default
  /// </summary>
  [Parameter]
  public string PreviousButtonLabel { get; set; } = "Previous";

  /// <summary>
  /// The tooltip and accessible name of the next arrow. <c>"Next"</c> by default
  /// </summary>
  [Parameter]
  public string NextButtonLabel { get; set; } = "Next";

  /// <summary>
  /// The tooltip and accessible name of the pause button while the carousel is moving by itself. <c>"Pause"</c> by default
  /// </summary>
  [Parameter]
  public string PauseButtonLabel { get; set; } = "Pause";

  /// <summary>
  /// The tooltip and accessible name of the pause button once the user has paused the carousel. <c>"Play"</c> by default
  /// </summary>
  [Parameter]
  public string PlayButtonLabel { get; set; } = "Play";

  /// <summary>
  /// The tooltip and accessible name of each of the pager's dots, where <c>{0}</c> is its page and <c>{1}</c> the number of
  /// pages. <c>"Page {0}"</c> by default
  /// </summary>
  [Parameter]
  public string PageButtonLabel { get; set; } = "Page {0}";

  /// <summary>
  /// What screen readers call the item being shown, where <c>{0}</c> is its page and <c>{1}</c> the number of pages.
  /// <c>"{0} of {1}"</c> by default
  /// </summary>
  [Parameter]
  public string SlideLabel { get; set; } = "{0} of {1}";

  /// <summary>
  /// Any other attributes are rendered on the carousel's outer element
  /// </summary>
  [Parameter(CaptureUnmatchedValues = true)]
  public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

  private ElementReference _root;
  private List<TItem> _items = [];
  private int _index;
  // The item that was showing before the last move. It slides out as the new one slides in, and is then hidden by its
  // animation. Blazor has no animationend event to take it away, so it stays (hidden, inert and out of sight) until the
  // next move, which keeps the component in it alive if it moves straight back
  private int? _leavingIndex;
  // 1 when the last move was forwards, -1 when it was backwards, and 0 before anything has moved, so the first item doesn't
  // slide in when the page loads
  private int _direction;
  private int _lastPage = int.MinValue;
  private bool _lastAutomaticPageChange;
  private int _lastInterval;
  private bool _interactive;
  private bool _hovered;
  private bool _keyboardFocus;
  private bool _pausedByUser;
  private double? _pointerDownX;
  private double _pointerDownY;
  private CancellationTokenSource? _timer;

  private string RootClass =>
    PixataCss.Classes("pixata-blazor-carousel",
      $"pixata-blazor-carousel-{(string.IsNullOrWhiteSpace(ThemeColor) ? PixataThemeConstants.Carousel.ThemeColor.Light : ThemeColor)}",
      Class);

  private string? RootStyle {
    get {
      string style = $"{(string.IsNullOrWhiteSpace(Width) ? "" : $"width:{Width};")}{(string.IsNullOrWhiteSpace(Height) ? "" : $"height:{Height};")}";
      return style == "" ? null : style;
    }
  }

  private bool MovesByItself =>
    AutomaticPageChange && AutomaticPageChangeInterval > 0 && _items.Count > 1;

  private bool IsPaused =>
    _pausedByUser || _hovered || _keyboardFocus;

  /// <summary>
  /// Whether the carousel is moving by itself now, in which case screen readers aren't told about each new item
  /// </summary>
  private bool IsRotating =>
    MovesByItself && !IsPaused;

  private bool CanGoNext =>
    _items.Count > 1 && (LoopPages || _index < _items.Count - 1);

  private bool CanGoPrevious =>
    _items.Count > 1 && (LoopPages || _index > 0);

  private bool ShowsArrows =>
    Arrows && _items.Count > 1;

  private bool ShowsPager =>
    Pageable && _items.Count > 1;

  private bool ShowsPauseButton =>
    ShowPauseButton && MovesByItself;

  private string ItemClass(bool active) =>
    active
      ? PixataCss.Classes("pixata-blazor-carousel-item", "pixata-blazor-carousel-item-active", _direction switch {
        > 0 => "pixata-blazor-carousel-enter-next",
        < 0 => "pixata-blazor-carousel-enter-previous",
        _ => null
      })
      : PixataCss.Classes("pixata-blazor-carousel-item", "pixata-blazor-carousel-item-leaving",
        _direction < 0 ? "pixata-blazor-carousel-leave-previous" : "pixata-blazor-carousel-leave-next");

  protected override void OnParametersSet() {
    _items = Data?.ToList() ?? [];
    if (Page != _lastPage) {
      _lastPage = Page;
      int target = Clamp(Page - 1);
      MoveTo(target, target > _index ? 1 : -1);
    }
    KeepInRange();
    if (_interactive && (AutomaticPageChange != _lastAutomaticPageChange || AutomaticPageChangeInterval != _lastInterval)) {
      RestartTimer();
    }
    _lastAutomaticPageChange = AutomaticPageChange;
    _lastInterval = AutomaticPageChangeInterval;
  }

  protected override void OnAfterRender(bool firstRender) {
    if (firstRender) {
      // Not called while prerendering, so the timer only starts once the page is interactive
      _interactive = true;
      RestartTimer();
    }
  }

  /// <summary>
  /// Moves to the next item, or to the first one from the last if <see cref="LoopPages"/> is true
  /// </summary>
  public Task Next() =>
    InvokeAsync(async () => {
      await Step(1);
      RestartTimer();
      StateHasChanged();
    });

  /// <summary>
  /// Moves to the previous item, or to the last one from the first if <see cref="LoopPages"/> is true
  /// </summary>
  public Task Previous() =>
    InvokeAsync(async () => {
      await Step(-1);
      RestartTimer();
      StateHasChanged();
    });

  /// <summary>
  /// Stops the carousel moving by itself, as the pause button does, until <see cref="Play"/> is called or the user clicks
  /// the button again
  /// </summary>
  public Task Pause() =>
    InvokeAsync(() => {
      _pausedByUser = true;
      StateHasChanged();
    });

  /// <summary>
  /// Undoes <see cref="Pause"/> (or the user's click on the pause button), so the carousel moves by itself again, if
  /// <see cref="AutomaticPageChange"/> is true
  /// </summary>
  public Task Play() =>
    InvokeAsync(() => {
      UpdatePause(() => _pausedByUser = false);
      StateHasChanged();
    });

  /// <summary>
  /// Reads <see cref="Data"/> again and redraws the carousel, for when items have been added to or removed from the same
  /// collection
  /// </summary>
  public Task Rebind() =>
    InvokeAsync(() => {
      _items = Data?.ToList() ?? [];
      KeepInRange();
      StateHasChanged();
    });

  public void Dispose() {
    StopTimer();
    GC.SuppressFinalize(this);
  }

  private int Clamp(int index) =>
    _items.Count == 0 ? 0 : Math.Clamp(index, 0, _items.Count - 1);

  private void KeepInRange() {
    _index = Clamp(_index);
    if (_leavingIndex is { } leaving && (leaving >= _items.Count || leaving == _index)) {
      _leavingIndex = null;
    }
  }

  /// <summary>
  /// Shows the item at <paramref name="index"/>, sliding it in from the side <paramref name="direction"/> says, once the
  /// carousel is interactive
  /// </summary>
  private void MoveTo(int index, int direction) {
    if (index == _index) {
      return;
    }
    _leavingIndex = _interactive ? _index : null;
    _direction = _interactive ? direction : 0;
    _index = index;
  }

  private async Task GoTo(int index, int direction) {
    if (_items.Count == 0 || index == _index) {
      return;
    }
    MoveTo(index, direction);
    await PageChanged.InvokeAsync(_index + 1);
  }

  private async Task Step(int direction) {
    if (direction > 0 ? !CanGoNext : !CanGoPrevious) {
      return;
    }
    await GoTo((_index + direction + _items.Count) % _items.Count, direction);
  }

  private async Task ClickNext() {
    await Step(1);
    RestartTimer();
  }

  private async Task ClickPrevious() {
    await Step(-1);
    RestartTimer();
  }

  private async Task ClickPage(int index) {
    await GoTo(index, index > _index ? 1 : -1);
    RestartTimer();
  }

  private void TogglePause() =>
    UpdatePause(() => _pausedByUser = !_pausedByUser);

  private async Task ControlKeyDown(KeyboardEventArgs e) {
    UpdatePause(() => _keyboardFocus = true);
    switch (e.Key) {
      case "ArrowLeft" or "ArrowRight":
        // The arrow that points at the next item: right, or left in a right-to-left page
        bool forwards = e.Key == "ArrowRight" != await IsRightToLeft();
        await Step(forwards ? 1 : -1);
        break;
      case "Home":
        await GoTo(0, -1);
        break;
      case "End":
        await GoTo(_items.Count - 1, 1);
        break;
    }
  }

  private void KeyUp(KeyboardEventArgs e) {
    // Tabbing into the carousel, or from one of its buttons to another, ends with the key coming up inside it
    if (e.Key == "Tab") {
      UpdatePause(() => _keyboardFocus = true);
    }
  }

  private void FocusOut() =>
    UpdatePause(() => _keyboardFocus = false);

  private void PointerEnter() =>
    UpdatePause(() => _hovered = true);

  private void PointerLeave() =>
    UpdatePause(() => _hovered = false);

  private void PointerDown(PointerEventArgs e) {
    if (!e.IsPrimary) {
      return;
    }
    _pointerDownX = e.ClientX;
    _pointerDownY = e.ClientY;
  }

  private void PointerCancel() =>
    _pointerDownX = null;

  private async Task PointerUp(PointerEventArgs e) {
    if (_pointerDownX is not { } startX || !e.IsPrimary) {
      return;
    }
    _pointerDownX = null;
    double distance = e.ClientX - startX;
    if (Math.Abs(distance) < SwipeDistance || Math.Abs(distance) < Math.Abs(e.ClientY - _pointerDownY)) {
      return;
    }
    // A swipe to the left brings in the next item, or a swipe to the right in a right-to-left page
    bool forwards = distance < 0 != await IsRightToLeft();
    await Step(forwards ? 1 : -1);
    RestartTimer();
  }

  private Task<bool> IsRightToLeft() =>
    PixataJs.Invoke(Js, "isRightToLeft", false, _root);

  /// <summary>
  /// Makes a change to what pauses the carousel, and starts the timer again if that change unpaused it, so the item now
  /// showing gets its full time
  /// </summary>
  private void UpdatePause(Action change) {
    bool wasPaused = IsPaused;
    change();
    if (wasPaused && !IsPaused) {
      RestartTimer();
    }
  }

  private void RestartTimer() {
    StopTimer();
    if (!_interactive || !AutomaticPageChange || AutomaticPageChangeInterval <= 0) {
      return;
    }
    CancellationTokenSource timer = new();
    _timer = timer;
    _ = Rotate(timer.Token);
  }

  private void StopTimer() {
    _timer?.Cancel();
    _timer?.Dispose();
    _timer = null;
  }

  private async Task Rotate(CancellationToken token) {
    try {
      while (!token.IsCancellationRequested) {
        await Task.Delay(AutomaticPageChangeInterval, token);
        await InvokeAsync(async () => {
          if (token.IsCancellationRequested || IsPaused || !CanGoNext) {
            return;
          }
          await Step(1);
          StateHasChanged();
        });
      }
    }
    catch (OperationCanceledException) {
    }
    catch (ObjectDisposedException) {
      // The circuit went while the timer was running
    }
    catch (Exception ex) {
      // Eg a PageChanged handler that threw, which would otherwise be lost, as nothing awaits the timer
      await DispatchExceptionAsync(ex);
    }
  }
}
