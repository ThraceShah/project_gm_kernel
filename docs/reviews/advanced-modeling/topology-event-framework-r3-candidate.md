# Topology Event Framework — R3 Spine-Frame Candidate (Gemini Worker)

This document records the evaluation of the R3 spine-frame candidate on branch `fix/topology-r3-gemini` (base `90f4d7840b4d3d8219ba29d1845ccbaff3386f5a`), establishing reproducible evidence for independent review by GPT reviewer.

## 1. Provenance and Scope

- **Patch Source**: `temp_docs/opus-fix/r3b-support-axis.patch`
- **Patch SHA256**: `02e39e5ba6fdfd6cdfe29c2c9e535ffa9ed1608a9ecd598151461881e5928b9a` (4,735 bytes)
- **Modified Production File**: `src/ProjectGmKernel.Native/Runtime/KernelRuntime.AnalyticRollingCandidate.cs`
- **Instrumentation**: Pure production logic. All temporary diagnostic hooks (`DiagAddPoint`, `DiagDisableSpineFrameRule`, coordinate filters) were excluded.
- **Scope**: Canonicalizes the spine ellipse frame for rolling blends between two equal-radius cylinder supports whose bisecting plane normal is parallel to $A+B$ and major axis parallel to $A-B$.

```csharp
// KernelRuntime.AnalyticRollingCandidate.cs
var plus = Add(a.Axis, b.Axis); var minus = Sub(a.Axis, b.Axis);
if (ProfileNormalize(ref plus) && ProfileNormalize(ref minus)
    && Math.Abs(Math.Abs(Dot(axis, plus)) - 1) <= 1e-9 && Math.Abs(Math.Abs(Dot(refDir, minus)) - 1) <= 1e-9)
{
    if (Dot(axis, plus) < 0) { axis = Scale(axis, -1); spineSense = FlipLocalSense(source.Sense); }
    if (Dot(refDir, minus) < 0) refDir = Scale(refDir, -1);
}
```

The selected carrier's original major direction (`carrierMajor`) is preserved for subsequent contact sense calculation, ensuring contact sense remains unchanged.

## 2. Primary Geometry Gate Verification

All gates were executed from the repository root using `.NET 10` in `Release` configuration with `MSBUILDDISABLENODEREUSE=1` and `PKToy d820719`.

### 2.1 Standard Lifecycle (`--proof-only-lifecycle`)
- **Command**:
  ```bash
  MSBUILDDISABLENODEREUSE=1 dotnet run scripts/ShortEdgeBlendOracle.cs -c Release \
    -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true -- \
    --event-arrangement --geometry --lifecycle --material-ownership \
    --require-native-fin-uvbox --require-native-face-domains --proof-only-lifecycle
  ```
- **Exit Code**: `0` (recorded in `temp_docs/r3-gemini/r3-standard.exit`)
- **Fault Checks**:
  - Native full check: `0 faults`
  - Native own roundtrip full check: `0 faults`
  - GM fresh XT via real PK full check: `0 faults`
- **PK_DEBUG_BODY_compare**:
  - `global=21921`, `local=21931`, `face_pairs=0` (Only internal chart points `n_cht_pts` diagnostic difference; zero topology, type, sense, or missing diffs)
- **Mass Properties** (accuracy `0.99999999`):
  - Normalized 15-property relative error: `4.6504558502419685E-09` (Strict 1e-7 threshold PASS)
  - Worst term: `inertia.yz`
- **Finite Boundary Matching**:
  - Finite ICurves: `3`, `endpoint_max=5.377e-12`, `length_delta_max=3.684e-11`
  - Native finite face domains: `10 matched, both_directions=True`

### 2.2 Transverse Local Cut Lifecycle (`--transverse-local-cut`)
- **Command**:
  ```bash
  MSBUILDDISABLENODEREUSE=1 dotnet run scripts/ShortEdgeBlendOracle.cs -c Release \
    -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true -- \
    --event-arrangement --geometry --lifecycle --material-ownership \
    --require-native-fin-uvbox --require-native-face-domains \
    --require-native-cut-witness --require-cutter-chart-witness \
    --reload-before-local-cut --transverse-local-cut
  ```
