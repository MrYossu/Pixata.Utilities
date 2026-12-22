using System;
using System.Collections.Generic;
using Bunit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.Blazor.Auditing.Components;
using Pixata.Extensions.Auditing.Models;

namespace Pixata.Blazor.Tests.Components;

[TestClass]
public class AuditTimeline_Tests {
  private static List<AuditEntryViewModel> Entries => [
    new() {
      Id = 1,
      EntityType = "Sample.Customer",
      EntityId = "1",
      ChangedBy = "fred",
      ChangedAt = new DateTime(2026, 1, 1),
      Properties = new() { ["Name"] = "Jim" }
    }
  ];

  [TestMethod]
  public void AuditTimeline_HorizontalView_LeavesTheHeightToTheCssByDefault() {
    using BunitContext context = PixataTestContext.Create();
    IRenderedComponent<AuditTimeline> cut = context.Render<AuditTimeline>(parameters => parameters.Add(p => p.Entries, Entries));
    Assert.IsFalse(cut.Find(".pixata-blazor-audit-horizontal-scroll").HasAttribute("style"));
  }

  [TestMethod]
  public void AuditTimeline_HorizontalMaxHeight_SetsTheHeightVariable() {
    using BunitContext context = PixataTestContext.Create();
    IRenderedComponent<AuditTimeline> cut = context.Render<AuditTimeline>(parameters => parameters
      .Add(p => p.Entries, Entries)
      .Add(p => p.HorizontalMaxHeight, "400px"));
    Assert.AreEqual("--pixata-audit-horizontal-height: 400px;", cut.Find(".pixata-blazor-audit-horizontal-scroll").GetAttribute("style"));
  }
}
