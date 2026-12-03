# qingyu2 archive, cleanup and coverage audit

2026-12-03 · Asia/Shanghai

## Result

- Scanned 82 registered worktrees, 90 original local branches, 108 pre-push origin branch tips and one stash. The census included the primary checkout, detached and nested worktrees, and the checkout outside the code and Orca directories. The task worktree was excluded from archival.
- Created and verified 25 new remote archive branches using an atomic, creation-only push and explicit `git ls-remote origin "refs/heads/archive/qingyu2/*"` SHA matching. They add 83 distinct reachable commits relative to the pre-push origin refs, counting shared history once. Eight snapshots preserve 18 files, including five untracked files. The stash additionally preserves five changed tracked files and one untracked file.
- The unpublished original commit dates and the observed mtimes of the archived worktree files all predate 2026-11-27. Older unpublished work was included. File mtimes describe observed filesystem metadata, and Git commit dates describe the commits.
- Removed one verified November 6 worktree and ran `git worktree prune`. Rechecked the other 81 original worktree registrations, original HEADs, statuses, snapshot-file hashes and the original stash. There were no new reportable changes on that rescan. A remote heads comparison after the archive push confirmed the 108 original remote branches still matched their initial SHAs.
- The protected delivery board was inspected read-only with optional index writes disabled. It had no Git-visible changes on the initial scan. The user-level refresh timer was active. The publisher checkout was outside the audit and was left intact.
- The coverage audit is static Git and source evidence. No build, Parasolid oracle, browser probe, cherry-pick or integration was run.

## Verified branches

Each name is under `archive/qingyu2/`. Commits counts revisions unreachable from any pre-push `origin/*` tip. Counts may overlap across rows. Dirty files counts worktree snapshot paths, with the original stash contents called out separately.

| Archive branch suffix | Remote SHA | Commits | Dirty files | Coverage |
|---|---|---:|---:|---|
| `cylinder-trim-baseline` | `ff00f2dc079324447170ed8cc50bd5131fcd0827` | 1 | 1 | Independent oracle evidence |
| `feat-convex-plane-consumers` | `8ff78c1460ba873e0150b467773a20d054ac66ef` | 4 | 0 | Covered |
| `feat-modeling-performance` | `95a546bfb656118fca772b2d94bf93a97dde83c6` | 2 | 0 | Covered by adapted implementation |
| `fix-plane-anchor-error-bound` | `68171b3c0449058baea59317b2d063ce1d7fdcb3` | 1 | 0 | Covered |
| `gm-operation-ledger` | `b3099c32b856f132b69bf6f53871c28e2d811a94` | 1 | 5 | Independent implementation candidate |
| `gm-opus-r1r2-review` | `870f8d1b548dceb3d85c5c827e8cc7215f36f43c` | 1 | 0 | Independent review evidence |
| `gm-private-env-verify` | `b98287b6d722f23d285cc0318311a7c95f0477bf` | 1 | 0 | Independent setup candidate |
| `gm-project-overview-review` | `121890ee0d3797d624b0d8ec290b1c8d8ff3154b` | 1 | 4 | Independent historical validation |
| `gm-strategy-audit` | `ec82b850dd58a4bf30fa89d6bbbbb54467ccf77a` | 19 | 0 | Independent research evidence |
| `gm-topology-contract-sol` | `704bcaf73145e577aaa56556f2252b3e6af1b748` | 19 | 0 | Independent research and prototype |
| `gm-topology-fix` | `04e0c181c4d68d6902ecb935df48dffe04e1275f` | 1 | 2 | Partial successor coverage |
| `gm-topology-opus` | `249c73aaaa64f72a322157e4f7278184eec90e3a` | 1 | 3 | Independent diagnostics |
| `gm-topology-r3-gemini` | `e7278a1d6e4ddcefd253a28512767d3bf3a9482f` | 5 | 1 | Independent experiment |
| `gm-topology-review` | `a3e9a489d17d374bb756fe65e6efb5407f1f896b` | 1 | 0 | Independent review evidence |
| `gm-web-real-uv-probe` | `3f1947b85e1f29ab3d5103a33aa591ea9cff1b87` | 1 | 1 | Independent smoke probe |
| `project_gm_kernel-wt-blend-corners` | `39701be230c7359da9dee793033f1eba6cbbb2c0` | 14 | 0 | Covered |
| `project_gm_kernel-wt-contact-consumers` | `5f5d9659e5d75cac668514c2161bf4a9436a3362` | 2 | 0 | Covered |
| `project_gm_kernel-wt-intersection-events` | `526343a3be5bab7164176ba75081b0358072d49b` | 12 | 0 | Covered by adapted implementation |
| `project_gm_kernel-wt-mixed-analytic` | `22947514dfef97a8f3beacd82ba97088791447d1` | 3 | 0 | Covered |
| `project_gm_kernel-wt-mixed-plane-ssi` | `afed15456d2dc0e633a0e9de84355fe3012029ba` | 4 | 0 | Covered |
| `project_gm_kernel-wt-modeling-performance` | `932176a0d9c90816c8a5ba0d661e4e2af763cadd` | 1 | 0 | Covered |
| `project_gm_kernel-wt-support-chain` | `a33172757675f4619248dcd52a094cdb765f1b1f` | 1 | 0 | Covered |
| `project_gm_kernel-wt-xt-range` | `4521bfc16bda99eb28d24ad047f7f5c79690fa49` | 1 | 0 | Covered |
| `stash-blend-corners` | `a95e5effe851b9b7b8174b4e16a1b739437229b4` | 11 | 6 (stash) | Implementation superseded |
| `uv-1eb-source-consumer` | `6ccbae46d5277501ddf4923aa5ac01d9edd14899` | 1 | 1 | Covered on delivery board |

## Legacy cleanup

| Code-directory sibling | Clean status | Required remote | Commits outside required remote | Result |
|---|---|---|---:|---|
| `../project_gm_kernel-wt-blend-corners` | 0 | `origin/main` | 14 | Retained and archived |
| `../project_gm_kernel-wt-contact-consumers` | 0 | `origin/main` | 2 | Retained and archived |
| `../project_gm_kernel-wt-debug-body-compare` | 0 | `origin/probe/debug-body-compare` | 0 | Removed |
| `../project_gm_kernel-wt-intersection-events` | 0 | `origin/main` | 12 | Retained and archived |
| `../project_gm_kernel-wt-mixed-analytic` | 0 | `origin/main` | 3 | Retained and archived |
| `../project_gm_kernel-wt-mixed-plane-ssi` | 0 | `origin/main` | 4 | Retained and archived |
| `../project_gm_kernel-wt-modeling-performance` | 0 | `origin/main` | 1 | Retained and archived |
| `../project_gm_kernel-wt-support-chain` | 0 | `origin/main` | 1 | Retained and archived |
| `../project_gm_kernel-wt-xt-range` | 0 | `origin/main` | 1 | Retained and archived |

