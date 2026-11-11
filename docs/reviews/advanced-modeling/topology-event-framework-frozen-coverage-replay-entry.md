# Frozen coverage replay entry, prepared but not launched

The generated residual implementation is fixed at `92d7b74` for independent
review. This script-only preparation adds a read-only replay entry; no new
production code or coefficient changes are included.

`RollingSharedPlaneCandidate.cs --inspect/--replay` reads an existing v2 file
with a required expected SHA-256. It validates version, array sizes/counts,
provenance boundaries, generated kind, finite T limits and prepared node
records. Neither mode enters the original candidate-construction/writer
path. The expected hash is a command argument, not a case-specific production
route or a rewritten baseline.

`--inspect` was force-built and run successfully, **exit0**, log
`temp_docs/contract-sol/shared-plane-replay-inspect-final.log`. It prints:

```text
REPLAY_INPUT sha256=5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26 expected_match=True kind=SharedPlaneGenerated nodes=40 candidate_preparation=False finite=[0,2.653063227875798] candidate_generation=1 provenance_sha256=8f21bb3a5136f1829dfcfd438beee8b34b15839b48b9d72b0f0408e06043ff2b
INSPECT_ONLY joint_bound_queries=0 proof_queries=0 candidate_bytes_unchanged=True
```

The shared qualification routine retains the same strict contraction,
endpoint-root requirements, nonzero-N, positive `-gT`, finite nonperiodic child
and unique finite-foot gates. The regularity check now queries the common
generated Interval residual for partial-T, with fixed XYZ derivatives zero,
instead of separately subtracting N/d bounds; it is the same real strict
inequality and uses the implementation awaiting review. Normal bounds and
all thresholds remain unchanged.

Replay records every cell's transition/finite/foot state, including partial
and NotRun results. A budget stop includes the current cell and interval;
depth failures include N-norm/gT/child bounds, and foot stops include the
child window. These are logging additions, not weaker proof conditions.

The limit remains **1024 proof queries / depth8**. The original preparation's
78 root/UV queries are not repeated or silently counted as new calls. For
comparison, the original failed total1024 comprised those78 preparation
queries plus946 coverage queries. A replay must report its actual calls on
that basis; neither the omitted preparation nor local model width ratios may
be advertised as measured whole-process speedup.

The prepared coverage command is below. **It has not been executed in this
checkpoint**; the coordinator requires fixed-patch acceptance and an explicit
single-pass authorization first:

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/RollingSharedPlaneCandidate.cs --no-cache -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- --replay \
  temp_docs/contract-sol/shared-plane-candidate-once.bin \
  5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26
```

The routine retains its conservative exit1/overall CoverageUnproven while
consumer inverse/identity/owner integration is pending, even if every
mathematical cell check completes. Per-cell counts and stop reasons determine
the local proof result; exit1 must not hide which gate remains open. No P/S,
PK, Boolean or901 result is implied by inspection or this prepared command.
