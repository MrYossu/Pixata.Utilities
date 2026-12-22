# Audit viewer

>Part of [Pixata.Blazor](Readme.md)

The `AuditViewer` component browses the audit trail recorded by the auditing feature, so you can see what changed on an entity, when, and who changed it.

The feature spans three packages. The models live in `Pixata.Extensions`, the EF Core interceptor that records the changes lives in `Pixata.AspNetCore`, and the component that displays them lives here. For the recording half - the interceptor, the `[NoAudit]` attribute, identifying the user and the retention policy - see the [auditing documentation](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.AspNetCore/Readme.Auditing.md) in the Pixata.AspNetCore package.

You will need these package versions or later...

- `Pixata.Extensions` 2.7.0
- `Pixata.AspNetCore` 1.5.0
- `Pixata.Blazor` 2.25.0

## Registering the viewer's service

The component talks to `AuditViewerServiceInterface`, and which implementation you register depends on where the component runs.

### Server-side apps

The component can reach the database directly, so register the server-side implementation in `Program.cs`...

```csharp
builder.Services.AddPixataAuditViewer();
```

You'll need `using Pixata.AspNetCore.Auditing.Extensions;`.

>**Moved.** As of Pixata.Blazor v4.0.0, `AddPixataAuditViewer()` and the `AuditViewerService` it registers live in the **Pixata.AspNetCore** package rather than in this one. The service needs a `DbContext`, so keeping it here forced EF Core into every client-side app that used any component from this package. The method and its behaviour are otherwise unchanged.
>
>Nothing changes for the client side. The `AuditViewer` component only ever talked to `AuditViewerServiceInterface`, which stays in Pixata.Extensions.

### Mixed-mode and WASM apps

The component runs in the browser, so it needs an API to talk to. In the server project's `Program.cs`, add...

```csharp
app.MapAuditApi("/api/audit");
```

The route can be anything you like.

As this endpoint exposes audit information, you should ensure that it is protected by authentication and authorisation. For example...

```csharp
app.MapAuditApi("/api/audit")
   .RequireAuthorization("AuditViewerPolicy");
```

Then, in the client project's `Program.cs`, add...

```csharp
builder.Services.AddAuditViewerHttpService(builder.HostEnvironment.BaseAddress + "api/audit/");
```

...where the route matches the one you used in the server project.

>Before v5.45.0, `AddAuditViewerHttpService()` gave the viewer the app's plain `HttpClient` rather than the one pointed at the route, so every call failed ("Couldn't load the entity types"). From v5.48.0, the viewer needs Pixata.AspNetCore v2.6.0 or later, as it loads its lists from the `entity-ids-page` and `all-entries-page` endpoints, which `MapAuditApi()` didn't map before that.

## Using the audit viewer

To view audit information, add the `AuditViewer` component to any Blazor component...

```xml
<AuditViewer />
```

When you navigate to a page containing this component, you will see a dropdown containing the names of all entities that are being audited. By default "All" is selected, meaning that you see all entities...

![Audit viewer list](Icon/01AuditViewer.png)

The filters at the top allow you to narrow down the results.