The debug-body-compare HEAD matched `origin/probe/debug-body-compare` at `390f9e3de1fbf8bedb81072401ad3e713134a2d2`. Removal first refused the initialized PKToy submodule. After checking that submodule at the pinned gitlink with zero status entries, I verified a full copy of the checkout and its per-worktree Git metadata, including the PKToy Git directory, in `../gm-qingyu2-debug-body-compare-local-i4upw_va/`, relative to the primary checkout. The backup includes `temp_docs/debug-body-compare/results.txt` and the ignored schema cache and dependency link. After rechecking stability and the remote SHA, `git worktree remove --force` removed that one worktree. The subsequent prune found no stale entries.

## Additional discoveries and handling

- Eight legacy worktree HEADs are beyond the required remote refs by ancestry. All eight were archived and retained even where later Git patches show the same intent on the targets.
- Three unpublished branch tips had no registered source worktree. They are `feat/convex-plane-consumers`, `feat/modeling-performance`, and `fix/plane-anchor-error-bound`.
- The private-environment detached checkout and branch had the same HEAD. One archive branch preserves both.
- The nested `temp_docs/topology-event-framework/branch-proof-native-baseline` worktree substitutes a local PKToy symlink for the gitlink. Ordinary status with submodule checking exits 128. Status excluding the gitlink was empty, and the linked PKToy checkout was clean at the exact recorded gitlink SHA `d820719b6d8510d623972ab9d8efc65edbc312f9`. The parent HEAD was already reachable from origin. The machine-local link was left in place.
- Snapshot commits were constructed with a temporary index and Git object plumbing. Each original file was hashed and compared to the committed blob. No original index, branch, or dirty file was edited.

## Coverage method

The pinned targets are shown below. For each archive and target, the audit compared merge-base file deltas, exact path mode and content, ancestry and `git cherry` patch equivalence. Range-diff and source inspection were used where surrounding edits changed patch IDs. Full ahead counts can include history already published to a different origin branch. A touched path alone does not establish coverage or acceptance.

- `origin/main` at `2928f215c57390789fd8cc2a5a4d7f5e161c43e0`
- `origin/feat/pk-native-system-alignment` at `3a3d87538c562ffe964ea8f059e223885f0aaa32`
- `origin/feat/modeling-delivery-board` at `2d3e03f5e6fc91d1893178f19145aaf0c45c6570`

Each branch lists its pre-push-unpublished change paths, or the six stash paths for the stash entry. The target table gives full graph ahead count, merge-base file overlap (shared paths divided by archive delta paths), and overlap and exact tree entries among the focused paths. The stash merge commit and index parent are preserved as objects and do not get an ordinary single-parent patch-match score.

### cylinder-trim-baseline

`detached HEAD in temp_docs/topology-event-framework/cylinder-trim-baseline` at `00623c930fdda54e78cbd60ed03aac481d41947b`. The snapshot tightens two-distinct-coedge transfer checks and revises cylinder-trim oracle handling. The same script changed on all three targets and the snapshot patch is unmatched. Review the assertions against current native tracking before porting any of them.

| Snapshot path | Original status | Original mtime (UTC+08:00) |
|---|---|---|
| `scripts/ShortEdgeBlendOracle.cs` | modified | `2026-11-08T17:03:14.511885+08:00` |

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 1 | 1/1 | 1/1 | 0 | 0 |
| `feat/pk-native-system-alignment` | 1 | 1/1 | 1/1 | 0 | 0 |
| `feat/modeling-delivery-board` | 1 | 1/1 | 1/1 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `ff00f2dc` Archive qingyu2 worktree cylinder-trim-baseline

- `scripts/ShortEdgeBlendOracle.cs`

</details>

### feat-convex-plane-consumers

`refs/heads/feat/convex-plane-consumers` at `8ff78c1460ba873e0150b467773a20d054ac66ef`. All four near-contact SSI, thin-cell Boolean and validation patches match on all three targets.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 4 | 15/15 | 15/15 | 6 | 4 |
| `feat/pk-native-system-alignment` | 4 | 15/15 | 15/15 | 4 | 4 |
| `feat/modeling-delivery-board` | 4 | 15/15 | 15/15 | 6 | 4 |

<details>
<summary>Commit subjects and focused paths</summary>

- `8ff78c14` Record complete near-contact consumer regression results
- `3a311f2e` Verify near-contact SSI and solid Boolean event families against PK
- `a0817ac7` Resolve regular near-tangent spline-plane loops with stable constraints
- `22ff7845` Retry thin Boolean cells with certified interior witnesses and reduced plane cuts

- `docs/Near_Contact_Plane_Consumers.md`
- `docs/reviews/near-contact-plane-consumers-oracle.log`
- `docs/reviews/near-contact-plane-consumers-tests.log`
- `scripts/ConvexPlaneContactOracle.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/BSurfaceEvaluation.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/ParametricICurveEvaluation.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/SplinePlaneResidual.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/SurfaceIsoPlaneRoots.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/SurfacePlaneIntersection.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.GeneralIntersections.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBoolean.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularCellWitness.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetIntersections.cs`
- `tests/KernelTests/NearTangentPlaneCurveTests.cs`
- `tests/KernelTests/SplinePlaneResidualTests.cs`

</details>

### feat-modeling-performance

`refs/heads/feat/modeling-performance` at `95a546bfb656118fca772b2d94bf93a97dde83c6`. The spline-jet reuse patch matches on all targets. Range-diff pairs the command-owned cache and complete Boolean profiling commit 95a546bf with 3075169c on main and its descendants. The latter carries the same cache and profiling intent with changes to surrounding offset and cache contracts.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 2 | 17/17 | 17/17 | 2 | 1 |
| `feat/pk-native-system-alignment` | 2 | 17/17 | 17/17 | 1 | 1 |
| `feat/modeling-delivery-board` | 2 | 17/17 | 17/17 | 2 | 1 |

<details>
<summary>Commit subjects and focused paths</summary>

- `95a546bf` perf(modeling): reuse command-owned certified bounds and profile complete Booleans
- `35b23506` perf(geometry): reuse certified spline jets within rolling blend bounds

- `docs/Modeling_Performance.md`
- `docs/reviews/advanced-modeling/modeling-performance-command-cache.txt`
- `scripts/MixedCurvedBooleanOracle.cs`
- `scripts/ModelingPerformanceOracle.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendBounds.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendIntervalSupport.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/ParametricSurfaceIntersection.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/SurfaceIntersectionPatch.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/SurfaceIsoPlaneRoots.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/SurfacePlaneIntersection.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.BlendIntersections.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBoolean.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularSurfacePatches.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangementGeometry.cs`
- `src/ProjectGmKernel.Native/Runtime/ModelingPerformance.cs`
- `tests/KernelTests/ModelingPerformanceTests.cs`
- `tests/KernelTests/NestedBlendSplineCacheTests.cs`

