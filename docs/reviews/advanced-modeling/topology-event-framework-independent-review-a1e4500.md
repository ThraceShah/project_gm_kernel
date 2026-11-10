# Independent topology event framework review — a1e4500

Review status: **not accepted; implementation gates still fail**. This is a review-only handoff, following the coordinator's updated instruction that Gemini implements and GPT independently reviews. No production code, tests, fixture coordinates, native baselines or acceptance thresholds were changed by this review.

## Reviewed snapshot and isolation

- Baseline and tested production SHA: `a1e45006c08491db85f4ef87ced6d236342b15e6`, fetched and equal to `origin/main` at review start on 2026-11-11.
- Review branch: `ThraceShah/gm-topology-review`; initially clean independent worktree. Other worktrees, `main`, `web/` and UI files were not edited.
- Independent PKToy checkout: `d820719b6d8510d623972ab9d8efc65edbc312f9`; SDK/runtime copied into this worktree's ignored `third_party/parasolid/`, without modifying the source installation. No SDK or license assets are committed.
- .NET SDK `10.0.302`, runtime `10.0.10`; actual running PK `38.0.150`, precision `1E-08`. Managed kernel called through project references; genuine `pskernel` remains the independent native oracle.
- Existing `ParasolidScriptHost`, PskernelSharp and `ParasolidBodyCompare` were used. API signatures were checked against the query service/generated bindings. No C ABI change or NativeAOT build/publish.
- Raw evidence root: `temp_docs/topology-event-review/`. `baseline.head`, `baseline.status` and `environment.log` pin the snapshot/environment. Each executed gate has a complete `.log` and its saved process `.exit`; these are not historical logs.

## Findings, ordered for implementation

### R1 — P1: standard lifecycle publishes fresh XT with invalid face loops

Production entry: `src/ProjectGmKernel.Native/Runtime/KernelRuntime.ModelingBrep.cs:255` invokes `CloneBoundaryCurve`; the new compaction path is `src/ProjectGmKernel.Native/Runtime/KernelRuntime.Copy.cs:51` and `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedCurveArc.cs:215`. Oracle hard gate: `scripts/ShortEdgeBlendOracle.cs:617`, full check implementation at line 1695.

The standard command requesting proof-only self cuts below exits **134**, with **two** independent full-check failures. `--proof-only-lifecycle` is passed to the self `Lifecycle` call; the separate imported-product call at `ShortEdgeBlendOracle.cs:252` uses the default spatial-reuse behavior. Their globally derived filenames both contain `proof-only-cuts`, which does not mean both calls use that guard.

| Path / first cut fresh XT | Fault | Entity / class | Support / class |
| --- | --- | --- | --- |
| Imported PK product, modeled by GM | `13826 = PK_FACE_state_bad_loops_c` | `1329 / 5004` (face) | `1433 / 4002` (cylinder) |
| Self-constructed product, modeled by GM | `13826 = PK_FACE_state_bad_loops_c` | `2557 / 5004` (face) | `2661 / 4002` (cylinder) |

In each case the independent native cut and its own native XT roundtrip report **0 faults**. Immediately before the GM fresh full-check failure, strict comparison reports `global=21921 local=21931 face_pairs=0`. Therefore strict comparison alone does not establish valid loops. The first-cut full check throws; neither path reaches its second cut, first-cut finite-domain/material/mass checks, or post-first-cut editable reload. These stages must be reported as **not reached**, not passed or mass-only failures.

Raw evidence: `baseline-standard-lifecycle.log` (imported fault lines 435–437; self fault near the end), `baseline-standard-lifecycle.exit = 134`. Both reference and failed GM XT files, plus inputs/uncut/copy products, are preserved in `baseline-standard-models/`. Hash manifest: `baseline-standard-models.sha256`.

| First-cut artifact suffix under `baseline-standard-models/` | SHA-256 |
| --- | --- |
| `proof-only-cuts-imported-product-copy-reflected-cut-native.x_t` | `997f426a42aec783f9bde2dd29e2a77209d13462bf28c5977fb5a2d13980dbd9` |
| `proof-only-cuts-imported-product-copy-reflected-cut.x_t` | `5e9f508f49786e4bccff9800be300a7ad09b951e4fc3944dec8563b38ebe5d62` |
| `proof-only-cuts-self-constructed-product-copy-reflected-cut-native.x_t` | `997f426a42aec783f9bde2dd29e2a77209d13462bf28c5977fb5a2d13980dbd9` |
| `proof-only-cuts-self-constructed-product-copy-reflected-cut.x_t` | `3d91b9fd3256f877b2971c4eb98d054f59c27017c09285ef1d0a7b5ab003ef96` |

