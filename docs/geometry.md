# Curve geometry

[CurveGeometry](../src/CurveGeometry/) contains evaluation and SVG export. [CurveEditor.Core](../src/CurveEditor.Core/) contains measurement, fragments, and chains. Geometry points use finite `double` coordinates and curve evaluation accepts finite parameters $0\le t\le1$.

## Line segments and cubic Bézier curves

`LineSegment` evaluates the line from $P_0$ to $P_1$ by linear interpolation.

$$
L(t)=(1-t)P_0+tP_1.
$$

`CubicBezier` takes points in the order start, first control, second control, end. Using the four Bernstein basis polynomials of degree three,

$$
B_{i,3}(t)=\binom{3}{i}(1-t)^{3-i}t^i,\qquad
B(t)=\sum_{i=0}^3 B_{i,3}(t)P_i.
$$

In particular, $B(0)=P_0$ and $B(1)=P_3$. The middle control points shape the curve. Equal endpoints make a line segment constant, and four equal points make a Bézier curve constant. The parameter $t$ describes progress in the formula. Equal steps in $t$ can cover different distances along a curve.

![A line segment and a cubic Bézier curve](examples/line-and-bezier.svg)

## Length and inverse lookup

`ArcLengthTable` samples at uniform parameter values $t_i=i/N$ for $N=256$. It stores cumulative Euclidean chord lengths.

$$
s_0=0,\qquad s_i=s_{i-1}+\lVert C(t_i)-C(t_{i-1})\rVert_2.
$$

For an interior parameter, `LengthAt` sets $i=\lfloor Nt\rfloor$ and interpolates $s_i+(Nt-i)(s_{i+1}-s_i)$. It returns $s_N$ directly at $t=1$. A line gives its Euclidean length up to floating-point rounding. For curved segments, the fixed chord count is an approximation with no bound on error supplied by the implementation.

`ParameterAt` rejects lengths outside $[0,s_N]$ and uses binary search to find adjacent samples bracketing an interior positive length. It linearly interpolates the parameter over that interval. Zero length returns $t=0$, including for a zero-length curve. For a nonzero curve its total tabulated length maps to $t=1$. `LengthAtParameter` and `ParameterAtLength` expose these operations as selectable strategies.

## Fragments and chains

For endpoints $a,b\in[0,1]$, `CurveFragment` reparameterizes the underlying curve as $F(t)=C((1-t)a+tb)$. Decreasing endpoints traverse it in reverse. `Reversed()` exchanges $a$ and $b$ in a new fragment. `TranslatedCurve` adds an offset vector $d$ to every point and preserves that offset during reversal.

To append a fragment after a curve $P$, the join sets its new offset to $d=P(1)-F(0)$. Thus the two endpoints meet up to floating-point precision. The join imposes no tangent continuity. `FragmentChain` keeps these fragments in insertion order, starts with zero offset, and places each later fragment after the preceding translated curve. Its interface exposes a list of fragments and does not supply a single parameter across the chain.

![Two translated fragments joined end to start](examples/fragment-chain.svg)

## Reproduce the SVG examples

From the repository root, run the example program against the existing geometry library.

```sh
dotnet restore docs/examples/GeometryExport
dotnet build docs/examples/GeometryExport -c Release --no-restore -p:UseSharedCompilation=false
dotnet run --project docs/examples/GeometryExport -c Release --no-build --no-restore -- demo-svg
```

The program writes `line-and-bezier.svg` and `fragment-chain.svg` with fixed control points and dimensions. `SvgExporter` uses 32 straight segments per curve. SVG sampling and length measurement use separate resolutions. These examples are geometry exports rather than captures of a WinForms window.
