# Changelog

All notable changes to BlazorExpress.ChartJS are listed here, newest first.

## Unreleased

### Changed

- **Chart.js 4.6.4 is the documented version.** The getting-started script tags, the README and the demo site now load Chart.js 4.6.4 instead of 4.6.3, with its SRI hash. 4.6.4 is a release of fixes. Update the Chart.js script tag in your app to get them; the library needs no code change. Some charts can look different: tick labels lose a needless trailing zero (`1.20` becomes `1.2`) ([chartjs/Chart.js#12543](https://github.com/chartjs/Chart.js/pull/12543)), stacked fills follow stepped lines ([#12538](https://github.com/chartjs/Chart.js/pull/12538)) and no longer disappear ([#12326](https://github.com/chartjs/Chart.js/pull/12326)), start and end titles of reversed axes stay inside the chart ([#12627](https://github.com/chartjs/Chart.js/pull/12627)), `Bounds = "data"` no longer adds a tick above the data ([#12717](https://github.com/chartjs/Chart.js/pull/12717)), and reversed radar and polar area scales show their `BackgroundColor` ([#12716](https://github.com/chartjs/Chart.js/pull/12716)). See the [4.6.4 release notes](https://github.com/chartjs/Chart.js/releases/tag/v4.6.4).

## 2.1.0

Released 2026-12-12.

2.1.0 is a minor release: zoom and pan, annotations, and other Chart.js plugins by name, with the `ToRgbaString` culture fix. Code and charts built for 2.0.0 keep working.

### Breaking changes

None. Two things to know:

- **An unregistered plugin name now logs a console error.** In 2.0.0, names other than `"ChartDataLabels"` in the `plugins` argument of `InitializeAsync` were ignored silently. 2.1.0 looks them up in the plugin registry and logs one console error for a name that isn't there. The chart is drawn the same as before. Register the plugin with `blazorexpress.chartjs.registerPlugin`, or remove the name.
- **Chart.js 4.6.3 can draw some ticks differently.** This applies only when you update your app's Chart.js script tag to 4.6.3: an explicit `Min` or `Max` no longer gets `Grace` padding, zero ticks use the number format, and log and `StepSize` tick spacing is fixed. See **Changed** below.

### New

- **Zoom and pan.** Bar, line, scatter and bubble charts take typed options for [chartjs-plugin-zoom](https://www.chartjs.org/chartjs-plugin-zoom/) 3.0.2 in `Options.Plugins.Zoom`: wheel, pinch and drag-rectangle zoom, pan, modifier keys and limits per axis (numbers, dates or `ChartZoomLimitValue.Original`). New methods `ZoomAsync`, `PanAsync`, `ZoomScaleAsync`, `ResetZoomAsync`, `GetZoomLevelAsync` and `IsZoomedOrPannedAsync`, and new events `OnZoomComplete` and `OnPanComplete`, which report each axis's range as numbers, category labels or dates. The user's zoom and pan survive `UpdateAsync` until the app resets it; an update that changes an axis's own `Min` or `Max` clears that axis's zoom. The click that ends a drag zoom or a pan no longer raises `OnClick`.
- **Annotations.** Bar, line, scatter and bubble charts take typed options for [chartjs-plugin-annotation](https://www.chartjs.org/chartjs-plugin-annotation/) 3.1.0 in `Options.Plugins.Annotation`: line, box, label, point, ellipse and polygon annotations in a keyed map, placed by number, category label or date. Doughnut charts take the doughnut label annotation for text in the hole. New events `OnAnnotationClick`, `OnAnnotationEnter` and `OnAnnotationLeave` report the annotation's key. A chart created in a hidden container draws its annotations once it is shown.
- **Other Chart.js plugins by name.** Register any Chart.js plugin in your own script with `blazorexpress.chartjs.registerPlugin(name, plugin)`, list the name in the `plugins` argument of `InitializeAsync`, and send its options with the new `ChartPlugins.Custom`. Names are looked up only in this registry, never on `window`.
- **Docs and samples.** A new [Plugins](https://chartjs.blazorexpress.com/docs/plugins) page covers script tags, zoom, annotations and the registry, and 14 new samples show them on line, bar, scatter and doughnut charts, each with keyboard buttons where the chart zooms, pans or drags.

The library ships no plugin code: add the zoom and annotation script tags after Chart.js only if your charts use them. When a chart sets zoom or annotation options and the plugin's script is missing, the browser console shows one warning and the chart is drawn without the plugin. Thanks to the authors of [Blazor Bootstrap #875](https://github.com/vikramlearning/blazorbootstrap/pull/875), which proposed annotation and zoom support.

### Changed

- **Chart.js 4.6.3 is the documented version.** The getting-started script tags, the README and the demo site now load Chart.js 4.6.3 instead of 4.6.1, with its SRI hash. 4.6.3 fixes a prototype pollution issue in `Chart.defaults` ([chartjs/Chart.js#12268](https://github.com/chartjs/Chart.js/pull/12268)) and a click handler that ran twice when `Events` lists both `click` and `mouseup` ([#12526](https://github.com/chartjs/Chart.js/pull/12526)). Update the Chart.js script tag in your app to get these fixes; the library needs no code change. Some ticks can look slightly different: 4.6.2 and 4.6.3 no longer add `Grace` padding to an explicit `Min` or `Max`, apply the number format to zero ticks, and fix log and `StepSize` tick spacing ([4.6.2](https://github.com/chartjs/Chart.js/releases/tag/v4.6.2) and [4.6.3](https://github.com/chartjs/Chart.js/releases/tag/v4.6.3) release notes).
- **A plugin name that is not registered logs a console error.** Names other than `"ChartDataLabels"` in the `plugins` argument of `InitializeAsync` are now looked up in the plugin registry. A name that isn't there logs one console error, and the chart is drawn without it, as before. Register the plugin with `blazorexpress.chartjs.registerPlugin`, or remove the name.

### Fixed

- **`ToRgbaString` colours work in every culture.** The alpha value now always uses a decimal point, for example `RGBA(255, 99, 132, 0.5)`. Before, a culture with a decimal comma, such as Italian or German, wrote `RGBA(255, 99, 132, 0,5)`, which Chart.js cannot read, so the chart drew those areas black. This showed up on phones and browsers set to such a language ([Blazor Bootstrap #924](https://github.com/vikramlearning/blazorbootstrap/issues/924)).

### Security

- **`net10.0` now needs `Microsoft.AspNetCore.Components.Web` 10.0.16 or later.** 2.0.0 was built against 10.0.0, which brings in `Microsoft.Extensions.Validation` 10.0.0, affected by a high-severity denial-of-service advisory ([GHSA-rqwp-67g9-2w53](https://github.com/advisories/GHSA-rqwp-67g9-2w53), CVE-2026-136568). 2.1.0 is built against 10.0.16, which has the fix. If your app pins an older 10.0.x version of that package, raise it to 10.0.16 or later. Apps on .NET 8, 9 and 11 are not affected.

## 2.0.0

Released 2026-11-21.

2.0.0 is a major release. Code compiled against 1.2.4 keeps working: package validation against 1.2.4 reports no binary break. Some charts look or behave differently without any code change, though, so read **Breaking changes** before you upgrade. Chart.js 4.6.1 is the documented version.

### Breaking changes

Each item says how to keep the 1.2.4 behaviour where there is a way.

- **Radar and bubble axes start at zero.** Like the other charts, radar and bubble charts now start their axes at zero by default. To keep the previous look, set `options.Scales.R.BeginAtZero = false` (radar) or `options.Scales.X.BeginAtZero = false` and `options.Scales.Y.BeginAtZero = false` (bubble).
- **Radar and bubble data labels match the other charts.** Radar and bubble charts that register the `ChartDataLabels` plugin now get the library's label style: white, bold, 6 px padding and a 4 px corner radius (the new `RadarChartPlugins.Datalabels` and `BubbleChartPlugins.Datalabels` defaults). In 1.2.4 they used the plugin's own grey text. To restore it, set `options.Plugins.Datalabels.Color = "#666"` (the Chart.js default text colour), `options.Plugins.Datalabels.Font.Weight = null`, `options.Plugins.Datalabels.Padding = 4` and `options.Plugins.Datalabels.BorderRadius = 0`.
- **Bar chart data labels use the dataset colour from the first render.** Bar charts that use `ChartDataLabels` show the dataset-coloured label background from the first render, not only after an update. Bubble charts keep the 1.2.4 behaviour.
- **Hidden datasets stay hidden after `UpdateAsync`.** A dataset, slice, bar or point hidden at runtime (from C# or by a legend click) now stays hidden after `UpdateAsync`. In 1.2.4 a legend-hidden dataset reappeared on every update. Items are matched by `ChartDataset.Key` when set, otherwise by label. To show an item again, call `ShowAsync(datasetIndex)`, or `ShowAsync(datasetIndex, dataIndex)` for a slice, bar or point. Setting `Hidden` in C# does not show an item that was hidden at runtime.
- **Animated updates move from the current values.** With animation on, `UpdateAsync` animates each dataset still on the chart from its current values to the new ones, as native Chart.js does. New datasets grow in from their base, and removed datasets disappear. Updates with `ChartUpdateMode.None` or `Reset` apply the new data directly, as before. The final drawing is unchanged. To replay the 1.2.4 grow-in animation, call `ResetAsync()` and then `UpdateAsync(...)`.
- **The built-in date adapter replaces a third-party adapter.** The library registers its own Chart.js date adapter, built on the browser's `Date` and `Intl`. On a page that also loads a third-party adapter (for example `chartjs-adapter-date-fns` or luxon), the library's adapter replaces it. Default tick formats change to the library defaults, and date-fns or luxon tokens in raw Chart.js options are read as .NET date format strings. Remove the third-party adapter script and write .NET date formats such as `"dd MMM yyyy"`.
- **Single-value `AddDataAsync` on doughnut, pie, polar area and radar works like bar and line.** `dataLabel` is now the new category label, added once to `ChartData.Labels`, and the value goes to the dataset named by the data's `DatasetLabel`; on doughnut, pie and polar area the data's `BackgroundColor` is also appended to that dataset's colours. In 1.2.4 the C# code used `dataLabel` as the dataset's name and added no label, while the drawn chart added the label, so `ChartData` and the chart could differ. If you passed a dataset's label as `dataLabel`, pass it as the data's `DatasetLabel` and pass the new slice's label as `dataLabel`.
- **Scatter and bubble `AddDataAsync` no longer use labels.** Both overloads append each point to the dataset named by its data's `DatasetLabel`; `dataLabel` is not used and `ChartData.Labels` is never read or changed, so it can be null. The one exception is a time point (`ChartTimePoint`): it still goes to the dataset named by `dataLabel`, which must equal the data's `DatasetLabel`. The collection overload no longer needs one item per dataset or a new label. In 1.2.4 the single-value overload used `dataLabel` as the dataset's name: pass that name as the data's `DatasetLabel` instead.
- **Removed: the undocumented JavaScript function `updateDataValues`** on `window.blazorexpress.chartjs`, `.radar` and `.scatter`. No C# method called it. Use `UpdateAsync`.
- **`blazorexpress.chartjs.js` changed.** `initialize` and `update` take new optional trailing arguments. Apps that load the script from the package (`_content/BlazorExpress.ChartJS/blazorexpress.chartjs.js`) need nothing. Apps that copied the file into their own folder must copy the new one.

### New

- **.NET 11.** The package targets `net11.0` alongside `net8.0`, `net9.0` and `net10.0`, built against `Microsoft.AspNetCore.Components.Web` 11.0.0. Nothing changes for apps on the other targets.
- **Time axes.** `time` and `timeseries` axes work with only Chart.js and `blazorexpress.chartjs.js`; no extra script. Date labels (`ChartData.TimeLabels`), date points on line, bar, scatter and bubble datasets (`TimeData`), `ChartTimeValue` (assign a `DateOnly`, `DateTime` or `DateTimeOffset`), time axis options, and .NET date format strings for tick and tooltip formats, localized with `ChartOptions.Locale`. `DateOnly` and `Unspecified` `DateTime` values are wall-clock values that show the same date and time in every browser time zone; `Utc` and `Local` `DateTime` and `DateTimeOffset` values are exact instants.
- **`AddTimeDataAsync`** on line and bar charts adds a date label with one value for each dataset, the date-label counterpart of `AddDataAsync`. `AddDataAsync` also appends a time point to one dataset's `TimeData` on line, bar, scatter and bubble charts.
- **JavaScript functions.** Options that Chart.js takes as a JavaScript function (tick labels, tooltip text, legend filters and clicks, line segment styles, gradient colours and more) can now be set from C#. Register your function by name in your own JavaScript file with `blazorexpress.chartjs.registerFunction('formatCurrency', fn)`, load that file **after** `blazorexpress.chartjs.js`, and reference it with `new ChartFunction("formatCurrency")`. Value properties such as `BackgroundColor` have a function sibling, such as `BackgroundColorFunction`, which is sent instead when set. A legend `OnClick` function replaces Chart.js's default toggle; the library still raises `OnLegendClick`. Radar datasets have no `SegmentStyle`.
- **`Ticks.Format` (`ChartNumberFormat`)** gives currency, percent and compact axis labels with no JavaScript.
- **Chart methods:** `ToBase64ImageAsync`, `DownloadImageAsync`, `ResetAsync`, `RenderAsync`, `StopAsync`, `ClearAsync` and `UpdateAsync(…, ChartUpdateMode)`.
- **Visibility methods:** `ShowAsync`, `HideAsync`, `SetDatasetVisibilityAsync`, `IsDatasetVisibleAsync`, `ToggleDataVisibilityAsync`, `GetVisibleDatasetCountAsync` and `SetActiveElementsAsync`.
- **Events:** `OnLegendClick` (with `LegendClickToggles`) and `OnHover`.
- **`ChartAnimation.Disabled`** turns animation off (`animation: false`) on chart options or on a dataset; before, `Duration = 0` was the closest option.
- **`ChartDataset.Key`** keeps a dataset's identity across updates when its label changes, for example on relabelling or localization.
- **Options on every chart type.** All eight chart types have `Plugins`, `Interaction` and `Layout`, created by default, so `options.Plugins.Title.Text = "Sales"` works on all of them. Radar and polar area charts have a radial `Scales.R` axis, and bubble charts have `Scales.X` and `Scales.Y`.
- **Axis options:** additional axes (`Scales.AdditionalAxes`, for example a right-hand `y1`), `Position`, `Reverse`, `Offset`, `Grace`, `Bounds`, `Weight`, `Stack`, `StackWeight`, `Display`, `BackgroundColor` and `Axis`. Tick options include `StepSize`, `Precision`, `Count`, `MaxTicksLimit`, `AutoSkip`, rotation and `Font`. Axis titles have `Padding`.
- **Chart-level options:** `AspectRatio`, `ResizeDelay`, `DevicePixelRatio`, `Events`, `Hover`, `Elements`, per-side layout padding (`Layout.PaddingSides`), and `Interaction.Axis` and `IncludeInvisible`.
- **Plugin options:** a subtitle plugin; title `FullSize`, `Padding` and `Position`; 14 tooltip options including `Mode`, `Position`, `Padding`, `CornerRadius` and `UsePointStyle`, plus the tooltip `Callbacks`, `External`, `Filter` and `ItemSort` functions; legend label `TextAlign`; and the colors and filler plugins.
- **Line charts:** the dashed hover line can be styled or turned off with `options.Plugins.TooltipLine` (default unchanged).
- **Doughnut and pie:** `Cutout`, `Radius`, `Rotation` and `Circumference` (for example a half-doughnut gauge), and `Animation.AnimateRotate` and `AnimateScale`.
- **Datasets:** floating bars (`BarChartDataset.FloatingData`, also through `AddDataAsync` with `new BarChartDatasetData(label, start, end)`), bar `Base`, per-corner `BorderRadiusCorners` and `HoverBorderRadiusCorners`, `InflateAmount` and `PointStyle`; line `MaxSpanGap`; per-side `ClipSides`; `SpacingMode` on arc datasets; scatter `Segment`; radar `RAxisID`.

### Changed

- **Chart.js 4.6.1** is the documented version (a new "2.0.0+" row in the version tables). The browser console shows a one-time warning when a Chart.js version below 4.6.0 is loaded.
- `Stack` now lives on the shared `ChartDataset<TData>`, so scatter, bubble and radar datasets have it too. Bar and line code keeps compiling and sends the same JSON.
- Doughnut, pie and polar area charts now also send default `interaction` and `layout` options. They equal the Chart.js defaults, so nothing changes on screen.
- A bar dataset with no `BorderRadius` no longer sends `"borderRadius": null`; it leaves the key out, so `options.Elements.Bar.BorderRadius` can apply. Nothing changes on screen. Code that inspects the serialized dataset JSON sees one key fewer.
- Decimation and the `parsing` and `normalized` options are not included in 2.0.0.

### Fixed

- Data label `Alignment` values `Left`, `Top`, `Right` and `Bottom` are sent to Chart.js; they were dropped before. A data label `Anchor` that was never set is no longer sent as `null`.
- A chart placed in a container that starts hidden (a tab, accordion, collapsible panel or dialog), or one whose container is resized as an animation ends, could stay blank until the window was resized or the chart was hovered. A responsive chart now always draws at its container's size.
- Charts are destroyed when the component is disposed, so they no longer pile up across navigation. Chart calls after dispose are ignored, and disconnected circuits no longer raise errors.
- `ResizeAsync` now resizes the container and redraws the chart; in 1.2.4 it had no effect.
- The shared `ChartComponentBase` data path includes bubble datasets.
- A registered JavaScript function that throws is logged to the console once, and the chart keeps drawing.

### Security

- A `ChartFunction` names a function you registered with `registerFunction`. It is looked up only in that registry, never on `window` or through globals, and never evaluated as code (no `eval` or `new Function`). An unregistered name logs one console error naming the function and the option, and the option keeps its Chart.js default.

### Docs and demos

- A samples gallery with a page per sample, each with "How to use" steps and copyable source, covering the official Chart.js samples the library can express.
- Each chart's docs page lists its Common Parameters, Events and Methods, so inherited members such as `ResizeAsync` and `OnClick` are documented too.
- A Scenarios sample category (loading data from an API, live updates, charts in tabs and dialogs, dark theme colours and large datasets), and a "Use it when" line on every sample.
- Sample URLs of removed or merged samples open their replacement or the chart page instead of "sample not found".
- An Accessibility docs page, and the demo site follows WCAG 2.2 AA.
- Getting started covers time axes and JavaScript functions, including where to load your function script in WebAssembly, Server, Auto and MAUI apps. The step-by-step setup guides cover Blazor WebAssembly and Blazor Web App (Server); the Auto and MAUI guides were removed.
- The Pie chart demo page links to the Pie chart docs, and the README's Getting Started link opens the getting-started page.

### For contributors

- New test project `BlazorExpress.ChartJS.Tests` (xUnit v3 and bUnit). Run it with `dotnet test --solution BlazorExpress.ChartJS.slnx`. The root `global.json` opts in to Microsoft.Testing.Platform, which needs the .NET 10 SDK; older SDKs ignore the setting.
- The demo site deploys to production only when the workflow is run by hand with "Do you want to release to production?" ticked. Pushes to `main` no longer deploy, and pull requests still get preview deploys.

## 1.2.4

Released 2026-07-14.

### New

- **Chart item click events.** Every chart type has an `OnClick` callback that runs when a user clicks a bar, point or slice. It receives `ChartClickEventArgs` with the dataset index and label, the data item index and label, and the value. The JavaScript interop passes the Chart.js click to .NET. (#37)

### Docs and demos

- Each chart's docs and demo pages show the click event. (#37)
- The install snippets, README and package version say 1.2.4. (#39)

## 1.2.3

Released 2026-05-22.

### New

- **Dataset `Stack`.** `BarChartDataset` and `LineChartDataset` have a `Stack` property. Datasets with the same `Stack` value stack together, and datasets with different values form separate stacks side by side in the same category. The axis-level `Stacked` option still stacks every dataset into one. (#32, by @berndlueneburg in their first contribution)

### Docs and demos

- A "Stacked bar chart with groups" demo and a stacked line chart demo. (#32, #33)
- A Supported Tech Stack table in the README and in Getting started lists the .NET, Chart.js and chartjs-plugin-datalabels versions for each release. (#30, by @mu439)
- The bar and line chart docs show how to turn on data labels by passing the `ChartDataLabels` plugin to `InitializeAsync`, and the line chart docs have a stacked line chart section. (#33)
- The install snippets, README and package version say 1.2.3. (#34)

## 1.2.2

Released 2026-04-18.

### New

- **Combo bar and line charts.** `BarChart` and `LineChart` accept a mix of `BarChartDataset` and `LineChartDataset` in the same `ChartData.Datasets`, for example columns with a line on top. (#28, by @mu439 in their first contribution)

### Docs and demos

- The bar and line chart docs have a Combo bar/line section with a demo, and the README shows how to mix the datasets. (#28)
- The install snippets and package version say 1.2.2. (#29, by @mu439)

## 1.2.1

Released 2026-02-25.

### New

- **.NET 9 and .NET 10.** The package targets `net9.0` and `net10.0` alongside `net8.0`, each built against the matching `Microsoft.AspNetCore.Components.Web`.

### Fixed

- The dashed vertical line that line charts draw at the hovered point is 2 px wide, as intended. A typo (`ctx.linewidth` for `ctx.lineWidth`) left it at 1 px, and the canvas state is now restored once, after both halves of the line are drawn. (#24)

### Docs and demos

- Smoother animation delays in the bar chart demo, and chart images keep their own width. (#20)
- Demo site layout updates. (#21)

## 1.2.0

Released 2025-08-13.

### New

- **Bar border radius.** New docs and demos for rounding bar corners with `BorderRadius`, and a `BorderSkipped` property on `BarChartDataset`.
- **Animation options.** `ChartAnimation` (`Delay`, `Duration`, `Easing` and `Loop`) on the chart options and on each dataset, so bars can grow in one after another or one dataset after another.
- **Line interpolation modes.** Docs and a demo for linear interpolation (the default), cubic interpolation with `Tension`, and monotone cubic interpolation with `CubicInterpolationMode = "monotone"`.
- **Line `Segment`.** `LineChartDataset.Segment` passes custom line segment styles to Chart.js.

### Changed

- **Getting started.** Clearer steps for WebAssembly and Server projects: installation is split into labelled snippets, the script references and service registration are explained, and the examples use a bar chart.
- **Bubble chart.** New dataset colours and border width for a cleaner look.
- **Chart docs.** Clearer "How to use" and "How it works" sections, with the same image references and formatting on every chart page.
- **Chart options and parameters.** Refined animation properties on `ChartDataset<TData>` and `ChartOptions`, and simpler parameter attributes and initialization.

## 1.1.0

Released 2025-08-09.

### New

- **Four new chart types:** `BubbleChart`, `PolarAreaChart`, `RadarChart` and `ScatterChart`, each with its own dataset, options and plugin types, docs and demos. (#15)

### Docs and demos

- Updated docs and demos for every chart. (#15)
- A wider demo sidebar and updated links. (#12)
- Site analytics on the demo site. (#14)
- Chart images for each chart type, and README links to each chart's docs. (#17)
- Code cleanup. (#16)

## 1.0.0

Released 2024-06-16.

The first stable release, for .NET 8, with four chart components: `BarChart`, `DoughnutChart`, `LineChart` and `PieChart`.

### Changed since 1.0.0-preview1

- Bar data labels take the `Alignment` and `Anchor` enums in place of the `Align` and `Anchor` strings.
- An `InteractionMode` enum sets how the tooltip and hover find items.
- More dataset properties on bar, doughnut, line and pie datasets.

## 1.0.0-preview1

Released 2024-06-14.

The first preview, for .NET 8, with four chart components: `BarChart`, `DoughnutChart`, `LineChart` and `PieChart`.
