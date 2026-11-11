# Shared-plane candidate: 39 node checks, finite proof budget exhausted

The one authorized SharedPlaneGenerated candidate was constructed under
`b973732`. It remains unpublished and **CoverageUnproven**. Only one of its
39 whole cells has completed both the finite joint-root and unique finite
foot proof. All 39 node-equation checks succeeded; these do not imply 39-cell
coverage, full finite ownership, or a completed Boolean.

## Fixed candidate and single preparation

`scripts/RollingSharedPlaneCandidate.cs` reads the original immutable P/S v1
snapshots and the captured provenance JSON. It requires identical frozen
programs and retains the same 40 node count, support equations, conic, radius,
native finite range and sense. Each nonduplicated node is prepared once from
the original right-cell certified joint root and derivative. Normal seeds are
oriented unit derivatives; the coefficient derivative is a central finite
difference in the original native T, with cyclic neighbor indices. This
finite difference **defines coefficient data**, not a derivative certificate.
The actual Hermite derivative is subsequently bounded analytically.

At a node, `d=N·seed` defines a new shared cut plane. Its derivative is
`dprime=Nprime·seed+speed`, with positive seed speed; no zero-derivative
default is used. The duplicate terminal record copies the first record's
geometry, derivatives and node key with a different finite T. Existing
Chord/Scale are not reinterpreted. There is no point-count increase,
P-dependent retry, native-baseline edit or geometric tolerance change.

The frozen v2 candidate is
`temp_docs/contract-sol/shared-plane-candidate-once.bin`, SHA-256
`5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26`.
The header explicitly names v2, followed by native domain/witness and
size/count-checked surface, spine, chart, scalar and SharedPlaneNode arrays.
The final `GM unpublished candidate provenance v1` block contains the length
and original JSON bytes. Full-file hashing covers kind, coefficients, node
keys and provenance. It is an internal frozen diagnostic, not a portable
format or live generation certificate.

Captured source support identities are rolling176/generation1 and
plane515/generation2; origin carrier801/generation1 and source line517/
generation2, occurrence34/62, witness8705, certificate5. Their origin is
`temp_docs/contract-sol/frozen-projection.log`. The original program hash is
`10f33c3501f69f742846601b85dd80f4139e49094248e72b9efe81375ee8e2c9`.
No new runtime tag is allocated or impersonated. The child remains finite
`[1.5707963267948966,4.71238898038469]`, Terminator/Terminator; there is no
periodic parameter lift.

## Exact scope of completed checks

All 39 canonical generated node roots contract. For each of the 38 interior
and one cyclic endpoint pairs, the same node key, N/d and Nprime/dprime are
checked directly. The canonical full seven-state root is then required to
lie in the other side's joint uniqueness box. Here the shared gauge equation
is actually identical; this supplies the premise absent from the old
`require:P` counterexample. The 37/38 and cyclic38/0 checks both succeed.
Endpoint values/first derivatives share a definition; D2 remains one-sided.

Whole-cell verification splits intervals without changing stored data. Each
successful leaf proves the joint interval contraction and contains both
endpoint roots in its uniqueness box, so neighboring certified pieces are
connected through their shared root. It additionally bounds N away from zero,
`-gT` strictly positive, and the complete child-U box within its original
finite domain. N alone is not treated as a joint regularity proof.

For the completed cell, global finite-foot uniqueness is proved separately:
`h(u)=(X-C(u))·C'(u)` is strictly decreasing on a window containing the full
certified foot interval; interval h is positive to the left and negative to
the right throughout the rest of the child's actual finite domain. Thus its
stationary minimum is unique on that finite conic. Neither local-minimum
status nor a handful of point evaluations substitutes for this proof.

| Completed portion | Actual result |
| --- | --- |
| Shared node transitions, including cyclic | 39/39 succeeded |
| Cell0 `[0,0.10659595004413476]` | 128 interval leaves; whole cell succeeded at call666 |
| Cell0 unique finite foot | succeeded at call671 |
| Cell1 | 87 accepted partial leaves, last `[0.18915538600763493,0.19011537944907098]` |
| Full-cell / finite-foot total | **1/39**, remaining coverage unproved |
| Final stop | **1024/1024**, phase `regularity.gauge` while working on cell1 |

The budget counts preparation root/UV bounds (78), generated node and
transition bounds, interval contraction, regularity gauge and foot exclusion
queries. Maximum subdivision depth is8. The pass stops at the first budget
failure. The precise in-flight regularity subinterval was not printed by this
version; the cell and last completed leaf above are recorded without guessing
the next piece. No cell2–38 whole-domain checks ran. No P/S inverse,
identity/owner negative matrix, directional/gauge matrix, PK or Boolean ran.

Actual process exit **1**, raw log
`temp_docs/contract-sol/shared-plane-candidate-once.log`, SHA-256
`d351580a62514a723a2039c6d7ee87da37581ab3a404fb72d98faf3b6102878c`.
Script hash is
`8ea2df20babc2642e5352c51d3f33b25f7da032a962c4d0498b81298f7c8527c`.
The budget stop is an unresolved proof result, not proof of geometric
degeneracy or nonexistent support intersection. In particular it never used
the inverse subsequently repaired in `ae3b7e2` as coverage evidence.

## Reproduction and next diagnostic boundary

The provenance file is
`temp_docs/contract-sol/shared-plane-provenance.json`, SHA-256
`8f21bb3a5136f1829dfcfd438beee8b34b15839b48b9d72b0f0408e06043ff2b`.
It is embedded in the frozen v2 file for independent extraction. Required
JSON fields are sourcePSha256/sourceSSha256, candidateGeneration,
support0Tag/support0Generation and support1Tag/support1Generation; the
additional origin fields above remain diagnostic provenance.

The actual one-preparation command was:

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/RollingSharedPlaneCandidate.cs -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- \
  temp_docs/contract-sol/frozen-projection/projection-801-517-8.bin \
  temp_docs/contract-sol/frozen-projection/projection-801-208-3.bin \
  temp_docs/contract-sol/shared-plane-provenance.json \
  temp_docs/contract-sol/shared-plane-candidate-once.bin
```

The writer refuses an existing output; this command is historical evidence,
not authorization to generate a second candidate. The next authorized step
is read-only failure-cost diagnosis on this same payload. One hypothesis is
that separately bounding `N(T)·X` and `d(T)` loses a shared T dependency in
the residual; directly forming scalar Hermite residual coefficients before
Horner evaluation may give a tighter enclosure of the same function. That
change has not been implemented or verified in this checkpoint. Neither
1024/depth8 nor the geometry may be enlarged to obtain a green status.

A0 and the accepted3344/default-blend scopes remain as before. The real
same-input Boolean157, rollback and unreached901 remain open. This is a
partial implementation checkpoint, not M0–M5 completion or final acceptance.