- **Exit Code**: `0` (recorded in `temp_docs/r3-gemini/r3-transverse.exit`)
- **Fault Checks**:
  - Native full check: `0 faults`
  - Native own roundtrip full check: `0 faults`
  - GM fresh XT via real PK full check: `0 faults`
- **PK_DEBUG_BODY_compare**:
  - `global=21921`, `local=21931`, `face_pairs=0` (Zero non-diagnostic differences)
- **Mass Properties** (accuracy `0.99999999`):
  - Volume: `535.3240435815326` (GM) vs `535.3240435756962` (PK)
  - Area: `384.7897053007782` (GM) vs `384.78970529616885` (PK)
  - Normalized 15-property relative error: `1.3333236290568892E-08`
  - Root cause resolved: 이전 self transverse cut normalized inertia error (1.204e-7 / 1.126e-7) completely resolved below strict 1e-7 threshold!
- **Finite Boundary Matching**:
  - Finite ICurves: `5`, `endpoint_max=3.669e-13`, `length_delta_max=6.031e-10`
  - Native finite face domains: `13 matched, both_directions=True`
  - Material: `12 probes agree on both sides`

## 3. Targeted Units and Static Guards

- **Targeted Unit Tests**:
  - Command: `MSBUILDDISABLENODEREUSE=1 dotnet test tests/KernelTests -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true --filter 'FullyQualifiedName~CompactBranchCertificateTests|FullyQualifiedName~BlendSupportChainTests|FullyQualifiedName~RegularSolidBlendTests|FullyQualifiedName~ExplicitSpineTests|FullyQualifiedName~FiniteNativeBoundaryRayTests|FullyQualifiedName~ContactSupportCutTests|FullyQualifiedName~FinitePlaneSeparationTests|FullyQualifiedName~NestedBlend|FullyQualifiedName~BlendIntersectionTests|FullyQualifiedName~AnalyticSpineContactTests|FullyQualifiedName~RollingSectionLimitTests'`
  - Result: `Passed: 286, Failed: 0, Skipped: 0` (Exit code: 0)
- **Allocation Guard**:
  - Command: `MSBUILDDISABLENODEREUSE=1 dotnet run scripts/AllocationBanCheck.cs -c Release`
  - Result: `checked 2888 methods: CLEAN` (Exit code: 0)
- **Function Catalog**:
  - Command: `MSBUILDDISABLENODEREUSE=1 dotnet run scripts/GenerateFunctionCatalog.cs -c Release -- --check`
  - Result: `175 implemented dispatch descriptors verified` (Exit code: 0)

## 4. RollingNetwork Regression Analysis and Baseline Comparison

### 4.1 Test Command and Baseline Status
- **Test Command**:
  ```bash
  MSBUILDDISABLENODEREUSE=1 dotnet test tests/KernelTests -c Release --no-build \
    --filter 'FullyQualifiedName~RollingNetworkTests'
  ```
- **Baseline at `90f4d7840b4d3d8219ba29d1845ccbaff3386f5a` (Pre-R3)**:
  - Exit Code: `0`
  - Result: `Total: 19, Passed: 19, Failed: 0, Skipped: 0` (Confirmed in `temp_docs/opus-fix/unit-rolling.log` and `unit-rolling2.log`).
- **Candidate at `9b2f4c6530a66d03f0d4ca067c293774618e4fe6` (R3 spine-frame candidate)**:
  - Exit Code: `1`
  - Result: `Total: 19, Passed: 16, Failed: 3, Skipped: 0` (Duration: 5m 36s).