All four names have prefix `a1-r0.5-t1E-07-reverseFalse-default-`. Native references are identical across the two independently exercised lifecycle paths. The compaction/publication change is a relevant investigation entry, **not a proven root cause** of this fault. Acceptance requires both standard lifecycles to complete both cuts, with zero full-check faults at every fresh receive and all original later gates executed.

### R2 — P1: sampled CHART checks are not finite branch certification

`src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedCurveArc.cs:164`–212, consumed at line 317 before `BindNestedBlendSpine`, does not prove its advertised `CertifyBranchCoverage` contract:

- Geometry is evaluated only at original CHART parameters strictly inside the trim (lines 183–192). Endpoints are explicitly skipped. There is no interval enclosure, full-interval derivative/rank test, uniqueness domain, common-root proof or coverage of the gaps between samples.
- A trimmed use contained in one original CHART cell has **no interior CHART anchors**. With increasing `_stations` and `_parameters` and matching old endpoints, the method returns `true` without evaluating either program at all. A two-anchor original chart over its full range has the same empty-loop behavior if invoked directly. No valid/invalid program distinction is possible in that branch.
- The piecewise-linear station map is reversible by construction; its numerical inverse recovering an input does not prove that the two procedural evaluators use the same geometric branch.
- The single Newton-like displacement at lines 199–201 is clamped to the entire target interval; there is no proved bracket/uniqueness or proof that projection stays on the corresponding segment. A successful sample distance and tangent test cannot fill this gap.
- Candidate station rules at lines 237–264 (`1e-3`, `.40`, `.33743`, `.0005484304319`) may propose charts, but cannot themselves certify a finite intersection. The current certificate cannot justify publishing those proposals.

Minimum negative controls: a trim lying wholly inside one CHART cell with a mismatched compiled program; two branches sharing endpoint/sample positions but differing between anchors; a wrong finite trim or opposite branch; an uncertain/singular interval. They must fail certification or preserve the original certified representation. Equivalent recharting must retain complete finite coverage, branch/sense and all support witnesses. Do not remedy this by adding denser sampling or exempting short curves/case IDs. Existing interval machinery (`Geometry/Evaluation/NestedBlendBounds.cs`) is distinct from the sampled method; its existence is not evidence that this production caller uses it.

The preceding commit also changes `NestedBlendCompilation.cs:243` from `previous.Upper <= 8*accuracy` to `<=16*accuracy`. Here `accuracy` is the coordinate-scaled binary64 residual budget (`JointNestedBlendEvaluation.cs:373`), and `previous` comes from an interval-enclosed root. This is a production repair-skip threshold change, **not** a remaining relaxation of the oracle's raw mass threshold. Its rationale/negative controls still need to preserve the original geometric contract; no blanket exactness or zero-allocation claim follows from it. The current allocation IL guard passes, but is not a proof of the full BCL call graph or of geometric accuracy.

### R3 — P1: the original raw inertia gate still fails after both self transverse cuts

`scripts/ShortEdgeBlendOracle.cs:931`–953 correctly retains the original normalized point test `abs(a-b)/(1+abs(a)) < 1e-7` at the original accuracies `.99999999` and `.99999999999`. The error-modulus overlap in `ReportMassBounds` is diagnostic only and does **not** convert a failure to success. Net diff of this function from `a6a00bc^` to the reviewed SHA restores the raw gate; there is no remaining `unitScale` multiplier in this acceptance test.

The current transverse command exits **134**, exactly **two self cut mass failures**, rather than the historical four raw failures:

| Product | First accuracy normalized15 | Second accuracy normalized15 | Worst raw reference / fresh value |
| --- | --- | --- | --- |
| Self first cut | `1.2044614001336382E-07` | `1.2044611267910417E-07` | `0.6693399562066136 / 0.669340157272122` (`inertia.yz`, second accuracy) |
| Self second cut after reload | `1.1264688900815523E-07` | `1.126468644220207E-07` | `0.4359758812269926 / 0.435976042985173` (`inertia.yz`, second accuracy) |

