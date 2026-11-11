# Generated-only combined interval residual

This is the minimal production step authorized by independent direction
review `e1cdb630`. It implements the same real Hermite residual identified in
`docs/reviews/advanced-modeling/topology-event-framework-shared-plane-bound-cost.md`.
It does not yet replay or qualify the full frozen carrier.

Only two production files change:

- `GeneratedPlaneParameterMap.cs` adds an outward IntervalDual residual helper
  that combines node data `N·X-d` and `h(Nprime·X-dprime)` before Horner
  evaluation. All endpoint differences, dots and coefficients use existing
  outward interval operations. It retains point derivatives for Joint
  Jacobian columns and total derivatives.
- `SpineParameterMap.cs` sends only SharedPlaneGenerated interval residuals
  through this helper. Inverse reuses the helper after the existing ae3
  reconstruction of fixed XYZ values with zero source derivatives.

At an exact singleton node, the helper uses the existing shared-record
normal/distance path, including both `N·XDerivative` and
`(Nprime·X-dprime) TDerivative`. A neighboring double does not trigger that
branch. Scalar/Series evaluation and floating-point operation order,
Gradient, second/mixed derivatives, named one-sided D2, UV, clear/cache,
moving-gauge RHS, solver thresholds/budgets and OriginalChart are unchanged.
Runtime binding/support-certificate/old-locator rejection stays in place.
No C ABI, payload layout, geometry coefficient or frozen byte changed.

## Actual verification

```sh
MSBUILDDISABLENODEREUSE=1 dotnet test tests/KernelTests -c Release \
  --filter 'FullyQualifiedName~SharedPlaneGeneratedMapTests|FullyQualifiedName~NestedBlendBoundsTests|FullyQualifiedName~NestedBlendSeriesTests' \
  -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true
```

**27 passed, exit0**, raw log
`temp_docs/contract-sol/shared-plane-combined-residual-final-tests.log`.
The earlier 25-pass run preceded two additional Jacobian/nonfinite controls,
and remains `shared-plane-combined-residual-tests.log`.

New independent expected-value controls use `N=(1,T,T²)`, `d=T+T³`:

- At T=1/4, point values `(17/64,1/8,-1/4)`, derivatives `(3,-2,4)` and
  TDerivative5, the residual is exactly1/64 and total derivative-51/16.
  The unchanged Series path gives those values, and Interval encloses them.
- Shared endpoint point values `(2,3,4)`, derivatives `(-1,2,-3)` and
  TDerivative5 give value/total derivative `(2,9)` at0 and `(7,33)` at1.
  Returning a constant node residual would fail these checks.
- A nondegenerate XYZ/T box has independently derived rational extrema:
  value `[1,31/8]` and total derivative `[4,51/2]`; the interval helper
  encloses both. A nonunit native span `[1/4,1]` retains the same polynomial.
- Individual XYZ Jacobian columns, partial-T and existing mixed XT gradient
  meanings are checked; active nonfinite dual inputs and unknown map kinds
  reject. Wrong XYZ cannot acquire the known interior root; exact finite
  endpoint roots remain unresolved without an ownership certificate.

The original fixed-X carried-derivative regression, finite trim rejection,
node D0/D1 identity with left/right D2=6/12, singular Joint/normal cases,
missing payload, range guards and runtime publication rejection remain in
the passing set. These are finite mathematical controls, not a PK oracle or
a whole-branch certificate.

The unmodified reviewer probe is also rebuilt with `--no-cache`, avoiding
file-app up-to-date assumptions about referenced DLLs:

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run temp_docs/contract-sol/fixed-x-probe/BoundaryProbe.cs \
  --no-cache -v normal -c Release -p:BuildInParallel=false \
  -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true
```

Exit0; `shared-plane-combined-original-probe-identity.log` records the actual
copy of this tree's freshly tested Native DLL/PDB into the file-app runtime.
The test DLL and copied probe Native DLL hashes both equal
`f69d2c3e2eb85b52cc8d6a941db1da9b58491ae5ec645fd674b6a4137d3e7c9f`.
Probe source hash remains
`d50ef627813df20272aab11e6b299f4ee4eee946555c92d13529277d50b2caa9`.
Both zero/carried derivative inputs return **Success `[.25,.25]`** and bad
offset returns InvalidInput. The original zero-normal fixture still has
inverse Success but Joint NotConverged, preserving that layer boundary.
The initial cached invocation is not used as current-DLL identity evidence.

A0 and decoder negatives were force-built/replayed with:

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/FiniteProjectionSnapshotCheck.cs --no-cache -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- \
  temp_docs/contract-sol/frozen-projection/projection-801-517-8.bin \
  temp_docs/contract-sol/frozen-projection/projection-801-208-3.bin
```

Exit0; `temp_docs/contract-sol/shared-plane-combined-a0.log` retains P67/S0/
wrong-phase157/excluded-trim67 and all decoder rejection controls. Original
input hashes are unchanged. Own test processes exited; no global testhost
cleanup, AOT, PK, Boolean, 19/151 or performance run occurred.

## Remaining gate

The patch needs its own fixed-commit independent review; the ff4 direction
acceptance does not accept this implementation. The single candidate remains
SHA `5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26`,
with its historical1/39 coverage and1024 stop unchanged. After the coordinator
authorizes a fixed-patch replay, the next step is exactly one same-payload
1024/depth8 pass with actual calls and every cell/transition state. No new
candidate preparation or geometry/budget change is part of that replay.
