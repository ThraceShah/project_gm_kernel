#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property AllowUnsafeBlocks=true
#:property UseFiniteProjectionSnapshot=true
#:property UseGeneratedPlaneOwnerProof=true
using System.Text.Json;

if(args.Length!=7||args[0]!="--identity-only")throw new ArgumentException("--identity-only candidate expected-sha P S source-trace-log expected-trace-sha (project-relative paths)");
GeneratedOwnerInput.LoadedRuntimeIdentity();
var candidate=GeneratedOwnerInput.Load(args[1],true);if(!candidate.Sha256.Equals(args[2],StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("candidate hash");
var p=GeneratedOwnerInput.Load(args[3],false);var s=GeneratedOwnerInput.Load(args[4],false);
using var identity=JsonDocument.Parse(candidate.Provenance);
if(identity.RootElement.GetProperty("sourcePSha256").GetString()!=p.Sha256||identity.RootElement.GetProperty("sourceSSha256").GetString()!=s.Sha256)throw new InvalidDataException("frozen source hashes");
Console.WriteLine($"FROZEN_CANDIDATE sha256={candidate.Sha256} generation={identity.RootElement.GetProperty("candidateGeneration").GetInt32()} live_command_table=False");
foreach(var item in new[]{(Label:"P",Snapshot:p,Path:args[3]),(Label:"S",Snapshot:s,Path:args[4])})
{
    var trace=GeneratedOwnerInput.Trace(item.Path,args[5],args[6]);var association=GeneratedOwnerInput.Association(item.Label,candidate,item.Snapshot,trace);
    Console.WriteLine($"SOURCE label={association.Label} snapshot_sha256={association.SourceSnapshotSha256} captured_target_program_sha256={association.CapturedTargetProgramSha256} support_digest={association.CommonSupportSha256} full7_digest={association.FullSevenStateSha256}");
    Console.WriteLine($"FROZEN_TRACE label={item.Label} source={trace.Source}/{trace.Generation} target={trace.Target} occurrence={trace.Occurrence} certificate={trace.Certificate} witness={trace.Witness} supports={trace.Supports} native={trace.NativeRoot} record_sha256={trace.RecordSha256} trace_sha256={trace.TraceSha256}");
    Console.WriteLine($"CHECKPOINT label={item.Label} support={association.ProgramStage} source_math={association.SourceStage} independent_source_curve_program={association.IndependentSourceCurveProgramAvailable} native_inverse={association.InverseStage} live_owner={association.LiveStage}; captured program belongs to target carrier, not source curve");
}
Console.WriteLine("IDENTITY_ONLY proof_calls=0/512 inverse_not_attempted=True runtime_not_bound=True candidate_unchanged=True");
