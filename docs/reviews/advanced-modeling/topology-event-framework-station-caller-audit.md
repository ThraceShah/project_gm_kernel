# Native-station caller contracts at 9889ce6

This is a read-only source audit of fixed implementation
`9889ce66caf1f1a83515aaa8d2ce5bfbf6a9d7be`, prepared while the independent
mathematical review examines the frozen P/S projection inputs. It introduces no
behavioral patch and runs no modeling, regression or lifecycle gate. The
source-root increment `3344c539` retains its independent narrow acceptance;
the two-tool Boolean remains error 157, with same-input PK success, unchanged
GM rollback and an unreached projected-replacement injection.

## A representative is already distinct from an enclosed root

`LocateCertifiedChart` returns a representative `parameter` inside `isolation`.
The representative is not generally the exact scalar root: the implementation
may choose a midpoint or a clamped forward projection. Its stronger promise is
that the finite native enclosure belongs to the same source root, established
using shared equations, the full coupled witness and a uniqueness box. A
singleton native end additionally names a declared finite endpoint.

Consequently a bounded, spatially linked seam representative would need a new
meaning, not merely a new name for the existing representative double. In the
frozen P case, neither adjacent native cell contains the source projection.
Putting K in the existing `isolation` output would assert a native-root
enclosure that the current proof has not supplied.

Sources:
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.NativeCutLocator.cs:313`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.BoundaryStationOrder.cs:45`.

## Source identity, generation and finite ownership

| Stage | Actual retained identity / lifetime |
| --- | --- |
| Cached finite producer result | `FiniteCurveSurfaceResult` carries input-edge occurrence, curve/surface tags and generations, exact finite First/Last, state and root count. `RegularBoundarySurfaceRoots` checks these before accepting a cached result. |
| Fresh Boolean line/Blend root | Certificate 5 is built from the current finite source edge and its two planar incidences. `TryPlanePairSourceLine` identifies the other finite coedge and orders the two plane equations consistently. Its line isolation supplies the native root and rolling station. It is generated in the current command rather than replayed from a stored handle certificate. |
| Root packet | `RegularBoundaryRoot` retains source curve, input edge/coedge, contact/cutting supports, native root box, rolling station, certificate, exact-coordinate mask and root witness. It has no standalone generation tuple. Its validity is tied to the current command's live input geometry and the producer checks. |
| Root witness | `1 + inputEdge * IntersectionPointCapacity + rootOrdinal` is a command-local occurrence/ordinal identity under the named equation. Equal numbers from different commands are not persistent event identity. |
| Registered native station | `BoundaryParameter` carries event, carrier and carrier generation, equation tag, witness or line occurrence, representative and native bounds. Its equation tag is explicitly command-local; no surface-generation field is stored here. |
| Finite carrier/support incidence | `BoundaryCarrierSurface` separately retains carrier and surface generations, finite First/Last and optional input edge. Surface-incidence reuse checks both generations and full interval coverage. |
| Source-edge rediscovery | `KnownSourceBoundaryParameter` chooses the requested finite input-edge occurrence. A witness belonging to a different occurrence prevents an unqualified XYZ inverse fallback. |

For P specifically, the source trace records line 517 generation 2, occurrence
34/62, witness 8705, current plane 515 / rolling 176, certificate 5 and the
finite source-root/rolling boxes given in the seam-gap report. The same line's
other planar coedge is cutter 543. This is the source proof; it does not itself
issue a target-801 native enclosure. The subsequent surface matching checks
the live target support definitions before constructing the seven-coordinate
target witness.

Sources:
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.FiniteIntersectionEvents.cs:15`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs:19`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs:117`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs:212`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.FiniteBoundary.cs:15`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.BoundaryAssociations.cs:12`.

## Direct consumers of the native enclosure

