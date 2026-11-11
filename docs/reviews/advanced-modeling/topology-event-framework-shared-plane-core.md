# SharedPlaneGenerated: unpublished evaluation core

This implements the core scope authorized by independent review `f14873dd`.
It does not bind or publish a carrier, close the Boolean failure, or claim a
new map can be exported, transformed, wrapped or reloaded.

`BlendSpineInstruction.MapKind` distinguishes existing OriginalChart from
SharedPlaneGenerated. The new payload is a separate array of shared
`(Key,T,N,d,Nprime,dprime)` records, parallel to chart indices. Existing CHART
Chord/Scale fields keep their original meaning. A prepared cell holds the
same two shared records for every evaluator. A copied view that loses this
payload rejects rather than falling back to OriginalChart.

The mathematical generated gauge is `N(T)·X-d(T)`, with C1 cubic Hermite
interpolation between node records. Point, Taylor, interval, gradient and
finite inverse paths use this definition. Difference coefficients in Horner
form avoid the excessive interval dependency of independently expanded basis
functions. Interval coefficients include outward endpoint differences; an
exact node reads its shared value and first derivative directly. One-sided
second derivatives still belong to the selected cell and are not averaged.
The projected acceleration path uses
`N·Xsecond=dsecond-2Nprime·Xprime-Nsecond·X`; OriginalChart retains its prior
zero-RHS arithmetic path.

The finite inverse requires strict endpoint signs and a nonzero derivative
over its finite cell, then interval Newton contraction. Ambiguous endpoint
ownership remains unresolved. It is not an identity/support certificate or
permission to join two source events. The existing runtime cut locator
explicitly refuses the new kind until a qualified consumer path exists.

Both runtime bind entries reject programs with non-OriginalChart kinds before
dispatch or allocation. Runtime support-certificate comparison also refuses
them. Consequently an unpublished diagnostic candidate cannot reach existing
clone/wrap/transform/export paths through a bound runtime entity. No C export,
C ABI structure, calling convention, or native ownership contract changed;
the internal spine-instruction layout did change. No AOT or PK modeling
operation was used to validate this unpublished core.

## Verification

```sh
MSBUILDDISABLENODEREUSE=1 dotnet test tests/KernelTests -c Release \
  --filter 'FullyQualifiedName~SharedPlaneGeneratedMapTests|FullyQualifiedName~NestedBlendBoundsTests|FullyQualifiedName~NestedBlendSeriesTests' \
  -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true
```

Actual result: **17 passed, exit0**, in
`temp_docs/contract-sol/shared-plane-core-horner-tests.log`. The new controls
use the independently known line intersection with moving gauge
`N=(1,T,0)`, `d=T+T³`: at T=.5 the exact position, D1 and D2 are
`.625`, `1.75` and `3`. They also check finite inverse and trim rejection,
missing payload, degenerate normal, nonzero-normal/singular joint Jacobian,
zero-speed inverse rejection, and runtime publication rejection. A shared
node has identical D0/D1 but independently expected left/right D2 values 6
and 12. These are finite mathematical controls, not a PK oracle.

The initial new-test compile failed because the test file omitted the
Generated namespace; zero tests executed. After that correction, 3 of 4 new
tests passed, while the inverse positive rejected because the expanded-basis
interval derivative could not prove monotonicity on the whole cell. The
algebraically identical difference/Horner form resolves that specific
overestimation without changing equations, geometry or thresholds. Those
logs remain `shared-plane-core-tests.log` and
`shared-plane-core-tests-fixed.log`. Own test processes exited; no global
testhost cleanup was performed.

## Frozen diagnostic compatibility and A0

Adding the internal discriminator changed the raw instruction size. The first
A0 attempt stopped at `snapshot layout mismatch` before evaluating geometry
(exit134, `shared-plane-a0-p.log`). This is a diagnostic decoder failure, not
an algorithmic regression or a changed native baseline.

`scripts/FiniteProjectionSnapshot.cs` explicitly decodes the old, own v1
spine fields and initializes MapKind to OriginalChart. It does not cast old
bytes to the new instruction or read old padding as a discriminator. Its
conditional inclusion is limited to these diagnostic scripts. A v1 writer
converts fields back to the legacy layout and refuses generated maps. A new
generated snapshot uses explicit v2 and separate payload. Unknown versions,
wrong element sizes, negative counts and truncated arrays reject.

The old P replay after explicit decoding remains **67 / exit1**, in
`temp_docs/contract-sol/shared-plane-a0-p-decoded.log`; its SHA remains
`f6dacaa07c99bc467c7915718d8e4f9ff20280362e001377f3c466963c768d79`.
The combined A0/decoder entry is:

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/FiniteProjectionSnapshotCheck.cs -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- \
  temp_docs/contract-sol/frozen-projection/projection-801-517-8.bin \
  temp_docs/contract-sol/frozen-projection/projection-801-208-3.bin
```

The expected original results are P67, S0, wrong-phase157 and excluded-trim67.
The S file SHA remains
`eff6fabced8f5c63088226b892b1c9d9e1537ee05b03c8b085e6bc2986f28b09`.
The entry additionally checks rejection of unknown version, wrong element
size, negative count, truncated array, and generated-as-v1 serialization.
Neither original snapshot is modified.

The next bounded step is one new, unpublished 40-node candidate. It must
prove all 39 finite cells and 39 adjacent/cyclic transitions with the actual
finite, nonperiodic child foot retained. The stopping budget is 1024 bound
queries / depth8. A nonzero N is not a joint regularity certificate. Full
branch/nearest-foot, generation, finite owner, S/P ordering, directional and
negative controls remain required before any consumer or Boolean integration.