The corresponding reported error moduli are `0.0005556404501366775 / 0.000518798133319237` and `0.00048274113005749013 / 0.0004496329392067656`. Both diagnostic overlaps are `15/15`; the process nevertheless fails, as required. These moduli do not authorize an acceptance change or prove exact equality.

Current improvements that must also be retained: uncut self raw residual `3.965655017106088E-09`; reflected self copy `4.544547029326304E-08`; imported first/second transverse cuts `1.624780726367111E-08` / `1.3332702740584307E-08`, all passing the original gate. The uncut independent finite ICurve checks report count `3`, endpoint maximum `3.317704005367006E-12`, length delta maximum `4.695133171139787E-12`.

Transverse evidence: `baseline-transverse-lifecycle.log` and `.exit = 134`; saved products in `baseline-transverse-models/`. Both paths complete their cuts; strict compare and full native checks pass. Oriented finite faces are imported `10/13/13`, self `10/10/13/13`; four cutter coedges are certified and self material probes are `48/48`. These are separate passing subgates, not a passing command. Neither raw acceptance nor `PK_TOPOL_eval_mass_props` accuracy may be relaxed to close this finding.

### R4 — P1: fixed-probe acceptance remains open

Replay implementation: `scripts/ShortEdgeBlendOracle.cs:1337`–1368. The code reads all original CSV coordinates verbatim, compares all four columns, counts native-baseline changes separately and throws on differences. `--diagnostics` collects extra native range evidence only after completing all classifications. It is not a passing-mode switch.

Both processes completed **510/510** coordinates and exit **134**. Both have **zero API errors** and `native_class_changed=0`. CSV SHA-256 before and after is unchanged: `90b5dc64507142a4303a8e4263d4253e187a8920d780dd7818934aaeb4fd41dc`.

| Path | Union of differing rows | Native vs native roundtrip | Native vs GM | Native vs fresh GM XT |
| --- | --- | --- | --- | --- |
| Self product | 15 | 7 | 9 | 1 |
| Imported product | 16 | 7 | 11 | 7 |

Pairwise sets overlap; their counts must not be summed. In both runs native-vs-native rows are exactly `102,153,204,254,289,390,441`, **not all 16 imported differing rows**. Self native-vs-GM rows are `50,101,152,203,254,339,340,442,493`; native-vs-fresh self differs only at `339`. Imported native-vs-GM additionally differs at `289,391`; native-vs-fresh imported differs at the same seven native-roundtrip rows. No difference is an inside/outside exchange; every differing pair involves on-boundary classification. This does not make the strict gate pass.

For example, row 50 `(-1.5,-2,5.00000001)` returns `5702/5702/5703/5702` on both paths, so neither native roundtrip nor native fresh geometry explains the GM classification there. Self row 339 `(-1.4999996684760124,-2.4999999842132272,4.500076070478264)` is `5701/5701/5703/5703`; imported row 339 is `5701/5701/5703/5701`. Row 289 has no API 5018 error on either path: self is `5702/5703/5702/5702`, imported is `5702/5703/5703/5703`.

Evidence: `baseline-probes-{self,imported}.{log,exit}`, `probes-{before,after}.sha256`, and machine-readable `fixed-probe-pair-evidence.json`. The JSON retains every mismatch probe number, exact coordinate strings, four original classifications and API error, plus the pairwise sets; the unmodified CSV supplies all 510 original coordinates/baselines. Other rows agreed in all four columns. Native roundtrip differences remain distinct from GM errors; neither may be silently erased, promoted to an allowed baseline or described as zero differences.

### R5 — P1: handoff completion and regression claims exceed their evidence

`docs/reviews/advanced-modeling/topology-event-framework-handoff.md:3` declares completion. Its section 4 calls `--matrix --both-updates --import-only --geometry` a completed 96-case gate, but `scripts/ShortEdgeBlendOracle.cs:256` skips the **entire self Fix path** for `--import-only`. `plan.md:435`–439 explicitly requires self construction and forbids that substitution. A real imported regression may be useful, but it does not certify the required self matrix or any lifecycle not invoked.

The same handoff describes native roundtrip disagreement at all 16 imported differing rows; the actual column-by-column replay in R4 disproves that explanation (7 native-roundtrip rows). Historical acceptance top/table still say uncut and reflected-copy raw gates fail, while the actual current raw numbers above pass. Its standard lifecycle claim of full checks and second-cut completion is contradicted by R1. End-of-plan completion prose repeats unsupported whole-branch proof/completion claims. Rewrite final status around actual per-snapshot evidence, preserving historical results as history.