</details>

### fix-plane-anchor-error-bound

`refs/heads/fix/plane-anchor-error-bound` at `68171b3c0449058baea59317b2d063ce1d7fdcb3`. The sole chord-error certificate patch matches on all targets. Native alignment contains 60fc2401.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 1 | 1/1 | 1/1 | 0 | 1 |
| `feat/pk-native-system-alignment` | 1 | 1/1 | 1/1 | 0 | 1 |
| `feat/modeling-delivery-board` | 1 | 1/1 | 1/1 | 0 | 1 |

<details>
<summary>Commit subjects and focused paths</summary>

- `68171b3c` Preserve chord error certificates through plane anchor refinement

- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.GeneralIntersections.cs`

</details>

### gm-operation-ledger

`detached HEAD in gm-operation-ledger` at `5d45dad0b92bd28276f88c1f2cb4fcf35deda6ef`. The snapshot adds declared API support checks, capture-error attribution and first-failure handling across five scripts. Board and native alignment changed some of the same files without a matching snapshot. Review against the current ledger and publishing validation before porting.

| Snapshot path | Original status | Original mtime (UTC+08:00) |
|---|---|---|
| `scripts/OperationAcceptanceLedger.cs` | modified | `2026-11-11T09:38:58.515001+08:00` |
| `scripts/RefreshWebProgress.cs` | modified | `2026-11-11T09:40:28.509421+08:00` |
| `scripts/ShortEdgeBlendOracle.cs` | modified | `2026-11-11T09:40:40.547342+08:00` |
| `scripts/WebProgressCapture.cs` | modified | `2026-11-11T09:39:44.282706+08:00` |
| `scripts/WebProgressDataValidation.cs` | modified | `2026-11-11T09:39:26.233822+08:00` |

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 5 | 0/21 | 0/5 | 0 | 0 |
| `feat/pk-native-system-alignment` | 5 | 4/21 | 2/5 | 0 | 0 |
| `feat/modeling-delivery-board` | 5 | 4/21 | 3/5 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `b3099c32` Archive qingyu2 worktree gm-operation-ledger

- `scripts/OperationAcceptanceLedger.cs`
- `scripts/RefreshWebProgress.cs`
- `scripts/ShortEdgeBlendOracle.cs`
- `scripts/WebProgressCapture.cs`
- `scripts/WebProgressDataValidation.cs`

</details>

### gm-opus-r1r2-review

`detached HEAD in gm-opus-r1r2-review` at `870f8d1b548dceb3d85c5c827e8cc7215f36f43c`. The detached commit preserves a bd7 capture-ownership and historical-compatibility review plus its artifact inspector. Its two paths are absent from all target deltas. The similarly named existing remote review at 4e8f0ce1 covers c301 R1/R2 certificates.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 8 | 0/28 | 0/2 | 0 | 0 |
| `feat/pk-native-system-alignment` | 8 | 4/28 | 0/2 | 0 | 0 |
| `feat/modeling-delivery-board` | 8 | 4/28 | 0/2 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `870f8d1b` docs(review): audit bd7 capture owners and historical compatibility

- `docs/reviews/advanced-modeling/operation-capture-bd7-evidence/InspectArtifacts.cs`
- `docs/reviews/advanced-modeling/operation-recording-capture-review-bd7a979.md`

</details>

### gm-private-env-verify

`refs/heads/feat/gm-private-env-verify in gm-private-env-verify` at `b98287b6d722f23d285cc0318311a7c95f0477bf`. The checkout hook, setup script and instructions are absent from the targets. This SHA also covers the clean detached gm-private-env-hooks worktree. The snapshot contains the committed setup code and docs. Ignored dependency payloads were outside Git status and were not published.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 1 | 0/3 | 0/3 | 0 | 0 |
| `feat/pk-native-system-alignment` | 1 | 0/3 | 0/3 | 0 | 0 |
| `feat/modeling-delivery-board` | 1 | 0/3 | 0/3 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `b98287b6` feat(orca): add repo setup hook for private schema/runtime prepare

- `docs/gm-private-env-setup.md`
- `orca.yaml`
- `scripts/gm-private-env-setup.sh`

</details>

### gm-project-overview-review

`refs/heads/review/project-overview-2bece5d in gm-project-overview-review` at `ed875cbc756ddaf891c097504377399282f35f7f`. The board contains 3968948b and edits to the two audit scripts. The archived script revisions and two 396 JSON receipts differ from the board and are useful evidence for that specific review. Review individual assertions if they apply to the current board.

| Snapshot path | Original status | Original mtime (UTC+08:00) |
|---|---|---|
| `scripts/AuditOverviewEvents.cs` | modified | `2026-11-12T12:06:32.130261+08:00` |
| `scripts/AuditProjectOverviewData.cs` | modified | `2026-11-12T12:04:54.608874+08:00` |
| `docs/reviews/web/receipts/396-overview-data-audit.json` | untracked | `2026-11-12T12:06:40.817207+08:00` |
| `docs/reviews/web/receipts/396-overview-events-audit.json` | untracked | `2026-11-12T12:07:10.271022+08:00` |

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 59 | 0/108 | 0/4 | 0 | 0 |
| `feat/pk-native-system-alignment` | 59 | 0/108 | 0/4 | 0 | 0 |
| `feat/modeling-delivery-board` | 3 | 4/12 | 2/4 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `121890ee` Archive qingyu2 worktree gm-project-overview-review

- `docs/reviews/web/receipts/396-overview-data-audit.json`
- `docs/reviews/web/receipts/396-overview-events-audit.json`
- `scripts/AuditOverviewEvents.cs`
- `scripts/AuditProjectOverviewData.cs`

</details>

### gm-strategy-audit

`detached HEAD in gm-strategy-audit` at `ec82b850dd58a4bf30fa89d6bbbbb54467ccf77a`. The archive has the frozen shared-plane Hermite and foot coverage replays, owner-association diagnostics and the ec82b850 independent review of the exit gap and live gate. Native alignment touches related files. Eighteen unpublished commits are shared with gm-topology-contract-sol.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 31 | 0/66 | 0/44 | 0 | 0 |
| `feat/pk-native-system-alignment` | 31 | 21/66 | 8/44 | 0 | 0 |
| `feat/modeling-delivery-board` | 31 | 0/66 | 0/44 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `ec82b850` docs: review local node use math with external exit gap and live gate scope
- `d15df915` record frozen local node and cyclic use diagnostic results
- `e4ff4754` prepare scoped node and cyclic use diagnostic without global claims
- `6383b696` record conditional frozen P S inverse and layered diagnostic controls
- `7c3b3faa` prepare owner continuation bound to reviewed187-operation evidence
- `870c7934` diagnose all compatible cells and retain unresolved owner associations
- `8a8432cd` freeze owner diagnostic inputs and loaded runtime identity boundary
- `a5ab85dd` record segmented finite domain and foot coverage with actual calls
- `ae39247e` add bounded remaining-range replay linked to prior frozen evidence
- `de05d028` record single frozen coverage replay and exact quota stop
- `3b0ec935` prepare read-only frozen coverage replay with explicit status output
- `92d7b741` combine generated interval residual before Hermite evaluation
- `ff4e6b63` diagnose shared-plane residual dependency on frozen payload
- `67f211cc` freeze bounded shared-plane candidate coverage checkpoint
- `ae3b7e24` fix generated inverse to hold source position constant
- `b973732f` add unpublished shared-plane Hermite map evaluation core
- `07d61737` bound one closed-chart candidate and reject unproved seam coverage
- `afe80705` diagnose disjoint certified roots at shared chart knot
- `8bd0c723` Audit exact native-root enclosure consumers and spatial error propagation

- `docs/reviews/advanced-modeling/node-use-d15-evidence-check.cs`
- `docs/reviews/advanced-modeling/topology-event-framework-chart-seam-gap.md`
- `docs/reviews/advanced-modeling/topology-event-framework-closed-producer-candidate.md`
- `docs/reviews/advanced-modeling/topology-event-framework-frozen-92d-coverage-checkpoint.md`
- `docs/reviews/advanced-modeling/topology-event-framework-frozen-92d-segmented-coverage.md`
- `docs/reviews/advanced-modeling/topology-event-framework-frozen-coverage-replay-entry.md`
- `docs/reviews/advanced-modeling/topology-event-framework-generated-owner-input-checkpoint.md`
- `docs/reviews/advanced-modeling/topology-event-framework-generated-owner-partial-enumeration.md`
- `docs/reviews/advanced-modeling/topology-event-framework-generated-residual-implementation.md`
- `docs/reviews/advanced-modeling/topology-event-framework-node-use-entry.md`
- `docs/reviews/advanced-modeling/topology-event-framework-node-use-independent-review-d15.md`
- `docs/reviews/advanced-modeling/topology-event-framework-node-use-result.md`
- `docs/reviews/advanced-modeling/topology-event-framework-owner-continuation-entry.md`
- `docs/reviews/advanced-modeling/topology-event-framework-owner-frozen-p-s-result.md`
- `docs/reviews/advanced-modeling/topology-event-framework-remaining-range-entry.md`
- `docs/reviews/advanced-modeling/topology-event-framework-shared-plane-bound-cost.md`
- `docs/reviews/advanced-modeling/topology-event-framework-shared-plane-candidate-checkpoint.md`
- `docs/reviews/advanced-modeling/topology-event-framework-shared-plane-core.md`
- `docs/reviews/advanced-modeling/topology-event-framework-shared-plane-fixed-x.md`
- `docs/reviews/advanced-modeling/topology-event-framework-station-caller-audit.md`
- `scripts/Directory.Build.props`
- `scripts/FiniteProjectionSnapshot.cs`
- `scripts/FiniteProjectionSnapshotCheck.cs`
- `scripts/GeneratedPlaneNodeUseDiagnostic.cs`
- `scripts/GeneratedPlaneNodeUseProof.cs`
- `scripts/GeneratedPlaneOwnerContinuation.cs`
- `scripts/GeneratedPlaneOwnerDiagnostic.cs`
- `scripts/GeneratedPlaneOwnerProof.cs`
- `scripts/RollingBooleanConsumerOracle.cs`
- `scripts/RollingChartTransitionExact.cs`
- `scripts/RollingClosedChartCandidate.cs`
- `scripts/RollingProjectionReplay.cs`
- `scripts/RollingSharedPlaneCandidate.cs`
- `scripts/SharedPlaneBoundCostProbe.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/GeneratedPlaneParameterMap.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/JointNestedBlendEvaluation.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendBounds.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendIntervalSupport.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendProgram.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/SpineParameterMap.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NativeCutLocator.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedBlend.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SupportCertificate.cs`
- `tests/KernelTests/SharedPlaneGeneratedMapTests.cs`

</details>

### gm-topology-contract-sol

`detached HEAD in gm-topology-contract-sol` at `704bcaf73145e577aaa56556f2252b3e6af1b748`. The unique tip 704bcaf7 previews command-scoped live root and finite-use identity. Native alignment touches 11 related paths and has no matching focused patch. Review the live identity experiment with its frozen proof limits and the companion strategy audit.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 31 | 0/70 | 0/50 | 0 | 0 |
| `feat/pk-native-system-alignment` | 31 | 22/70 | 11/50 | 0 | 0 |
| `feat/modeling-delivery-board` | 31 | 0/70 | 0/50 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `704bcaf7` add command scoped live root and finite use identity preview
- `d15df915` record frozen local node and cyclic use diagnostic results
- `e4ff4754` prepare scoped node and cyclic use diagnostic without global claims
- `6383b696` record conditional frozen P S inverse and layered diagnostic controls
- `7c3b3faa` prepare owner continuation bound to reviewed187-operation evidence
- `870c7934` diagnose all compatible cells and retain unresolved owner associations
- `8a8432cd` freeze owner diagnostic inputs and loaded runtime identity boundary
- `a5ab85dd` record segmented finite domain and foot coverage with actual calls
- `ae39247e` add bounded remaining-range replay linked to prior frozen evidence
- `de05d028` record single frozen coverage replay and exact quota stop
- `3b0ec935` prepare read-only frozen coverage replay with explicit status output
- `92d7b741` combine generated interval residual before Hermite evaluation
- `ff4e6b63` diagnose shared-plane residual dependency on frozen payload
- `67f211cc` freeze bounded shared-plane candidate coverage checkpoint
- `ae3b7e24` fix generated inverse to hold source position constant
- `b973732f` add unpublished shared-plane Hermite map evaluation core
- `07d61737` bound one closed-chart candidate and reject unproved seam coverage
- `afe80705` diagnose disjoint certified roots at shared chart knot
- `8bd0c723` Audit exact native-root enclosure consumers and spatial error propagation

- `docs/reviews/advanced-modeling/topology-event-framework-chart-seam-gap.md`
- `docs/reviews/advanced-modeling/topology-event-framework-closed-producer-candidate.md`
- `docs/reviews/advanced-modeling/topology-event-framework-frozen-92d-coverage-checkpoint.md`
- `docs/reviews/advanced-modeling/topology-event-framework-frozen-92d-segmented-coverage.md`
- `docs/reviews/advanced-modeling/topology-event-framework-frozen-coverage-replay-entry.md`
- `docs/reviews/advanced-modeling/topology-event-framework-generated-owner-input-checkpoint.md`
- `docs/reviews/advanced-modeling/topology-event-framework-generated-owner-partial-enumeration.md`
- `docs/reviews/advanced-modeling/topology-event-framework-generated-residual-implementation.md`
- `docs/reviews/advanced-modeling/topology-event-framework-live-owner-preview.md`
- `docs/reviews/advanced-modeling/topology-event-framework-node-use-entry.md`
- `docs/reviews/advanced-modeling/topology-event-framework-node-use-result.md`
- `docs/reviews/advanced-modeling/topology-event-framework-owner-continuation-entry.md`
- `docs/reviews/advanced-modeling/topology-event-framework-owner-frozen-p-s-result.md`
- `docs/reviews/advanced-modeling/topology-event-framework-remaining-range-entry.md`
- `docs/reviews/advanced-modeling/topology-event-framework-shared-plane-bound-cost.md`
- `docs/reviews/advanced-modeling/topology-event-framework-shared-plane-candidate-checkpoint.md`
- `docs/reviews/advanced-modeling/topology-event-framework-shared-plane-core.md`
- `docs/reviews/advanced-modeling/topology-event-framework-shared-plane-fixed-x.md`
- `docs/reviews/advanced-modeling/topology-event-framework-station-caller-audit.md`
- `scripts/Directory.Build.props`
- `scripts/FiniteProjectionSnapshot.cs`
- `scripts/FiniteProjectionSnapshotCheck.cs`
- `scripts/GeneratedCarrierOwnerPreviewCheck.cs`
- `scripts/GeneratedPlaneNodeUseDiagnostic.cs`
- `scripts/GeneratedPlaneNodeUseProof.cs`
- `scripts/GeneratedPlaneOwnerContinuation.cs`
- `scripts/GeneratedPlaneOwnerDiagnostic.cs`
- `scripts/GeneratedPlaneOwnerProof.cs`
- `scripts/RollingBooleanConsumerOracle.cs`
- `scripts/RollingChartTransitionExact.cs`
- `scripts/RollingClosedChartCandidate.cs`
- `scripts/RollingProjectionReplay.cs`
- `scripts/RollingSharedPlaneCandidate.cs`
- `scripts/SharedPlaneBoundCostProbe.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/GeneratedPlaneParameterMap.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/JointNestedBlendEvaluation.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendBounds.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendIntervalSupport.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendProgram.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/SpineParameterMap.cs`
- `src/ProjectGmKernel.Native/Runtime/ApiDispatch.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.GeneratedCarrierOwner.TestHooks.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.GeneratedCarrierOwner.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NativeCutLocator.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedBlend.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedBlendCompilation.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SupportCertificate.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelTypes.cs`
- `tests/KernelTests/SharedPlaneGeneratedMapTests.cs`

</details>

### gm-topology-fix

`refs/heads/fix/topology-event-framework in gm-topology-fix` at `a1e45006c08491db85f4ef87ced6d236342b15e6`. Native alignment changes branch certification in 2922ff52 using compact certificates and a dedicated test suite. The archived NestedBranchCoverageTests.cs is absent there. Review its negative cases for possible test coverage gaps against the replacement implementation.

| Snapshot path | Original status | Original mtime (UTC+08:00) |
|---|---|---|
| `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedCurveArc.cs` | modified | `2026-11-11T02:15:08.764639+08:00` |
| `tests/KernelTests/NestedBranchCoverageTests.cs` | untracked | `2026-11-11T02:16:56.391951+08:00` |

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 1 | 0/2 | 0/2 | 0 | 0 |
| `feat/pk-native-system-alignment` | 1 | 1/2 | 1/2 | 0 | 0 |
| `feat/modeling-delivery-board` | 1 | 0/2 | 0/2 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `04e0c181` Archive qingyu2 worktree gm-topology-fix

- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedCurveArc.cs`
- `tests/KernelTests/NestedBranchCoverageTests.cs`