| Consumer | Current assumption that a bounded nonexact correspondence must address |
| --- | --- |
| `LocateBoundedStation` | The complete bound must fit one finite native use. A declared end must be owned by the same event and contain the exact limit; that case returns the limit as a singleton. A straddling interval is unresolved. |
| `ReconcileCertifiedCutRoot` | Bounds of the same source root are intersected, preserving one representative when possible. Other roots require endpoint identity or an independent same-root proof. Native overlap alone cannot establish identity. |
| `SortBoundaryStations` / open-gap witness | Native bounds order distinct events; overlapping bounds reject. Material witnesses are selected strictly in the open gap between those bounds. A spatial-link radius has different units and cannot be substituted for this ordering enclosure. |
| `SheetArrangement.AssociateParameter` | Rediscoveries under the same carrier generation must have compatible native bounds. Same root witness under one equation cannot silently create a second event. |
| Event position registration | Clipping normally evaluates the target cut at its chosen native station. An original vertex overrides that position; `3344c539` adds only the proved analytic-contact/source-line case. A non-contact ICurve seam correspondence does not currently preserve the interior source-line point through that helper. |
| Wrapped carrier transfer | Explicit conics use an outward period lift. A rebuilt ICurve requires the stored endpoint chart transfer; an unavailable map becomes unqualified, and an inconsistent finite map rejects. |
| `NativeLocatorEnds` / cut graph | Any nonzero endpoint flag enters declared-end mode. Both actual cut endpoints must have known carrier stations covering their exact native limits. Events become graph endpoints and native bounds determine later splitting. |
| `SplitRegularSourceEdges` | The selected source occurrence and finite native enclosure decide which edge fragments are emitted. Carrier sense maps the native ends to directed vertices. |
| Halfedge tangents / curvature order | `SheetCoedgePoint`, `SheetCurveUV` and curvature bounds evaluate the actual stored native station/trim. They do not consume an extra target spatial-link error or correspondence kind. Tangency identity alone does not define the native derivative location. |
| Final B-rep | Persistent edges store representative Start/End parameters and vertex handles/points. Command-local root IDs and boundary parameter packets are not persisted by this path. Fresh later operations must reconstruct their own proofs. |

Key source locations:
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.CertifiedCutOrder.cs:11`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.BoundaryStationOrder.cs:81`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs:67`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs:680`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs:473`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs:853`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangementGeometry.cs:137`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs:732`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.ModelingBrep.cs:258`.

## Existing error semantics and the actual gap in propagation

`FiniteCurveSurfaceRoot.SpatialError` is a spatial enclosure for the source
root. The blade locator uses it to build XYZ intervals, with certified constant
source-line coordinates retained by `ExactPositionAxes`. It is not a target
native-parameter uncertainty and is not automatically a target seam-link error.

`BoundaryParameter` currently has neither a correspondence-kind discriminator
nor a spatial-error field. `AssociateParameter` stores native numbers and
identity, and `KnownBoundaryParameter` intersects those native bounds. Source
spatial error also appears in the root/native-locator trace, but that trace is
not persistent vertex precision. `AddPoint` initializes a newly generated
vertex's precision to zero, or inherits an original vertex's precision.
`CloneRegularBoundaryBody` transfers the model's vertex precision into the final
vertices; it does not derive it from `Root.SpatialError` or a target seam link.
This is a propagation boundary to audit if a nonexact correspondence is chosen.

There is an existing tolerance-based association route:
`AssociateCompatibleBoundaryEvent` first requires independent support incidence,
then inspects eligible finite gauges and rejects distinct native answers. Its
accepted scalar is registered without an equation, root witness or nontrivial
native enclosure. `HasBoundedStation` distinguishes such an unqualified scalar
from bounded source-root evidence. This route is not an existing explicit
bounded-nonexact certificate that can be returned through the strict locator.

The exercised Boolean sets `model.Tolerance = min(default_tol, 1e-8)`, so its
saved default_tol `1e-5` gives `1e-8`. The projected-cell stage uses half that
resolution. These spatial quantities are distinct from the original normalized
mass threshold `1e-7`, mark/fix tolerance, stored CHART chordal-error metadata,
and the much smaller source-root enclosure. None has been changed or promoted
to an unproved root-identity rule by this audit.

Sources:
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.NativeCutLocator.cs:111`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs:234`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.BoundaryAssociations.cs:196`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.BoundaryStationOrder.cs:10`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanBuild.cs:243`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanBuild.cs:287`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBoolean.cs:36`,
`src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularSliverReduction.cs:27`.

The remaining choice is still under independent review. This audit does not
enable a seam flag, insert K, alter closed-curve refinement, widen a bound,
change a tolerance or relax product incidence.