### R6 — P2: proof-only diagnostic coverage is not the normal Boolean default

`KernelRuntime.RegularBoolean.cs:135`–145 selects the certified rolling/plane/plane joint pass and `ReadThirdFaceEvents(... requireProof:true)` only when the internal `ForbidSpatialBoundaryReuse` is enabled. `RegularBoolean.cs:29` initializes `SheetArrangement` without `RequireBoundaryAssociations=true`; `SheetArrangement.cs:227`–233 still permits a position-only reuse when neither the proof flag nor a certified anchor blocks it. `ThirdFaceEvents.cs:132` onward retains a nonproof XYZ inverse fallback. By contrast, `RollingArrangement.cs:31` sets `RequireBoundaryAssociations=true` for heterogeneous Fix.

This is a production contract limitation, not evidence that every existing Boolean result is wrong. The guarded oracle shows the stricter consumer can run on the checked target; that must not be generalized into a claim that normal multi-tool Boolean always enforces the same identity/completeness contract. Preserve the declared scope or demonstrate the required proof on the actual normal production path, with nearby distinct roots and unresolved multi-participant cases as negative controls.

## M0–M5 requirement → consumer → evidence matrix

“Source present” and a passing local subgate do not imply the milestone is accepted. Unsupported geometry outside the declared provider domain is distinguished from missing evidence for the requested target.

| Requirement | Actual production consumer | Required evidence / current independent evidence | Status |
| --- | --- | --- | --- |
| M0 snapshot, independent PK and focused baseline | Oracle dual native/GM construction; `ParasolidScriptHost`; managed project references | Baseline SHA/environment pinned; focused 71/71 exit 0; default lifecycle failures independently reproduced | Baseline established |
| M1 common finite occurrence/event/arrangement consumed by fillet and Boolean | `FiniteRegularBlend.cs:96` → `ArrangeFiniteReplacementFace` → `ExtractSheetCycles`; `RegularBoolean.cs:162` → `ArrangeSheetFace`; common `FiniteBoundary.cs` and `SheetArrangementLoops.cs` | Guarded provenance/rollback within 71/71; guarded plane-NURBS bore, fillet, lifecycle and cut oracle passes exit 0, cut raw mass residual `1.888225357055113E-09` | Verified scoped path; not blanket acceptance |
| M1 actual legacy-template guard | `LocalOperations.RegularBlend.cs:231` guard; current regular constructor calls finite assembler | Source call chain and trace assertions, rather than a migration boolean | Present; guard alone proves no geometry |
| M2 retain all loops on affected support | `FiniteRegularBlend.cs:17` counts all loops, lines 67–96 retain finite boundary; shared cycle/hole publishing | `RemoteBoreInModifiedSupportSurvivesFilletAndSubsequentCut` passes within 71/71 and checks the actual selected support/retained handle; guarded affected-support bore oracle also passes with real PK | Scoped managed/native positive verified |
| M2 independent equivalent records vs nearby nonequivalent records | `SupportCertificate.cs:35`; `BlendSupportChain.cs:146`; chart/normal certificates | Exact copies/reversed planar charts pass; `1e-10` displacement rejects and preserves bytes/generation/memory within 71/71. Guarded independent `asymmetric43-base --separate-support` oracle passes, cut mass residual `5.119010088369448E-10` | Verified for sufficient supported identity/chart certificates; not arbitrary G1/NURBS equivalence |
| M3 selected-network intent and all-pair interactions | `LocalOperations.Blend.cs:122`; `RollingNetwork.cs:25` applicability, `BuildInteractingRollingBlends` candidates before BRep edit and pair loop | Event/network suite 30/30, including separated components and interference rejection; all-pair source loop before publication | Verified for declared providers |
| M3 provider scope and honest unresolved result | `RollingNetwork.cs:25`–39 and interaction-degree rejection at lines 134–137 | Plane/plane line and equal-radius cylinder/cylinder elliptic convex rolling; unsupported combinations, singularities or more than one interacting neighbor reject before publication | Valid limited provider; arbitrary higher-valence networks are not claimed |
| M3 finite association, no proximity identity under guard | `BoundaryAssociations.cs`; `FiniteBoundary.cs` generation/occurrence/root witnesses; `RollingArrangement.cs:31,58,83` | Finite-association suite 122/122 covers native intervals, third faces, nearby distinct roots and occurrence-qualified incidence; guarded transverse trace has two events/four coedges. Normal Boolean limitation R6 | Guarded scoped evidence only |
| M3/M4 finite branch completeness at publication | `Copy.cs:51` → `NestedCurveArc.cs:317` | Needs interval/common-root coverage and negative controls; R2 has only samples and empty-loop acceptance | **Fail: proof missing** |
| M4 live unfilleted seed → self Fix, short finite ICurves and fresh native receive | `ShortEdgeBlendOracle.cs:256`–275; `RollingArrangement` → selection → `ModelingBrep` | Current uncut strict/native/full/finite/material/geometry and original raw gate pass; two real short edges remain, no imported product used as the self output | Default uncut subgate passes |
| M4 self downstream standard cut/copy/delete/reload | `Lifecycle` at `ShortEdgeBlendOracle.cs:341`, `CompareFresh` at line 606 | Copy/source deletion verified, but first cut fresh native check fails on both paths; later gates not reached (R1) | **Fail** |
| M4 self transverse lifecycle and persistent witnesses | Same lifecycle with native/cutter witness flags; fresh XT before cut and second cut | Both cuts, source deletion, editable reload, strict/full/finite and 48 probes pass; two raw gates fail (R3) | **Fail overall** |
| M4 transforms, parameter variants, selected split/order, external geometry | `AnalyticRollingCandidate`, `RollingSubdivisionStation`, native-limit persistence and lifecycle APIs | Existing source/tests contain rigid, split and order cases; this review does not claim fresh complete native lifecycle/parameter matrix evidence from another SHA or from imported-only commands | Full final evidence missing |
| M4/M5 rollback, generations, holes, ownership | Existing command journal; `ReplaceLocalBody`; `RollingNetworkTests` allocation/projected union rollback; regular/support-chain rollback | 71/71 focused plus 30/30 event/network; includes publication failure after actual tool consumption/projected replacement with exact XT/generation/allocation restoration | Verified scoped regressions; not a branch-equivalence proof |
| M5 frozen 510 classification replay | `SavedProbes`, all four columns retained | Self 15/imported 16 union differences, both exit 134; unchanged native baseline and fixture, zero API errors, pairwise breakdown in R4 | **Fail**, with separated native transport and GM differences |
| M5 required self matrix | Original `--matrix --both-updates --geometry`, without `--import-only` | The handoff's import-only 96 cases do not satisfy it. No duplicate heavy matrix started during simultaneous Gemini repair | **Gap** |
| M5 full managed regression, XT, allocation and catalog | KernelTests and existing scripts | No current full-suite claim; focused runs below, allocation IL guard 2879 methods CLEAN exit 0, catalog 175 exit 0 | Partial; full regression remains a final implementation gate |

