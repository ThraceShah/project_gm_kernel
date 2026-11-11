# Fixed-X inverse and prepared-range repair

The independent probe of `b973732` found a real inverse-contract violation:
for `N=(1,T,0)`, `d=T+T³`, and fixed `X=.265625`, the true root is T=.25.
Changing only the carried source X derivative to `1e100` changed the reported
successful enclosure to approximately .5, excluding .25. This was not an
acceptable native inverse or a candidate-coverage certificate.

`GeneratedPlaneParameterMap.Inverse` now reconstructs a constant XYZ box from
the input values and differentiates only target T. Source derivative fields
cannot enter `g_T`. `SpineParameterMap.Prepare` additionally validates offset,
count and segment boundaries before indexing, with subtraction-based extent
checks that do not overflow. Negative/overflowing ranges return InvalidInput.
No candidate node, coefficient, geometry, tolerance or proof budget changed.

The six `SharedPlaneGeneratedMapTests` pass, exit0, including a derivative
pollution regression and negative/overflowing range controls:

```sh
MSBUILDDISABLENODEREUSE=1 dotnet test tests/KernelTests -c Release \
  --filter FullyQualifiedName~SharedPlaneGeneratedMapTests \
  -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true
```

Raw log: `temp_docs/contract-sol/shared-plane-fixed-x-tests.log`. Own testhost
processes exited; no global process cleanup or AOT/PK/Boolean run occurred.

The original reviewer `BoundaryProbe.cs` and its reference-only props were
copied unchanged into `temp_docs/contract-sol/fixed-x-probe/`. Source hash is
`d50ef627813df20272aab11e6b299f4ee4eee946555c92d13529277d50b2caa9`.
It references this tree's freshly tested DLLs; it does not rebuild another
worktree or alter probe inputs:

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run temp_docs/contract-sol/fixed-x-probe/BoundaryProbe.cs -c Release \
  -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GmInProcessLinkTasks=true
```

Actual exit0; raw log
`temp_docs/contract-sol/shared-plane-fixed-x-original-probe.log`:

```text
BASE inverse=Success root=[0.25,0.25] trueRoot=.25
FIXED_X_WITH_CARRIED_DERIVATIVE inverse=Success root=[0.25,0.25] containsTrueRoot=True
BAD_OFFSET InvalidInput
```

The probe's other layer boundaries remain explicit: scalar polynomial
evaluation may evaluate the mathematical extension outside a prepared cell,
while finite inverse and ownership checks enforce their declared domain.
For its interior-zero-normal fixture the scalar inverse still succeeds but
the joint bound returns NotConverged. A polynomial preimage alone is not a
regular joint-root/branch certificate. Runtime binding and the old cut
locator continue to refuse generated maps.

The frozen shared-plane candidate's earlier 1024-query pass never invoked
inverse. It stopped with only one fully proved cell; this fix does not turn
that failed coverage checkpoint into success or regenerate the candidate.
