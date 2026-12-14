using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Pixata.Extensions.Auditing.Models;
using Pixata.Extensions.Auditing.Services;

namespace Pixata.AspNetCore.Auditing.Services;

public class AuditService : AuditServiceInterface {
  private readonly DbContext? _context;
  private readonly Func<DbContext>? _createContext;

  /// <summary>
  /// Reads the audit trail through the given context, which is owned by the caller
  /// </summary>
  public AuditService(DbContext context) =>
    _context = context;

  /// <summary>
  /// Creates a context for each read, and disposes of it afterwards. <c>AddAuditing&lt;TContext&gt;()</c> uses this when the app registers an
  /// <c>IDbContextFactory&lt;TContext&gt;</c>, as Microsoft recommend for Blazor Server, where a scoped context would live as long as the
  /// browser tab
  /// </summary>
  public AuditService(Func<DbContext> createContext) =>
    _createContext = createContext;

  public async Task<List<Audit>> GetAuditHistory(string entityType, string entityId) =>
    await Read(context => context.Set<Audit>()
      .AsNoTracking()
      .Where(a => a.EntityType == entityType && a.EntityId == entityId)
      .OrderByDescending(a => a.ChangedAt)
      .ToListAsync());

  public async Task<List<string>> GetAllAuditedEntityTypes() =>
    await Read(context => context.Set<Audit>()
      .Select(a => a.EntityType)
      .Distinct()
      .OrderBy(t => t)
      .ToListAsync());

  /// <summary>
  /// The IDs of the entities of the given type that have been audited. When every ID is a whole number, they are in numerical order (1, 2,
  /// 10 rather than 1, 10, 2), otherwise in the database's text order
  /// </summary>
  public async Task<List<string>> GetDistinctEntityIds(string entityType) {
    List<string> ids = await Read(context => context.Set<Audit>()
      .Where(a => a.EntityType == entityType)
      .Select(a => a.EntityId)
      .Distinct()
      .OrderBy(id => id)
      .ToListAsync());
    // The IDs are stored as text, so whole numbers come back from the database as 1, 10, 11, 2...
    return ids.All(id => long.TryParse(id, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _))
      ? ids.OrderBy(id => long.Parse(id, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture)).ToList()
      : ids;
  }

  /// <summary>
  /// Takes a block of the IDs of the entities of the given type that have been audited, along with how many there are. The IDs are stored
  /// as text, so they are sorted by length and then by text, which puts whole numbers in numerical order (1, 2, 10 rather than 1, 10, 2),
  /// and IDs that are all the same length (such as GUIDs) in text order. The search ignores case
  /// </summary>
  public async Task<AuditPage<string>> GetDistinctEntityIds(string entityType, string? search, int skip, int take) =>
    await Read(async context => {
      IQueryable<string> ids = context.Set<Audit>()
        .Where(a => a.EntityType == entityType)
        .Select(a => a.EntityId);
      if (!string.IsNullOrWhiteSpace(search)) {
        string lowerSearch = search.Trim().ToLower();
        ids = ids.Where(id => id.ToLower().Contains(lowerSearch));
      }
      ids = ids.Distinct();
      int total = await ids.CountAsync();
      List<string> items = await ids
        .OrderBy(id => id.Length)
        .ThenBy(id => id)
        .Skip(Math.Max(0, skip))
        .Take(Math.Max(0, take))
        .ToListAsync();
      return new AuditPage<string> { Items = items, TotalCount = total };
    });

  public async Task<List<Audit>> GetAuditsByEntityTypes(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user) =>
    await Read(context => FilterAudits(context, entityTypes, fromDate, toDate, user).ToListAsync());

  /// <summary>
  /// Takes a block of the audit entries for the given types, newest first, along with how many there are
  /// </summary>
  public async Task<AuditPage<Audit>> GetAuditsByEntityTypes(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user, int skip, int take) =>
    await Read(async context => {
      IQueryable<Audit> query = FilterAudits(context, entityTypes, fromDate, toDate, user);
      int total = await query.CountAsync();
      List<Audit> items = await query
        .Skip(Math.Max(0, skip))
        .Take(Math.Max(0, take))
        .ToListAsync();
      return new AuditPage<Audit> { Items = items, TotalCount = total };
    });

  // The Id breaks ties, so that entries saved at the same moment don't move between blocks
  private static IQueryable<Audit> FilterAudits(DbContext context, IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user) {
    List<string> types = entityTypes.ToList();
    fromDate = AsUtc(fromDate);
    toDate = AsUtc(toDate);
    IQueryable<Audit> query = context.Set<Audit>().AsNoTracking().Where(a => types.Contains(a.EntityType));
    if (fromDate.HasValue) {
      query = query.Where(a => a.ChangedAt >= fromDate.Value);
    }
    if (toDate.HasValue) {
      query = query.Where(a => a.ChangedAt <= toDate.Value);
    }
    if (!string.IsNullOrWhiteSpace(user)) {
      query = query.Where(a => a.ChangedBy == user);
    }
    return query.OrderByDescending(a => a.ChangedAt).ThenByDescending(a => a.Id);
  }

  // The audit times are stored in UTC, so a filter date that doesn't say what it is (eg one from a date input, or a query
  // string without a Z) is taken to be UTC as well. It is marked as such, as Npgsql refuses to compare a DateTime whose Kind
  // isn't Utc with a timestamp with time zone column
  private static DateTime? AsUtc(DateTime? date) =>
    date?.Kind switch {
      null => null,
      DateTimeKind.Local => date.Value.ToUniversalTime(),
      _ => DateTime.SpecifyKind(date.Value, DateTimeKind.Utc)
    };

  private async Task<T> Read<T>(Func<DbContext, Task<T>> query) {
    if (_context is not null) {
      return await query(_context);
    }
    await using DbContext context = _createContext!();
    return await query(context);
  }
}