## Exact commands and process results

All commands ran from the project root. Environment prefix for every command: `MSBUILDDISABLENODEREUSE=1`. All `.exit` values are the original process results, saved before cleanup. Initial focused-test cleanup finished before the parallel repair worker started; subsequent cleanup is restricted to testhost processes whose working directory belongs to this review worktree. No global cleanup is used while the other worker is active.

```sh
MSBUILDDISABLENODEREUSE=1 dotnet test tests/KernelTests -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true --filter 'FullyQualifiedName~BlendSupportChainTests|FullyQualifiedName~RegularSolidBlendTests|FullyQualifiedName~ExplicitSpineTests' --logger 'console;verbosity=normal'
MSBUILDDISABLENODEREUSE=1 dotnet test tests/KernelTests -c Release --no-build --filter 'FullyQualifiedName~RollingNetworkTests|FullyQualifiedName~FiniteNativeBoundaryRayTests|FullyQualifiedName~ContactSupportCutTests|FullyQualifiedName~AllocationGuardTests' --logger 'console;verbosity=normal'
MSBUILDDISABLENODEREUSE=1 dotnet test tests/KernelTests -c Release --no-build --filter 'FullyQualifiedName~FinitePlaneSeparationTests' --logger 'console;verbosity=normal'
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/ShortEdgeBlendOracle.cs -c Release -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true -- --event-arrangement --geometry --lifecycle --proof-only-lifecycle --material-ownership --require-native-fin-uvbox --require-native-face-domains
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/ShortEdgeBlendOracle.cs -c Release -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true -- --event-arrangement --geometry --lifecycle --require-native-cut-witness --require-cutter-chart-witness --reload-before-local-cut --transverse-local-cut --material-ownership --require-native-fin-uvbox --require-native-face-domains
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/ShortEdgeBlendOracle.cs -c Release -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true -- --event-arrangement --self-saved-probes --diagnostics
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/ShortEdgeBlendOracle.cs -c Release -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true -- --import-only --saved-probes --diagnostics
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/RegularSolidBlendOracle.cs -c Release -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true -- plane-nurbs --event-arrangement --remote-bore --require-cut-section
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/SupportBlendChainOracle.cs -c Release -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true -- asymmetric43-base --separate-support --event-arrangement
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/AllocationBanCheck.cs -c Release
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/GenerateFunctionCatalog.cs -c Release -- --check
```

