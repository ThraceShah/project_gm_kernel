# Independent Capture / Refresh review — bd7a979

Reviewed candidate `bd7a97919fcba9c607375c7172124ce7cdab2807` against `a2be6682f0f108bcfc80a0b47a98b37b297c8a35`, on `ThraceShah/gm-operation-capture-bd7-review`. The candidate is **blocked for integration** by historical interpretation compatibility and a concrete ShortEdge owner-binding path. This does not revoke the narrow shared-layer a2 acceptance in report commit `ebed51368a51e90ff85ffcdfdbc6ce3f83074064`.

This review covers the seven-file committed delta, associated existing compile includes, and existing single/multi artifacts. It does not review later receipt or compatibility changes, remaining leaf implementations, kernel changes, or performance qualification. No production file, formal test, historical artifact, threshold, CSV, main branch, or live service was modified. No PK session, kernel build, expensive oracle rerun, Mac job, AOT build, or test suite was started. New execution was limited to .NET 10.0.302 BCL validators, self-tests and evidence inspection.

## Blocking findings

### C1 — New rules reject an unchanged, previously valid historical run

`scripts/OperationAcceptanceRules.cs:45` adds `PK_BODY_boolean_2` to the supported contract. `scripts/WebProgressDataValidation.cs:129–134` then applies this current interpreter to every recorded operation and requires its status, primary status and reasons to match. There is no dispatch by the historical rules source/version. The old and new recordings both use `operation-layered-v1`; `checkVersion` remains unknown/null. A capture definition/source hash exists, but the validator does not use it to select historical interpretation.

The original `r2-shared-capture-single-multi` run conservatively records `analytic-boolean.equal-overlap-subtract / sample-0:op-1` as unverified because Boolean2 was unsupported at collection time. It contains both actual successful returns and 24 body-result primary checks. Adding current Boolean2 support does not retroactively change the recorded status. This is **one historical operation with three discrepancies**, not three broken Boolean cases.

Independent public-entry before/after validation used an old-only index referencing the unchanged original run directory. The index is a deliberately derived selection; every selected run file is copied byte for byte. The manifest SHA256 is `57117536c174211f85be9a2c20d2560c6925b768491ff50d831340f7dd20dca0`.

| Interpreter | Exit | Cases / meshes / triangles | Result |
|---|---:|---|---|
| Exact retained a2 validator + ledger + rules | 0 | 463 / 16 / 13794 | No errors |
| Fixed bd7 validator | 1 | 463 / 16 / 13794 | Three errors below |
| Fixed bd7, original combined index | 1 | 926 / 26 / 15168 | Same three errors |
| Fixed bd7, repeat-only dataset | 0 | 463 / 10 / 1374 | No errors |

Actual bd7 errors:

```text
analytic-boolean.equal-overlap-subtract sample-0:op-1: status disagrees with recorded facts; expected pass
analytic-boolean.equal-overlap-subtract sample-0:op-1: primaryStatus disagrees with recorded facts
analytic-boolean.equal-overlap-subtract sample-0:op-1: incorrect unqualified reasons
```

This establishes a version interpretation regression rather than pre-existing corrupt data. The exact a2 snapshot hashes were checked against `git show a2be668:<path>`: rules `ccb01be785fc2c7d9c239883e72d285cc86d4b4ace6ed21fb5ad650d0e225137`, validator `dce3e785970d9cc919d879eeb7b5326ab32f2c43618a524f479f6f6135e3b86d`, ledger `776ab7c7597a902559a5c619a48452ded63d414f50c6205bed19516b92ce16ea`.

The default Refresh integration path validates the whole retained index at `scripts/RefreshWebProgress.cs:211–213`, sets `exporterBroken`, withholds publication, and returns 2 at line 226. The author's observed combined Refresh exit 2 is consistent with that path; this reviewer reran validators, not Refresh. Isolating the latest run demonstrates that run's validity, but does not restore compatibility of the default retained index.

Required correction: preserve version-bound historical interpretation, including unverified states and their reasons, without rewriting old bytes, deleting/filtering old runs, inventing `checkVersion`, or re-signing old records as pass. A separately identified current re-evaluation may coexist with original facts. New Boolean2 support itself is reasonable; applying its status semantics indiscriminately to historical records is the failure.

### C2 — Ambient lifecycle context still separates the ShortEdge manual owner from the observed API owner

This is a source-proven control-flow counterexample, not a claimed new real-PK lifecycle execution. With capture enabled, use the normal ShortEdge path with `--lifecycle`, without `--native-only` or `--import-only`, and reach the managed fillet after the imported native product's lifecycle:

