using System;
using System.Collections.Generic;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.Blazor.Components;

namespace Pixata.Blazor.Tests.Components;

[TestClass]
public class Carousel_Tests {
  private static readonly List<string> Colours = ["Red", "Green", "Blue"];

  private BunitContext _ctx = null!;

  [TestInitialize]
  public void Initialise() =>
    _ctx = PixataTestContext.Create();

  [TestCleanup]
  public void Cleanup() =>
    _ctx.Dispose();

  // AutomaticPageChange is off unless a test is about it, so the timer can't move the carousel in the middle of a test
  private IRenderedComponent<PixataCarousel<string>> Render(Action<ComponentParameterCollectionBuilder<PixataCarousel<string>>>? parameters = null, bool automatic = false) =>
    _ctx.Render<PixataCarousel<string>>(p => {
      p.Add(c => c.Data, Colours)
        .Add(c => c.AutomaticPageChange, automatic)
        .Add(c => c.Template, colour => $"<span class=\"colour\">{colour}</span>");
      parameters?.Invoke(p);
    });

  private static IElement Active(IRenderedComponent<PixataCarousel<string>> carousel) =>
    carousel.Find(".pixata-blazor-carousel-item-active");

  private static string ActiveText(IRenderedComponent<PixataCarousel<string>> carousel) =>
    Active(carousel).TextContent.Trim();