</details>

### gm-topology-opus

`refs/heads/fix/topology-event-framework-opus in gm-topology-opus` at `90f4d7840b4d3d8219ba29d1845ccbaff3386f5a`. The dirty snapshot probes the equal-cylinder spine-frame rule and a single point insertion in sheet arrangement, with diagnostic toggles and a rolling-network case. Native alignment touches all three files. Preserve this for diagnosis and review individual assertions separately from the temporary instrumentation.

| Snapshot path | Original status | Original mtime (UTC+08:00) |
|---|---|---|
| `src/ProjectGmKernel.Native/Runtime/KernelRuntime.AnalyticRollingCandidate.cs` | modified | `2026-11-11T07:20:58.816637+08:00` |
| `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs` | modified | `2026-11-11T07:27:03.365695+08:00` |
| `tests/KernelTests/RollingNetworkTests.cs` | modified | `2026-11-11T07:27:03.365867+08:00` |

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 5 | 0/14 | 0/3 | 0 | 0 |
| `feat/pk-native-system-alignment` | 5 | 8/14 | 3/3 | 0 | 0 |
| `feat/modeling-delivery-board` | 5 | 0/14 | 0/3 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `249c73aa` Archive qingyu2 worktree gm-topology-opus

- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.AnalyticRollingCandidate.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs`
- `tests/KernelTests/RollingNetworkTests.cs`

</details>

### gm-topology-r3-gemini

`detached HEAD in gm-topology-r3-gemini` at `ec39359824a5def170dc8c4f8d26b07f1cf934d4`. The four original commits and dirty short-edge probe investigate one-ULP stationary endpoint drift, quadrant-exact evaluation and spine-domain mapping. Native alignment has its own stationary-endpoint and zero-width routing changes. Review the observed failure and test separately before considering implementation changes.

| Snapshot path | Original status | Original mtime (UTC+08:00) |
|---|---|---|
| `tests/KernelTests/RollingNetworkTests.cs` | modified | `2026-11-11T09:26:42.071745+08:00` |

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 10 | 0/18 | 0/6 | 0 | 0 |
| `feat/pk-native-system-alignment` | 10 | 8/18 | 2/6 | 0 | 0 |
| `feat/modeling-delivery-board` | 10 | 0/18 | 0/6 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `e7278a1d` Archive qingyu2 worktree gm-topology-r3-gemini
- `ec393598` feat(geometry): resolve stationary short-end 1-ULP drift via quadrant-exact evaluation and map spine parameter domain
- `50f5a0e6` docs: align regression call paths, 1-ulp sine residual at pi, and separate line 234 contract defect
- `c7cf3d48` docs(review): record 1-ULP frame basis inversion as unified root cause of 3 regressions
- `5703eaed` docs(review): expand R3 regression analysis with 90f4d78 baseline comparison and 3-failure audit

- `docs/reviews/advanced-modeling/topology-event-framework-r3-candidate.md`
- `src/ProjectGmKernel.Native/Computation/Numerics/TaylorJet.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/CurveEvaluation.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/EvaluationMath.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.FiniteIntersectionEvents.cs`
- `tests/KernelTests/RollingNetworkTests.cs`

</details>

### gm-topology-review

`detached HEAD in gm-topology-review` at `a3e9a489d17d374bb756fe65e6efb5407f1f896b`. The strict acceptance review of a1e45006 is unique to the detached commit. Its evidence applies to the pinned revision.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 1 | 0/1 | 0/1 | 0 | 0 |
| `feat/pk-native-system-alignment` | 1 | 0/1 | 0/1 | 0 | 0 |
| `feat/modeling-delivery-board` | 1 | 0/1 | 0/1 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `a3e9a489` Review topology framework a1e4500 against strict independent gates

- `docs/reviews/advanced-modeling/topology-event-framework-independent-review-a1e4500.md`

</details>

### gm-web-real-uv-probe

`refs/heads/feat/web-inspection-reviewed-integration in gm-web-real-uv` at `ff5fecf913a5f86340ecb2399b303b55cbee124e`. The untracked Playwright probe opens run history and reports option contents from a local board preview. Its path is absent from the three targets. It captures a narrow UI check and has machine-specific executable and preview assumptions.

| Snapshot path | Original status | Original mtime (UTC+08:00) |
|---|---|---|
| `web/probe-overview.cjs` | untracked | `2026-11-12T09:12:35.363915+08:00` |

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 29 | 0/75 | 0/1 | 0 | 0 |
| `feat/pk-native-system-alignment` | 29 | 0/75 | 0/1 | 0 | 0 |
| `feat/modeling-delivery-board` | 1 | 0/1 | 0/1 | 0 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `3f1947b8` Archive qingyu2 worktree gm-web-real-uv

- `web/probe-overview.cjs`

</details>

### project_gm_kernel-wt-blend-corners

`refs/heads/feat/blend-corners in ../project_gm_kernel-wt-blend-corners` at `39701be230c7359da9dee793033f1eba6cbbb2c0`. All 14 trivalent corner, carrier, continuation and lifecycle patches match on the three targets, including the evidence commit.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 14 | 44/44 | 44/44 | 15 | 14 |
| `feat/pk-native-system-alignment` | 14 | 44/44 | 44/44 | 12 | 14 |
| `feat/modeling-delivery-board` | 14 | 44/44 | 44/44 | 15 | 14 |

<details>
<summary>Commit subjects and focused paths</summary>

- `39701be2` Preserve cap-growth proof review and unaccepted extended lifecycle mass diagnostics
- `5c0f1f0f` Certify moving rolling-ball feet globally on C1 spline natural domains
- `5591a6b2` Verify copied and transformed solid corner lifecycles against independent PK
- `440e5644` Assemble certified band-extinction events and preserve ordered spherical section carriers
- `29479e23` Retain pending blend definition order through copy and public fix dispatch
- `38b8737d` Preserve selected curve carriers in cylindrical corner bands and continued cuts
- `0c295838` Wire certified trivalent corner plans into public fix_blends dispatch
- `ed129bb2` Assemble certified trivalent equal-radius solid corners in one topology plan
- `be725b92` Keep affine contact chart endpoint seeds inside their certified station bracket
- `80734476` Preserve joint spline contact coordinates outside natural knot domains
- `9c41b9db` Certify signed Bezier offset patches for shared three-support roots
- `deac2f73` perf(geometry): reuse certified spline jets within rolling blend bounds
- `bbcce8ad` Certify rolling continuation through implicit linear spline extensions
- `84e6bb30` Support certified spherical finite domains across native seams and poles

- `docs/Finite_Rolling_Continuation.md`
- `docs/Rolling_Ball_Reach.md`
- `docs/Spherical_Finite_Domains.md`
- `docs/Trivalent_Corner_Blends.md`
- `docs/Trivalent_Corner_Consumer_Review.md`
- `scripts/SphericalFaceDomainOracle.cs`
- `scripts/TrivalentBlendCornerOracle.cs`
- `scripts/TrivalentCornerMassDiagnostic.cs`
- `src/ProjectGmKernel.Native/Geometry/Bounds/OffsetBezierBounds.cs`
- `src/ProjectGmKernel.Native/Geometry/Bounds/RollingBallReach.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/JointNestedBlendContactParameters.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendBounds.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/NestedBlendIntervalSupport.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/SurfaceIntersectionPatch.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.BlendContactCurve.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.Copy.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.GeneralSheetPartition.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.Imprint.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.Blend.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCornerBrep.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCornerEvents.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCornerGeometry.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCornerValidation.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCorners.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedBlendConstruction.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBoundary.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularClassification.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularSurfacePatches.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RollingBlendContinuation.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangementGeometry.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangementLoops.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SphericalFaceDomain.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelTypes.cs`
- `src/ProjectGmKernel.Native/Runtime/TopologyRecords.cs`
- `tests/KernelTests/BlendContactEndpointTests.cs`
- `tests/KernelTests/BlendMarkOrderTests.cs`
- `tests/KernelTests/LocalOperationTests.cs`
- `tests/KernelTests/NestedBlendSplineCacheTests.cs`
- `tests/KernelTests/OffsetCornerRootTests.cs`
- `tests/KernelTests/RollingBallReachTests.cs`
- `tests/KernelTests/RollingBlendContinuationTests.cs`
- `tests/KernelTests/SphericalFaceDomainTests.cs`
- `tests/KernelTests/TrivalentSolidBlendTests.cs`

</details>

### project_gm_kernel-wt-contact-consumers

`refs/heads/fix/near-parallel-icurve-plane-fallback in ../project_gm_kernel-wt-contact-consumers` at `5f5d9659e5d75cac668514c2161bf4a9436a3362`. Both the finite ICurve fallback and its support-chain regression evidence match on the three targets.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 2 | 5/5 | 5/5 | 4 | 2 |
| `feat/pk-native-system-alignment` | 2 | 5/5 | 5/5 | 4 | 2 |
| `feat/modeling-delivery-board` | 2 | 5/5 | 5/5 | 4 | 2 |

<details>
<summary>Commit subjects and focused paths</summary>

- `5f5d9659` Record full support-chain regressions after finite plane isolation fallback
- `efe4c4ea` Fallback finite ICurve plane isolation when infinite plane reduction is ill-conditioned

- `docs/Near_Contact_Plane_Consumers.md`
- `docs/Smooth_Support_Chain_Acceptance.md`
- `docs/reviews/advanced-modeling/support-chain-finite-fallback-validation.txt`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetIntersections.cs`
- `tests/KernelTests/GeneralSheetPartitionTests.cs`