The list only loads the entries you can see (and a few either side), and loads more as you scroll, so it opens quickly however big the audit table is. The filtering, counting and searching are done by the database. The list scrolls inside a box, whose height is set by `--pixata-audit-list-height` (see [styling](#styling)), and shows how many entries there are above it. Before v5.48.0, the viewer loaded the whole audit table when it opened, and showed it a page at a time.

The dropdown allows you to select multiple entities...

![Audit viewer list](Icon/02AuditViewer.png)

>Note that if you click on an entity in the dropdown, it will select just that one, and the display will only show the Id. I intend to change this, as it's less than useful, but for now, you just need to remember to click All after selecting your desired entities.

You can click the "Show properties (n)" link to see what changed in that audit entry...

![Audit viewer list](Icon/03AuditViewer.png)

Click the blue button to see all audit entries for the entity...

![Audit viewer details](Icon/AuditViewer2.png)

The "Show only changed properties" checkbox will only show properties that were changed at some point...

![Audit viewer details](Icon/AuditViewer3.png)

The "Properties" dropdown allows you to choose which properties are displayed, making it easier to track changes over a few selected ones...

![Audit viewer details](Icon/AuditViewer4.png)

The View buttons change the way the entries are displayed. By default, the audit entries are displayed side-by-side, with the newest on the left. If you change to Vertical view, the entries are listed down the page...

![Audit viewer details](Icon/AuditViewer5.png)

The side-by-side view scrolls both ways inside its own box, with the dates and the property names kept in view, so its scrollbars can be reached even when it's in a dialog. Set `HorizontalMaxHeight` to change how tall the box can be.

Clicking a "Show properties" link will expand the entry to show the changes...

![Audit viewer details](Icon/AuditViewer6.png)

Checking the "Show only changed properties" checkbox works here too...

![Audit viewer details](Icon/AuditViewer7.png)

The current view is kept in the query string, so refreshing the page (or sending someone the link) preserves what you were looking at.

If the audit entries can't be loaded, for example because the database can't be reached, the viewer shows the error at the top, and logs it. Before v5.18.1, the error ended the Blazor Server circuit.

## Parameters

```xml
<AuditViewer DefaultEntityType="Person"
             DefaultHorizontalView="false" />
```

| Parameter | Default | What it does |
| --- | --- | --- |
| `DefaultEntityType` | | The entity type to show when the page first loads. If it isn't set, the viewer shows the first entity type alphabetically |
| `DefaultHorizontalView` | `true` | Whether the entries start off side-by-side rather than down the page |
| `HorizontalMaxHeight` | | The most the side-by-side view takes up before it scrolls, as a CSS length such as `"400px"`. If it isn't set, `--pixata-audit-horizontal-height` is used (see [styling](#styling)). `AuditTimeline` has this parameter too (added in v5.50.0) |
| `TimeZone` | `TimeZoneInfo.Utc` | The time zone the change times are shown in. Audit times are stored in UTC, so without this, a UK user sees times an hour out for half the year. The date filters are treated as being in this zone too |
| `DateFormat` | `"yyyy-MM-dd HH:mm:ss"` | The format used to show the change times |
| `TimeZoneLabel` | `"UTC"`, or the zone's ID | Shown in the date column header (eg "Date (UK time)") and as a tooltip on the timeline, so the reader knows which zone they're looking at |

For example, to show UK times...

```xml
<AuditViewer TimeZone="@TimeZoneInfo.FindSystemTimeZoneById("Europe/London")"
             TimeZoneLabel="UK time" />
```

The entity IDs are listed in numerical order (1, 2, 10 rather than 1, 10, 2) when they're all whole numbers, which needs Pixata.AspNetCore v2.2.0 or later. Other IDs, such as GUIDs, are in text order.

`TimeZone`, `DateFormat` and `TimeZoneLabel` were added in v4.5.0. Properties that were left out of the audit trail with `[NoAudit]` (see the [auditing documentation](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.AspNetCore/Readme.Auditing.md)) are shown as "(hidden)".

## Styling

The viewer's styles are in pixata.css (see [Styling](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Styling.md)), and its colours come from the same variables as the rest of the components, so it picks up your theme. For example, the buttons use `--pixata-primary`, the borders `--pixata-border-color` and `--pixata-card-border-color`, the panels and table headers `--pixata-light`, and the corners `--pixata-border-radius`. These variables are specific to the viewer...

| Variable | Default | What it colours |
| --- | --- | --- |
| `--pixata-audit-changed-bg` | `#fff8e1` | The background of a property that changed |
| `--pixata-audit-old-value-color` | `#c62828` | A changed property's old value |
| `--pixata-audit-new-value-color` | `#2e7d32` | A changed property's new value |
| `--pixata-audit-view-button-color` | `--pixata-primary-color` | The text of the "View history" links, which look like buttons (added in v5.45.0) |
| `--pixata-audit-list-height` | `70vh` | Not a colour, but the most the lists of entries and entities take up before they scroll (added in v5.48.0) |
| `--pixata-audit-horizontal-height` | `60vh` | Not a colour, but the most the side-by-side view of an entity's changes takes up before it scrolls (added in v5.50.0) |

The drop-downs' shadow is `--pixata-popup-shadow`.

Every class the viewer uses starts with `pixata-blazor-audit-`, so you can restyle any part of it without `!important`, and without the risk of its styles clashing with yours. The one exception is the text colour of the "View history" links, which is `!important`, so that an app that puts pixata.css in a cascade layer doesn't give them the colour of its own `a` rule, which would match the button's background. Set `--pixata-audit-view-button-color` to change it. An error is shown in `pixata-blazor-audit-error-state`, coloured with `--pixata-danger`.

>**Changed in v5.4.0.** The styles used to be in a `<style>` block inside the component, with hard-coded colours and global class names such as `view-btn` and `filters`. If you overrode any of those, add `pixata-blazor-audit-` to the front of the class name, dropping any `audit-` it started with, eg `view-btn` is now `pixata-blazor-audit-view-btn`, and `audit-timeline` is now `pixata-blazor-audit-timeline`.
