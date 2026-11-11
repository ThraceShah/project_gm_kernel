#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property AllowUnsafeBlocks=true
#:property UseFiniteProjectionSnapshot=true
#:property UseGeneratedPlaneOwnerProof=true
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

// Only preparation is enabled while the fixed partial evidence is reviewed.
// No --continue alias silently executes a fresh187-operation scan.
if(args.Length!=9||args[0] is not ("--inspect" or "--continue"))throw new ArgumentException("--inspect/--continue candidate expected-sha P S trace expected-trace-sha prior-diagnostic-log expected-prior-sha");
GeneratedOwnerInput.LoadedRuntimeIdentity();
var candidate=GeneratedOwnerInput.Load(args[1],true);if(!candidate.Sha256.Equals(args[2],StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("candidate hash");
var p=GeneratedOwnerInput.Load(args[3],false);var s=GeneratedOwnerInput.Load(args[4],false);
using var identity=JsonDocument.Parse(candidate.Provenance);
if(identity.RootElement.GetProperty("sourcePSha256").GetString()!=p.Sha256||identity.RootElement.GetProperty("sourceSSha256").GetString()!=s.Sha256)throw new InvalidDataException("frozen P/S identity");
var traceP=GeneratedOwnerInput.Trace(args[3],args[5],args[6]);var traceS=GeneratedOwnerInput.Trace(args[4],args[5],args[6]);
var associationP=GeneratedOwnerInput.Association("P",candidate,p,traceP);var associationS=GeneratedOwnerInput.Association("S",candidate,s,traceS);
var priorBytes=File.ReadAllBytes(GeneratedOwnerInput.PathFromRoot(args[7]));var priorSha=Convert.ToHexStringLower(SHA256.HashData(priorBytes));
if(!priorSha.Equals(args[8],StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("prior diagnostic hash");
var lines=Encoding.UTF8.GetString(priorBytes).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(a=>a.TrimEnd('\r')).ToArray();
Require(lines.Single(a=>a.StartsWith("FROZEN_CANDIDATE ",StringComparison.Ordinal)).Contains("sha256="+candidate.Sha256,StringComparison.Ordinal),"prior candidate identity");
var source=lines.Single(a=>a.StartsWith("SOURCE label=P ",StringComparison.Ordinal));
Require(source.Contains("snapshot_sha256="+p.Sha256,StringComparison.Ordinal)&&source.Contains("captured_target_program_sha256="+p.CapturedProgramSha256,StringComparison.Ordinal)
    &&source.Contains("support_digest="+associationP.CommonSupportSha256,StringComparison.Ordinal)&&source.Contains("full7_digest="+associationP.FullSevenStateSha256,StringComparison.Ordinal),"prior P program/support/full7 identity");
var priorTrace=lines.Single(a=>a.StartsWith("FROZEN_TRACE label=P ",StringComparison.Ordinal));
Require(priorTrace.Contains("record_sha256="+traceP.RecordSha256,StringComparison.Ordinal)&&priorTrace.Contains("trace_sha256="+traceP.TraceSha256,StringComparison.Ordinal),"prior source record identity");
var operations=lines.Where(a=>a.StartsWith("PROOF_CALL ",StringComparison.Ordinal)).ToArray();
for(var i=0;i<operations.Length;i++)Require(operations[i].StartsWith($"PROOF_CALL n={i+1}/512 ",StringComparison.Ordinal),"prior cumulative operation sequence");
Require(operations.Length==187&&lines.Single(a=>a.StartsWith("STOP ",StringComparison.Ordinal)).Contains("operations=187/512",StringComparison.Ordinal),"fixed partial stop/count");
var rootLine=lines.Single(a=>a.StartsWith("CELL_ASSOC source=P ",StringComparison.Ordinal)&&a.Contains("state=InverseInteriorProven",StringComparison.Ordinal));
var root=Range(rootLine,"native=[");var rootCell=Number(Field(rootLine,"cell"));
var unresolved=lines.Where(a=>a.StartsWith("CELL_ASSOC source=P ",StringComparison.Ordinal)&&a.Contains("state=EndpointOrAdjacentEnclosureUnproven",StringComparison.Ordinal))
    .Select(a=>new PlannedUnresolvedWindow(Number(Field(a,"cell")),Range(a,"domain=["),0)).ToArray();
Require(unresolved.Length==2,"fixed partial unresolved window count");
var definition=candidate.Spines[candidate.Spine];
for(var i=0;i<unresolved.Length;i++)
{
    var window=unresolved[i];
    Require(window.Cell>=0&&window.Cell<definition.ChartCount-1,"prior window cell");
    var lower=candidate.Charts[definition.ChartOffset+window.Cell].Parameter;var upper=candidate.Charts[definition.ChartOffset+window.Cell+1].Parameter;
    Require(window.Native.Finite&&window.Native.Lower>=lower&&window.Native.Upper<=upper,"prior window finite domain");
    unresolved[i]=window with{OriginalDepth=Depth(lower,upper,window.Native)};
}
var coverageA=CheckedLog("temp_docs/contract-sol/shared-plane-frozen-92d-replay.log","743a04bf3e13592e118dce3c4549fee792636af0524a8791ea937cace4a4e394");
var coverageB=CheckedLog("temp_docs/contract-sol/shared-plane-frozen-92d-remaining-range.log","e24d7bd8f13fa8066fd7f5f88a67e813257e5ee5b132797062f23d484b52366a");
foreach(var window in unresolved)
{
    var marker=$"LEAF cell={window.Cell} domain=[{window.Native.Lower:R},{window.Native.Upper:R}] depth={window.OriginalDepth} ";
    Require(coverageA.Any(a=>a.StartsWith(marker,StringComparison.Ordinal))||coverageB.Any(a=>a.StartsWith(marker,StringComparison.Ordinal)),"same accepted target branch leaf identity");
}
// Keep the exact old entry/helper artifacts fixed. The future continuation
// belongs in this separate file, not a rewritten historical scan.
const string entrySha="f6cfffc19b2da9877afd0770dfd1ff72eb862689a39f6233fdee486145ed4134";
const string helperSha="a1ca9cf2458cb975ec8a17a7d452d25b17195c2125f29e1e57c0c373cccbc046";
CheckFile("scripts/GeneratedPlaneOwnerDiagnostic.cs",entrySha);CheckFile("scripts/GeneratedPlaneOwnerProof.cs",helperSha);
var inheritedBudget=new OwnerProofBudget{Count=operations.Length};
Console.WriteLine($"CONTINUATION_BINDING prior_commit=870c79346257b7581a216a6c842f2afecfe326ed prior_log_sha256={priorSha} candidate_sha256={candidate.Sha256} source_P_sha256={p.Sha256} support_digest={associationP.CommonSupportSha256} full7_digest={associationP.FullSevenStateSha256} original_scan_artifacts_match=True");
Console.WriteLine($"CONTINUATION_SOURCE_S snapshot_sha256={s.Sha256} target_program_sha256={s.CapturedProgramSha256} full7_digest={associationS.FullSevenStateSha256} source_record_sha256={traceS.RecordSha256} source_trace_sha256={traceS.TraceSha256}");
Console.WriteLine($"CONTINUATION_SOURCE_P record_sha256={traceP.RecordSha256} source_trace_sha256={traceP.TraceSha256} native_source_tree_checked_externally=93e64aa744d1532fed895cf478aa40b734590d16 review=2d6856847b9abd4efedfcb491d9c58e3c3703b5e");
var rolling=candidate.Surfaces[definition.First].IsBlend?candidate.Surfaces[definition.First]:candidate.Surfaces[definition.Second];var child=candidate.Spines[rolling.Spine];
Console.WriteLine($"CONTINUATION_BRANCH child_kind={child.Curve.Kind} finite=[{candidate.Charts[child.ChartOffset].Parameter:R},{candidate.Charts[child.ChartOffset+child.ChartCount-1].Parameter:R}] limits={child.StartType}/{child.EndType} node_keys_and_T={string.Join(',',candidate.Nodes.AsSpan(definition.ChartOffset,definition.ChartCount).ToArray().Select(a=>$"{a.Key}@{a.Parameter:R}"))}");
Console.WriteLine($"INHERITED_LOCAL_EVIDENCE source=P cell={rootCell} native=[{root.Lower:R},{root.Upper:R}] new_proof=False global_status=InverseUnproven source_root_premise=InheritedAcceptedFrozenCertificate live_owner=LiveIdentityUnavailable");
foreach(var window in unresolved)Console.WriteLine($"PLANNED_EXCLUSION cell={window.Cell} domain=[{window.Native.Lower:R},{window.Native.Upper:R}] required=CertifiedEntireTargetTubeAndStrictXYZSeparation status=NotExecuted original_depth={window.OriginalDepth} total_depth_cap=8 accepted_branch_leaf_match=True");
Console.WriteLine($"CONTINUATION_BUDGET inherited_operations={inheritedBudget.Count}/512 remaining={OwnerProofBudget.Limit-inheritedBudget.Count} additional_operations=0 no_reset=True source_S=NotExecuted subsequent_controls=NotExecuted");
if(args[0]=="--inspect"){Console.WriteLine("INSPECT_ONLY proof_calls=0 prior_proof_not_reexecuted=True independent_partial_review=2d685684 runtime_PkBoolean_not_run=True");return;}
try
{
    foreach(var window in unresolved)if(!Exclude(window.Cell,window.Native,window.OriginalDepth,default))throw new ContinuationUnproven("unresolved target window retained");
    var priorP=new DiagnosticStation(OwnerDiagnosticStage.InverseInteriorProven,"reviewed187 plus fresh complete target-tube XYZ separation",[new(root,rootCell,DiagnosticSide.Interior,null)],true,true,OwnerDiagnosticStage.LiveIdentityUnavailable);
    Console.WriteLine($"P_ENUMERATION_COMPLETED reused187=True new_target_window_exclusions={unresolved.Length} conditional_source_root_premise=True live_owner=LiveIdentityUnavailable cumulative_operations={inheritedBudget.Count}/512");
    var sourceS=new GeneratedOwnerMath.SourceFact("S",s,s.Witness,true,traceS,traceS);var before=inheritedBudget.Count;
    var resultS=GeneratedOwnerMath.Locate(candidate,sourceS,inheritedBudget);
    Console.WriteLine($"CONTINUATION_CASE label=S stage={resultS.Stage} reason={resultS.Reason} complete_cells={resultS.CompleteCellEnumeration} representations={resultS.Representations.Count} additional_operations={inheritedBudget.Count-before} live=LiveIdentityUnavailable");
    if(!resultS.CompleteCellEnumeration||resultS.Stage==OwnerDiagnosticStage.InverseUnproven)throw new ContinuationUnproven("S enumeration unresolved; later controls NotRun");
    var whole=new DiagnosticFiniteUse(candidate.First,candidate.Last,1,true,true,DiagnosticSide.Either);
    var pu=Use("P_use",priorP,whole,true);var su=Use("S_use",resultS,whole,true);Order("S_then_P",su,pu,1);
    var pr=Use("P_reverse",priorP,whole with{Sense=-1},true);var sr=Use("S_reverse",resultS,whole with{Sense=-1},true);Order("P_then_S_reverse",pr,sr,-1);
    Use("P_trim_excluded",priorP,whole with{Last=candidate.First+(candidate.Last-candidate.First)*.5},false);
    var factP=new GeneratedOwnerMath.SourceFact("P",p,p.Witness,true,traceP,traceP);
    var phase=(IntervalNumber[])p.Witness.Clone();phase[6]+=.01;Negative("wrong_phase",candidate,factP with{Label="wrong_phase",FullState=phase});
    var foot=(IntervalNumber[])p.Witness.Clone();foot[6]+=.1;inheritedBudget.Spend("continuation.wrong_foot.center");
    var fs=SpineParameterMap.Interval(child.Curve,new(foot[6],0),out var fc,out _);if(fs!=AlgorithmStatus.Success)throw new ContinuationUnproven("wrong-foot fixture unavailable");
    foot[3]=fc.X.Value;foot[4]=fc.Y.Value;foot[5]=fc.Z.Value;Negative("wrong_finite_foot",candidate,factP with{Label="wrong_finite_foot",FullState=foot});
    var variant=Clone(candidate);var planeIndex=candidate.Surfaces[definition.First].IsBlend?definition.Second:definition.First;var plane=variant.Surfaces[planeIndex].Analytic;
    var shifted=plane.Origin;shifted.Y+=.001;variant.Surfaces[planeIndex].Analytic=new(plane.Kind,shifted,plane.Axis,plane.X,plane.Radius,plane.Secondary);
    Negative("wrong_support",variant,factP with{Label="wrong_support"});
    Negative("frozen_generation_record",candidate,factP with{Label="frozen_generation_record",SuppliedTrace=traceP with{Generation=traceP.Generation+1}});
    Negative("frozen_occurrence_record",candidate,factP with{Label="frozen_occurrence_record",SuppliedTrace=traceP with{Occurrence=traceP.Occurrence+"/wrong"}});
    Console.WriteLine($"CONTINUATION_COMPLETE additional_operations={inheritedBudget.Count-187} inherited_operations=187 cumulative_operations={inheritedBudget.Count}/512 source_root_premise=InheritedAcceptedFrozenCertificate live_owner=LiveIdentityUnavailable node_cyclic_owner_controls=NotRun runtime_PK_Boolean=NotRun");
}
catch(OwnerProofLimit e){Console.WriteLine($"STOP BudgetUnproven inherited_operations=187 added={inheritedBudget.Count-187} cumulative={inheritedBudget.Count}/512 reason={e.Message} later_controls=NotRun live_owner=LiveIdentityUnavailable");Environment.ExitCode=1;}
catch(ContinuationUnproven e){Console.WriteLine($"STOP ContinuationUnproven inherited_operations=187 added={inheritedBudget.Count-187} cumulative={inheritedBudget.Count}/512 reason={e.Message} later_controls=NotRun live_owner=LiveIdentityUnavailable");Environment.ExitCode=1;}

bool Exclude(BufferOffset cell,IntervalNumber domain,BufferCount depth,ReadOnlySpan<IntervalNumber> parentTube)
{
    var view=GeneratedOwnerMath.CellView(candidate,cell);var captured=new IntervalNumber[7];var bounds=new IntervalNumber[9];
    inheritedBudget.Spend($"continuation.target_finite_tube.cell{cell}.totaldepth{depth}");
    var status=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,candidate.Spine,new(domain.Lower,domain.Upper,0,0),bounds,capture:captured,require:parentTube);
    Console.WriteLine($"TARGET_WINDOW cell={cell} domain=[{domain.Lower:R},{domain.Upper:R}] total_depth={depth} status={status} branch_link={(parentTube.IsEmpty?"ExactAcceptedCoverageLeafInputs":"CertifiedParentTubeInChildUniquenessBox")}");
    if(status!=AlgorithmStatus.Success)return false;
    inheritedBudget.Spend($"continuation.strict_xyz_separation.cell{cell}.totaldepth{depth}");var separated=false;
    for(var axis=0;axis<3;axis++)
    {
        var disjoint=captured[axis].Upper<p.Witness[axis].Lower||p.Witness[axis].Upper<captured[axis].Lower;separated|=disjoint;
        Console.WriteLine($"TARGET_XYZ cell={cell} axis={axis} target=[{captured[axis].Lower:R},{captured[axis].Upper:R}] source=[{p.Witness[axis].Lower:R},{p.Witness[axis].Upper:R}] strictly_disjoint={disjoint}");
    }
    if(separated){Console.WriteLine($"EXCLUDED_LEAF cell={cell} domain=[{domain.Lower:R},{domain.Upper:R}] full_closed_window=True target_branch_certified=True");return true;}
    if(depth==8)return false;var middle=domain.Midpoint;if(!(domain.Lower<middle&&middle<domain.Upper))return false;
    return Exclude(cell,new(domain.Lower,middle),depth+1,captured)&&Exclude(cell,new(middle,domain.Upper),depth+1,captured);
}
DiagnosticStation Use(string label,DiagnosticStation station,DiagnosticFiniteUse use,bool positive)
{
    var result=GeneratedOwnerMath.ResolveUse(station,use,inheritedBudget,label);
    Console.WriteLine($"CONTINUATION_USE label={label} domain=[{use.First:R},{use.Last:R}] sense={use.Sense} stage={result.Stage} reason={result.Reason} live=LiveIdentityUnavailable");
    if(positive&&result.Stage!=OwnerDiagnosticStage.FiniteUseResolved||!positive&&result.Stage==OwnerDiagnosticStage.FiniteUseResolved)throw new ContinuationUnproven(label+" use expectation");return result;
}
void Order(string label,DiagnosticStation first,DiagnosticStation second,KernelSense sense)
{
    inheritedBudget.Spend(label+".strict_oriented_order");var a=first.Representations.Single().Native;var b=second.Representations.Single().Native;
    var lo=sense>0?a.Upper:-a.Lower;var hi=sense>0?b.Lower:-b.Upper;var gap=new IntervalNumber(hi)-lo;
    Console.WriteLine($"CONTINUATION_ORDER label={label} first=[{a.Lower:R},{a.Upper:R}] second=[{b.Lower:R},{b.Upper:R}] gap=[{gap.Lower:R},{gap.Upper:R}] curve_regular_by_accepted_coverage=True material_classification=NotRun");
    if(!(gap.Lower>0))throw new ContinuationUnproven(label+" interval order not strict");
}
void Negative(string label,OwnerFrozenSnapshot target,GeneratedOwnerMath.SourceFact source)
{
    var before=inheritedBudget.Count;var result=GeneratedOwnerMath.Locate(target,source,inheritedBudget);
    Console.WriteLine($"CONTINUATION_NEGATIVE label={label} stage={result.Stage} first_reason={result.Reason} operations={inheritedBudget.Count-before} live=LiveIdentityUnavailable");
    if(result.CompleteCellEnumeration&&result.Representations.Count>0)throw new ContinuationUnproven(label+" unexpectedly associated");
}

static string Field(string line,string key)=>line.Split(' ',StringSplitOptions.RemoveEmptyEntries).Single(a=>a.StartsWith(key+"=",StringComparison.Ordinal))[(key.Length+1)..];
static BufferOffset Number(string value)=>int.Parse(value,System.Globalization.CultureInfo.InvariantCulture);
static IntervalNumber Range(string line,string prefix)
{
    var at=line.IndexOf(prefix,StringComparison.Ordinal);if(at<0)throw new InvalidDataException("prior range missing");at+=prefix.Length;
    var end=line.IndexOf(']',at);if(end<0)throw new InvalidDataException("prior range end");var values=line[at..end].Split(',');if(values.Length!=2)throw new InvalidDataException("prior range arity");
    return new(double.Parse(values[0],System.Globalization.CultureInfo.InvariantCulture),double.Parse(values[1],System.Globalization.CultureInfo.InvariantCulture));
}
static void Require(bool condition,string message){if(!condition)throw new InvalidDataException(message);}
static void CheckFile(string path,string expected)
{
    var actual=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(GeneratedOwnerInput.PathFromRoot(path))));
    Require(actual==expected,"historical diagnostic source changed: "+path);
}
static string[] CheckedLog(string path,string hash)
{
    var bytes=File.ReadAllBytes(GeneratedOwnerInput.PathFromRoot(path));Require(Convert.ToHexStringLower(SHA256.HashData(bytes))==hash,"coverage log identity");
    return Encoding.UTF8.GetString(bytes).Split('\n');
}
static BufferCount Depth(double first,double last,IntervalNumber window)
{
    for(BufferCount depth=0;depth<=8;depth++)
    {
        if(first==window.Lower&&last==window.Upper)return depth;var middle=first+(last-first)*.5;
        if(window.Upper<=middle)last=middle;else if(window.Lower>=middle)first=middle;else throw new InvalidDataException("non-dyadic prior window");
    }
    throw new InvalidDataException("prior depth exceeds8");
}
static OwnerFrozenSnapshot Clone(OwnerFrozenSnapshot source)=>new(){Sha256=source.Sha256,CapturedProgramSha256=source.CapturedProgramSha256,Spine=source.Spine,First=source.First,Last=source.Last,
    Witness=source.Witness,Surfaces=(BlendSurfaceInstruction[])source.Surfaces.Clone(),Spines=source.Spines,Charts=source.Charts,Scalars=source.Scalars,Nodes=source.Nodes,Provenance=source.Provenance};
internal readonly record struct PlannedUnresolvedWindow(BufferOffset Cell,IntervalNumber Native,BufferCount OriginalDepth);
internal sealed class ContinuationUnproven(string reason):Exception(reason);