</details>

### project_gm_kernel-wt-intersection-events

`refs/heads/feat/intersection-events in ../project_gm_kernel-wt-intersection-events` at `526343a3be5bab7164176ba75081b0358072d49b`. Nine patches match exactly by patch equivalence. Range-diff pairs the remaining finite-plane separation, coincident domain and vertex-loop changes with 6147f321, 4a9c8ed8 and 65d88824. All three counterparts are ancestors of each audit target.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 12 | 48/48 | 48/48 | 23 | 9 |
| `feat/pk-native-system-alignment` | 12 | 48/48 | 48/48 | 18 | 9 |
| `feat/modeling-delivery-board` | 12 | 48/48 | 48/48 | 23 | 9 |

<details>
<summary>Commit subjects and focused paths</summary>

- `526343a3` Verify finite cylinder extents against independent Parasolid geometry
- `bbd1feb7` Certify finite cylinder face extents from complete boundary projections
- `b05021fc` Evaluate rational spherical boundaries with complete curve jets
- `3adac9c7` Complete different-trim coincident Boolean overlays with PK38 imprint precision
- `932775f5` Prove affine NURBS maps without endpoint cancellation
- `a4e0184c` Consume isolated surface contacts as finite solid vertex loops
- `a5782882` feat(intersection): retain certified convex plane contact preimages for solid consumers
- `10f40448` Support coincident finite surface domains in regular solid Booleans
- `7874e8e2` Prove finite planar face separation before infinite support intersection
- `93ded8c2` Preserve joint spline contact coordinates outside natural knot domains
- `fba87183` Certify rolling continuation through implicit linear spline extensions
- `0cf5bb10` Support certified spherical finite domains across native seams and poles

