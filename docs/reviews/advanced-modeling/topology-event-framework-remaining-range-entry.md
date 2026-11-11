# Remaining-range replay entry and evidence linkage

After the recorded fixed92d 1024-query stop, the coordinator explicitly
authorized at most2048 additional queries for **cells17–38 only**, retaining
depth8 and the same mathematical gates. This gives a3072 ceiling for the
current fixed92d two-segment stage, not an automatic budget increase or a
geometry/precision change. The historical pre92d failure remains separate.

The diagnostic script now accepts first/last-cell plus a prior-log path and
expected hash. It verifies that both evidence segments reference exactly the
same frozen payload. The prior SHA is
`743a04bf3e13592e118dce3c4549fee792636af0524a8791ea937cace4a4e394`;
the payload SHA remains
`5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26`.
The same ordered node keys/native T values, support generations176/1 and515/2,
candidate generation1, and finite Terminator/Terminator child are printed
as the evidence linkage. Native source remains fixed92d tree
`93e64aa744d1532fed895cf478aa40b734590d16`, checked separately before execution.

The remaining-range mode does not redo finite/foot checks for0–16 or the
already completed39 transition checks. It obtains endpoint witnesses only
for the new range; its final cyclic boundary witness is taken at the end of
cell38, not by rerunning cell0's finite interval. The prior exact shared-node
and cyclic branch evidence stays explicitly inherited under the same
source/program identity. Old CELL_STATUS values are not copied into new
Success records: outside-range cells print NotRunInThisSegment and prior
transition evidence is labeled PriorEvidenceNotRerun. The new finite-domain
and finite-foot checks must succeed independently for each requested cell.

Range inspection has run **exit0 with zero joint/proof queries**, log
`temp_docs/contract-sol/shared-plane-range-inspect.log`. It verifies input and
prior-log hashes, complete ordered node identity and finite child branch;
it is not new mathematical coverage. No candidate is prepared or rewritten.

The authorized remaining-range command is prepared below; it has **not yet
executed in this entry checkpoint**:

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/RollingSharedPlaneCandidate.cs --no-cache -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- --replay \
  temp_docs/contract-sol/shared-plane-candidate-once.bin \
  5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26 \
  --first-cell=17 --last-cell=38 \
  --prior-log=temp_docs/contract-sol/shared-plane-frozen-92d-replay.log \
  --prior-sha256=743a04bf3e13592e118dce3c4549fee792636af0524a8791ea937cace4a4e394
```

Current and cumulative calls are reported separately. Any actual bound,
regularity, branch, foot or quota failure stops this range; no retry or new
budget is implicit. Owner remains Unproven everywhere. Even a successful
two-segment finite/foot result would not authorize publication, export, PK,
Boolean,901 or final acceptance.
