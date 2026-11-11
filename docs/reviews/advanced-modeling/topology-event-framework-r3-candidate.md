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

### 4.4 Unified Root Cause Discovery: The 1-ULP Frame Basis Inversion

Detailed bit-level comparison across `def-native.dump`, `def-base-self.dump`, and `def-r3-self.dump` reveals the exact mechanism linking all 3 failures:

1. **Native Parasolid Frame vs Baseline GM Frame**:
   - Parasolid native blend spine normal is $(0, +q, +q)$ and major axis is $(0, +q, -q)$.
   - `r3b-support-axis.patch` flipped GM's spine frame from $(0, -q, -q)$ to $(0, +q, +q)$ to match Parasolid native.
   - This alignment is why standard and transverse lifecycle gates pass with zero faults and 1e-8 mass accuracy.

2. **Downstream Basis Invariant Violation**:
   - The rest of GM's `RollingArrangement` was implemented under the invariant that the blend's spine curve shares the exact frame basis $(axis, refDir)$ of the input edge's carrier curve (`band.Source`).
   - In `KernelRuntime.FiniteIntersectionEvents.cs` (`ReadRollingFiniteEvents` line 234):
     `LiftPeriodicEdgeParameter(edge.Curve, edge.Start, edge.End, ref parameter);`
     Here, `edge.Curve` is the carrier curve of `band.Source`, but `parameter` (`band.First = lower`) is in the coordinate frame of the new `spine`. When `spine`'s basis signs are inverted, evaluating `edge.Curve` at `spine`'s parameter shifts the parameter by $\pi$ or flips direction.
   - `FiniteRollingEndpointRoot` lines 365–367 checks `Math.Abs(parameter - first) <= delta` to match the original edge's vertex. Because of the basis mismatch, `vertex` fails to match (`vertex = -1`), so the exact original vertex is not retained.

3. **Bit-Level Shift (1 ULP)**:
   - In `def-base-self` (pre-patch): vertex $X$ was exact `-1.5` (`0xbff8000000000000`).
   - In `def-r3-self` (candidate): vertex $X$ became `-1.5000000000000002` (`0xbff8000000000001`), exactly 1 ULP off ($2.22 \times 10^{-16}$).
   - In `KernelTests.RollingNetworkTests.cs:line 435` (`VerifyStationaryShortEnd`):
     `if (point.X != -1.5 || point.Y != -2 || point.Z != 5) continue;`
     Fails because `-1.5000000000000002 != -1.5` is true for every vertex.
   - In `KernelRuntime.StationaryBoundaryEndpoint.cs:line 77`:
     `ExactPointOnPlaneLevel` requires `(point - plane.Origin).Dot(plane.Axis).Magnitude == 0`.
     Because of the 1-ULP shift, `Magnitude == 2.22e-16 != 0`, causing `ExactPointOnPlaneLevel` to return false.
   - When `ExactPointOnPlaneLevel` fails, `TryStationaryNativePlaneEnd` fails and returns `PK_ERROR_cant_do_intersect` (157).
   - In `ProjectedRollingCellFailureRestoresTargetAndBothToolsAfterUnion`, `BodyBoolean2` hits this plane cut and fails early with 157 before reaching the injected allocation failure callback (expecting 901).
   - In row 289 probe, the 1-ULP shift pushes the evaluated distance from $1e-8 + 3.8e-16$ to $1e-8 - 5.4e-14$, crossing the $1e-8$ boundary from outside (5702) to on (5703).

### 4.5 Conclusion and Recommendation
All three regressions originate from a single root cause: **flipping the spine frame signs in `AnalyticRollingCandidate` without updating the downstream parameter translation in `ReadRollingFiniteEvents` and `StationaryBoundaryEndpoint`**.
- Candidate `9b2f4c6` is **not qualified** for merge or deployment.
- Primary geometry and lifecycle mass are solved by the canonical frame, but full qualification requires parameter mapping between the canonical spine frame and the input source edge carrier in downstream consumers.