- `docs/Coincident_Finite_Domain_Boolean.md`
- `docs/Cylindrical_Finite_Extents.md`
- `docs/Finite_Rolling_Continuation.md`
- `docs/Intersection_Point_Contact_Consumers.md`
- `docs/Spherical_Finite_Domains.md`
- `scripts/CylindricalFaceExtentOracle.cs`
- `scripts/ExteriorContactBooleanOracle.cs`
- `scripts/RegularCurvedBooleanOracle.cs`
- `scripts/SphericalFaceDomainOracle.cs`
- `src/ProjectGmKernel.Native/Geometry/Evaluation/JointNestedBlendContactParameters.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/ConvexPlaneContacts.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/SurfacePairRelation.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.AffineCurveRelations.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.AffineSurfaceRelations.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.BlendContactCurve.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.ContactSupportCuts.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.CurvedSheetPartition.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.CylindricalFaceExtent.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.FiniteNurbsPlaneSeparation.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.FinitePlaneSeparation.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.GeneralSheetPartition.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.Imprint.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.Intersections.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.NestedBlendConstruction.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBoolean.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanBuild.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanMerge.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBoundary.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularClassification.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularCurveIntersections.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularCurvePairRelations.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularPointContacts.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularSurfacePatches.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RollingBlendContinuation.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangementGeometry.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangementLoops.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetIntersections.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SphericalFaceDomain.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SurfacePairRelations.cs`
- `tests/KernelTests/ContactBooleanConsumerTests.cs`
- `tests/KernelTests/ContactSupportCutTests.cs`
- `tests/KernelTests/CylindricalFaceExtentTests.cs`
- `tests/KernelTests/FinitePlaneSeparationTests.cs`
- `tests/KernelTests/IntersectionEventBooleanTests.cs`
- `tests/KernelTests/RollingBlendContinuationTests.cs`
- `tests/KernelTests/SphericalFaceDomainTests.cs`

