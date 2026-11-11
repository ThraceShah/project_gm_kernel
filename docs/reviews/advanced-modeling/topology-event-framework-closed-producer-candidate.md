# One bounded unpublished closed-carrier preparation

This is an A1 failure checkpoint following independent review `c0a15e98` of
`9889ce66`. It is not acceptance of a producer repair. The candidate is never
bound into the runtime or published, and production `src` remains identical
to `9889ce66` (tree `1a741e66421d108508f4025aa848520ca0625c65`).
The independently accepted source-root repair `3344c539` is retained. The
two-tool Boolean remains incomplete at ProductOpenEdge157; its earlier genuine
PK success and GM rollback results are unchanged, not rerun here.

## Candidate preparation and frozen evidence

`scripts/RollingClosedChartCandidate.cs` reads the immutable P/S snapshots from
`temp_docs/contract-sol/frozen-projection/`. It checks that their complete
program arrays agree and restricts preparation to a closed Help/Help
plane/constant-radius explicit circle-or-ellipse rolling carrier. It prepares
exactly one candidate using the existing 40 chart points, without adding any
points or changing the supports, source witness, radius or branch equations.

For each nonduplicated node, the existing right-cell gauge defines a canonical
joint root. The existing bound solver supplies its seven-state enclosure;
its position midpoint supplies a corrected seed, and its joint derivative and
paired support contacts supply the seed tangent and UV. The whole root and new
seed must remain within half the shorter neighboring chord, so repair
neighborhoods are disjoint. The last seed copies the first seed and its UV;
this alone is explicitly **not** a cyclic root certificate. The original map
builder runs once with base parameter 0 and scale 1. There is no refinement or
density retry based on whether P happens to pass.

The sole candidate map builds successfully, with maximum outward seed motion
`3.132416988120216e-12`. Its finite range is `[0,2.653063227860588]`.
Only the root carrier's unpublished chart records and its outward chordal-error
metadata are changed in the copy. The metadata is not used as an acceptance
tolerance. The frozen file is
`temp_docs/contract-sol/closed-candidate-once.bin`, SHA-256
`617baa0d326708c35888a6bb67ef5fac16e77ef6dc6d27565160fca35a16b7a7`.
Its concatenated raw instruction-array hash, excluding snapshot header and
array-size/count headers, is
`71e67ad119948c4a3b6d65c272f2264f0555ee02b1622372f9d00e212ea64595`.
These are same-layout internal diagnostics containing only this project's own
instructions, not a public format or vendor binary.

The unchanged full-state/gauge locator on this new program returns:

| Source | Error | New native enclosure |
| --- | --- | --- |
| P | 0 | `[2.5498703951469808,2.549870395146987]` |
| S | 0 | `[2.549870312625887,2.5498703126260183]` |

`S.Upper < P.Lower` is strict; no short interval was merged or removed. This
local result does not qualify the whole carrier.

## Whole-cell checks and the failed transition premise

Every one of the 39 declared cell intervals is checked with the existing
interval joint-root bound. Failed broad contractions are split as intervals
at their midpoint, at most depth 8; stored charts and gauges are unchanged
during these checks. All 39 intervals are covered by successful finite tubes.
This is interval coverage of each cell's own equation, not point sampling.
It does not supply the missing common continuation coordinate, full branch
coverage, or identity between neighboring endpoint equations.

All 38 interior endpoint pairs and the actual last/first cyclic pair are
checked separately. Their contracted boxes overlap after preparation. The
script correctly prints `CommonRootUnproven` for all 39 rather than promoting
overlap to identity. In particular 37/38 and 38/0 remain unqualified.
The preparation/check process exits **1**, with final status
`CoverageUnproven`, no publication and no Boolean invocation. The raw log is
`temp_docs/contract-sol/closed-candidate-once.log`.

`scripts/RollingChartTransitionExact.cs` then tests a stronger necessary
condition on the **same frozen candidate**, without preparing another one.
It uses exact BigInteger rational arithmetic on the stored doubles:

1. A putative shared endpoint must satisfy the left native gauge plane, the
   right native gauge plane and the common analytic cut plane. All 39 systems
   have full rank and hence a unique rational position X. Cramer's rule is
   checked by substitution into the three original exact equations. X lies
   inside both certified spatial boxes in every pair, so those boxes alone
   cannot resolve the question.
2. For explicit conic `C(u)=O+A cos(u)+B sin(u)` and rolling radius r, the
   actual joint equations require `|X-C(u)|²=r²` and
   `(X-C(u))·C'(u)=0`. With `z=tan(u/2)`, write
   `N(z)=(X-O-A)-2Bz+(X-O+A)z²` and
   `q(z)=N(z)·N(z)-r²(1+z²)²`. At any finite real z, those two equations
   require `q(z)=q'(z)=0`. A constant exact polynomial gcd rules out every
   finite station, including all possible phases and branches. The omitted
   `u=pi` station is checked separately using the leading coefficient of q
   and `(X-O+A)·B`. A nonconstant gcd would remain inconclusive; it is never
   treated as a positive branch certificate.
3. For **all 39 pairs**, the finite-station gcd is constant and the omitted
   station is excluded. The unique common affine-plane position therefore
   cannot satisfy the rolling tube equations. Both the 37/38 transition and
   the cyclic 38/0 transition print `CommonRootDisproved`.

The exact checker includes an identity-plane solve/incorrect interval control
and a rational point on/off a radius-.5 tube around the unit circle. The known
tube point is not excluded and the wrong-radius point is excluded. These are
controls of this necessary-condition diagnostic, not a substitute for a
genuine PK modeling oracle. The raw final log is
`temp_docs/contract-sol/closed-candidate-exact-final.log`, exit **1**, with
`common_root_disproved=39`, `common_root_unproven=0`. Full rational positions
are printed for independent recomputation. An earlier endpoint-only exact
check and the first conic-gcd run are retained as
`closed-candidate-exact-transitions.log` and `closed-candidate-exact-tube.log`;
neither changes the frozen candidate.

This disproves this one corrected candidate's strict shared-endpoint premise.
It is not a theorem that every possible double-anchor representation fails,
and it does not show that the mathematical support intersection is broken.
It does show why P/S success and overlapping endpoint tubes cannot establish
the requested finite atlas certificate. Independent review must verify the
new exact necessary-condition evidence before it drives a larger change.

## Reproduction and remaining gates

Use a fresh candidate output filename; the writer refuses to overwrite an
existing file. All paths below are relative to the project root.

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/RollingClosedChartCandidate.cs -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- \
  temp_docs/contract-sol/frozen-projection/projection-801-517-8.bin \
  temp_docs/contract-sol/frozen-projection/projection-801-208-3.bin \
  temp_docs/contract-sol/closed-candidate-once.bin

MSBUILDDISABLENODEREUSE=1 dotnet run scripts/RollingChartTransitionExact.cs -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- temp_docs/contract-sol/closed-candidate-once.bin
```

- A0 remains the existing frozen P67 / S0 / wrong-phase157 / excluded-trim67
  evidence at `9889ce66`; no original snapshot or production equation changed.
- A1 preparation is executed once, and its necessary full transition gate
  fails. No A1 producer coverage certificate or publication is claimed.
- A2 identity/generation/ownership controls and A3 reversal/cross-seam material
  checks are pending for a qualified representation, not waived because this
  unqualified candidate never publishes.
- A4 live forward/UV/export/genuine-PK and same-input Boolean are not run:
  publishing this failed A1 candidate merely to exercise them is unjustified.
  Injection901 and full lifecycle gates remain open.

The next implementation requires an explicit common continuation/gauge
definition whose neighboring endpoints are the same equation, or a separately
reviewed representation contract. Merely repeating seed correction, widening
intervals, inserting K, or declaring overlapping boxes equivalent would not
address this failed premise. Any protected Joint/Bounds edits or public
capability/error changes must first be coordinated; this checkpoint touches
neither and leaves all existing failures executable.