  [TestMethod]
  public void Renders_OnlyTheItemForPage_LabelledForScreenReaders() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p.Add(c => c.Page, 2));

    IElement root = carousel.Find(".pixata-blazor-carousel");
    Assert.AreEqual("region", root.GetAttribute("role"));
    Assert.AreEqual("carousel", root.GetAttribute("aria-roledescription"));
    Assert.AreEqual(1, carousel.FindAll(".pixata-blazor-carousel-item").Count);
    Assert.AreEqual("Green", ActiveText(carousel));
    Assert.AreEqual("slide", Active(carousel).GetAttribute("aria-roledescription"));
    Assert.AreEqual("2 of 3", Active(carousel).GetAttribute("aria-label"));
    // Nothing slides in when the page loads
    Assert.IsFalse(Active(carousel).ClassList.Contains("pixata-blazor-carousel-enter-next"));
  }

  [TestMethod]
  public void WithoutATemplate_ShowsTheItemsText() {
    IRenderedComponent<PixataCarousel<string>> carousel = _ctx.Render<PixataCarousel<string>>(p => p
      .Add(c => c.Data, Colours)
      .Add(c => c.AutomaticPageChange, false));

    Assert.AreEqual("Red", ActiveText(carousel));
  }

  [TestMethod]
  public void Page_OutsideTheItems_ShowsTheNearestEnd() {
    Assert.AreEqual("Blue", ActiveText(Render(p => p.Add(c => c.Page, 7))));
    Assert.AreEqual("Red", ActiveText(Render(p => p.Add(c => c.Page, 0))));
  }

  [TestMethod]
  public void NoItems_RendersNoItemsOrControls() {
    IRenderedComponent<PixataCarousel<string>> carousel = _ctx.Render<PixataCarousel<string>>(p => p.Add(c => c.Data, []));

    Assert.AreEqual(0, carousel.FindAll(".pixata-blazor-carousel-item").Count);
    Assert.AreEqual(0, carousel.FindAll("button").Count);
  }

  [TestMethod]
  public void OneItem_HasNoArrowsPagerOrPauseButton() {
    IRenderedComponent<PixataCarousel<string>> carousel = _ctx.Render<PixataCarousel<string>>(p => p.Add(c => c.Data, ["Red"]));

    Assert.AreEqual("Red", ActiveText(carousel));
    Assert.AreEqual(0, carousel.FindAll("button").Count);
  }

  [TestMethod]
  public void NextArrow_MovesOn_RaisesPageChanged_AndSlidesTheItems() {
    int page = 0;
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.PageChanged, EventCallback.Factory.Create<int>(this, v => page = v)));

    carousel.Find(".pixata-blazor-carousel-next").Click();

    Assert.AreEqual(2, page);
    Assert.AreEqual("Green", ActiveText(carousel));
    Assert.IsTrue(Active(carousel).ClassList.Contains("pixata-blazor-carousel-enter-next"));
    IElement leaving = carousel.Find(".pixata-blazor-carousel-item-leaving");
    Assert.AreEqual("Red", leaving.TextContent.Trim());
    Assert.IsTrue(leaving.ClassList.Contains("pixata-blazor-carousel-leave-next"));
    Assert.AreEqual("true", leaving.GetAttribute("aria-hidden"));
    Assert.IsTrue(leaving.HasAttribute("inert"));

    // Only the last item to leave is kept
    carousel.Find(".pixata-blazor-carousel-next").Click();
    Assert.AreEqual(2, carousel.FindAll(".pixata-blazor-carousel-item").Count);
    Assert.AreEqual("Blue", ActiveText(carousel));
    Assert.AreEqual("Green", carousel.Find(".pixata-blazor-carousel-item-leaving").TextContent.Trim());
  }

  [TestMethod]
  public void PreviousArrow_SlidesTheOtherWay() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p.Add(c => c.Page, 2));

    carousel.Find(".pixata-blazor-carousel-prev").Click();

    Assert.AreEqual("Red", ActiveText(carousel));
    Assert.IsTrue(Active(carousel).ClassList.Contains("pixata-blazor-carousel-enter-previous"));
    Assert.IsTrue(carousel.Find(".pixata-blazor-carousel-item-leaving").ClassList.Contains("pixata-blazor-carousel-leave-previous"));
  }

  [TestMethod]
  public void LoopPages_GoesRoundFromTheLastToTheFirst() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p.Add(c => c.Page, 3));

    carousel.Find(".pixata-blazor-carousel-next").Click();
    Assert.AreEqual("Red", ActiveText(carousel));

    carousel.Find(".pixata-blazor-carousel-prev").Click();
    Assert.AreEqual("Blue", ActiveText(carousel));
  }

  [TestMethod]
  public void WithoutLoopPages_TheArrowsAreDisabledAtTheEnds() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p.Add(c => c.LoopPages, false));

    Assert.IsTrue(carousel.Find(".pixata-blazor-carousel-prev").HasAttribute("disabled"));
    Assert.IsFalse(carousel.Find(".pixata-blazor-carousel-next").HasAttribute("disabled"));

    carousel.Find(".pixata-blazor-carousel-next").Click();
    carousel.Find(".pixata-blazor-carousel-next").Click();

    Assert.AreEqual("Blue", ActiveText(carousel));
    Assert.IsTrue(carousel.Find(".pixata-blazor-carousel-next").HasAttribute("disabled"));
  }

  [TestMethod]
  public void Pager_HasADotForEachItem_AndGoesToTheOneClicked() {
    int page = 0;
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.PageChanged, EventCallback.Factory.Create<int>(this, v => page = v)));

    IReadOnlyList<IElement> dots = carousel.FindAll(".pixata-blazor-carousel-pager-item");
    Assert.AreEqual(3, dots.Count);
    Assert.AreEqual("true", dots[0].GetAttribute("aria-current"));
    Assert.AreEqual("Page 3", dots[2].GetAttribute("aria-label"));

    dots[2].Click();

    Assert.AreEqual(3, page);
    Assert.AreEqual("Blue", ActiveText(carousel));
    Assert.AreEqual("true", carousel.FindAll(".pixata-blazor-carousel-pager-item")[2].GetAttribute("aria-current"));
    Assert.IsNull(carousel.FindAll(".pixata-blazor-carousel-pager-item")[0].GetAttribute("aria-current"));
  }

  [TestMethod]
  public void ArrowsAndPager_CanBeTurnedOff() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.Arrows, false)
      .Add(c => c.Pageable, false));

    Assert.AreEqual(0, carousel.FindAll(".pixata-blazor-carousel-arrow").Count);
    Assert.AreEqual(0, carousel.FindAll(".pixata-blazor-carousel-pager").Count);
  }

  [TestMethod]
  public void Labels_CanBeTranslated() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.PreviousButtonLabel, "הקודם")
      .Add(c => c.NextButtonLabel, "הבא")
      .Add(c => c.PageButtonLabel, "{0}/{1}")
      .Add(c => c.SlideLabel, "Item {0}"));

    Assert.AreEqual("הקודם", carousel.Find(".pixata-blazor-carousel-prev").GetAttribute("aria-label"));
    Assert.AreEqual("הבא", carousel.Find(".pixata-blazor-carousel-next").GetAttribute("title"));
    Assert.AreEqual("2/3", carousel.FindAll(".pixata-blazor-carousel-pager-item")[1].GetAttribute("aria-label"));
    Assert.AreEqual("Item 1", Active(carousel).GetAttribute("aria-label"));
  }

  [TestMethod]
  public void ChangingPage_ShowsThatItem() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render();

    carousel.Render(p => p.Add(c => c.Page, 3));

    Assert.AreEqual("Blue", ActiveText(carousel));
    Assert.IsTrue(Active(carousel).ClassList.Contains("pixata-blazor-carousel-enter-next"));
  }

  [TestMethod]
  public void BindingPage_FollowsTheUsersMoves() {
    int bound = 1;
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.Page, bound)
      .Add(c => c.PageChanged, EventCallback.Factory.Create<int>(this, v => bound = v)));

    carousel.Find(".pixata-blazor-carousel-next").Click();
    carousel.Render(p => p.Add(c => c.Page, bound));

    Assert.AreEqual(2, bound);
    Assert.AreEqual("Green", ActiveText(carousel));
  }

  [TestMethod]
  public void Rebind_ReadsTheSameCollectionAgain() {
    List<string> colours = ["Red", "Green"];
    IRenderedComponent<PixataCarousel<string>> carousel = _ctx.Render<PixataCarousel<string>>(p => p
      .Add(c => c.Data, colours)
      .Add(c => c.AutomaticPageChange, false));
    Assert.AreEqual(2, carousel.FindAll(".pixata-blazor-carousel-pager-item").Count);

    colours.Add("Blue");
    carousel.InvokeAsync(() => carousel.Instance.Rebind());

    Assert.AreEqual(3, carousel.FindAll(".pixata-blazor-carousel-pager-item").Count);
  }

  [TestMethod]
  public void RemovingItems_KeepsThePageInRange() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p.Add(c => c.Page, 3));

    carousel.Render(p => p.Add(c => c.Data, ["Red", "Green"]));

    Assert.AreEqual("Green", ActiveText(carousel));
  }

  [TestMethod]
  public void NextAndPrevious_CanBeCalledFromCode() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render();

    carousel.InvokeAsync(() => carousel.Instance.Next());
    Assert.AreEqual("Green", ActiveText(carousel));

    carousel.InvokeAsync(() => carousel.Instance.Previous());
    Assert.AreEqual("Red", ActiveText(carousel));
  }

  [TestMethod]
  public void ArrowKeys_OnTheControls_MoveBetweenTheItems() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render();

    carousel.Find(".pixata-blazor-carousel-next").KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
    Assert.AreEqual("Green", ActiveText(carousel));

    carousel.Find(".pixata-blazor-carousel-next").KeyDown(new KeyboardEventArgs { Key = "End" });
    Assert.AreEqual("Blue", ActiveText(carousel));

    carousel.Find(".pixata-blazor-carousel-next").KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });
    Assert.AreEqual("Green", ActiveText(carousel));

    carousel.Find(".pixata-blazor-carousel-next").KeyDown(new KeyboardEventArgs { Key = "Home" });
    Assert.AreEqual("Red", ActiveText(carousel));
  }

  [TestMethod]
  public void ArrowKeys_AreTheOtherWayRound_RightToLeft() {
    _ctx.JSInterop.SetupModule(PixataBlazorScript.Path).Setup<bool>("isRightToLeft", _ => true).SetResult(true);
    IRenderedComponent<PixataCarousel<string>> carousel = Render();

    carousel.Find(".pixata-blazor-carousel-next").KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });

    Assert.AreEqual("Green", ActiveText(carousel));
  }

  [TestMethod]
  public void SwipingLeft_ShowsTheNextItem_AndRightThePrevious() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render();
    IElement viewport = carousel.Find(".pixata-blazor-carousel-viewport");

    viewport.PointerDown(new PointerEventArgs { ClientX = 300, ClientY = 50, IsPrimary = true });
    carousel.Find(".pixata-blazor-carousel-viewport").PointerUp(new PointerEventArgs { ClientX = 150, ClientY = 60, IsPrimary = true });
    Assert.AreEqual("Green", ActiveText(carousel));

    carousel.Find(".pixata-blazor-carousel-viewport").PointerDown(new PointerEventArgs { ClientX = 100, ClientY = 50, IsPrimary = true });
    carousel.Find(".pixata-blazor-carousel-viewport").PointerUp(new PointerEventArgs { ClientX = 250, ClientY = 50, IsPrimary = true });
    Assert.AreEqual("Red", ActiveText(carousel));
  }

  [TestMethod]
  public void ATapOrAnUpAndDownSwipe_DoesntMoveIt() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render();

    carousel.Find(".pixata-blazor-carousel-viewport").PointerDown(new PointerEventArgs { ClientX = 300, ClientY = 50, IsPrimary = true });
    carousel.Find(".pixata-blazor-carousel-viewport").PointerUp(new PointerEventArgs { ClientX = 290, ClientY = 50, IsPrimary = true });
    Assert.AreEqual("Red", ActiveText(carousel));

    carousel.Find(".pixata-blazor-carousel-viewport").PointerDown(new PointerEventArgs { ClientX = 300, ClientY = 50, IsPrimary = true });
    carousel.Find(".pixata-blazor-carousel-viewport").PointerUp(new PointerEventArgs { ClientX = 250, ClientY = 250, IsPrimary = true });
    Assert.AreEqual("Red", ActiveText(carousel));
  }

  [TestMethod]
  public void AutomaticPageChange_MovesOnByItself_WithTheLiveRegionOff() {
    int page = 1;
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.AutomaticPageChangeInterval, 50)
      .Add(c => c.PageChanged, EventCallback.Factory.Create<int>(this, v => page = v)), automatic: true);

    Assert.AreEqual("off", carousel.Find(".pixata-blazor-carousel-viewport").GetAttribute("aria-live"));
    carousel.WaitForAssertion(() => Assert.AreEqual("Green", ActiveText(carousel)), TimeSpan.FromSeconds(5));
    Assert.AreEqual(2, page);
  }

  [TestMethod]
  public void WithoutAutomaticPageChange_TheLiveRegionIsPolite_AndThereIsNoPauseButton() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render();

    Assert.AreEqual("polite", carousel.Find(".pixata-blazor-carousel-viewport").GetAttribute("aria-live"));
    Assert.AreEqual(0, carousel.FindAll(".pixata-blazor-carousel-pause").Count);
  }

  [TestMethod]
  public void PauseButton_StopsAndRestartsIt() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.AutomaticPageChangeInterval, 100), automatic: true);
    Assert.AreEqual("Pause", carousel.Find(".pixata-blazor-carousel-pause").GetAttribute("aria-label"));

    carousel.Find(".pixata-blazor-carousel-pause").Click();
    Assert.AreEqual("Play", carousel.Find(".pixata-blazor-carousel-pause").GetAttribute("aria-label"));
    Assert.AreEqual("polite", carousel.Find(".pixata-blazor-carousel-viewport").GetAttribute("aria-live"));
    System.Threading.Thread.Sleep(400);
    Assert.AreEqual("Red", ActiveText(carousel));

    carousel.Find(".pixata-blazor-carousel-pause").Click();
    carousel.WaitForAssertion(() => Assert.AreEqual("Green", ActiveText(carousel)), TimeSpan.FromSeconds(5));
  }

  [TestMethod]
  public void PointerOver_PausesIt_UntilItLeaves() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.AutomaticPageChangeInterval, 100), automatic: true);

    carousel.Find(".pixata-blazor-carousel").PointerEnter();
    System.Threading.Thread.Sleep(400);
    Assert.AreEqual("Red", ActiveText(carousel));
    // The pause button still offers to pause, as the user hasn't
    Assert.AreEqual("Pause", carousel.Find(".pixata-blazor-carousel-pause").GetAttribute("aria-label"));

    carousel.Find(".pixata-blazor-carousel").PointerLeave();
    carousel.WaitForAssertion(() => Assert.AreEqual("Green", ActiveText(carousel)), TimeSpan.FromSeconds(5));
  }

  [TestMethod]
  public void TabbingIn_PausesIt_UntilTheFocusLeaves() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.AutomaticPageChangeInterval, 100), automatic: true);

    carousel.Find(".pixata-blazor-carousel-pause").KeyUp(new KeyboardEventArgs { Key = "Tab" });
    System.Threading.Thread.Sleep(400);
    Assert.AreEqual("Red", ActiveText(carousel));

    carousel.Find(".pixata-blazor-carousel-pause").FocusOut();
    carousel.WaitForAssertion(() => Assert.AreEqual("Green", ActiveText(carousel)), TimeSpan.FromSeconds(5));
  }

  [TestMethod]
  public void WithoutLoopPages_ItStopsAtTheLastItem() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.Page, 2)
      .Add(c => c.LoopPages, false)
      .Add(c => c.AutomaticPageChangeInterval, 50), automatic: true);

    carousel.WaitForAssertion(() => Assert.AreEqual("Blue", ActiveText(carousel)), TimeSpan.FromSeconds(5));
    System.Threading.Thread.Sleep(300);
    Assert.AreEqual("Blue", ActiveText(carousel));
  }

  [TestMethod]
  public void SizeThemeAndAttributes_GoOnTheOuterElement() {
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.Width, "600px")
      .Add(c => c.Height, "300px")
      .Add(c => c.ThemeColor, PixataThemeConstants.Carousel.ThemeColor.Dark)
      .Add(c => c.Class, "news")
      .Add(c => c.AriaLabel, "Latest news")
      .AddUnmatched("data-test", "carousel"));

    IElement root = carousel.Find(".pixata-blazor-carousel");
    Assert.AreEqual("width:600px;height:300px;", root.GetAttribute("style"));
    Assert.IsTrue(root.ClassList.Contains("pixata-blazor-carousel-dark"));
    Assert.IsTrue(root.ClassList.Contains("news"));
    Assert.AreEqual("Latest news", root.GetAttribute("aria-label"));
    Assert.AreEqual("carousel", root.GetAttribute("data-test"));
  }

  [TestMethod]
  public void ByDefault_TheControlsAreLight_AndThereIsNoStyle() {
    IElement root = Render().Find(".pixata-blazor-carousel");

    Assert.IsTrue(root.ClassList.Contains("pixata-blazor-carousel-light"));
    Assert.IsNull(root.GetAttribute("style"));
  }

  [TestMethod]
  public void Disposing_StopsTheTimer() {
    int changes = 0;
    IRenderedComponent<PixataCarousel<string>> carousel = Render(p => p
      .Add(c => c.AutomaticPageChangeInterval, 50)
      .Add(c => c.PageChanged, EventCallback.Factory.Create<int>(this, _ => changes++)), automatic: true);

    carousel.Instance.Dispose();
    System.Threading.Thread.Sleep(300);

    Assert.AreEqual(0, changes);
  }
}
