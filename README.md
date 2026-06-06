# Custom Y-Axis Labeling: Annotations vs Events — WinForms

ProEssentials v10 **WinForms .NET 8** — two approaches to custom Y-axis labels
shown side-by-side in one chart split into stacked multi-axis sections. Direct2D.

![Custom Y-Axis Labeling WinForms](docs/winforms-chart-custom-axis-labeling-proessentials.png)

## What This Demonstrates
- **Top axis — line annotation method:** default numbers hidden (`ShowYAxis =
  Empty`), replaced by `GridLine`/`GridTick` annotations with custom text. Best
  for fixed design-time labels.
- **Bottom axis — PeCustomGridNumber event method:** `CustomGridNumbersY = true`
  with a handler that formats `e.NumberString` per grid line. Best for dynamic
  or zoomed ranges.
- **Multi-axis layout** — two sections at 50/50 with a draggable separator.
- **Code-built UI** — chart + event handler in `MainForm.cs`; no `.Designer.cs` / `.resx`.

## WinForms vs WPF
Chart config and the `PeCustomGridNumber` handler are identical to the WPF
version; only the two `Media.Color` fields became `Drawing.Color` and the host
shell changed.

➡️ WPF version: [wpf-chart-custom-yaxis-labels-annotations-events-proessentials](https://github.com/GigasoftInc/wpf-chart-custom-yaxis-labels-annotations-events-proessentials)

## How to Run
1. Clone, open `CustomYAxisLabeling.sln` in Visual Studio 2022
2. Build → Rebuild Solution; press F5.

## NuGet
References `ProEssentials.Chart.Net80.x64.Winforms` (>= 10.0.0.28).

## License
Example code is MIT licensed. ProEssentials requires a commercial license for continued use.
