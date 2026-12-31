# Release notes

## v8.2.0

Bundles ApexCharts.js 8.11.0 (was 8.8.1). The C# API is unchanged. A production page that renders a chart without a
license key now logs one console line; nothing on the page changes. I recommend setting a key now: a free Community key
is at [apexcharts.com/community-key](https://apexcharts.com/community-key/).

### License key and the console line

- A keyless chart on a production host logs one line in the browser console about 2 seconds after the first render.
  It stays quiet on development hosts (localhost, `*.local`, `*.test`), when a key is set within those 2 seconds, and
  while a trial watermark shows.
- From ApexCharts.js 9.0 (due February 2, 2027, in a future Blazor-ApexCharts major), keyless production pages show a
  small ApexCharts badge. Any license key removes it.
- Set a key with `AddApexCharts(o => o.LicenseKey = "...")` (also `AddApexChartsMaui`), `Chart.License` on one chart,
  or `ChartService.SetLicenseAsync`. See Community key in the README.
- A .NET MAUI app runs on a non-development host, so it logs the line until a key is set.

### License threshold

- The Community License threshold for the bundled ApexCharts.js is $1 million USD in annual revenue, operating budget,
  funding or equivalent financial resources from February 1, 2027, for every version ($2 million USD until January 31,
  2027). The README states the dated threshold. The Blazor-ApexCharts wrapper itself stays MIT licensed.

### From ApexCharts.js 8.9 to 8.11

- Data strings (series names, categories, labels) render as text in the legend, tooltips and exports, never as HTML.
  HTML your formatters return still renders. CSV export quotes cells and prefixes formula starts with `'`.
- Stacked area and line series with a `Group` stack per group, as stacked bars do.
- An OEM license key unlocks the premium features.
- Under the Ignite UI Fluent and Indigo themes, series take colours from palettes made for those themes.
- New Bengali (`bn`) and Tajik (`tg`) locales, listed in `LocaleResources`.

## v8.1.0

Moves `Blazor-ApexCharts-MAUI` to .NET 10. The `Blazor-ApexCharts` library code is the same as in 8.0.0; its
package only gets the updated README.

### ⚠️ Blazor-ApexCharts-MAUI targets .NET 10

- `Blazor-ApexCharts-MAUI` now targets `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst` and
  `net10.0-windows10.0.19041.0` (was `net9.0-*`), and depends on `Microsoft.Maui.Controls` 10.0.0 or later.
  Microsoft has ended support for .NET 9 MAUI, and SDK 11 refuses to build its targets (`NETSDK1202`).
- A .NET 9 MAUI app can stay on 8.0.0, the last version built for .NET 9. To upgrade, move the app to .NET 10 MAUI.
- `Blazor-ApexCharts` itself is unchanged and still targets `net8.0`, `net9.0` and `net10.0`.

### README

- Explains why a chart renders as blank space without an interactive render mode, and how to set one.
- New sections on choosing a chart type (including funnel and pyramid) and on updating a chart with new data. The
  update example calls `StateHasChanged()` before `UpdateSeriesAsync` after assigning a new list; without it the
  chart redraws the previous data.
- The licensing section now states that the bundled ApexCharts.js is dual licensed: free under the Community
  License for organizations under $2 million USD in annual revenue, budget or funding, and paid at or above that.

## v8.0.0

Bundles ApexCharts.js 8.8.1 (was 6.5.0). The core moves up two major versions, some of its defaults change what a
click or a scroll does, and the bundled files change shape, so this is a major release. Two properties changed type
(see C# changes below): code that assigns them still compiles, code that reads them back as `double?` does not.

### C# changes

- `AnnotationsPoint.Y` changed from `double?` to `object`, so a point annotation can name a category row on a
  horizontal bar or rangeBar chart. Assigning a number still compiles; reading it back needs a conversion, for example
  `point.Y is string ? 0 : Convert.ToDouble(point.Y)`.
- `AnnotationsYAxis.Width` changed from `double?` to `object` and is sent as a CSS length such as `"50%"` or
  `"200px"` (a number broke the chart, #611). Code that reads it as `double?` needs the same change.
- A library compiled against 7.x needs a rebuild.

### ⚠️ Behaviour changes to check when upgrading

- A legend click on a pie, donut or polar area chart hides or shows that slice instead of selecting it.
  `OnLegendClicked` still runs; `OnDataPointSelection` does not, so `DataPointSelectionSource.Legend` is no longer
  reported. To select from the legend, call `ToggleDataPointSelectionAsync` in `OnLegendClicked`.
- The mouse wheel zooms only with Ctrl or Cmd held (or a trackpad pinch); a plain wheel scrolls the page and shows a
  hint. `Zoom.AllowMouseWheelZoom = true` brings back the old wheel.
- A series hidden from the legend stays hidden when the chart updates.
- Data labels that collide across series are moved apart, and bar data labels slide to their new place on an update
  (`DataLabels.Animate.Enabled = false` to snap).
- `--apx-font-family` on the page sets the chart font unless `Chart.FontFamily` is set.
- A `Chart.ForeColor`, grid colour or axis colour you set now wins over the `--apx-fore` and `--apx-grid` tokens,
  even when it equals the default.
- If you set `JavascriptPath`, copy `js/apexcharts.full.min.js` next to your script as well as `js/apexcharts.esm.js`,
  which is now a small module that loads it, plus `js/features/ignite-ui.js` for Ignite UI.

### ✨ New

- Ignite UI theming, opt-in: `AddApexCharts(o => o.IgniteUI = true)` (also `AddApexChartsMaui`) loads the add-on, and
  charts take their palette, text, gridlines, tooltip, font and light or dark variant from the page's Ignite UI theme.
  No extra license key. `Theme.DesignSystem = false` turns it off for one chart. See the README.
- `--apx-*` tokens: `--apx-font-family` sets the chart font and `--apx-radius-factor` scales the built-in corner radii.
  `Theme.Tokens = false` stops one chart reading any token (`--apx-*` and `--ig-*`).
- Basque (`eu`) locale; the bundled locales gain the newer toolbar and accessibility strings.

## v7.1.0

### ⚠️ Property type changes

Code that assigns these properties keeps compiling. Code that reads them back as their old type needs a change.

- `PlotOptionsBar.DumbbellColors`: `List<string>` → `DumbbellColorList`. Each entry is a single color for both dots
  or a start/end pair, e.g. `DumbbellColors = [["#008FFB", "#00E396"]]`. Assigning a `List<string>` or
  `List<List<string>>` still compiles; reading the value as `List<string>` does not (#676).
- `LegendMarkers.StrokeWidth`: `double?` → `Size`, so it accepts one width per series. Assigning a number still
  compiles; reading the value as `double?` does not (#676).

### ✨ New

- `ChartType.Funnel` and `ChartType.Pyramid`, drawn from bar series (#663, #676).
- `PlotOptions.Funnel` { `Shape` = `Rectangle`/`Trapezoid`, `LastShape` = `Flat`/`Taper` } (#663, #676).
- `Animations.RespectReducedMotion`: set `false` to keep animations when the OS requests reduced motion (#674,
  fixes #672).
- Azerbaijani (`az`) locale, listed in `IApexChartService.LocaleResources` (#671, #675).
- Docs: an Examples gallery at `/blazor-chart-demos` and new demos for most chart types (#663, thanks @PeerConradi).

### 🐛 Fixes

- Chart events and `ApexPointTooltip` no longer throw after the host passes a new `Options` instance (#673, fixes
  #487).

## v7.0.0 (proposed): ApexCharts.js 6.5.0 upgrade + premium licensing

> The package version is set from the git tag at release time (`dotnet pack -p:Version=<tag>`). `7.0.0` is the
> recommended tag for this release (major: the vendored core jumps from 5.16.0 to 6.5.0, several ApexCharts 6.0
> behaviors are on by default, and a new licensing/watermark model is introduced). Change the tag if you prefer.

Upgrades the vendored ApexCharts core from **5.16.0 to 6.5.0** and surfaces the new v6 capabilities through the
strongly-typed Blazor API. The seven premium modules are gated by the same offline license/watermark mechanism used
across the ApexCharts family (apexgantt, apextree, apexsankey).

### ✨ New: licensing

- Premium modules (history, perspectives, link/crossfilter, ink, measure, contextMenu, storyboard) work fully in
  **trial mode** but show an `APEXCHARTS` watermark until a valid key is applied. All chart types and every other
  option are never gated.
- Apply a key application-wide: `services.AddApexCharts(o => o.LicenseKey = "APEX-...")` (also `AddApexChartsMaui`).
- Or per-chart: `Chart.License`.
- Or at runtime: `IApexChartService.SetLicenseAsync("APEX-...")`.
- Keys are validated offline (no network call); the format is shared across the ApexCharts family.

### ✨ New free options (no license required)

- **Canvas renderer** (`Chart.Renderer` = `Svg`/`Canvas`/`Auto`, `Chart.RendererThreshold`): hybrid SVG/canvas for
  large datasets and heatmaps. `chart.GetActiveRendererAsync()` reports the active renderer.
- **Real-time streaming** (`Chart.Streaming` { `Enabled`, `MaxPoints` }).
- **Native mobile gestures** (`Chart.Zoom.Pinch`, new `Chart.Pan` { `Inertia`, `Friction` }).
- **OS-aware themes** (`Theme.Follow` = `Os`, `Theme.Name`).
- **Pluggable easing**: `Easing` enum extended with `EaseInSine`…`EaseInOutBack`; new `DynamicAnimation.Easing`.
- **Bar chart race**: `DataLabels.Animate` and `DataLabels.CountUp`.
- **Measure toolbar tool**: `Toolbar.AutoSelected = Measure`, `Toolbar.Tools.Measure`.

### ✨ New premium options (gated)

- `Chart.History` (undo/redo), `Chart.Perspectives`, `Chart.Link` (+ `Chart.Group`, `ChartLinkBins`), `Chart.Ink`,
  `Chart.Measure` (+ `MeasureColors`, `MeasureFormat`), `Chart.ContextMenu` (+ items/labels/line).

### ✨ New methods (on `ApexChart<TItem>`)

- History: `UndoAsync`, `RedoAsync`, `JumpHistoryAsync`.
- Measure: `StartMeasureAsync`, `StopMeasureAsync`, `ClearMeasuresAsync`.
- Perspectives: `CapturePerspectiveAsync`, `ApplyPerspectiveAsync`, `PerspectiveToUrlAsync`, `ApplyPerspectiveFromUrlAsync` (restore a shared `#apex=` link on render), `SavePerspectiveAsync`, `ListPerspectivesAsync`.
- Storyboard: `StoryboardBindAsync` (with `StoryboardOptions.Scroller`/`Offset`/`Animate` and per-beat `View`/`Options`/`Announce` for scroll-driven scrollytelling), `StoryboardGoToAsync`, `StoryboardCurrentAsync`, `StoryboardUnbindAsync`.
- Renderer/theme: `GetActiveRendererAsync`, `RefreshTokensAsync`.

### ✨ New crossfilter engine (on `IApexChartService`)

- `RegisterCrossfilterAsync(id, records)` registers a shared record set (`ApexCharts.crossfilter`); charts that
  declare a matching `Chart.Link.Id` + `Chart.Link.Dimension` aggregate over it, and clicking a mark filters every
  linked chart. `ResetCrossfilterAsync(id)` clears filters; `SubscribeCrossfilterAsync(id, dotNetRef)` delivers
  `change` events (as `CrossfilterState`) to a `[JSInvokable] OnCrossfilterChange` handler.

### ✨ New events

- Ink: `OnAnnotationCreated`, `OnAnnotationDragged`, `OnAnnotationEdited`, `OnAnnotationStyled`, `OnAnnotationDeleted`.
- Measure: `OnMeasured`. Storyboard: `OnBeatChange`.

### 🔧 Behavior changes (from ApexCharts 6.0/6.4, on by default)

- Data updates that add/remove points animate coherently; two-finger pinch-zoom and pan are on for touch (opt out via
  `Chart.Animations.DynamicAnimation.Enabled`, `Chart.Zoom.Pinch`, `Chart.Pan.Inertia`).
- Heatmap defaults changed (tooltip anchored above the cell, zoom off, y-label thinning).
- Mouse-wheel zoom is now smooth and cursor-anchored.

### 📦 Internal

- Vendored `wwwroot/js/apexcharts.esm.js`, `wwwroot/css/apexcharts.css`, and `wwwroot/locales/*.json` refreshed to
  6.5.0 (adds `bg`, `gl`, `ro` locales and the `measure` toolbar label). Asset cache-busters (`?ver=`) set to `6.5.0`
  (the vendored core version).
- Changes mirrored in the `Blazor-ApexCharts-MAUI` service.
- E2E smoke test extended to assert the trial-vs-licensed watermark and the new demo routes render.

### Notes

- Function-valued options (e.g. `Measure.Format`, `Link.Dimension/Reduce`, custom `ContextMenu` item `OnClick`,
  `Storyboard` beats) are provided as JS function strings via the existing `@eval` convention.
- The JS-authoring statics (`registerPlugin`/Weave, `registerSeriesType`/Marks, `registerTheme`, `registerEasing`)
  are intentionally out of scope for the declarative Blazor wrapper. The `crossfilter()` engine is exposed via
  `IApexChartService` (see above).
