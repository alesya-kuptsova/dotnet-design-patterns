# Architecture and design patterns

## Project dependencies

Arrows point from each project to its direct project references. The console applications and the core libraries build on .NET 10 without WinForms. Windows applications and rendering assemblies target `net10.0-windows`. The three console applications have no project references. The optional documentation exporter sits outside both solutions and references `CurveGeometry` and `CurveEditor.Core`.

```mermaid
flowchart LR
    subgraph Windows["Windows projects"]
        CE[CurveEditor]
        LE[LayeredGraphicsEditor]
        CP[CurveCommandEditor]
        CD[CurveDrawing.Windows]
        LGR[LayeredGraphicsEditor.Rendering]
    end
    subgraph Portable["Cross-platform projects"]
        CG[CurveGeometry]
        CC[CurveEditor.Core]
        CH[CurveCommandEditor.Core]
        FC[FigureComposition]
        NS[NumericalSequences]
        LS[LectureSubscriptions]
        T[DesignPatterns.Tests]
    end
    CE --> CC
    CE --> CD
    CC --> CG
    CD --> CG
    LE --> LGR
    LGR --> CG
    CP --> CH
    CP --> CD
    CH --> CG
    T --> FC
    T --> NS
    T --> LS
    T --> CG
    T --> CC
    T --> CH
```

`CurveEditor` is the curve-editing exercise, with measurements and fragments. `LayeredGraphicsEditor` is a separate application. Its forms use `IVisualCurve` and `VisualCurve`; the rendering layer takes a `DrawingScheme` and draws with GDI. Geometry evaluation and SVG export are shared. Each form keeps its scene data and draws from it during `Paint`.

## Composite and ordered fragments

In FigureComposition, a `Picture` and a leaf expose the same traversal and angle-count operations. A picture can contain both leaves and other pictures. The implementation tracks references on the current path to skip back edges and still count a shared subtree each time it is reached through a different branch. `ChildCount` counts immediate entries.

```mermaid
classDiagram
    class Figure {
        +AngleCount
        +Traverse()
    }
    class Picture {
        +ChildCount
        +Add(figure)
        +RemoveLast()
    }
    Figure <|-- Picture
    Figure <|-- Circle
    Figure <|-- Rectangle
    Figure <|-- Polygon
    Picture o-- "*" Figure : children
```

`FragmentChain` is an ordered list of `TranslatedCurve` values. It joins each added fragment to the previous endpoint. It neither implements the `Curve` contract nor supports nested chains as curve nodes. Its purpose is to demonstrate ordered geometric composition.

## Bridge and Strategy

A `CurveEditorForm` paint handler creates a `CurveDrawing` around a `GdiDrawingSurface` for the current `Graphics`. The drawing class samples a `Curve` and sends the path and start marker to `ICurveDrawingSurface`. The interface gives a Bridge-style separation between the drawing abstraction and its backend. GDI is the only backend in this project. SVG export works directly from sampled geometry.

The measurement buttons choose an `ICurveMeasurement`. Both implementations use `ArcLengthTable`, so the forward and inverse operations refer to the same approximation.

```mermaid
flowchart LR
    F[CurveEditorForm] -->|paint| D[CurveDrawing]
    D -->|samples| C[Curve]
    D --> S[ICurveDrawingSurface]
    G[GdiDrawingSurface] -. implements .-> S
    F -->|measurement| M[ICurveMeasurement]
    L[LengthAtParameter] -. implements .-> M
    P[ParameterAtLength] -. implements .-> M
    L --> A[ArcLengthTable]
    P --> A
    A -->|samples| C
```

## Decorator and enumeration

`CurveFragment` wraps a `Curve` and evaluates it over a specified parameter interval. `TranslatedCurve` wraps a fragment and offsets the calculated point. Both keep the `Curve` API. `NegatedSequence` likewise keeps `INumberSequence` and transforms the yielded values. `DifferenceSequence` pairs two sources.

`Terms()` exposes lazy `IEnumerable<BigInteger>` enumeration. `SequenceTraversal.Visit` delivers a bounded number of terms to a `SequenceVisitor`. This callback is the continuation of the historical delegate-based traversal. The enumerator is supplied by the enumerable implementation.

## Observer

Each `Professor` retains its own subscribers. Subscription identity is by reference. Delivery iterates over a snapshot, so changes during a notification affect subsequent lectures. `Student` implements the observer contract and writes the message to its `TextWriter`.

```mermaid
sequenceDiagram
    participant A as Application
    participant P as Professor
    participant S as ILectureSubscriber (Student)
    A->>P: Subscribe(student)
    A->>P: DeliverLecture(message)
    P->>P: Copy subscriber list
    loop Each subscriber in snapshot
        P->>S: ReceiveLecture(message)
    end
    A->>P: Unsubscribe(student)
```

## Command and undo

A command receives an editable copy of the current scene. Successful changes push the previous read-only scene onto a stack and publish the new snapshot. Unchanged commands leave history alone. Undo pops the prior snapshot, including the initially empty scene after the first command. Repainting reads current state and does not replay commands.

The historical Singleton was removed so a form owns its history and independent forms and tests have independent state.

```mermaid
sequenceDiagram
    participant F as CurveCommandEditorForm
    participant H as CommandHistory
    participant C as ICurveCommand
    F->>H: Execute(command)
    H->>C: Execute(editable scene copy)
    alt Scene changed
        C-->>H: true
        H->>H: Push previous scene and publish snapshot
        H-->>F: true
        F->>F: Invalidate canvas
    else No change
        C-->>H: false
        H-->>F: false
    end
    F->>H: Undo()
    alt Prior snapshot exists
        H->>H: Pop prior scene into Curves
        H-->>F: true
        F->>F: Invalidate canvas
    else Empty history
        H-->>F: false
    end
```
