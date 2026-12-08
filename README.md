# Design Patterns in C#

Six applications from university laboratory exercises written in 2017–2020, recovered and modernized in 2026. The exercises demonstrate object composition, numerical sequences, subscriptions, curve editing, and undo. The modern code retains their teaching purpose and stays small enough to read alongside the tests.

## Applications

| Application | Runtime | What it demonstrates |
| --- | --- | --- |
| [FigureComposition](src/FigureComposition/) | Console | Nested figures, angle counts, recursive traversal, and a report written to the console and a file |
| [NumericalSequences](src/NumericalSequences/) | Console | Fibonacci and an additive recurrence, sequence negation, pointwise subtraction, and delegate-based traversal |
| [LectureSubscriptions](src/LectureSubscriptions/) | Console | A professor notifying each subscribed student, with explicit subscription and removal |
| [CurveEditor](src/CurveEditor/) | Windows Forms | Line segments and cubic Bézier curves, approximate length, inverse lookup, curve fragments, and SVG export |
| [LayeredGraphicsEditor](src/LayeredGraphicsEditor/) | Windows Forms | Separate geometry, rendering, and form layers, with two styled canvases and SVG export |
| [CurveCommandEditor](src/CurveCommandEditor/) | Windows Forms | Commands that show, change, and hide curves, with undo based on saved scene state |

## Patterns and architecture

| Pattern or technique | Where to look | Purpose |
| --- | --- | --- |
| Composite | `Figure`, `Picture`, `Circle`, `Rectangle`, `Polygon` in FigureComposition | Treat leaves and groups as figures during angle counting and traversal |
| Bridge | `CurveDrawing`, `ICurveDrawingSurface`, `GdiDrawingSurface` in CurveDrawing.Windows | Delegate drawing to a surface interface. GDI is the current backend. |
| Strategy | `ICurveMeasurement`, `LengthAtParameter`, `ParameterAtLength` in CurveEditor.Core | Choose the direction of measurement using the same arc-length table |
| Decorator-style wrappers | `CurveFragment`, `TranslatedCurve`, and `NegatedSequence` | Wrap a curve to change its parameter interval or position, or wrap a sequence to negate its terms |
| Observer | `Professor`, `ILectureSubscriber`, `Student` in LectureSubscriptions | Notify the current set of subscribers through a common contract |
| Command and snapshot-based undo | `ICurveCommand`, `ShowCurve`, `ChangeCurve`, `SetCurveVisibility`, `CommandHistory` | Apply a change to the scene and restore the prior snapshot on undo |
| Enumeration and callbacks | `INumberSequence.Terms()`, `SequenceTraversal.Visit`, `SequenceVisitor` | Enumerate lazily through `IEnumerable<BigInteger>` or deliver a requested number of terms to a callback |

`CurveGeometry` provides shared mathematics and SVG export. `CurveEditor.Core` adds measurements and fragment operations, and `CurveCommandEditor.Core` owns commands and scene state. `CurveEditor` and `CurveCommandEditor` use `CurveDrawing.Windows`. `LayeredGraphicsEditor` uses its own rendering project and shares the geometry library. The three console projects have no project dependencies. See [Architecture and patterns](docs/architecture.md) for the dependency graph and pattern boundaries.

## Build and run

Use the .NET 10 SDK and run the commands from the repository root. The projects use SDK-style C#, nullable reference types, `net10.0` for portable code, and `net10.0-windows` for WinForms and GDI. Tests use xUnit and the .NET test runner. A first restore needs access to NuGet.org or a feed that provides the same dependencies. Python is unnecessary.

**macOS and Linux** use the cross-platform solution.

```sh
dotnet restore DesignPatterns.CrossPlatform.sln
dotnet build DesignPatterns.CrossPlatform.sln -c Release --no-restore
dotnet test DesignPatterns.CrossPlatform.sln -c Release --no-build --no-restore
```

**Windows** can build the full solution, including the three WinForms applications, and run the same cross-platform tests.

```powershell
dotnet restore DesignPatterns.sln
dotnet build DesignPatterns.sln -c Release --no-restore
dotnet test DesignPatterns.CrossPlatform.sln -c Release --no-build --no-restore
```

**Console applications** run on all three platforms after either build.

```sh
dotnet run --project src/FigureComposition -c Release --no-build -- figure-demo.txt
dotnet run --project src/NumericalSequences -c Release --no-build -- 5
dotnet run --project src/LectureSubscriptions -c Release --no-build
```

FigureComposition appends to the named report file and prints the same text to the console. The default file is `figure-report.txt` in the current directory. NumericalSequences prints 21 terms by default and accepts a non-negative term count.

On **Windows**, use these commands after building the full solution.

```powershell
dotnet run --project src/CurveEditor -c Release --no-build
dotnet run --project src/LayeredGraphicsEditor -c Release --no-build
dotnet run --project src/CurveCommandEditor -c Release --no-build
```

## Examples

The first lines of [FigureComposition output](docs/examples/figure-composition.txt) show a root picture with three direct children and 29 angles across its figure occurrences.

```text
Picture: 29 angles, 3 direct children.
Picture: 4 angles, 2 direct children.
Rectangle: 4 angles, 0 direct children.
Circle: 0 angles, 0 direct children.
```

[NumericalSequences with five terms](docs/examples/numerical-sequences.txt) prints the difference between the additive recurrence and Fibonacci.

```text
1
0
2
3
6
```

[LectureSubscriptions output](docs/examples/lecture-subscriptions.txt) contains seven identical `abcdefghijklmnopqrstuvwxyz` lines, one per subscriber.

![A line segment and a cubic Bézier curve exported by the geometry library](docs/examples/line-and-bezier.svg)

The illustration is a headless export from the geometry library. [Geometry](docs/geometry.md) explains how to reproduce it and the fragment-chain example. [Numerical sequences](docs/numerical-sequences.md) gives the recurrences and explains the subtraction.

## Verification and limits

The Release cross-platform and full solutions built on macOS with .NET SDK 10.0.301 and no compiler warnings or errors. All 24 xUnit cases passed on macOS. The full build compiled the Windows targets using the targeting pack. Running the forms and checking their behavior in the Windows Designer require Windows. Linux and Windows runtime verification and hosted GitHub Actions runs are pending.

Curve length is a fixed-resolution polyline approximation. An SVG uses sampled geometry and a single stroke style for the selected canvas, with differences from GDI in markers, line caps, and per-fragment styling. The command exercise provides undo and keeps in-memory scene snapshots.

## Modernization

The migration introduced the two SDK-style solutions, separated geometry and scene state from WinForms, replaced fixed-size storage and unsafe traversal with checked operations, and used `BigInteger` for the recurrences. It preserved the historical subtraction and added regression tests for geometry, composition, subscriptions, sequences, and undo. See the [changelog](CHANGELOG.md) for the version summary.

Existing copyright notices are preserved in the relevant project metadata. No repository-wide license has been selected.