### 4.2 Discrepancy with Opus's Earlier "1 Failure" Report
In `docs/reviews/advanced-modeling/topology-event-framework-opus-r1-r2.md`, Opus stated only row 289 failed (`HeterogeneousBands(reverse: true)`).
Log audit of `temp_docs/opus-fix/r3b-unit-rolling.log` reveals:
```
[xUnit.net 00:04:12.85]     KernelTests.RollingNetworkTests.HeterogeneousBandsPublishThroughArrangementAndRetainPositiveShortIntervals(reverse: True) [FAIL]
The active test run was aborted. Reason: Test host process crashed
Failed!  - Failed: 1, Passed: 13, Skipped: 0, Total: 14, Duration: 4 m 12 s
Test Run Aborted.
```
Opus's test runner was prematurely terminated after test 14, so test 15 (`HeterogeneousBands(reverse: false)`) and test 16 (`ProjectedRollingCellFailure...`) were never executed in that run. When the full test suite runs to completion, all 19 tests execute, revealing 3 failures.

### 4.3 Detailed Audit of the 3 Regressions
1. **`HeterogeneousBandsPublishThroughArrangementAndRetainPositiveShortIntervals(reverse: True)`**
   - **Error**: `Assert.Equal() Failure: Expected: 5702, Actual: 5703`
   - **Location**: `RollingNetworkTests.cs:line 463` in `AssertSavedProbeOutside`
   - **Details**: Fixed probe row 289 at `(-1.499999667811987, -2.500000004201637, 4.50007614662344)`. Expected `PK_enclosure_outside_c` (5702), actual `PK_enclosure_on_c` (5703). The probe is $\approx 10^{-8}$ from the vertex, and is known to be one of PK's 4-ulp unstable probe set.
2. **`HeterogeneousBandsPublishThroughArrangementAndRetainPositiveShortIntervals(reverse: False)`**
   - **Error**: `Assert.True() Failure: Expected: True, Actual: False`
   - **Location**: `RollingNetworkTests.cs:line 439` in `VerifyStationaryShortEnd`
   - **Details**: `Assert.True(matched >= 0)` failed because the test searches for an ICurve edge with an endpoint vertex matching exact `(-1.5, -2.0, 5.0)`. With the canonical spine frame, the vertex is either shifted slightly or at the opposite end of the blend, so exact coordinate comparison fails.
3. **`ProjectedRollingCellFailureRestoresTargetAndBothToolsAfterUnion`**
   - **Error**: `Assert.Equal() Failure: Expected: 901, Actual: 157`
   - **Location**: `RollingNetworkTests.cs:line 127` in `BodyBoolean2`
   - **Details**: The test injects memory failure (`InjectAllocationFailure(0)`) at callback stage `ProjectedCellReplacement` to verify rollback restoration to code `PK_ERROR_memory_full` (901). Under the candidate spine frame, `BodyBoolean2` aborts earlier during boundary plane intersection with `PK_ERROR_cant_do_intersect` (157), so the injection point is never reached.

### 4.4 Downstream Investigation: Distinguishing General Contract Defect vs Fixture Regression Cause

#### 4.4.1 General Parameter Mapping Contract Defect (Confirmed Counterexample)
Comparing the native Parasolid spine frame and the GM carrier curve basis reveals an architectural contract gap:
- Parasolid native blend spine normal is $(0, +q, +q)$ and major axis is $(0, +q, -q)$.
- `r3b-support-axis.patch` flipped GM's spine frame from $(0, -q, -q)$ to $(0, +q, +q)$ to match Parasolid native.
- Downstream in `KernelRuntime.FiniteIntersectionEvents.cs:234` (`ReadRollingFiniteEvents`), `band.First` / `band.Last` are passed directly into carrier curve parameter evaluation:
  `LiftPeriodicEdgeParameter(edge.Curve, edge.Start, edge.End, ref parameter);`
- When carrier and spine frame bases differ by reflection/rotation (here $\sigma_X = -1, \sigma_Z = -1, \sigma_Y = +1$), the parameter relationship is $t_{carrier} = \pi - u_{spine} \pmod{2\pi}$.
- At an arbitrary parameter such as $u = \pi$, evaluating raw on carrier yields $(-1.5000000000000002, -0.5, 3)$, whereas mapped $t = 0$ yields $(-1.5, -2.5, 5)$. This proves that passing spine parameters directly to carrier curves is a general contract defect that requires exact parameter mapping.

