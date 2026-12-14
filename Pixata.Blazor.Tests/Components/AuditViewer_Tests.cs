using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.Blazor.Auditing.Components;
using Pixata.Extensions.Auditing.Models;
using Pixata.Extensions.Auditing.Services;

namespace Pixata.Blazor.Tests.Components;

[TestClass]
public class AuditViewer_Tests {
  private class FakeAuditViewerService : AuditViewerServiceInterface {
    public int EntityIdLoads { get; private set; }
    public int AllEntryLoads { get; private set; }
    public bool FailEntityTypes { get; set; }
    public bool FailLoads { get; set; }

    public Task<List<EntityTypeMetadata>> GetEntityTypes() =>
      FailEntityTypes
        ? throw new InvalidOperationException("The database is down")
        : Task.FromResult<List<EntityTypeMetadata>>([new() { FullName = "Sample.Customer", ShortName = "Customer" }]);

    public Task<List<string>> GetDistinctEntityIds(string entityType) =>
      throw new InvalidOperationException("The viewer should load the IDs a block at a time");

    public Task<List<AuditEntryViewModel>> GetAuditHistory(string entityType, string entityId) =>
      Task.FromResult<List<AuditEntryViewModel>>([]);

    public Task<List<AuditEntryViewModel>> GetAuditHistory(string entityType, string entityId, DateTime? fromDate, DateTime? toDate, string? user, AuditOperation? operation) =>
      Task.FromResult<List<AuditEntryViewModel>>([]);

    public Task<List<AuditEntryViewModel>> GetAllAuditEntries(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user) =>
      throw new InvalidOperationException("The viewer should load the entries a block at a time");

    // The viewer loads its lists a block at a time
    public List<string> Ids { get; set; } = ["1", "2", "10"];
    public int AllEntryCount { get; set; }
    public string? LastSearch { get; private set; }
    public List<string> LastEntityTypes { get; private set; } = [];
    public List<(int skip, int take)> AllEntryBlocks { get; } = [];

    public Task<AuditPage<string>> GetDistinctEntityIds(string entityType, string? search, int skip, int take) {
      EntityIdLoads++;
      LastSearch = search;
      if (FailLoads) {
        throw new InvalidOperationException("A second operation was started on this context instance");
      }
      List<string> ids = Ids.Where(id => string.IsNullOrEmpty(search) || id.Contains(search)).ToList();
      return Task.FromResult(new AuditPage<string> { Items = ids.Skip(skip).Take(take).ToList(), TotalCount = ids.Count });
    }

    public Task<AuditPage<AuditEntryViewModel>> GetAllAuditEntries(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user, int skip, int take) {
      AllEntryLoads++;
      LastEntityTypes = entityTypes.ToList();
      AllEntryBlocks.Add((skip, take));
      if (FailLoads) {
        throw new InvalidOperationException("A second operation was started on this context instance");
      }
      List<AuditEntryViewModel> items = Enumerable.Range(skip, Math.Max(0, Math.Min(take, AllEntryCount - skip)))
        .Select(n => new AuditEntryViewModel { Id = n, EntityType = "Sample.Customer", EntityId = $"{n}", ChangedBy = "fred", ChangedAt = new DateTime(2026, 1, 1) })
        .ToList();
      return Task.FromResult(new AuditPage<AuditEntryViewModel> { Items = items, TotalCount = AllEntryCount });
    }
  }

  private static (BunitContext context, FakeAuditViewerService service, NavigationManager navigation) Create(string uri = "audit") {
    BunitContext context = PixataTestContext.Create();
    FakeAuditViewerService service = new();
    context.Services.AddSingleton<AuditViewerServiceInterface>(service);
    NavigationManager navigation = context.Services.GetRequiredService<NavigationManager>();
    navigation.NavigateTo(uri);
    return (context, service, navigation);
  }

  [TestMethod]
  public void AuditViewer_HasNoInlineStyleSheet_SoPixataCssCanRethemeIt() {
    using BunitContext context = PixataTestContext.Create();
    context.Services.AddScoped<AuditViewerServiceInterface, FakeAuditViewerService>();
    IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();
    cut.WaitForAssertion(() => Assert.AreEqual(1, cut.FindAll(".pixata-blazor-audit-viewer").Count));
    Assert.AreEqual(0, cut.FindAll("style").Count);
  }

  [TestMethod]
  public void AuditViewer_ReloadsWhenTheQueryStringChanges() {
    (BunitContext context, FakeAuditViewerService service, NavigationManager navigation) = Create();
    using (context) {
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();
      cut.WaitForAssertion(() => Assert.AreEqual(1, service.AllEntryLoads));

      navigation.NavigateTo("audit?entityType=Sample.Customer");

      cut.WaitForAssertion(() => Assert.AreEqual(1, service.EntityIdLoads));
      Assert.AreEqual(3, cut.FindAll(".pixata-blazor-audit-view-btn").Count);
    }
  }

  [TestMethod]
  public void AuditViewer_DoesNotReloadWhenTheUserLeavesThePage() {
    (BunitContext context, FakeAuditViewerService service, NavigationManager navigation) = Create("audit?entityType=Sample.Customer");
    using (context) {
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();
      cut.WaitForAssertion(() => Assert.AreEqual(1, service.EntityIdLoads));

      navigation.NavigateTo("users");
      navigation.NavigateTo("users?entityType=Sample.Customer");

      Assert.AreEqual(1, service.EntityIdLoads);
      Assert.AreEqual(0, service.AllEntryLoads);
    }
  }

