# Pixata.Extensions [![Pixata.Extensions Nuget package](https://img.shields.io/nuget/v/Pixata.Extensions)](https://www.nuget.org/packages/Pixata.Extensions/)

![Pixata](https://raw.githubusercontent.com/MrYossu/Pixata.Utilities/master/Pixata.Extensions/VroumVroum.png "Pixata")

Some useful utility classes and methods I've developed over the past few years.

This is the shared kernel of the Pixata packages. It has no dependency on EF Core, ASP.NET Core or anything else that would stop you referencing it from a Blazor WASM app, so the types that both halves of a client/server feature need are kept here.

A [Nuget package](https://www.nuget.org/packages/Pixata.Extensions/) is available for this project.

>**Version 2.26.1** updates `Microsoft.Extensions.Caching.Memory` to 10.0.16 for .NET 10. No code changes.

>**Version 2.26.0** lets the audit viewer load its lists a block at a time, as the user scrolls, rather than all at once. `AuditServiceInterface` and `AuditViewerServiceInterface` have new overloads of `GetDistinctEntityIds()` (which can search the IDs), `GetAuditsByEntityTypes()` and `GetAllAuditEntries()` that take `skip` and `take`, and return an `AuditPage<T>`, with the block's items and the total. Their default implementations take the block from the whole list, so a class written against an older version still works (#231)

>**Version 2.25.0** adds `PdfMarkupItem` and the other types for mark-up on a PDF (notes, highlights, strike-through, drawing and text), which Pixata.Blazor.PdfViewer's viewer adds and Pixata.Pdf's `PdfMarkupFlattener` draws into a PDF, with `PdfMarkup.ToJson()` and `FromJson()` to store it. See [PDF mark-up](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.SharedModels.md#pdf-mark-up) (#140)

>**Version 2.24.0** adds `GridQueryOptions`, which `ToGridResult()` and `ApplyFilters()` now take, to convert the dates in a grid's filters before they go into the query. The dates picked in a grid's filters have a `Kind` of `Unspecified`, which Npgsql (PostgreSQL) refuses to compare with a `timestamp with time zone` column, so a date filter failed on PostgreSQL. Pass `GridQueryOptions.Utc` to mark them as UTC, or `GridQueryOptions.FromTimeZone(zone)` to convert them from the user's time zone. Without options, nothing changes. See [grid requests](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.SharedModels.md#grid-requests) (#144)

>**Version 2.23.0** adds `IgnoreTime` to `GridFilterDescriptor`, which makes a filter on a `DateTime` field compare the date only, so "is equal to 21/10/2026" finds anything that day, and `GridRequest.RemoveTime()`, which sets it on the filters for the fields you name, as `TelerikFilterHelper.RemoveTime()` does for Telerik's grid. See [grid requests](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.SharedModels.md#grid-requests).

>**Version 2.22.0** adds `DateOnly` overloads of `DateRangeToString()`, and a long format ("2 November 2026 to 10 January 2027") for `DateOnly` and `DateTime` ranges alike. See [date extension methods](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Dates.md). It also publishes the grid types (in `Pixata.Extensions.Grid`) that Pixata.Blazor 5.x and Pixata.AspNetCore's `ToGridResultAsync()` use. They were added after v2.21.0 was published, without a new version number, so they never reached NuGet, and any page with a `PixataGrid` threw a `TypeLoadException`.

## Documentation

The documentation is split over the following pages...

| Page | What's in it |
| --- | --- |
| [API responses](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.ApiResponse.md) | `ApiResponse<T>`, the result type used across these packages instead of exceptions, its states, and how to compose calls that return one. Also `Yunit`, which stands in for `void` |
| [String extension methods](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Strings.md) | Joining collections into strings, splitting camel case, working with multi-line strings, cleaning up strings and UK postcodes |
| [Number extension methods](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Numbers.md) | Ordinal suffixes, percentages, durations, file sizes, pluralisation, Hebrew numerals and fractions |
| [Date extension methods](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Dates.md) | Pretty date formatting, start and end of week, month and day, and human-friendly date ranges |
| [Collection extension methods](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Collections.md) | Observable collections, `ForEach`, `Flatten`, and synchronising a collection of entities with a collection of DTOs |
| [Object extension methods](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Objects.md) | Base64 encoding, shallow cloning and dumping an object's properties for debugging |
| [Exception extension methods](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Exceptions.md) | Flattening the `InnerException` stack into readable text |
| [Enum helpers](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Enums.md) | Listing the members of an `enum` with display-friendly names |
| [Caching](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.Caching.md) | `GetOrCreateSafe()`, which adds cache stampede protection to `IMemoryCache`, and the trouble with caching EF Core entities |
| [Shared models](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Extensions/Readme.SharedModels.md) | The auditing models, the encryption DTOs, the grid request types, the PDF mark-up types and `UploadFileDto`, which are shared between the client-side and server-side packages |

## Related packages

- [Pixata.Blazor](https://github.com/MrYossu/Pixata.Utilities/tree/master/Pixata.Blazor) - Blazor components, including one that renders an `ApiResponse<T>`
- [Pixata.AspNetCore](https://github.com/MrYossu/Pixata.Utilities/tree/master/Pixata.AspNetCore) - server-side helpers, auditing and payload encryption
- [Pixata.Email](https://github.com/MrYossu/Pixata.Utilities/tree/master/Pixata.Email) - a MailKit wrapper that returns an `ApiResponse<Yunit>`