1. `scripts/ShortEdgeBlendOracle.cs:204` calls `Fillet(false, ...)`. Its lines 1688–1689 reset Context to empty and create the observed native fillet operation under logical key `:PK_BODY_fix_blends:0`.
2. Line 253 calls `Lifecycle(..., name + "-imported-product", ...)` before the managed fillet. Lifecycle sets `WebProgressCapture.Context = name` at line 359 and never restores it; its `finally` at lines 407–411 only deletes entities/transforms. The other assignment to Context in this file is the fillet reset at line 1688.
3. The new `BeginObservedOperation` call at line 259 runs before `Fillet(true, ...)`. `scripts/WebProgressCapture.cs:34` forms its key using the stale imported-product Context and the GM occurrence for that Context/API. Lifecycle does not call the fillet API, so this key is not the native fillet's empty-context key. Lines 36–37 create a second ledger object and a pending requested operation under the stale key.
4. The actual managed `Fillet` resets Context to empty at line 1688. `Before` at `scripts/WebProgressCapture.cs:55–68` resolves the existing empty-context native operation and records GM return/timing and captured comparison checks on that object.
5. Manual checks at `scripts/ShortEdgeBlendOracle.cs:267–280` and EndOperation/catch at lines 281–286 still use the separate `filletOp`. A classification/mass failure can therefore be attached to the manual object rather than the actual observed fillet owner. Its API returns/options/contract remain absent, while the observed operation owns the actual API facts.

Thus the claimed single shared object holds on the plain path but fails on this concrete lifecycle ordering. This concerns the new owner bridge itself; it is distinct from the acknowledged unfinished exception scopes in other leaves. It does not establish a geometric failure or change an oracle exit by itself.

Required correction: bind the manual owner to the exact logical context/API/occurrence used by the actual observer, and preserve/restore nested context boundaries. Do not merge unrelated operations by API name or repair this by moving all later failures onto whichever operation was most recently observed. A targeted recording regression should exercise this ordering and verify object/owner identity, actual returns, and an auxiliary failure's owner while preserving primary status.

A bounded attempt to invoke an existing cached assembly only if both Capture and ShortEdge portable-PDB source hashes matched the fixed source found no qualifying binary and exited 2. No native initializer or API was invoked. The attempt remains in ignored evidence; it is not presented as an executable reproduction of C2. No further expensive lifecycle replay was justified for this bounded review.

## Improvements verified, with their limits

| Area | Verified implementation/evidence | Acceptance boundary |
|---|---|---|
| One shared ledger | Capture now serializes `Current.Operations` and `Current.AllChecks` at `scripts/WebProgressCapture.cs:269–275`; no second authoritative operation list | Plain paths improved; C2 prevents general owner-bridge acceptance |
| Returns and primary checks | `Complete` records actual side return/time before deferred comparison; real successful operations have both returns 0 and 24 owned primary checks | Existing artifacts, not new independent geometry reruns |
| Parameters / provenance | Options retain GM and PK snapshots; recomputed parameter hashes match all seven recorded operations; targets/tools are separate per-side entity references | Tags are references, not hashes or cross-process identity proofs |
| Chained inputs | Actual multi records declare `integration-step`; Boolean inputs link to the preceding operation on each side | No isolated same-target/all-tools experiment is claimed |
| Repetitions | Repeated multi retains four operations, unique sample-prefixed owners, global ordinals 0–3 and local `stepRef` 0,1,0,1 | Two successful samples only; no cross-sample owner collision in these artifacts |
| Check identity | Original `checkVersion` stays null; capture definition carries source SHA, primary contract, mass threshold and diagnostic whitelist | Definition SHA matches execution source hashes; this is source provenance, not a compiled assembly attestation or legacy dispatch |
| Timing | API elapsed capture is outside observer work; process wall includes startup/collection; Refresh preserves separate per-sample API sums and wall | No qualified same-input timing ratio is established |
| Failure retention | Repeated single records timeout/137, missing capture, null timings and zero operations | It did not reach the target API and is not a primary pass |
| Compile includes | Existing `scripts/Directory.Build.props` includes Ledger + Rules for Capture and Validation; no new kernel/ABI build required for BCL validation | Leaf and scheduler/receipt integration remains separate |

The full copied evidence contains **four actual successful subprocess samples**: initial single, initial multi, and repeated multi samples 0/1. These contain seven operations in total: one old unverified Boolean2, two initial primary-pass multi operations, and four repeated primary-pass multi operations. Each raw multi capture has 54 checks, four timing rows and zero capture errors; the initial single has 26 checks, two timings and zero capture errors. Per-operation 24 primary checks are distinct from all raw checks. Every recorded check owner in the seven operations matches its operation, and all checked option hashes recompute from their retained snapshots.

