using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Pixata.Extensions.Auditing.Models;

namespace Pixata.Extensions.Auditing.Services;

public interface AuditServiceInterface {
  Task<List<Audit>> GetAuditHistory(string entityType, string entityId);
  Task<List<string>> GetAllAuditedEntityTypes();
  Task<List<string>> GetDistinctEntityIds(string entityType);
  Task<List<Audit>> GetAuditsByEntityTypes(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user);

  /// <summary>
  /// Takes <paramref name="take"/> of the audited IDs of the given type, after skipping <paramref name="skip"/>, along with how many
  /// there are in all. If <paramref name="search"/> is given, only IDs that contain it are included
  /// </summary>
  // The default loads them all, so that an implementation written before this was added still works
  async Task<AuditPage<string>> GetDistinctEntityIds(string entityType, string? search, int skip, int take) =>
    AuditPageHelper.Page(await GetDistinctEntityIds(entityType), search, skip, take);

  /// <summary>
  /// Takes <paramref name="take"/> of the audit entries for the given types, newest first, after skipping <paramref name="skip"/>, along
  /// with how many there are in all
  /// </summary>
  // The default loads them all, so that an implementation written before this was added still works
  async Task<AuditPage<Audit>> GetAuditsByEntityTypes(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user, int skip, int take) =>
    AuditPageHelper.Page(await GetAuditsByEntityTypes(entityTypes, fromDate, toDate, user), skip, take);
}

internal static class AuditPageHelper {
  public static AuditPage<T> Page<T>(List<T> items, int skip, int take) =>
    new() {
      Items = items.Skip(Math.Max(0, skip)).Take(Math.Max(0, take)).ToList(),
      TotalCount = items.Count
    };

  public static AuditPage<string> Page(List<string> ids, string? search, int skip, int take) =>
    Page(string.IsNullOrWhiteSpace(search)
      ? ids
      : ids.Where(id => id.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList(), skip, take);
}