  [TestMethod]
  public void AuditViewer_IgnoresTheCaseOfThePathAndATrailingSlash() {
    (BunitContext context, FakeAuditViewerService service, NavigationManager navigation) = Create("Audit");
    using (context) {
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();
      cut.WaitForAssertion(() => Assert.AreEqual(1, service.AllEntryLoads));

      navigation.NavigateTo("audit/?entityType=Sample.Customer");

      cut.WaitForAssertion(() => Assert.AreEqual(1, service.EntityIdLoads));
    }
  }

  [TestMethod]
  public void AuditViewer_ShowsAnErrorWhenReloadingFails_RatherThanLettingItEscape() {
    (BunitContext context, FakeAuditViewerService service, NavigationManager navigation) = Create();
    using (context) {
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();
      cut.WaitForAssertion(() => Assert.AreEqual(1, service.AllEntryLoads));
      Assert.AreEqual(0, cut.FindAll(".pixata-blazor-audit-error-state").Count);

      service.FailLoads = true;
      navigation.NavigateTo("audit?entityType=Sample.Customer");

      cut.WaitForAssertion(() => StringAssert.Contains(cut.Find(".pixata-blazor-audit-error-state").TextContent, "A second operation was started"));
      Assert.AreEqual(0, cut.FindAll(".pixata-blazor-audit-loading-state").Count);

      // A load that works clears the error
      service.FailLoads = false;
      navigation.NavigateTo("audit?allView=true");

      cut.WaitForAssertion(() => Assert.AreEqual(0, cut.FindAll(".pixata-blazor-audit-error-state").Count));
    }
  }

  [TestMethod]
  public void AuditViewer_ShowsAnErrorWhenTheFirstLoadFails() {
    (BunitContext context, FakeAuditViewerService service, NavigationManager _) = Create();
    using (context) {
      service.FailEntityTypes = true;
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();

      cut.WaitForAssertion(() => StringAssert.Contains(cut.Find(".pixata-blazor-audit-error-state").TextContent, "Couldn't load the entity types. The database is down"));
      Assert.AreEqual(0, service.AllEntryLoads);
    }
  }

  [TestMethod]
  public void AuditViewer_LoadsTheEntriesInBlocks_AndShowsTheTotal() {
    (BunitContext context, FakeAuditViewerService service, NavigationManager _) = Create();
    using (context) {
      service.AllEntryCount = 1234;
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();

      cut.WaitForAssertion(() => Assert.AreEqual("1,234 entries", cut.Find(".pixata-blazor-audit-count").TextContent));
      Assert.IsTrue(service.AllEntryBlocks.All(block => block.take < 1234), "The viewer asked for every entry at once");
      Assert.AreEqual(0, service.AllEntryBlocks[0].skip);
      CollectionAssert.AreEqual(new[] { "Sample.Customer" }, service.LastEntityTypes);
    }
  }

  [TestMethod]
  public void AuditViewer_ShowsThatThereAreNoEntries() {
    (BunitContext context, FakeAuditViewerService _, NavigationManager _) = Create();
    using (context) {
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();

      cut.WaitForAssertion(() => StringAssert.Contains(cut.Find(".pixata-blazor-audit-empty-state").TextContent, "No audit entries found"));
      Assert.AreEqual(1, cut.FindAll(".pixata-blazor-audit-scroll-empty").Count);
    }
  }

  [TestMethod]
  public void AuditViewer_LoadsNothing_WhenNoEntityTypeIsTicked() {
    (BunitContext context, FakeAuditViewerService service, NavigationManager _) = Create();
    using (context) {
      service.AllEntryCount = 5;
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();
      cut.WaitForAssertion(() => Assert.AreEqual("5 entries", cut.Find(".pixata-blazor-audit-count").TextContent));
      int loads = service.AllEntryLoads;

      cut.Find(".pixata-blazor-audit-entity-type-dropdown-btn").Click();
      cut.FindAll(".pixata-blazor-audit-entity-type-dropdown-actions button")[1].Click();

      cut.WaitForAssertion(() => StringAssert.Contains(cut.Find(".pixata-blazor-audit-empty-state").TextContent, "Tick at least one entity type"));
      Assert.AreEqual(loads, service.AllEntryLoads);
    }
  }

  [TestMethod]
  public void AuditViewer_SearchesTheIdsOnTheServer() {
    (BunitContext context, FakeAuditViewerService service, NavigationManager _) = Create("audit?entityType=Sample.Customer");
    using (context) {
      service.Ids = ["1", "2", "10", "12", "20"];
      IRenderedComponent<AuditViewer> cut = context.Render<AuditViewer>();
      cut.WaitForAssertion(() => Assert.AreEqual("5 entities", cut.Find(".pixata-blazor-audit-count").TextContent));

      cut.Find(".pixata-blazor-audit-entity-search input").Change("1");

      cut.WaitForAssertion(() => Assert.AreEqual("3 entities", cut.Find(".pixata-blazor-audit-count").TextContent));
      Assert.AreEqual("1", service.LastSearch);
      Assert.AreEqual(3, cut.FindAll(".pixata-blazor-audit-view-btn").Count);
    }
  }
}
