# Unpublished owner diagnostic: frozen input and premise checkpoint

Independent review `7c1606eb1d39dd331dc2641300c519f2960f92e7` accepted the39
finite-domain/unique-foot and shared-node/cyclic mathematical layer. The next
authorized gate is script-only inverse/use/association diagnosis, with at most
512 explicit proof calls and no runtime permission. This first checkpoint
fixes its input identity and typed result boundary, **not inverse or owner**.

New files are `scripts/GeneratedPlaneOwnerDiagnostic.cs` and its locally
included helper `scripts/GeneratedPlaneOwnerProof.cs`. Only the script props
conditional include changes; production source remains fixed92d tree
`93e64aa744d1532fed895cf478aa40b734590d16`.

## Actual identity-only run

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run scripts/GeneratedPlaneOwnerDiagnostic.cs --no-cache -c Release \
  -p:KernelTestHooks=true -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -p:GmInProcessLinkTasks=true -- --identity-only \
  temp_docs/contract-sol/shared-plane-candidate-once.bin \
  5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26 \
  temp_docs/contract-sol/frozen-projection/projection-801-517-8.bin \
  temp_docs/contract-sol/frozen-projection/projection-801-208-3.bin \
  temp_docs/contract-sol/frozen-projection.log \
  3f03e3811706a18bbfd31dde907223aeccb3f2a3ab15b2a8ac0c46a85714e494
```

Exit0, **proof_calls=0/512**. Full log is
`temp_docs/contract-sol/generated-owner-identity-final.log`. The full candidate
hash is checked against the explicit argument. Original P/S hashes are checked
against its embedded frozen provenance; the original trace hash is also an
explicit independently fixed argument. The exact SOURCE ROOT immediately
preceding each uniquely named synchronous capture is matched against its
source/target filename tags, then preserved as a separate typed frozen record.

| Source | Snapshot SHA256 | Frozen record |
| --- | --- | --- |
| P | `f6dacaa07c99bc467c7915718d8e4f9ff20280362e001377f3c466963c768d79` | source517/2, target801, occurrence34/62, certificate5, witness8705, supports515/176 |
| S | `eff6fabced8f5c63088226b892b1c9d9e1537ee05b03c8b085e6bc2986f28b09` | source208/1, target801, occurrence10/41, certificate2, witness2561, supports176/515 |

Both old captured program hashes remain
`10f33c3501f69f742846601b85dd80f4139e49094248e72b9efe81375ee8e2c9`.
The common support digest recomputed separately from each original snapshot
and the candidate is
`8bf5c0d1eac411ad97aefef0a964a5b697d1fb33ceb2e292f3e12162022eb607`.
It covers support/scalar instructions and the referenced explicit child curve,
sense and finite domain, excluding the intentionally changed parent gauge.
Full7 witness digests are
`c28ecd0757718d48c3701b6a04b448e3312798bfd6a83a77057264be5d4ef66a` (P)
and `0558743ee1207e67cf9608dc574931661e6de6dd19cf8d8c7e25ba254bd82324` (S).

## Actual loaded artifact identity

The entry records its **loaded** Native assembly location/hash/MVID, checks
that the file's module MVID matches the loaded module, verifies CodeView
GUID/stamp/age against the portable PDB content ID, and compares all local
Native source checksums. It does not infer loaded identity from HEAD or a
cached file-app's version string.

- Loaded DLL SHA256:
  `f27b28a46f7480e6209922dfc4ecfab0c601a6498e937fab56261d9f6245a790`.
- MVID: `8acec975-3758-4777-a674-8408bead4e26`.
- PDB SHA256:
  `3409d4302d06b2786f7eeb84ce860007a1075d446fd00aa7fed001347566c477`.
- CodeView GUID `c4365846-2418-4a9b-b605-5e1012d871fe`, stamp2601599087,
  age1; pair and loaded-file MVID checks both true.
- 326 Native source checksums matched; three generated/external records were
  separately skipped. The earlier identity log counted the three current obj
  documents among329 checked records; final reporting correctly separates
  them. Neither run made a mathematical query.

This is another managed build configuration, not the earlier `f69d...` test
DLL. The diagnostic explicitly requires separate DLL/PDB files; the retained
IL3000 warning does not imply support for inspecting an embedded single-file
publication, and no AOT/publish occurred.

## Source premise and unavailable identity

The actual `TraceCutProjection` call serializes the **target801 program** and
the full7 source witness passed to it. It does not serialize line517's or
contactcurve208's own program, nor an independent command/entity-generation
table. This was checked against `LocateCertifiedBladeCut` and
`LocateInCertifiedCutChart`, rather than relabeling the captured target as a
source-curve definition.

The known source root and its incidence/foot constraints are inherited from
the existing accepted source certificate/capture evidence. This entry reports
`SourceRootPremiseInherited` and
`IndependentSourceCurveProgramAvailable=False`. It has not independently
reproved source-root existence from these snapshot arrays. Equality of the
common support equations is a separate verified frozen fact. A future
interval-consistency check containing zero must not be promoted into that
missing source-root existence proof or used to fabricate live identity.

Current typed results are `FrozenProgramSupportVerified`,
`SourceRootPremiseInherited`, `InverseUnproven` and
**`LiveIdentityUnavailable`**. No caller-provided tag/generation pair becomes
a live owner certificate. Candidate generation1 and the original record IDs
remain frozen diagnostic provenance, not freshly queried runtime state.

No inverse/P-S ordering, adjacent/cyclic ownership, negative mathematics,
runtime locator/binding/export, PK or Boolean has run in this checkpoint.
The512 proof allowance is untouched, and all input bytes remain unchanged.
