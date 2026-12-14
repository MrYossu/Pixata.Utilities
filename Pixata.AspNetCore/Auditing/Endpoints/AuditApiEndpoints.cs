using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Pixata.Extensions.Auditing.Models;
using Pixata.Extensions.Auditing.Services;

namespace Pixata.AspNetCore.Auditing.Endpoints;

public static class AuditApiEndpoints {
  /// <summary>
  /// Maps the audit viewer API endpoints under the given route prefix.
  /// Returns a <see cref="RouteGroupBuilder"/> so the caller can chain
  /// additional configuration such as <c>.RequireAuthorization()</c>.
  /// </summary>
  /// <example>
  /// app.MapAuditApi("/api/audit").RequireAuthorization();
  /// </example>
  public static RouteGroupBuilder MapAuditApi(this IEndpointRouteBuilder app, string prefix) {
    RouteGroupBuilder group = app.MapGroup(prefix);

    group.MapGet("entity-types", async (AuditViewerServiceInterface service) =>
      Results.Ok(await service.GetEntityTypes()));

    group.MapGet("entity-ids", async (string entityType, AuditViewerServiceInterface service) =>
      Results.Ok(await service.GetDistinctEntityIds(entityType)));

    group.MapGet("history", async (
      string entityType,
      string entityId,
      DateTime? fromDate,
      DateTime? toDate,
      string? user,
      AuditOperation? operation,
      AuditViewerServiceInterface service) =>
      Results.Ok(await service.GetAuditHistory(entityType, entityId, fromDate, toDate, user, operation)));

    // The viewer's "All" view, which sends one entityType for each type it shows
    group.MapGet("all-entries", async (
      [FromQuery] string[] entityType,
      DateTime? fromDate,
      DateTime? toDate,
      string? user,
      AuditViewerServiceInterface service) =>
      Results.Ok(await service.GetAllAuditEntries(entityType, fromDate, toDate, user)));

    // The blocks of IDs and entries the viewer loads as the user scrolls (from Pixata.Blazor v5.48.0). The endpoints above
    // are kept for older viewers
    group.MapGet("entity-ids-page", async (
      string entityType,
      string? search,
      int skip,
      int take,
      AuditViewerServiceInterface service) =>
      Results.Ok(await service.GetDistinctEntityIds(entityType, search, skip, take)));

    group.MapGet("all-entries-page", async (
      [FromQuery] string[] entityType,
      DateTime? fromDate,
      DateTime? toDate,
      string? user,
      int skip,
      int take,
      AuditViewerServiceInterface service) =>
      Results.Ok(await service.GetAllAuditEntries(entityType, fromDate, toDate, user, skip, take)));

    return group;
  }
}