#### 4.4.2 Independent Counterproof: Line 234 Does Not Explain Current Fixture Failures
However, independent tracing by the GPT reviewer disproved that line 234 is the direct cause of the current 3 test failures on the test fixture (`Seed()`):
- In this specific test fixture, the band is $[\pi/2, 3\pi/2]$ and the source edge interval is $[0, \pi/2]$.
- For the included cap at $u = \pi/2$, $\pi - \pi/2 = \pi/2$ is a mathematical **fixed point** of the transformation $t = \pi - u$. Both raw and mapped evaluate to the identical point.
- For the excluded cap at $u = 3\pi/2$, $\pi - 3\pi/2 = -\pi/2 \equiv 3\pi/2$, which falls outside the source edge interval $[0, \pi/2]$.
- Consequently, while the parameter mapping contract defect at line 234 is real in the general case, it **does not** explain why `VerifyStationaryShortEnd` failed to find $(-1.5, -2.0, 5.0)$, why `BodyBoolean2` returned 157 in `ProjectedRollingCellFailure...`, or why probe row 289 flipped from 5702 to 5703.

#### 4.4.3 Verified Call Trajectories and Divergence Points for All 3 Regressions

Through direct runtime tracing and bit-exact inspection of the active test runs, the exact divergence points and call paths for all 3 failures are isolated:

1. **`VerifyStationaryShortEnd` (`HeterogeneousBands(reverse: false)`)**:
   - **Call Point**: `tests/KernelTests/RollingNetworkTests.cs:line 435` in `VerifyStationaryShortEnd(body)`.
   - **Test Logic**: Searches the published body's edges for an `ICurve` edge with an endpoint satisfying `point.X == -1.5 && point.Y == -2.0 && point.Z == 5.0`.
   - **Published ICurve Edges**:
     - `edge=27` (tag 627, curve 535, ICurve):
       - `StartVertex`: `(-1.4999996678118752, -2.00007614662344, 4.999999994201636)`
       - `EndVertex`: `(-1.5000000000000002, -2.0, 5.0)`
     - `edge=33` (tag 633, curve 541, ICurve): `(-1.5000000000000002, -2.5, 4.5)` to `(-1.499999667815065, -2.499999994201691, 4.50007614662347)`
     - `edge=39` (tag 639, curve 547, ICurve): `(-1.4999996678118752, -2.00007614662344, 4.999999994201636)` to `(-1.499999667815065, -2.499999994201691, 4.50007614662347)`
   - **Exact Discrepancy**:
     - Expected `point.X`: `-1.5` (`0xbff8000000000000`)
     - Actual `point.X`: `-1.5000000000000002` (`0xbff8000000000001`), difference = $-2.220446049250313 \times 10^{-16}$ (1 ULP).
     - Because `point.X != -1.5` evaluates to `true`, the loop executes `continue`, leaving `matched = -1` and causing `Assert.True(matched >= 0)` at line 439 to fail.

2. **`ProjectedRollingCellFailureRestoresTargetAndBothToolsAfterUnion`**:
   - **Call Point**: `tests/KernelTests/RollingNetworkTests.cs:line 127` in `BodyBoolean2(target, 2, tools, &options, &tracking, &result)`.
   - **First Divergence Location**: `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs:line 172-175`.
   - **Execution Context**:
     - Stage: `SheetPartitionStage.BoundaryIntersections`
     - Cutting pair: `faces = 22 / 7`
     - Cutting edge: `curve = 208` (`CurveClass.ICurve`)
   - **Mechanism**:
     - `RegularBooleanCuts.cs:172` calls `TryStationaryNativePlaneEnd(edge, surface, originals, roots, nativeRoots, spatialErrors, out n, out endpoint)`.
     - Inside `TryStationaryNativePlaneEnd` (`StationaryBoundaryEndpoint.cs:38`), `ExactPointOnPlaneLevel(p, cutting)` checks:
       `IntervalVector.Dot(point - plane.Origin, plane.Axis).Value.Magnitude == 0`.
     - The cutting plane face has `plane.Origin.X = -1.5` and `plane.Axis = (1, 0, 0)`.
     - The vertex `point` has $X = -1.5000000000000002$.
     - `Dot = -1.5000000000000002 - (-1.5) = -2.220446049250313e-16 != 0`, so `Magnitude == 0` evaluates to `false`.
     - When `ExactPointOnPlaneLevel` fails, `TryStationaryNativePlaneEnd` returns `false` (`nativeProof = false`).
     - `RegularBooleanCuts.cs:174` falls through to `IntersectRegularSurfaceCurve(surface, edge.Curve, edge.Start, edge.End, roots, out n)`, which fails with `AlgorithmStatus.NotConverged`.
     - `IntersectionError(status)` maps `NotConverged` to error code `157` (`PK_ERROR_cant_do_intersect`), aborting `BodyBoolean2` before the callback at `BoundaryTraceStage.ProjectedCellReplacement` (expecting `PK_ERROR_memory_full` = 901) can be reached.

