#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property AllowUnsafeBlocks=true
#:property UseFiniteProjectionSnapshot=true
#:property UseGeneratedPlaneOwnerProof=true
using System.Text.Json;
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

if(args.Length!=7||args[0] is not ("--identity-only" or "--diagnose"))throw new ArgumentException("--identity-only/--diagnose candidate expected-sha P S source-trace-log expected-trace-sha (project-relative paths)");
GeneratedOwnerInput.LoadedRuntimeIdentity();
var candidate=GeneratedOwnerInput.Load(args[1],true);if(!candidate.Sha256.Equals(args[2],StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("candidate hash");
var p=GeneratedOwnerInput.Load(args[3],false);var s=GeneratedOwnerInput.Load(args[4],false);
using var identity=JsonDocument.Parse(candidate.Provenance);
if(identity.RootElement.GetProperty("sourcePSha256").GetString()!=p.Sha256||identity.RootElement.GetProperty("sourceSSha256").GetString()!=s.Sha256)throw new InvalidDataException("frozen source hashes");
Console.WriteLine($"FROZEN_CANDIDATE sha256={candidate.Sha256} generation={identity.RootElement.GetProperty("candidateGeneration").GetInt32()} live_command_table=False");
var sources=new List<GeneratedOwnerMath.SourceFact>();
foreach(var item in new[]{(Label:"P",Snapshot:p,Path:args[3]),(Label:"S",Snapshot:s,Path:args[4])})
{
    var trace=GeneratedOwnerInput.Trace(item.Path,args[5],args[6]);var association=GeneratedOwnerInput.Association(item.Label,candidate,item.Snapshot,trace);
    sources.Add(new(item.Label,item.Snapshot,item.Snapshot.Witness,true,trace,trace));
    Console.WriteLine($"SOURCE label={association.Label} snapshot_sha256={association.SourceSnapshotSha256} captured_target_program_sha256={association.CapturedTargetProgramSha256} support_digest={association.CommonSupportSha256} full7_digest={association.FullSevenStateSha256}");
    Console.WriteLine($"FROZEN_TRACE label={item.Label} source={trace.Source}/{trace.Generation} target={trace.Target} occurrence={trace.Occurrence} certificate={trace.Certificate} witness={trace.Witness} supports={trace.Supports} native={trace.NativeRoot} record_sha256={trace.RecordSha256} trace_sha256={trace.TraceSha256}");
    Console.WriteLine($"CHECKPOINT label={item.Label} support={association.ProgramStage} source_math={association.SourceStage} independent_source_curve_program={association.IndependentSourceCurveProgramAvailable} native_inverse={association.InverseStage} live_owner={association.LiveStage}; captured program belongs to target carrier, not source curve");
}
if(args[0]=="--identity-only"){Console.WriteLine("IDENTITY_ONLY proof_calls=0/512 inverse_not_attempted=True runtime_not_bound=True candidate_unchanged=True");return;}
var budget=new OwnerProofBudget();var results=new Dictionary<string,DiagnosticStation>(StringComparer.Ordinal);
try
{
    foreach(var source in sources)
    {
        var result=Run(source.Label,candidate,source,true);results.Add(source.Label,result);
        if(!result.CompleteCellEnumeration||result.Stage==OwnerDiagnosticStage.InverseUnproven)throw new DiagnosticUnproven(source.Label+" full carrier inverse unresolved");
    }
    var whole=new DiagnosticFiniteUse(candidate.First,candidate.Last,1,true,true,DiagnosticSide.Either);
    var pu=Use("P_use",results["P"],whole,true);var su=Use("S_use",results["S"],whole,true);Order("S_then_P",su,pu,1);
    var reverse=whole with{Sense=-1};var pr=Use("P_reverse",results["P"],reverse,true);var sr=Use("S_reverse",results["S"],reverse,true);Order("P_then_S_reverse",pr,sr,-1);
    Use("P_excluded_trim",results["P"],whole with{Last=candidate.First+(candidate.Last-candidate.First)*.5},false);
    var phase=(IntervalNumber[])sources[0].FullState.Clone();phase[6]+=.01;
    Run("wrong_phase",candidate,sources[0] with{Label="wrong_phase",FullState=phase},false);
    var foot=(IntervalNumber[])sources[0].FullState.Clone();foot[6]+=.1;var parent=candidate.Spines[candidate.Spine];
    var rolling=candidate.Surfaces[parent.First].IsBlend?candidate.Surfaces[parent.First]:candidate.Surfaces[parent.Second];var child=candidate.Spines[rolling.Spine];
    budget.Spend("wrong_finite_foot.prepare_center");var footStatus=SpineParameterMap.Interval(child.Curve,new(foot[6],0),out var center,out _);
    if(footStatus!=AlgorithmStatus.Success)throw new DiagnosticUnproven("wrong-foot fixture center");foot[3]=center.X.Value;foot[4]=center.Y.Value;foot[5]=center.Z.Value;
    Run("wrong_finite_foot",candidate,sources[0] with{Label="wrong_finite_foot",FullState=foot},false);
    var wrong=Clone(candidate);var planeIndex=candidate.Surfaces[parent.First].IsBlend?parent.Second:parent.First;var plane=wrong.Surfaces[planeIndex].Analytic;var shifted=plane.Origin;shifted.Y+=.001;
    wrong.Surfaces[planeIndex].Analytic=new(plane.Kind,shifted,plane.Axis,plane.X,plane.Radius,plane.Secondary);
    Run("wrong_support_digest",wrong,sources[0] with{Label="wrong_support_digest"},false);
    var sourceRecord=sources[0].ExpectedTrace!.Value;
    Run("frozen_generation_mismatch",candidate,sources[0] with{Label="frozen_generation_mismatch",SuppliedTrace=sourceRecord with{Generation=sourceRecord.Generation+1}},false);
    Run("frozen_occurrence_mismatch",candidate,sources[0] with{Label="frozen_occurrence_mismatch",SuppliedTrace=sourceRecord with{Occurrence=sourceRecord.Occurrence+"/wrong"}},false);
    var definition=candidate.Spines[candidate.Spine];var charts=candidate.Charts.AsSpan(definition.ChartOffset,definition.ChartCount);
    var node=GeneratedOwnerMath.NodeFixture(candidate,definition.ChartCount-2,"adjacent_node",budget);var nodeResult=Run(node.Label,candidate,node,true);
    var at=charts[^2].Parameter;
    Use("node_left_use",nodeResult,new(charts[^3].Parameter,at,1,false,true,DiagnosticSide.Left),true);
    Use("node_right_use",nodeResult,new(at,charts[^1].Parameter,1,true,false,DiagnosticSide.Right),true);
    Use("node_wrong_side",nodeResult,new(at,charts[^1].Parameter,1,true,false,DiagnosticSide.Left),false);
    if(!GeneratedOwnerMath.NamedNodeD2(candidate,node,budget))throw new DiagnosticUnproven("adjacent node named D2 unproved");
    var seam=GeneratedOwnerMath.NodeFixture(candidate,0,"cyclic_node",budget);var seamResult=Run(seam.Label,candidate,seam,true);
    Use("cyclic_both_endpoints_ambiguous",seamResult,whole,false);
    Use("cyclic_start_use",seamResult,new(candidate.First,charts[1].Parameter,1,true,false,DiagnosticSide.Right),true);
    Use("cyclic_end_use",seamResult,new(charts[^2].Parameter,candidate.Last,-1,false,true,DiagnosticSide.Left),true);
    if(!GeneratedOwnerMath.NamedNodeD2(candidate,seam,budget))throw new DiagnosticUnproven("cyclic node named D2 unproved");
    Console.WriteLine($"DIAGNOSTIC_COMPLETE proof_operations={budget.Count}/512 finite_uses_are_declared_fixtures=True inherited_source_certificate_premise=True live_owner=LiveIdentityUnavailable runtime_unbound=True PK_Boolean_not_run=True");
}
catch(OwnerProofLimit e){Console.WriteLine($"STOP BudgetUnproven operations={budget.Count}/512 reason={e.Message} remaining_controls=NotRun live_owner=LiveIdentityUnavailable");Environment.ExitCode=1;}
catch(DiagnosticUnproven e){Console.WriteLine($"STOP InverseOrUseUnproven operations={budget.Count}/512 reason={e.Message} remaining_controls=NotRun live_owner=LiveIdentityUnavailable");Environment.ExitCode=1;}

DiagnosticStation Run(string label,OwnerFrozenSnapshot target,GeneratedOwnerMath.SourceFact fact,bool positive)
{
    var before=budget.Count;var result=GeneratedOwnerMath.Locate(target,fact,budget);
    Console.WriteLine($"CASE label={label} expected={(positive?"math_association":"reject")} stage={result.Stage} reason={result.Reason} complete_cells={result.CompleteCellEnumeration} representations={result.Representations.Count} proof_operations={budget.Count-before} inherited_source_premise={result.SourceRootPremiseInherited} live={result.LiveStage}");
    if(!positive&&result.CompleteCellEnumeration&&result.Representations.Count>0)throw new DiagnosticUnproven(label+" negative unexpectedly associated");return result;
}
DiagnosticStation Use(string label,DiagnosticStation station,DiagnosticFiniteUse use,bool positive)
{
    var before=budget.Count;var result=GeneratedOwnerMath.ResolveUse(station,use,budget,label);
    Console.WriteLine($"FINITE_USE label={label} domain=[{use.First:R},{use.Last:R}] sense={use.Sense} include_first={use.IncludeFirst} include_last={use.IncludeLast} requested_side={use.RequestedSide} stage={result.Stage} reason={result.Reason} proof_operations={budget.Count-before} live={result.LiveStage}");
    if(positive&&result.Stage!=OwnerDiagnosticStage.FiniteUseResolved||!positive&&result.Stage==OwnerDiagnosticStage.FiniteUseResolved)throw new DiagnosticUnproven(label+" finite use expectation");return result;
}
void Order(string label,DiagnosticStation first,DiagnosticStation second,KernelSense sense)
{
    budget.Spend(label+".strict_order_positive_open_interval");var a=first.Representations[0].Native;var b=second.Representations[0].Native;
    var lo=sense>0?a.Upper:-a.Lower;var hi=sense>0?b.Lower:-b.Upper;var length=new IntervalNumber(hi)-lo;
    Console.WriteLine($"ORDER label={label} sense={sense} first=[{a.Lower:R},{a.Upper:R}] second=[{b.Lower:R},{b.Upper:R}] positive_length=[{length.Lower:R},{length.Upper:R}] material_classification=NotAttempted");
    if(!(length.Lower>0))throw new DiagnosticUnproven(label+" nonseparated root enclosures");
}
static OwnerFrozenSnapshot Clone(OwnerFrozenSnapshot source)=>new(){Sha256=source.Sha256,CapturedProgramSha256=source.CapturedProgramSha256,Spine=source.Spine,First=source.First,Last=source.Last,
    Witness=source.Witness,Surfaces=(BlendSurfaceInstruction[])source.Surfaces.Clone(),Spines=source.Spines,Charts=source.Charts,Scalars=source.Scalars,Nodes=source.Nodes,Provenance=source.Provenance};
sealed class DiagnosticUnproven(string reason):Exception(reason);
