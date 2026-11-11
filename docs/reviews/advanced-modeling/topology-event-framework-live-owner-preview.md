# Command-scoped live input preview checkpoint

This candidate adds an unpublished production identity preview. Its managed
fixture completed all12 controls with saved external exit0. Production build
also completed with saved exit0 and AllocationBan CLEAN. It does **not** bind
a generated carrier: every successful identity result has
`GeneratedPayloadUnbound`, `GeneratedReady=false`.

The scope follows independent review `ec82b850dd58a4bf30fa89d6bbbbb54467ccf77a`
and coordinator authorization for the first live command preview. Previous
frozen mathematical evidence stays at423/512 with89 unspent; no mathematical
fixture was replayed and no new proof budget was requested or consumed.

## Production changes

`KernelRuntime.GeneratedCarrierOwner.cs` adds a private ref-struct borrow,
typed input/rejection states and a scalar trace summary. The dispatcher
generates a fresh process-wide command sequence, publishes it only to the
executing thread and clears it in finally. Nested calls share the outer
command. No caller-supplied sequence, tag text, scratch address or frozen
file establishes lifetime. The descriptor cannot escape its stack scope;
the trace callback receives no spans, provider or consumable entity handle.

The borrow records current source/target curve slots and generations,
contact/cutting support certificates and generations, actual finite use,
face/edge/fin/loop generations, current root certificate/witness/input
edge/coedge, root interval/state, increasing use bounds, traversal sense,
numeric-bound inclusion and exact native representative/parameter side.
Live fin-to-edge-to-loop-to-face incidence is resolved from the actual input
coedge, preserving skipped vertex loops. The check includes the real fin
sense, curve/surface senses and face orientation.

Validation checks lifetime and live pools before borrowed program data.
A geometry epoch check prevents reading old program spans after rollback
that restores otherwise identical pool identities. Explicit curve values
are read from the current runtime. ICurve program values are independently
recompiled and compared, with real compiled support tags/generations retained;
compiler-only offset instructions are values, not invented live support tags.
Temporary compiler workspaces are reused sequentially and restored. The new
read-only compiler SurfaceTags view does not alter compilation or persistence.

The actual `NativeCutLocator` entry accepts scoped current input/use context
from `ClipRegularFacePair`. With the internal trace enabled, explicit-plane
roots create a preview before their unchanged locator call; the native ICurve
branch previews the current source Joint witness after its existing successful
capture. Without a trace subscriber there is no registration work. Preview
results never replace locator results or geometric decisions.

All existing generated-map rejection paths remain: BindNestedBlend,
BindNestedBlendSpine, OriginalChart locator and support-program certificate.
There is no generated tag, payload storage, runtime bind, material decision,
XT, copy or transform support added. No public ABI changes or AOT publish.

## Actual managed fixture and rejection layers

The new script `scripts/GeneratedCarrierOwnerPreviewCheck.cs` starts our managed
runtime using the verified private schema directory relative to the script.
It creates a real4×4×4 block and an independent plane through x=0, reads real
B-rep occurrences, obtains a current finite line/plane root through
RegularBoundarySurfaceRoots and creates its ordinary plane-pair cut line.
It calls the actual locator entrance with current boundary/use data. Each
control records exactly one `LiveInputVerified` entry preview; the original
locator returns0, handled=true in each case.

This fixture is **CurrentExplicitPlaneRoot**, certificate4, current XYZ
witness only, `CurrentSourceFull7=false`. It is not a current ICurve/full7
test, generated finite-child certificate or frozen P/S source-program proof.
The explicit definition is not relabeled as a nested compiled program.
Neither candidate5135 nor old CHART snapshots are loaded by this script.

| Control | Actual result after initial LiveInputVerified |
| --- | --- |
| unchanged input | LiveInputVerified / GeneratedPayloadUnbound |
| changed source coedge occurrence or witness | OccurrenceMismatch |
| changed numeric trim or traversal sense | FiniteUseMismatch |
| changed exact native representative or parameter side | NativeAliasMismatch |
| released/reallocated target curve slot | CarrierExpired; same slot, generation1→2 |
| released/reallocated cutting support slot | SupportExpired; same slot, generation1→2 |
| released/reallocated owner fin slot | OwnerExpired; same slot, generation1→2 |
| real command-undo replay deletes newly created target while borrow stays scoped | CarrierExpired, before program dereference |
| fixture command deliberately fails | command error157, actual dispatcher rollback deletes target; command lifetime gate expires |