All operation ratios and scenario ratios remain null. The inputs have no proved XT input hashes, provenance is `integration-step`, and `sameInput` is not proved. Primary pass therefore coexists correctly with unqualified performance; neither seven operations nor four primary passes means seven/four qualified benchmarks.

Repeated multi timing reconciliation, in milliseconds:

| Sample | Process wall | Sum of raw GM API rows | Sum of raw PK API rows |
|---|---:|---:|---:|
| 0 | 26850.2509 | 12311.862299999999 | 5.8245000000000005 |
| 1 | 19413.1264 | 12055.904499999999 | 5.0443 |
| Recorded scenario total | 46263.3773 | 24367.766799999998 | 10.8688 |

These agree with the serialized per-sample and scenario sums. This verifies field boundaries and arithmetic for these runs, not controlled performance or cold/JIT attribution. The repeated single has process wall 70399.7008 ms, raw exit 137 / `timedOut=true`, no capture, null API sums. Refresh currently leaves `samples[]` empty when a capture is missing (`scripts/RefreshWebProgress.cs:131,142`); the attempted sample is still present in raw execution/evidence. Consumers must not equate `samples[]` count with attempted processes. Likewise, unattempted requested repetitions are not invented API operations.

A smaller consistency limitation remains: Refresh prefixes predecessors in `inputProvenance` at lines 104–105 but not the duplicate predecessor references under `entityReferences.*.input`. In sample 1 the canonical provenance refers to `sample-1:op-1`, while the copied entity reference still says `op-1`. These raw IDs are sample-local and require sample context; they are not globally unique links. This is not used to qualify any current ratio.

## Artifact identity and execution provenance

Original read-only source: `../gm-operation-recording-r2/temp_docs/operation-review-r2/data`. Its combined index SHA256 is `e0f76597bd8ded1423b85e358cece12fbcb2ffbd4595f36f79c403006b77759f`. Reviewer copies and logs are retained in `temp_docs/operation-capture-bd7-review/`. The author's repeated-only selection is `../gm-operation-recording-r2/temp_docs/operation-r2-repetition-validation/data`; the reviewer copied it independently as `repeated-only-data`.

| Artifact | SHA256 |
|---|---|
| Initial run manifest | `57117536c174211f85be9a2c20d2560c6925b768491ff50d831340f7dd20dca0` |
| Repeated run manifest | `33ed04f2c0408e9ca8817503a79bac88774aa33e46ef7d39b86c7a9b616ae1ad` |
| Initial single capture | `c80f05eba623517e97d8de65c0412f9aed79f55ab524c7da4f96e0d9ba1c303e` |
| Initial multi capture | `3982a591ce2e82117943a5f0001c3dd4d85d875c472373a653e502101b809222` |
| Repeated multi sample 0 capture | `3e8fa1fe58b538ec2543f3816662aa89c88d838d12495519abcfa085b6151d71` |
| Repeated multi sample 1 capture | `ec13192d026cf4ea6442b0bbaf2fa2de328e37fa8fb6abf8f2ae69e4d0451965` |
| Timed-out single execution | `85cee1adb81902982f82c1558f023113a8c7c93825f0ce008954d048cbf7f2f8` |

Original manifests identify dirty collection trees: initial base commit `12e0043a87f612f54b7e7d5d9541e1371ea61adc`, repeat base `a2be6682f0f108bcfc80a0b47a98b37b297c8a35`. They must not be represented as clean bd7 reruns. Repeated execution source hashes match the reviewed bd7 Capture, Refresh, ShortEdge, Ledger, Rules and Validator; the older initial Ledger/Rules differ, as expected for C1. Raw oracle-log hashes match every corresponding execution record; capture definition source hashes match the recorded Capture source hashes. These checks establish the recorded source provenance and preserved bytes, not independent kernel correctness or binary identity.

The author reports initial Refresh exit 0 and repeated Refresh exit 2. Copied logs show original oracle exits `[0]`, `[0]`, `[137]`, and `[0,0]`, respectively; they do not themselves contain shell exit-code receipts for the Refresh processes. The report's Refresh exit claims are therefore attributed to the author, while the independently executed validator exits below are directly recorded by this review. The original timeout is incomplete work, not a successful single-operation sample.

## New commands and results