</details>

### project_gm_kernel-wt-mixed-analytic

`refs/heads/feat/mixed-analytic-domain in ../project_gm_kernel-wt-mixed-analytic` at `22947514dfef97a8f3beacd82ba97088791447d1`. All three finite cylinder domain, winding rejection and validation commits match across the three targets.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 3 | 11/11 | 11/11 | 2 | 3 |
| `feat/pk-native-system-alignment` | 3 | 11/11 | 11/11 | 1 | 3 |
| `feat/modeling-delivery-board` | 3 | 11/11 | 11/11 | 2 | 3 |

<details>
<summary>Commit subjects and focused paths</summary>

- `22947514` Record full mixed analytic domain validation
- `484c2fea` Reject unresolved cylindrical winding events conservatively
- `904f1ae7` Support finite cylinder domains in common curved Boolean pipeline

- `docs/Mixed_Analytic_Face_Domains.md`
- `scripts/MixedAnalyticBooleanOracle.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.AnalyticFaceDomain.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBooleanCuts.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularBoundary.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.RegularClassification.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangement.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangementGeometry.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetArrangementLoops.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.SheetIntersections.cs`
- `tests/KernelTests/MixedAnalyticBooleanTests.cs`

</details>

### project_gm_kernel-wt-mixed-plane-ssi

`refs/heads/feat/mixed-plane-ssi in ../project_gm_kernel-wt-mixed-plane-ssi` at `afed15456d2dc0e633a0e9de84355fe3012029ba`. All four scalar graph, budget, bounds and isolated-contact patches match across the three targets.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 4 | 5/5 | 5/5 | 3 | 4 |
| `feat/pk-native-system-alignment` | 4 | 5/5 | 5/5 | 1 | 4 |
| `feat/modeling-delivery-board` | 4 | 5/5 | 5/5 | 3 | 4 |

<details>
<summary>Commit subjects and focused paths</summary>

- `afed1545` fix(geometry): validate isolated plane contacts after chart graph assembly
- `ac39163c` perf(geometry): reuse certified Bezier nets and homogeneous first bounds
- `84c799f9` fix(geometry): share planar intersection budgets and reject isolated graph contacts
- `d0f46f0d` feat(geometry): isolate regular surface-plane intersections as scalar graphs

- `src/ProjectGmKernel.Native/Geometry/Bounds/BezierSurfaceBounds.cs`
- `src/ProjectGmKernel.Native/Geometry/Intersection/SurfacePlaneIntersection.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.BlendIntersections.cs`
- `tests/KernelTests/BezierSurfaceBoundsOptimizationTests.cs`
- `tests/KernelTests/SurfacePlaneIntersectionTests.cs`

</details>

