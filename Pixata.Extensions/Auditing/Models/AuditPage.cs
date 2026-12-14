using System.Collections.Generic;

namespace Pixata.Extensions.Auditing.Models;

/// <summary>
/// One block of a longer list, as the audit viewer loads it while the user scrolls
/// </summary>
/// <typeparam name="T">The type of the items</typeparam>
public class AuditPage<T> {
  /// <summary>
  /// The items in this block
  /// </summary>
  public List<T> Items { get; set; } = [];

  /// <summary>
  /// How many items the whole list has
  /// </summary>
  public int TotalCount { get; set; }
}