| Evidence basename under `temp_docs/topology-event-review/` | Result |
| --- | --- |
| `baseline-focused` | Exit 0; 71 passed, zero failed/skipped; 1.3925 minutes |
| `baseline-event-tests` | Exit 0; 30 passed, zero failed/skipped; 7.7022 minutes. `AllocationGuardTests` matches no test class; the independent IL guard below is the actual allocation check |
| `baseline-finite-association-tests` | Exit 0; 122 passed, zero failed/skipped; 1.4558 seconds |
| `baseline-standard-lifecycle` | Exit 134; imported and self first-cut full BODY_check bad loops; second cuts not reached |
| `baseline-transverse-lifecycle` | Exit 134; two self raw inertia failures; independent structural/finite/material subgates pass |
| `baseline-probes-self` | Exit 134; 510 points, 15 union differences, native baseline changed 0, API errors 0 |
| `baseline-probes-imported` | Exit 134; 510 points, 16 union differences, native baseline changed 0, API errors 0 |
| `baseline-plane-nurbs-bore` | Exit 0; one guarded independent bore/fillet/cut case plus lifecycle; 9 geometry sections pass; original cut raw mass residual `1.888225357055113E-09` |
| `baseline-separate-support` | Exit 0; guarded asymmetric43-base separate-support fillet/reload/cut; original cut raw mass residual `5.119010088369448E-10` |
| `baseline-allocation` | Exit 0; allocation IL guard checked 2879 methods, CLEAN |
| `baseline-function-catalog` | Exit 0; 175 implemented dispatch descriptors verified |

## Fix ordering and independent re-review conditions

1. Resolve the publication/certification gap (R2) and reproduce/reject the saved invalid standard-cut artifacts (R1). Confirm zero full BODY_check faults independently; compare success cannot excuse a fault.
2. On the corrected representation rerun both original default lifecycle paths through their second cuts; then retain the same raw inertia gate (R3). Do not optimize a representation to a mass value without finite branch/geometry evidence.
3. Rerun the immutable CSV on both paths; report exact native-vs-native, native-vs-GM and native-vs-fresh differences, unchanged baseline and nonzero failure status (R4). A proposed native numerical explanation requires its own independent evidence and does not change the requested gate.
4. Complete a self-construction 96-case matrix, representative transformed lifecycles, affected native oracles, allocation/catalog checks and necessary full managed regressions on the final implementation SHA. Preserve negative tests and constrained unsupported-provider behavior.
5. Reconcile handoff/acceptance/plan status with those exact results (R5), then obtain separate GPT re-review of Gemini's implementation. This review neither implements a fix nor accepts any of the outstanding failures.

## Review disposition

All review processes have settled. Final fetch still has `origin/main = a1e4500`; this report's documentation-only commit does not alter the tested implementation. **223/223 scoped managed tests pass**, as do both scoped native M1/M2 oracles, the allocation IL guard and catalog check. **Four required acceptance commands fail**: standard lifecycle, transverse lifecycle and both immutable replay paths, all exit 134. R1–R5 remain open; R6 is an explicit production-contract limitation requiring scoped claims or proof on the normal consumer.

No implementation repair was performed in this review. No current full-suite, required self 96-case matrix, complete transform-lifecycle or whole-branch-equivalence pass is claimed. The coordinator has already dispatched Gemini on a separate repair branch. Future reviews should track these finding IDs against each repair SHA and record fixed issues/new regressions; repeated failure or an A→B→C→A cycle is grounds to ask the coordinator to change the implementation model, not to weaken acceptance.