### project_gm_kernel-wt-modeling-performance

`refs/heads/feat/modeling-chain-performance in ../project_gm_kernel-wt-modeling-performance` at `932176a0d9c90816c8a5ba0d661e4e2af763cadd`. The smooth blend chain and Boolean cache evidence patch matches across all targets. Main counterpart is 7f36aedc.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 1 | 3/3 | 3/3 | 1 | 1 |
| `feat/pk-native-system-alignment` | 1 | 3/3 | 3/3 | 1 | 1 |
| `feat/modeling-delivery-board` | 1 | 3/3 | 3/3 | 1 | 1 |

<details>
<summary>Commit subjects and focused paths</summary>

- `932176a0` docs(performance): verify smooth blend chain reload and Boolean cache gains

- `docs/Modeling_Performance.md`
- `docs/reviews/advanced-modeling/chain-performance-instrumentation.patch`
- `docs/reviews/advanced-modeling/modeling-performance-chain-cache.txt`

</details>

### project_gm_kernel-wt-support-chain

`refs/heads/feat/blend-support-chain in ../project_gm_kernel-wt-support-chain` at `a33172757675f4619248dcd52a094cdb765f1b1f`. Support seam fillet transport and its oracle, fixture and tests match across all targets. Main counterpart is 0890f436.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 1 | 8/8 | 8/8 | 3 | 1 |
| `feat/pk-native-system-alignment` | 1 | 8/8 | 8/8 | 3 | 1 |
| `feat/modeling-delivery-board` | 1 | 8/8 | 8/8 | 3 | 1 |

<details>
<summary>Commit subjects and focused paths</summary>

- `a3317275` feat(modeling): transport smooth fillet chains across real support-face seams

- `docs/Smooth_Support_Chain_Acceptance.md`
- `docs/reviews/advanced-modeling/smooth-support-chain-validation.txt`
- `scripts/SupportBlendChainOracle.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendChain.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendSupportChain.cs`
- `tests/KernelTests/BlendSupportChainTests.cs`
- `tests/KernelTests/Fixtures/smooth-support-chain.x_t`
- `tests/KernelTests/KernelTests.csproj`

</details>

### project_gm_kernel-wt-xt-range

`refs/heads/fix/xt-edge-ranges in ../project_gm_kernel-wt-xt-range` at `4521bfc16bda99eb28d24ad047f7f5c79690fa49`. Finite spline range recovery in B-rep receive and its regression patch match across all targets.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 1 | 4/4 | 4/4 | 0 | 1 |
| `feat/pk-native-system-alignment` | 1 | 4/4 | 4/4 | 0 | 1 |
| `feat/modeling-delivery-board` | 1 | 4/4 | 4/4 | 0 | 1 |

<details>
<summary>Commit subjects and focused paths</summary>

- `4521bfc1` fix(xt): recover finite spline edge intervals on B-rep receive

- `docs/Regular_Curved_Boolean_Operations.md`
- `scripts/RegularCurvedBooleanOracle.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.XtBrep.cs`
- `tests/KernelTests/RegularCurvedBooleanTests.cs`

</details>

### stash-blend-corners

`stash@{0}` at `a95e5effe851b9b7b8174b4e16a1b739437229b4`. Main commit 27814b89 implements the same band-extinction intent and carries a stricter interval-based event file and broader oracle checks. This commit is an ancestor of all targets. The original stash preserves a distinct intermediate worktree, index and untracked precursor for provenance.

The original `stash@{0}` is `a95e5effe851b9b7b8174b4e16a1b739437229b4`. Its base, index, and untracked parents are `0c295838e1268ba6c3e21df3ae6092d6e1e888e9`, `2967bc485773223a9aaeb8bed45538e09cf6d14e`, and `0290a540dab9350eb998ad26a5a39a2656fff7f7`. The untracked parent stores `KernelRuntime.LocalOperations.BlendCornerEvents.cs` and the stash worktree commit retains the five tracked changes. The original stash entry remains in place.

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 11 | 33/33 | 6/6 | 0 | 8 |
| `feat/pk-native-system-alignment` | 11 | 33/33 | 6/6 | 0 | 8 |
| `feat/modeling-delivery-board` | 11 | 33/33 | 6/6 | 0 | 8 |

<details>
<summary>Commit subjects and focused paths</summary>

- `0290a540` untracked files on feat/blend-corners: 0c29583 Wire certified trivalent corner plans into public fix_blends dispatch
- `2967bc48` index on feat/blend-corners: 0c29583 Wire certified trivalent corner plans into public fix_blends dispatch
- `a95e5eff` On feat/blend-corners: corner-zero-event-integration
- `0c295838` Wire certified trivalent corner plans into public fix_blends dispatch
- `ed129bb2` Assemble certified trivalent equal-radius solid corners in one topology plan
- `be725b92` Keep affine contact chart endpoint seeds inside their certified station bracket
- `80734476` Preserve joint spline contact coordinates outside natural knot domains
- `9c41b9db` Certify signed Bezier offset patches for shared three-support roots
- `deac2f73` perf(geometry): reuse certified spline jets within rolling blend bounds
- `bbcce8ad` Certify rolling continuation through implicit linear spline extensions
- `84e6bb30` Support certified spherical finite domains across native seams and poles

- `scripts/TrivalentBlendCornerOracle.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCornerBrep.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCornerEvents.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCornerValidation.cs`
- `src/ProjectGmKernel.Native/Runtime/KernelRuntime.LocalOperations.BlendCorners.cs`
- `tests/KernelTests/TrivalentSolidBlendTests.cs`

</details>

### uv-1eb-source-consumer

`detached HEAD in temp_docs/uv-1eb-source` at `1eb9308bc400aa7b4cfac44222fc9ec66738a4fb`. The previously untracked cold/warm UV provenance counterexample script is byte-identical to the file on the board at df64688f. Main and native alignment lack this path.

| Snapshot path | Original status | Original mtime (UTC+08:00) |
|---|---|---|
| `scripts/ReviewWebRealUvF3Consumer.cs` | untracked | `2026-11-11T15:04:41.522670+08:00` |

| Target | Ahead | Net file overlap | Focused paths touched on target | Exact focused entries | Focused patch matches |
|---|---:|---:|---:|---:|---:|
| `main` | 14 | 0/32 | 0/1 | 0 | 0 |
| `feat/pk-native-system-alignment` | 14 | 0/32 | 0/1 | 0 | 0 |
| `feat/modeling-delivery-board` | 1 | 1/1 | 1/1 | 1 | 0 |

<details>
<summary>Commit subjects and focused paths</summary>

- `6ccbae46` Archive qingyu2 worktree uv-1eb-source

- `scripts/ReviewWebRealUvF3Consumer.cs`

</details>
