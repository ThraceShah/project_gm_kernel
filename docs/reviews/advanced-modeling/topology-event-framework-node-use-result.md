# Frozen local node and cyclic finite-use result

The single authorized node/cyclic execution reached `NODE_GATE_COMPLETE` with
**40 new operations, 423/512 cumulative**, leaving89 unspent. The prior383
operations were verified against their pinned logs, not rerun. Entry commit
is `e4ff4754ed1a1405a6ec44223c67fb4394574844`; production source and the frozen
candidate are unchanged. This is a local mathematical diagnostic awaiting
independent review, not a completed owner/runtime or M0–M5 acceptance gate.

## Certified fixtures and whole local domains

Each fixture came from a real Joint node capture, followed by finite-child
binding, shared equation/C1 identity and peer-side full7 capture/require.
Neither fixture is a midpoint approximation or an original P/S source
certificate. Original P/S source existence retains its inherited premise.

| Fixture | Shared key / canonical native | Full7 SHA256 | Finite child U |
| --- | --- | --- | --- |
| node38 | `38 / 2.5498703951611956` | `d47b553825763fd4244b037fdb3be243b68cdbaac84b18c64219054114b21fde` | `[3.1415926535896457,3.141592653589659]` |
| cyclic0 | `0 / 0` | `f6380058e42804a585663d680439da310ad56d86d5a744a3606687d697a4f7a2` | `[3.0393256617773137,3.0393256617773288]` |

All seven coordinate intervals are retained in the raw log. The child stays
within its original finite nonperiodic domain; there is no child-U lift.
For fixed XYZ with zero source derivatives, the actual generated residual
has these strict partial-T enclosures over each entire closed local domain:

| Fixture / side / cell | Native domain | Partial-T enclosure |
| --- | --- | --- |
| node38 / Right / 38 | `[2.5498703951611956,2.653063227875798]` | `[-1.0025709773827511,-0.9900018101022839]` |
| node38 / Left / 37 | `[2.4549933296261197,2.5498703951611956]` | `[-1.0094393802972683,-0.9909622331187427]` |
| cyclic0 / Right / 0 | `[0,0.10659595004413476]` | `[-1.0052787686384321,-0.9806153484073731]` |
| cyclic0 / Left / 38 | `[2.5498703951611956,2.653063227875798]` | `[-1.0034808770852301,-0.9925765557640406]` |

Each bound succeeds at depth0 with one full-domain leaf. A certified endpoint
and strict monotonicity establish uniqueness only within that declared
domain. Cyclic key0's peer endpoint is native `2.653063227875798`; shared
record and real full7 require associate the two known representatives.
There is no all39 locator call or assertion that all global aliases are known.

## Finite-use controls

All20 use controls matched their expected status. Bounds always increase;
IncludeFirst/Last attach to the numeric bounds and Left/Right denote
parameter side independently of traversal sense.

| Controls | Count | Result |
| --- | --- | --- |
| node38 left/right, cyclic start/end, each sense±1 | 8 | `LocalUseResolved` with explicit cell and parameter side |
| node38 wrong side and cyclic wrong start/end side | 4 | `ParameterSideRejected` |
| node38 excluded upper/lower and cyclic excluded start/end | 4 | `NoPreimageInProvenUse` within the proved domain |
| end claimed as start and start claimed as end | 2 | `AliasRejected`, no native period rewrite |
| use including both native0 and native end | 1 | `KnownRepresentativesAmbiguous`, no only-two-global-aliases claim |
| remote use `[0.6544360498800317,0.722124874358709]` | 1 | `ScopeUnproven`, no absence claim |

Typed `LocalUseScope` and `ProvenUseDomain` keep
`CompleteCarrierEnumeration=false` throughout. Endpoint Inverse conditions
were not weakened. Actual-carrier D2 is **NotRun**, not inferred from C1 or
required for this position/use diagnostic. Live identity remains
`LiveIdentityUnavailable`; no live occurrence, material owner, locator,
binding, export, PK or Boolean has been established or exercised.

## Execution and immutable evidence

The command is the `--diagnose` command in
`docs/reviews/advanced-modeling/topology-event-framework-node-use-entry.md`,
executed once. Log `temp_docs/contract-sol/generated-node-use-once.log`
SHA256 is `cb6d30529fb74af508c1459fa26f528f0651e56daaa0a45e8dbdb4c54a9dab34`.
It ends with the completion marker after consecutive operations384–423 and
all20 expected-status checks. The terminal session had already been reaped
when its final status was collected after context handoff; an external
process exit code was not separately retained. No second execution was made
to replace that missing process-status record.

Entry SHA256 is
`ca9ff85aaab27f515c5a3b649bca47c37a2c1506b81c3ff3e765ee3e625584d5`;
helper SHA256 is
`3e824e719133301d1a313b68652b0fe64ddaab202ff475d1e034eaa1288ff4ce`.
Candidate SHA256 remains
`5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26`.
The Git `src` tree remains `93e64aa744d1532fed895cf478aa40b734590d16`
(`src/ProjectGmKernel.Native` subtree
`7491072bccca09802397ca0835509ed57339f449`), identical to fixed92d.

Actual loaded Native DLL SHA256 is
`693b48ee45d2d0a018227649a66fee1b586e745e04a57c55163986e0819763a3`;
MVID `2f3e3377-0a8a-40c2-981c-f96fc27721e6`; PDB SHA256
`1d8b66a589cd6dcb0375802bf8eccef89c3da0e2f70e71bfef06ae6d7e34c939`.
Loaded-file MVID matches; CodeView/PDB pairing passes with GUID
`bce43d23-e9c5-436e-8da9-38e8420cddfd`, stamp3187445317, age1.
All326 Native source checksums match, with three generated records skipped.
Operations384–393 certify node38,394–401 its uses,402–411 certify cyclic0,
and412–423 cover cyclic uses. No testhost was started by this managed script.

The remaining89 operations are unspent and do not authorize another query.
Independent review and coordinator direction are required before further
work. Historical real Boolean, material, lifecycle, mass/probe and full
regression gaps remain open; this result does not close them.
