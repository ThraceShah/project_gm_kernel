# Same-payload interval dependency diagnosis and residual proposal

This is a read-only diagnosis of the single frozen SharedPlaneGenerated
candidate SHA-256
`5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26`.
It does not prepare another candidate, alter production bounds, raise the
1024/depth8 budget, or close any remaining whole-cell/foot/ownership gate.
The original pass remains one fully qualified cell and 1024 queries exhausted
while processing cell1. The subsequent fixed-X/range repair `ae3b7e2` has
separate narrow independent acceptance `d5dd9d7`; it did not change this
payload or the previous pass's equations.

## Actual API evidence

`scripts/SharedPlaneBoundCostProbe.cs` loads the same v2 bytes read-only and
checks its version, arrays and provenance-block boundaries. It examines only
cell1 `[0.10659595004413476,0.229475110547949]`, using its exact original
endpoints and four predetermined centered subdivisions. There are 21 actual
joint bound queries: one certified midpoint and, for each of five intervals,
two endpoint bounds plus a whole-interval bound with/without endpoint-root
requirements. No inverse or P/S acceptance is invoked.

| Width divided by | Actual width | Plain / endpoint-connected bound |
| --- | --- | --- |
| 1 | `.12287916050381424` | NotConverged / NotConverged |
| 8 | `.015359895062976803` | NotConverged / NotConverged |
| 32 | `.003839973765744187` | NotConverged / NotConverged |
| 64 | `.0019199868828720934` | NotConverged / NotConverged |
| 128 | `.0009599934414360467` | Success / Success |

The successful narrow interval has N-norm
`[.9949654795114957,.9965374567667739]`, gT
`[-1.0256293327759682,-.960401216833599]`, and finite child-U
`[2.881449252632271,2.89402936053662]`. The midpoint gT is
`-.9929959402065638`, and its reconstructed point Jacobian has a regular LU.
These facts provide no evidence of an actual singularity in this neighborhood;
the point result alone is not used as a finite proof.

The original stop at `regularity.gauge` was a quota exception, not a recorded
failure of its strict gT/N inequality. The earlier pass did not print its
exact in-flight piece. This probe uses named fixed intervals rather than
pretending to reconstruct that missing trace.

## Same-function outward interval proposal

The mathematical gauge remains `g(X,T)=N(T)·X-d(T)`. Both N and d are Hermite
polynomials over the same node pair and local coordinate
`x=(T-Ta)/(Tb-Ta)`. By linearity, combine their scalar residual data **before**
the polynomial evaluation:

```text
f0 = Na·X - da                  f1 = Nb·X - db
p0 = h (Nprime_a·X - dprime_a)  p1 = h (Nprime_b·X - dprime_b)
delta = f1-f0                  h = Tb-Ta
c2 = 3 delta - 2 p0 - p1       c3 = -2 delta + p0 + p1
g = f0 + x (p0 + x (c2 + x c3))
```

This is the same real Hermite function, not another plane, a wider native
domain or a smaller tolerance. The script's prototype uses outward
IntervalNumber/IntervalDual operations, including the endpoint difference h.
It preserves the complete point-variable derivative when checking a joint
Jacobian; fixed-X inversion must continue to strip source derivatives as in
`ae3b7e2`. Exact-node value/first-derivative handling must still read the shared
record, and D2 must remain named by side in any production implementation.

For the certified midpoint's fixed spatial box, the current separate form
loses the shared T dependence between N and d. At the whole-cell T range:

| Enclosure | Current separate form | Combined residual prototype |
| --- | --- | --- |
| g | `[-.9514413191821072,.9532434132037549]` | `[-.061932549036918555,.06114750973166651]` |
| gT | `[-3.5720417034372707,1.610880430074846]` | `[-1.0136881127489734,-.959526347928675]` |

The residual-width ratio is **15.475169182093483**. At the 1/8 window it is
**15.132693287216984**; gT narrows from
`[-1.3167345844335296,-.6688693177444341]` to
`[-.9954337371831163,-.9901701649948274]`.

## Strict inequalities and cost limits

The probe independently reconstructs the supported seven-state interval
equations, including the actual finite conic, rolling distance, cut plane and
stationarity row. It obtains a point preconditioner and uses the same six
radius factors/formula as the production bound. This is a separately
reconstructed diagnostic, **not an instrumented production snapshot**.
For each of five domains it compares six Krawczyk expansion pairs, keeping
the same interval Jacobian, preconditioner and boxes between current and
proposed center-residual enclosures. A Jacobian enclosure of the unchanged
function is valid for either algebraic form.

At width1/8, expansion0 has weighted remainder norm
`.2994316672419406 < .9`. Current center residual makes the image fail strict
containment in all seven rows; the combined prototype has **no failing row**.
Expansion1 likewise contracts (`.594600926441055 < .9`) and only the combined
image is inside. The full-cell model still fails its contraction norm
(`2.5762568351969852 > .9` at expansion0), so the proposal does not magically
prove a whole cell without subdivision.

At width1/128, the current reconstructed image first fits at expansion4,
where the norm is `.2874276704422661`; the combined image already fits at
expansion0 (`.018437316278832112`). Thus the local model shows both a wider
admissible window and fewer expansion attempts. It does **not** measure a new
production whole-pass call count: actual API queries here are 21, the failed
candidate pass remains 1024, and no saved global calls are claimed. A production
implementation and a separately authorized same-payload bounded replay would
be needed to measure that change honestly.

## Reproduction, history and remaining work

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/SharedPlaneBoundCostProbe.cs -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- temp_docs/contract-sol/shared-plane-candidate-once.bin
```

Actual exit0; raw log
`temp_docs/contract-sol/shared-plane-bound-cost-fixed-domain.log` includes all
21 API queries and 30 algebraic expansion pairs. The first diagnostic attempt
formed full-cell endpoints as `center +/- half`, rounded just outside a strict
stored limit, and stopped at its endpoint guard (exit134,
`shared-plane-bound-cost.log`). The corrected diagnostic uses the exact frozen
first/last for that full interval. No frozen coordinate, node or payload byte
was changed.

Next proposed change is limited to generated-map residual evaluation, with
Scalar/Series/Interval/inverse and exact shared-node derivative consistency
controls. Existing OriginalChart, public math, all thresholds and the final
regularity/finite-foot/identity/owner gates remain required. This proposal
needs independent review before a new production bound implementation or a
new bounded coverage pass; runtime publication, PK, Boolean and901 remain open.