All runs used `MSBUILDDISABLENODEREUSE=1`, `dotnet run --no-cache --file`, Release and `-p:UseSharedCompilation=false`. Commands below are from the repository root; validator arguments resolve relative to their script, as required.

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run --no-cache --file temp_docs/operation-shared-a2-review/scripts/ValidateWebProgress.cs -c Release -p:UseSharedCompilation=false -- ../../operation-capture-bd7-review/old-only-data
MSBUILDDISABLENODEREUSE=1 dotnet run --no-cache --file scripts/ValidateWebProgress.cs -c Release -p:UseSharedCompilation=false -- ../temp_docs/operation-capture-bd7-review/old-only-data
MSBUILDDISABLENODEREUSE=1 dotnet run --no-cache --file scripts/ValidateWebProgress.cs -c Release -p:UseSharedCompilation=false -- ../temp_docs/operation-capture-bd7-review/full-data
MSBUILDDISABLENODEREUSE=1 dotnet run --no-cache --file scripts/ValidateWebProgress.cs -c Release -p:UseSharedCompilation=false -- ../temp_docs/operation-capture-bd7-review/repeated-only-data
MSBUILDDISABLENODEREUSE=1 dotnet run --no-cache --file scripts/OperationAcceptanceSelfTest.cs -c Release -p:UseSharedCompilation=false
MSBUILDDISABLENODEREUSE=1 dotnet run --no-cache --file docs/reviews/advanced-modeling/operation-capture-bd7-evidence/InspectArtifacts.cs -c Release -p:UseSharedCompilation=false
```

| New execution / retained log basename | Exit | Observation |
|---|---:|---|
| `old-before.log` | 0 | Exact a2 public validator accepts original run |
| `old-after.log` | 1 | Fixed bd7 rejects same run, C1 |
| `full-validation.log` | 1 | Combined original index, same C1 |
| `repeated-validation.log` | 0 | Repeat-only public validation |
| `selftest.log` | 0 | 34 PASS lines, explicitly synthetic recording tests |
| `summary.log` | 0 | BCL artifact inspector; no PK execution |
| `data-audit.log` | 0 | Initial BCL inventory, raw SHA256/owners/source checks and old-only selection |
| `owner-probe.log` | 2 | No exact-source cached binary; no runtime C2 claim |

Log SHA256: old-before `3d3c2db81346b83c89af9b8ae18e257b1ba1d087e153cc3b707d167e716717d0`; old-after `a19fe540c3e97611f9e8f1ca99192b505d0516536b1cae0c4deec7285cc0fe76`; full validation `0f8b7ddbc582d633a18849e77d80a3004ea26bd52ae3aee2006b3db8c4e56c16`; repeated validation `120bfe5fefac52103438f1aebc1b0b43ef19a088b9c336453a86f37e7475fe58`; self-test `02dd1351eac17b0eb551bb5558323535fc5cc86d8c8e63a3bc1d40125d984836`; inspector `5af27d708c5baa01c481fc13c7d073d8ee407dbdb6f0ee2835df6b22b410eb9a`.

The BCL inspector is committed beside this report, SHA256 `d56ffa2a6cb8ab3551dc6f6a8413becfc8573235bf9dde21253bb627e3692942`. It reads existing artifacts and computes identities/sums; it does not call the shared interpreter to manufacture expected geometry results. Full raw files stay ignored. Build warnings were emitted, but none of these commands invoked NativeAOT or a PK initializer.

Fixed source SHA256: Capture `9e1251978be0d7ff910aade374cf41e697feb3c9137113e5e7fa09678c09e875`; Refresh `f4ebbbad02d83adda3cb046f03434346167a1e32cd9b183d9e3eee1560fb05df`; ShortEdge `a0d61313f995f0f362410dc79e5d98200f2648af73cdad31de4003dcff85660d`; Rules `551bd5af5949cea6f14e596538cff3176a36694b50a89acd468b621ce36f0872`; Ledger `debe7942c5387a119baed0145d5794e04c3f2ae11e2a8a559b7d066f5efda127`; Validator `d600bef75107ba2f947aa9a201507dc92bfe6113d2214363ae1d56b8094f8979`.

## Handoff boundary

Retain the a2 shared acceptance, the improved repeated-operation evidence, actual timeout and original checks. Close C1 and C2 on a new fixed candidate with historical before/after and targeted owner tests. Remaining A3–A7 leaf API scope/exception attribution, real single/multi qualification, legacy aggregate handling, optional receipts and future Web consumption remain separate unaccepted work. This review grants neither whole-framework acceptance, a qualified GM/PK performance ratio, kernel geometry acceptance, nor permission to merge main.