3. **Origin of `-1.5000000000000002` (The 1-ULP Sine Residual at $\pi$)**:
   - The ellipse spine and contact curves have plane normal $axis = (0, +q, +q)$ and major axis $refDir = (0, +q, -q)$.
   - The semi-minor axis direction is $axis \times refDir = (-1, 0, 0)$ with radius $R_2 = 1.0$.
   - Conic point evaluation in `CurveEvaluation.cs:57` and `SpineParameterMap.Series`:
     $\mathbf{P}(u) = \mathbf{Center} + R_1 \cos(u) \mathbf{refDir} + R_2 \sin(u) (\mathbf{axis} \times \mathbf{refDir})$.
   - The $X$ coordinate equation is:
     $P_X(u) = Center_X + R_2 \sin(u) (-1) = -1.5 - 1.0 \times \sin(u)$.
   - In mathematical theory, at $u = \pi$, $\sin(\pi) \equiv 0$, so $P_X(\pi) = -1.5$ exactly.
   - In binary64 IEEE-754 arithmetic, $\pi$ is represented by `Math.PI` ($3.1415926535897931...$), and:
     `Math.Sin(Math.PI) = 1.2246467991473532e-16`.
   - Consequently:
     $-1.5 - 1.2246467991473532 \times 10^{-16} = -1.5000000000000002$ (`0xbff8000000000001`).
   - In baseline `90f4d78` (where $refDir$ pointed in the opposite direction), this endpoint was at parameter $u = 0$, where `Math.Sin(0.0) == 0.0` is exact, producing `-1.5` (`0xbff8000000000000`). Flipping $refDir$ moved the endpoint to $u = \pi$, exposing the floating-point sine evaluation residual.

4. **`AssertSavedProbeOutside` (`HeterogeneousBands(reverse: true)`)**:
   - Fixed probe row 289 is located at `(-1.499999667811987, -2.500000004201637, 4.50007614662344)`.
   - The probe lies $\approx 10^{-8}$ from the blend boundary face and vertex.
   - The 1-ULP coordinate shift alters the distance evaluation across the $10^{-8}$ enclosure boundary from $5702$ (`outside`) to $5703$ (`on`).

### 4.5 Summary and Next Actions
- **Primary Geometry Gates**: Confirmed PASS (lifecycle exit 0, 0 faults, mass accuracy $< 1e-7$, `PK_DEBUG_BODY_compare` clean).
- **Regressions Isolated**: The 3 failing tests are confirmed to stem from the 1-ULP coordinate shift ($-1.5000000000000002$ vs $-1.5$) caused by floating-point $\sin(\pi) \neq 0$ when evaluating conics at $u = \pi$.
- **General Parameter Mapping**: Confirmed separate contract defect at `KernelRuntime.FiniteIntersectionEvents.cs:234` ($t_{carrier} \neq u_{spine}$ in general, verified by $u=\pi$ counterexample), which must be addressed via exact parameter mapping with dedicated regression tests.
- **Next Steps**:
  1. Share the exact verified call trajectories and bit-exact trace evidence with GPT reviewer for alignment.
  2. Implement canonical-to-carrier parameter mapping in `FiniteIntersectionEvents.cs` as an isolated change.
  3. Address the conic evaluation stability / exact boundary alignment so that vertices on planar cuts retain exact plane levels without floating-point $\sin(\pi)$ drift.
