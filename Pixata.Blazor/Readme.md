# Pixata.Blazor [![Pixata.Blazor Nuget package](https://img.shields.io/nuget/v/Pixata.Blazor)](https://www.nuget.org/packages/Pixata.Blazor/)

![Pixata](https://raw.githubusercontent.com/MrYossu/Pixata.Utilities/master/Pixata.Blazor/avion.png "Pixata")

Like many developers, I find myself writing the same Blazor components over and over again. I have gathered some of those components together in one place, and am making them available for anyone else who might find them useful.

A [Nuget package](https://www.nuget.org/packages/Pixata.Blazor/) is available for these components.

See the [release notes](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Releases.md) for what changed in each version.

I sometimes waffle on about these components [in my blog](https://www.pixata.co.uk/tag/blazor/). No-one reads it, but it satisfies my deeply buried desire to be a writer. If you read the blog, you'll realize why the desire is still deeply buried!

There is a [complementary package](https://github.com/MrYossu/Pixata.Utilities/tree/master/Pixata.Blazor.TelerikComponents), which contains additional components for those who have a subscription to Telerik.

## Sample project

I have added a [Blazor web project](https://github.com/MrYossu/Pixata.Utilities/tree/master/Pixata.Blazor.Sample) to the repository, and use that to try out and demonstrate the components. It doesn't contain samples for all the components yet, but I hope to add more over time. It is deployed at [test.pixata.co.uk](https://test.pixata.co.uk).

## Documentation

The documentation is split over the following pages...

| Page | What's in it |
| --- | --- |
| [Styling](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Styling.md) | The stylesheet the components ship with, how to fit it to your own theme, and what changed when the Bootstrap dependency was dropped |
| [Components](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Components.md) | `VirtualiseWithState`, `SitePageTitle`, `IdentityInspector`, `HebrewDatePicker`, `ListOrGridChooser` and the `CommonComponentBase` base class |
| [Grid](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Grid.md) | `PixataGrid`, a data grid with paging, sorting, filtering, selection, editing (including pasting cells from a spreadsheet), grouping and aggregates, resizable, movable and frozen columns, saved state, virtual scrolling, detail rows, row dragging, CSV export, keyboard navigation, translation and right-to-left layout. Excel export is in the [Pixata.Blazor.Grid.Excel](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor.Grid.Excel/Readme.md) package |
| [Date picker](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.DatePicker.md) | `PixataDatePicker`, `PixataDateInput` and `PixataCalendar`, for picking and typing dates, with days shaded or labelled as you choose |
| [Date range picker](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.DatePicker.md#date-range-picker) | `PixataDateRangePicker`, for picking the start and end of a range of dates, and the calendar's range mode |
| [Time picker](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.DatePicker.md#time-picker) | `PixataTimePicker`, for picking and typing a `TimeOnly`, or the time of a `DateTime` |
| [Hebrew date picker](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.DatePicker.md#hebrew-date-picker) | `PixataHebrewDatePicker`, a replacement for `TelerikHebrewDatePicker` that shows Hebrew dates and shades Shabbos, Yom Tov and bank holidays |
| [Containers](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Containers.md) | `HtmlRaw`, `Busy`, `Loader`, `Confirm`, `Inform`, `MessageView`, `Expander` and `DumpCollection` |
| [ApiResponseView](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.ApiResponseView.md) | The container that renders an `ApiResponse<T>`, handling loading, errors and expired sessions for you |
| [Forms](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Forms.md) | The form layout components and the complete `FormRowXxx` rows |
| [Validation](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Validation.md) | `Satisfies`, which replaces FluentValidation's `Must` and `Custom`, as those crash a published Blazor WebAssembly app |
| [Notifications](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Notifications.md) | Toast-style notifications, and how to have API errors reported through them |
| [Audit viewer](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.AuditViewer.md) | The component for browsing the audit trail recorded by Pixata.AspNetCore |
| [Helpers and services](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Helpers.md) | `PersistentStateHelper`, `TemplateHelper`, `MessageBroker`, `PasswordOptionsHelper`, `ScrollStateService`, `PixataBaseClientService`, `PixataFiles` (saving and printing files) and `TryGetQueryString()` |
| [Payload encryption](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Encryption.md) | Client-side setup for encrypting API traffic between a WASM app and an ASP.NET Core server |
| [Declarative control flow](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.ControlFlow.md) | `If`, `Switch` and `ForEach`, which replace the Razor `@if`, `@switch` and `@foreach` statements |
| [Drop-downs](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.DropDowns.md) | `PixataComboBox`, `PixataDropDownList`, `PixataMultiSelect` and `PixataAutoComplete`, a text box that suggests values as you type |
| [Tab strip](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.TabStrip.md) | `PixataTabStrip` and `PixataTab` |
| [Carousel](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Carousel.md) | `PixataCarousel`, which shows pictures or other items one at a time, with arrows, a pager, swiping and an optional timer that moves it on |
| [Tree view](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.TreeView.md) | `PixataTreeView`, for showing flat or hierarchical data as a tree, with selection, checkboxes, loading on demand, and drag and drop |
| [Editor](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Editor.md) | `PixataEditor`, a rich (HTML) text editor |
| [File select and upload](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.FileUpload.md) | `PixataFileSelect`, which hands the chosen files to your code, and `PixataUpload`, which posts them to an endpoint |
| [Dialogs](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Dialogs.md) | `PixataDialog`, and the alert, confirm and prompt dialogs you can show from code |
| [Window](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Window.md) | `PixataWindow`, a floating window that can be moved, resized, minimised and maximised |
| [Wizard and stepper](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Wizard.md) | `PixataWizard` and `PixataStepper` |
| [Radio group](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.RadioGroup.md) | `PixataRadioGroup` |
| [Numeric text box](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.NumericTextBox.md) | `PixataNumericTextBox`, for typing numbers, with spin buttons, a minimum and maximum, rounding and a display format |
| [Text box](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.TextBox.md) | `PixataTextBox`, a single-line text box or password box, with a clear button, a prefix and suffix, and an optional debounce |
| [Text area](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.TextArea.md) | `PixataTextArea`, a multi-line text box that can grow with its text, with an optional character count |
| [Slider](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Slider.md) | `PixataSlider`, for picking a number by dragging, with ticks, labels and buttons, horizontal or vertical |
| [Switch](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Switch.md) | `PixataSwitch`, a toggle switch for booleans |
| [Checkbox](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.CheckBox.md) | `PixataCheckBox`, a checkbox for booleans, with an indeterminate state |
| [Colour picker](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.ColorPicker.md) | `PixataColorPicker`, a button showing a colour, which opens a popup to pick another from a gradient or a palette |
| [Charts](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Charts.md) | `PixataChart`, with column, bar, line, pie and donut series |
| [Heatmap](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Heatmap.md) | `PixataHeatmap`, a grid of values shown as coloured cells, such as the days of the week against the hours of the day |
| [Tooltip](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Tooltip.md) | `PixataTooltip`, which shows any content next to an element when it's hovered, focused, tapped or clicked, for one element or for every element a CSS selector matches |
| [Media query](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.MediaQuery.md) | `PixataMediaQuery`, which tells your code whether a CSS media query matches, such as a breakpoint, and when that changes |
| [Buttons](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Buttons.md) | `PixataButton`, `PixataPrimaryButton`, `PixataSecondaryButton`, `PixataDropDownButton` and `PixataSplitButton` |
| [Scheduler](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Scheduler.md) | `PixataScheduler`, for showing and editing appointments in day, multi-day, week, month, timeline and agenda views |
| [PDF viewer](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor.PdfViewer/Readme.md) | `PixataPdfViewer`, which shows a PDF with page navigation, zoom, rotation, search, download and print, and lets users mark it up with notes, highlights, strike-through, drawing and text. It's in the [Pixata.Blazor.PdfViewer](https://www.nuget.org/packages/Pixata.Blazor.PdfViewer/) package, as PDF.js would otherwise add 5MB to every app that uses Pixata.Blazor |

## Registering dependencies

Some components in this package require services to be registered in the DI container. To make this easier, you can use the `AddPixataBlazor` extension method in your `Program.cs` file...

```csharp
builder.Services.AddPixataBlazor();
```

This registers the following services (all from this package)...

| Service | What needs it |
| --- | --- |
| `MessageBrokerInstance` | The [`MessageBroker`](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Helpers.md#messagebroker), which lets components send messages to each other without knowing about each other |
| `NotificationHelper` | The [notifications](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Notifications.md) ([sample page](https://test.pixata.co.uk/Notifications)) |
| `PasswordOptionsHelper` | Showing the user your Identity password requirements |
| `PersistentStateHelper<T>` | Avoiding hitting the database twice when a page loads. Used by the [`ApiResponseView`](https://test.pixata.co.uk/ApiResponseViewRegular), but can be used independently |
| `PixataDialogFactory` | The [alert, confirm and prompt dialogs](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Dialogs.md) you show from code ([sample page](https://test.pixata.co.uk/DialogsSample)). It also needs `<PixataDialogHost />` in your layout, as described below |
| `PixataDialogTexts` | The button text and tooltips used by the dialogs and windows (OK, Cancel, Close and so on). Register your own instance before calling `AddPixataBlazor()` to translate them |
| `ScrollStateService` | The `VirtualiseWithState` component |
| `TemplateHelper` | Building templates for grids and other templated components ([sample page](https://test.pixata.co.uk/pixata-grid)) |

>`PersistentStateHelper<T>` does the same job as the [`[PersistentState]` attribute](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#declarative-model-for-persisting-state-from-components-and-services) added in .NET 10. This one was written around .NET 8, and is still useful for projects targetting .NET versions before 10.

It also registers [Blazored.LocalStorage](https://github.com/Blazored/LocalStorage), which `ScrollStateService` needs. This package has always referenced Blazored.LocalStorage, but until v2.34.0 it left you to register it, so unless you knew to add `builder.Services.AddBlazoredLocalStorage()` yourself, your app fell over at startup when the container was validated. If you have already registered it (with your own options, for example), your registration is left alone.

Note that you need to do this in any `Program.cs` file, so if you have a mixed rendering mode (both server-side and client-side), you'll need to call `AddPixataBlazor` in both `Program.cs` files.

It is a good idea to add this line **after** your own service registrations, as it checks for duplicate registrations. Therefore, if you have already registered any of the services, you will see a message in your console...

>A service of type TemplateHelper has already been registered

This isn't actually a problem, but removing the duplicate registration will keep the code file a bit cleaner.

The audit viewer and the payload encryption have their own registration methods, as most apps don't want them. See the pages listed above.

### The dialog host

If you want to show the alert, confirm and prompt dialogs from code (with `PixataDialogFactory`), add the host component to your layout, inside an interactively rendered component...

```razor
@using Pixata.Blazor.Components

<PixataDialogHost />
```

If you ask for one of these dialogs without a host on the page, you get an exception telling you to add it. If your layout is rendered statically and only some pages are interactive, put the host in those pages instead, as it has to share a DI scope with the code that shows the dialogs. See [Dialogs](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Dialogs.md) for more.

## Styling

Don't forget to add the stylesheet, or the components will render unstyled...

```html
<link rel="stylesheet" href="_content/Pixata.Blazor/pixata.css" />
```

See [Styling](https://github.com/MrYossu/Pixata.Utilities/blob/master/Pixata.Blazor/Readme.Styling.md) for what's in it, and how to fit it to your own theme.