The recycle controls use the runtime's real FinalReleaseEntity and allocator
paths, not assigned generation numbers or a frozen mismatch. They exercise
physical slot reuse in isolated disposable sessions; they are not a passed
public delete/rollback lifecycle suite. The on-stack undo control calls the
same UndoCommandEffects journal replay used by failed commands. The final
control returns the actual cant_do_intersect error and lets the dispatcher
perform rollback. After dispatch no borrowed descriptor is dereferenced:
only the scalar command-lifetime gate and safe tag lookup are queried.

Example positive identity: source11/gen1, target89/gen1, face0, edge2, fin1,
input edge1/coedge1, witness257, certificate4, finite use `[0,4]`, sense−1,
parameter side Interior. All12 controls begin at a verified live input;
negative results are not masked by the missing generated capability. Every
command's scalar identity is expired after dispatch.

## Commands, exits and preserved failures

Unified private-env ensure returned `ENV_READY: profile=native pk=38.0
platform=linux-x64`; output is
`temp_docs/contract-sol/generated-live-preview-env.log`, observed exit0.

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/GeneratedCarrierOwnerPreviewCheck.cs --no-cache -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true

MSBUILDDISABLENODEREUSE=1 dotnet build src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj -c Release \
  -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true
```

The successful fixture log is
`temp_docs/contract-sol/generated-live-preview-fixture-undo.log`, SHA256
`aa2c99366b92c570af4b2d1c668199b2abc64fac59b64f9a066c1ce9a7b70f0f`;
its `.exit` file contains0. The terminal also observed process exit0.
Production build log is
`temp_docs/contract-sol/generated-live-preview-production-build.log`, SHA256
`7f1895cbdecedf5df913fe15df0c8df24bc1ab4004ba30268e9a9898acfbebca`;
its `.exit` file contains0, catalog175, AllocationBan2919 methods CLEAN.

Build artifact hashes observed after those commands: testhooks Native DLL
`14cd2c96c8deacb0cd0ab458b73a98bac1334c8caad2dc04b0a54540630956bb`;
production Native DLL
`250ac8d6e5e6d4572d3ae4e0770fc4ec3c47705fd41a46ffe175f8220cf5949d`.
These are build-file observations; this fixture did not emit the prior
mathematical scripts' in-process DLL/PDB/source-checksum manifest, so they
are not claimed as an independently paired loaded-artifact attestation.

Five necessary existing regression checks passed, skipped0, external exit0:
CertifiedLineCutTransferPreservesOrderAndChecksBothCarrierEquations,
CoincidentCarrierDoesNotIdentifyDistinctSourceEdgeOccurrences,
PeriodicStationUsesOneCertifiedLiftAndExplicitEndIdentity,
ThreadIdsAndChain_RoundTrip and UnlockedLocalCommands_SerializeAcrossThreads.
The command was `dotnet test tests/KernelTests/KernelTests.csproj -c Release`
with those five names joined in `--filter`, the same three build properties,
MSBUILDDISABLENODEREUSE=1 and P_SCHEMA naming this worktree's verified schema.
Log and saved exit are
`temp_docs/contract-sol/generated-live-preview-related-tests.log` and `.exit`.
The test ran in its own setsid process group; cleanup targeted only that
recorded group. A subsequent process-group check found no remaining process.

Earlier attempts remain available with saved exits: build exit1 caught an
IntervalNumber.Equals boxing allocation, corrected by direct bound comparison;
fixture-first exit134 lacked the schema environment; schema/staged exit134
localized a tangent endpoint instead of the intended interior plane root;
interior exit134 exposed that Spine compilation accepts ICurve, not explicit
line values; explicit exit134 preserved the successful first10 controls and
the real error39 from forbidden reentrant MarkCreate. The final fixture
uses actual undo replay and dispatcher failure rollback without weakening
that model-control entry guard. These logs are not substituted with exit0.

## Remaining blockers and acceptance boundary

The Native ICurve/full7 preview branch is implemented but **not dynamically
validated by the explicit-root fixture**. A full current generated source
program, finite-child/coverage receipt, native-alias enumeration and actual
target finite owner are still unavailable. GeneratedNodes are not persisted
or compiled by current program-block paths. This candidate refuses readiness
instead of treating that missing payload as a live provider.

Independent review of this fixed candidate is required before any controlled
binding scope. Original M0–M5, actual-carrier D2, material, full regression,
copy/delete/transform/XT lifecycle and true self construction remain open.
Historical real Boolean157/ProductOpenEdge and injection901 not reached,
mass/probe differences and the original missing node-gate external exit are
unchanged; the deliberate fixture failure157 is a separate identity test.
No real PK or Boolean command, old heavy capture,19/151 gate, performance
run, Mac data or Web/exporter change occurred here.
