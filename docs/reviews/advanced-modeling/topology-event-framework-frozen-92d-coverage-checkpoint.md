# Fixed92d single frozen-payload coverage pass

The generated-only interval patch `92d7b74` has narrow independent acceptance
`67d38547784ac21679f6f4d579354d450e985685`. Following explicit coordinator
authorization, exactly one 1024/depth8 coverage pass was run on the existing
SharedPlaneGenerated payload. It stopped at the budget, with **17/39 finite
domains and unique finite feet** proved. This is not17 publishable carrier
cells: owner remains unproved everywhere and runtime binding is still refused.

## Fixed inputs and actual invocation

Before execution, both HEAD and fixed92d `src` tree hashes were
`93e64aa744d1532fed895cf478aa40b734590d16`. No new production code, support
generation, node key, coefficient, anchor, window or tolerance changed.
The input remains
`temp_docs/contract-sol/shared-plane-candidate-once.bin`, SHA-256
`5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26`.
Embedded provenance hash remains
`8f21bb3a5136f1829dfcfd438beee8b34b15839b48b9d72b0f0408e06043ff2b`.
Its same recorded rolling176/generation1 and plane515/generation2, candidate
generation1, ordered shared node keys and finite Terminator child are retained.

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/RollingSharedPlaneCandidate.cs --no-cache -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- --replay \
  temp_docs/contract-sol/shared-plane-candidate-once.bin \
  5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26
```

Actual process **exit1**. The loader verified the full expected hash and did
not enter preparation or the writer. Its source hash is
`c867ad0e6b3eb9a8825972972a387cf6bdc9e420f300583fde2b3c08fd1de090`.
Full raw log: `temp_docs/contract-sol/shared-plane-frozen-92d-replay.log`,
SHA-256 `743a04bf3e13592e118dce3c4549fee792636af0524a8791ea937cace4a4e394`.
The candidate file hash was checked again after execution and is unchanged.

## Exact completed and incomplete portions

All39 shared-node joint-root identity checks succeeded, including37/38 and
cyclic38/0, without a child-U periodic lift. The child remains
`[1.5707963267948966,4.71238898038469]`, Terminator/Terminator.

| Cell | Certified interval leaves | Calls after finite domain | Calls after unique finite foot |
| --- | --- | --- | --- |
| 0 | 14 | 135 | 140 |
| 1 | 11 | 185 | 190 |
| 2 | 10 | 237 | 242 |
| 3 | 10 | 286 | 291 |
| 4 | 10 | 336 | 341 |
| 5 | 10 | 388 | 393 |
| 6 | 10 | 439 | 444 |
| 7 | 10 | 488 | 493 |
| 8 | 16 | 555 | 560 |
| 9 | 19 | 637 | 642 |
| 10 | 10 | 686 | 691 |
| 11 | 10 | 737 | 742 |
| 12 | 12 | 793 | 798 |
| 13 | 9 | 840 | 845 |
| 14 | 11 | 890 | 895 |
| 15 | 11 | 937 | 942 |
| 16 | 14 | 999 | 1002 |

Cell17 has five accepted partial leaves. The quota was exhausted **before**
the next joint bound on
`[1.283091523443275,1.2949698391189277]`. Its last completed leaf was
`[1.2712132077676221,1.283091523443275]`, with `-gT` enclosure
`[.22269384122380345,1.7753744913351353]`. No actual inequality or branch
failure was reported for the unattempted next interval; it is a resource stop.
Cell17's whole-domain and foot checks remain unproved, and cells18–38 were
not attempted for finite-domain/foot coverage.

All39 `CELL_STATUS` lines are retained. Cells0–16 say finite/foot Success;
cell17 says PartialOrUnproven/NotRun; cells18–38 say NotRun/NotRun.
Every line explicitly says **owner=Unproven**. No P/S inverse, finite-owner
or generation negative matrix, runtime bind, export, PK, Boolean or901 ran.

## Work accounting and remaining boundary

This pass made1024 proof queries. Unlike the original preparation/check pass,
it did not repeat78 preparation root/UV queries. The original failed total1024
was78 preparation plus946 proof queries; those historical results remain
recorded separately.

For the same cell0 finite-domain-plus-foot task, old proof work was
`671-156=515` queries and128 leaves; new proof work was `140-78=62` queries
and14 leaves. This is a measured local proof-work difference. It is not a
whole-pipeline performance claim, a 15x speedup or an all39-cell pass.

The coordinator subsequently authorized a **separate remaining-range check**
of cells17–38 only, with at most2048 additional queries/depth8 and a3072
ceiling for this fixed92d two-segment stage. That is an explicit resource
authorization after this failure, not a changed mathematical threshold.
The remaining-range run has not executed in this checkpoint. It must preserve
the same full payload/source/branch identity, retain the original39-node
evidence, and distinguish inherited segment evidence from new proofs.

Even if the remaining finite domains/feet succeed, owner and consumer gates
remain separate. This checkpoint does not close M0–M5, the same-input
Boolean157, original cut-mass/probe differences, lifecycle or final acceptance.
