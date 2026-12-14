using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.AspNetCore.Auditing.Extensions;
using Pixata.AspNetCore.Auditing.Services;
using Pixata.Extensions.Auditing.Models;
using Pixata.Extensions.Auditing.Services;

namespace Pixata.Blazor.Tests.Components;

// The blocks the audit viewer loads as the user scrolls are taken by the database, so these run against SQLite to check that the
// queries translate
[TestClass]
public class AuditService_Tests {
  private class AuditContext(DbContextOptions<AuditContext> options) : DbContext(options) {
    public DbSet<Audit> Audits { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
      modelBuilder.ConfigureAuditing();
  }

  private static readonly DateTime Start = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

  private static async Task<(SqliteConnection connection, AuditContext context)> Create(IEnumerable<Audit> audits) {
    SqliteConnection connection = new("DataSource=:memory:");
    await connection.OpenAsync();
    AuditContext context = new(new DbContextOptionsBuilder<AuditContext>().UseSqlite(connection).Options);
    await context.Database.EnsureCreatedAsync();
    context.Audits.AddRange(audits);
    await context.SaveChangesAsync();
    context.ChangeTracker.Clear();
    return (connection, context);
  }

  private static Audit NewAudit(string entityType, string entityId, int minutes, string user = "fred") =>
    new() { EntityType = entityType, EntityId = entityId, ChangedBy = user, ChangedAt = Start.AddMinutes(minutes), Operation = AuditOperation.Updated, FullSnapshot = "{}" };

  [TestMethod]
  public async Task GetAuditsByEntityTypes_TakesABlock_NewestFirst_WithTheTotal() {
    (SqliteConnection connection, AuditContext context) = await Create(Enumerable.Range(1, 50).Select(n => NewAudit(n % 2 == 0 ? "Customer" : "Order", n.ToString(), n)));
    await using (connection)
    await using (context) {
      AuditServiceInterface service = new AuditService(context);

      AuditPage<Audit> page = await service.GetAuditsByEntityTypes(["Customer"], null, null, null, 5, 3);

      Assert.AreEqual(25, page.TotalCount);
      CollectionAssert.AreEqual(new[] { "40", "38", "36" }, page.Items.Select(a => a.EntityId).ToArray());
    }
  }

  [TestMethod]
  public async Task GetAuditsByEntityTypes_FiltersBeforeTakingTheBlock() {
    (SqliteConnection connection, AuditContext context) = await Create(Enumerable.Range(1, 20).Select(n => NewAudit("Customer", n.ToString(), n, n <= 10 ? "fred" : "jim")));
    await using (connection)
    await using (context) {
      AuditServiceInterface service = new AuditService(context);

      AuditPage<Audit> page = await service.GetAuditsByEntityTypes(["Customer"], Start.AddMinutes(3), null, "fred", 0, 100);

      Assert.AreEqual(8, page.TotalCount);
      Assert.AreEqual("10", page.Items[0].EntityId);
      Assert.AreEqual("3", page.Items[^1].EntityId);
    }
  }

  [TestMethod]
  public async Task GetDistinctEntityIds_TakesABlock_InNumericalOrder_WithTheTotal() {
    // Two entries for each ID, so they have to be made distinct before they're counted
    (SqliteConnection connection, AuditContext context) = await Create(Enumerable.Range(1, 30).SelectMany(n => new[] { NewAudit("Customer", n.ToString(), n), NewAudit("Customer", n.ToString(), n + 100) }));
    await using (connection)
    await using (context) {
      AuditServiceInterface service = new AuditService(context);

      AuditPage<string> page = await service.GetDistinctEntityIds("Customer", null, 7, 4);

      Assert.AreEqual(30, page.TotalCount);
      CollectionAssert.AreEqual(new[] { "8", "9", "10", "11" }, page.Items);
    }
  }

  [TestMethod]
  public async Task GetDistinctEntityIds_SearchesIgnoringCase() {
    (SqliteConnection connection, AuditContext context) = await Create([NewAudit("Customer", "ABC-1", 1), NewAudit("Customer", "xabc-22", 2), NewAudit("Customer", "DEF-3", 3), NewAudit("Order", "abc-4", 4)]);
    await using (connection)
    await using (context) {
      AuditServiceInterface service = new AuditService(context);

      AuditPage<string> page = await service.GetDistinctEntityIds("Customer", "Abc", 0, 10);

      Assert.AreEqual(2, page.TotalCount);
      CollectionAssert.AreEqual(new[] { "ABC-1", "xabc-22" }, page.Items);
    }
  }

  [TestMethod]
  public async Task AuditViewerService_MapsTheBlockOfEntries() {
    (SqliteConnection connection, AuditContext context) = await Create(Enumerable.Range(1, 5).Select(n => NewAudit("Customer", n.ToString(), n)));
    await using (connection)
    await using (context) {
      AuditViewerServiceInterface service = new AuditViewerService(new AuditService(context), typeof(AuditContext));

      AuditPage<AuditEntryViewModel> page = await service.GetAllAuditEntries(["Customer"], null, null, null, 1, 2);

      Assert.AreEqual(5, page.TotalCount);
      CollectionAssert.AreEqual(new[] { "4", "3" }, page.Items.Select(e => e.EntityId).ToArray());
    }
  }

  // An implementation written before the blocks were added still works, as the interface takes the block from the whole list
  private class OldAuditViewerService : AuditViewerServiceInterface {
    public Task<List<EntityTypeMetadata>> GetEntityTypes() => Task.FromResult<List<EntityTypeMetadata>>([]);
    public Task<List<string>> GetDistinctEntityIds(string entityType) => Task.FromResult<List<string>>(["1", "12", "2", "21"]);
    public Task<List<AuditEntryViewModel>> GetAuditHistory(string entityType, string entityId) => Task.FromResult<List<AuditEntryViewModel>>([]);
    public Task<List<AuditEntryViewModel>> GetAuditHistory(string entityType, string entityId, DateTime? fromDate, DateTime? toDate, string? user, AuditOperation? operation) => Task.FromResult<List<AuditEntryViewModel>>([]);
    public Task<List<AuditEntryViewModel>> GetAllAuditEntries(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user) =>
      Task.FromResult(Enumerable.Range(1, 10).Select(n => new AuditEntryViewModel { Id = n }).ToList());
  }

  [TestMethod]
  public async Task TheDefaultBlocks_ComeFromTheWholeList() {
    AuditViewerServiceInterface service = new OldAuditViewerService();

    AuditPage<AuditEntryViewModel> entries = await service.GetAllAuditEntries([], null, null, null, 8, 5);
    AuditPage<string> ids = await service.GetDistinctEntityIds("Customer", "2", 1, 5);

    Assert.AreEqual(10, entries.TotalCount);
    CollectionAssert.AreEqual(new long[] { 9, 10 }, entries.Items.Select(e => e.Id).ToArray());
    Assert.AreEqual(3, ids.TotalCount);
    CollectionAssert.AreEqual(new[] { "2", "21" }, ids.Items);
  }
}
