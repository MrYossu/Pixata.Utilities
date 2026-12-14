using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Pixata.Extensions.Auditing.Models;

namespace Pixata.Extensions.Auditing.Services;

public interface AuditViewerServiceInterface {
  Task<List<EntityTypeMetadata>> GetEntityTypes();
  Task<List<string>> GetDistinctEntityIds(string entityType);
  Task<List<AuditEntryViewModel>> GetAuditHistory(string entityType, string entityId);
  Task<List<AuditEntryViewModel>> GetAuditHistory(string entityType, string entityId, DateTime? fromDate, DateTime? toDate, string? user, AuditOperation? operation);
  Task<List<AuditEntryViewModel>> GetAllAuditEntries(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user);

  /// <summary>
  /// Takes <paramref name="take"/> of the audited IDs of the given type, after skipping <paramref name="skip"/>, along with how many
  /// there are in all. If <paramref name="search"/> is given, only IDs that contain it are included. The viewer calls this as the
  /// user scrolls
  /// </summary>
  // The default loads them all, so that an implementation written before this was added still works
  async Task<AuditPage<string>> GetDistinctEntityIds(string entityType, string? search, int skip, int take) =>
    AuditPageHelper.Page(await GetDistinctEntityIds(entityType), search, skip, take);

  /// <summary>
  /// Takes <paramref name="take"/> of the audit entries for the given types, newest first, after skipping <paramref name="skip"/>, along
  /// with how many there are in all. The viewer's "All" view calls this as the user scrolls
  /// </summary>
  // The default loads them all, so that an implementation written before this was added still works
  async Task<AuditPage<AuditEntryViewModel>> GetAllAuditEntries(IEnumerable<string> entityTypes, DateTime? fromDate, DateTime? toDate, string? user, int skip, int take) =>
    AuditPageHelper.Page(await GetAllAuditEntries(entityTypes, fromDate, toDate, user), skip, take);
}
