#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property UseFiniteProjectionSnapshot=true
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

if(args.Length>=3&&args[0] is "--replay" or "--inspect")
{Replay(args,args[0]=="--inspect");return;}
if(args.Length!=4)throw new ArgumentException("Original P, S, provenance JSON, new v2 output; or --inspect/--replay frozen-v2 expected-sha256");
var p=Load(args[0]);var s=Load(args[1]);
if(p.ProgramHash!=s.ProgramHash||p.Spine!=s.Spine||p.First!=s.First||p.Last!=s.Last)throw new Exception("P/S frozen program mismatch");
var provenance=File.ReadAllBytes(PathFromRoot(args[2]));using var identity=JsonDocument.Parse(provenance);
if(identity.RootElement.GetProperty("sourcePSha256").GetString()!=p.Hash||identity.RootElement.GetProperty("sourceSSha256").GetString()!=s.Hash)
    throw new Exception("provenance source hash mismatch");
var definition=p.Spines[p.Spine];var original=p.Charts.AsSpan(definition.ChartOffset,definition.ChartCount);var count=original.Length;var cells=count-1;
var support0=p.Surfaces[definition.First];var support1=p.Surfaces[definition.Second];var rolling=support0.IsBlend?support0:support1;var plane=support0.IsBlend?support1:support0;
var child=p.Spines[rolling.Spine];var childCharts=p.Charts.AsSpan(child.ChartOffset,child.ChartCount);
if(support0.IsBlend==support1.IsBlend||plane.IsBSpline||plane.Analytic.Kind!=SurfaceClass.Plane||Math.Abs(rolling.Range0)!=Math.Abs(rolling.Range1)
    ||child.Curve.Kind is not (CurveClass.Circle or CurveClass.Ellipse)||SpineParameterMap.Periodic(child)
    ||definition.MapKind!=SpineMapKind.OriginalChart||definition.StartType!=LimitType.Help||definition.EndType!=LimitType.Help
    ||!Same(original[0].Position,original[^1].Position))throw new Exception("outside finite nonperiodic-conic closed candidate scope");
var budget=new ProofBudget();var nodes=new SharedPlaneNode[p.Charts.Length];var charts=(BlendChartInstruction[])p.Charts.Clone();var spines=(BlendSpineInstruction[])p.Spines.Clone();
var normals=new KernelVector3[count];var speeds=new double[count];var positions=new KernelVector3[count];var uv=new double[4*count];
var old=new NestedBlendProgram(p.Surfaces,p.Spines,p.Charts,p.Scalars);
Span<IntervalNumber> bounds=stackalloc IntervalNumber[9],state=stackalloc IntervalNumber[7];Span<KernelVector3> jets=stackalloc KernelVector3[2];Span<double> contacts=stackalloc double[4];
for(BufferOffset i=0;i<cells;i++)
{
    var view=CellView(old,p.Spine,i);var t=original[i].Parameter;budget.Spend("prepare.root");
    var status=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,p.Spine,new(t,t,0,0),bounds,capture:state);
    if(status!=AlgorithmStatus.Success)throw new Exception($"single preparation root unproved node={i} status={status}");
    positions[i]=new(){X=state[0].Midpoint,Y=state[1].Midpoint,Z=state[2].Midpoint};
    status=JointNestedBlendEvaluation.EvaluateSpine(view,p.Spine,t,1,jets);if(status!=AlgorithmStatus.Success)throw new Exception("preparation derivative");
    speeds[i]=Math.Sqrt(Dot(jets[1],jets[1]));if(!(speeds[i]>0)||!double.IsFinite(speeds[i]))throw new Exception("preparation zero/nonfinite speed");
    normals[i]=Scale(jets[1],1/speeds[i]);budget.Spend("prepare.uv");
    status=JointNestedBlendEvaluation.BoundSpineAnchor(view,p.Spine,t,bounds,contacts);if(status!=AlgorithmStatus.Success)throw new Exception("preparation UV");
    contacts.CopyTo(uv.AsSpan(4*i,4));
}
positions[^1]=positions[0];normals[^1]=normals[0];speeds[^1]=speeds[0];uv.AsSpan(0,4).CopyTo(uv.AsSpan(4*cells,4));
var period=p.Last-p.First;
for(BufferOffset i=0;i<cells;i++)
{
    var previous=(i+cells-1)%cells;var next=(i+1)%cells;
    var previousT=original[previous].Parameter-(i==0?period:0);var nextT=original[next].Parameter+(next==0?period:0);
    var prime=Scale(Sub(normals[next],normals[previous]),1/(nextT-previousT));
    nodes[definition.ChartOffset+i]=new(){Key=i,Parameter=original[i].Parameter,Normal=normals[i],Distance=Dot(normals[i],positions[i]),
        NormalDerivative=prime,DistanceDerivative=Dot(prime,positions[i])+speeds[i]};
}
nodes[definition.ChartOffset+cells]=nodes[definition.ChartOffset];nodes[definition.ChartOffset+cells].Parameter=original[^1].Parameter;
for(BufferOffset i=0;i<count;i++)
{
    ref var chart=ref charts[definition.ChartOffset+i];chart.Position=positions[i];
    chart.FirstU=uv[4*i];chart.FirstV=uv[4*i+1];chart.SecondU=uv[4*i+2];chart.SecondV=uv[4*i+3];
}
spines[p.Spine].MapKind=SpineMapKind.SharedPlaneGenerated;
var program=new NestedBlendProgram(p.Surfaces,spines,charts,p.Scalars,generatedNodes:nodes);
var output=PathFromRoot(args[3]);
using(var file=new FileStream(output,FileMode.CreateNew))using(var writer=new BinaryWriter(file))
{
    writer.Write("GM finite projection v2");writer.Write(p.Spine);writer.Write(p.First);writer.Write(p.Last);
    Write(writer,p.Witness);Write(writer,p.Surfaces);Write(writer,spines);Write(writer,charts);Write(writer,p.Scalars);Write(writer,nodes);
    writer.Write("GM unpublished candidate provenance v1");writer.Write(provenance.Length);writer.Write(provenance);
}
using(var file=File.OpenRead(output))Console.WriteLine($"FROZEN path={args[3]} sha256={Convert.ToHexStringLower(SHA256.HashData(file))} kind=SharedPlaneGenerated nodes={count} cells={cells} attempts=1 published=False preparation_bound_calls={budget.Count}");
Console.WriteLine($"IDENTITY provenance_sha256={Convert.ToHexStringLower(SHA256.HashData(provenance))} source_program_sha256={p.ProgramHash} candidate_generation={identity.RootElement.GetProperty("candidateGeneration").GetInt32()} support0={identity.RootElement.GetProperty("support0Tag").GetInt32()}/{identity.RootElement.GetProperty("support0Generation").GetInt32()} support1={identity.RootElement.GetProperty("support1Tag").GetInt32()}/{identity.RootElement.GetProperty("support1Generation").GetInt32()}");
Console.WriteLine($"CHILD finite=[{childCharts[0].Parameter:R},{childCharts[^1].Parameter:R}] limits={child.StartType}/{child.EndType} periodic=False; no parameter lift");
Qualify(program,p.Spine,budget);Environment.ExitCode=1;

static void Qualify(in NestedBlendProgram program,BufferOffset spine,ProofBudget budget,BufferOffset firstCell=0,BufferOffset lastCell=-1,bool reuseTransitions=false)
{
var definition=program.Spines[spine];var original=program.Charts.Slice(definition.ChartOffset,definition.ChartCount);var cells=original.Length-1;
if(lastCell<0)lastCell=cells-1;if(firstCell<0||lastCell<firstCell||lastCell>=cells)throw new ArgumentOutOfRangeException(nameof(firstCell));
var firstSupport=program.Surfaces[definition.First];var secondSupport=program.Surfaces[definition.Second];var rolling=firstSupport.IsBlend?firstSupport:secondSupport;
var child=program.Spines[rolling.Spine];var childCharts=program.Charts.Slice(child.ChartOffset,child.ChartCount);var nodes=program.GeneratedNodes;
Span<IntervalNumber> bounds=stackalloc IntervalNumber[9],state=stackalloc IntervalNumber[7];
var roots=new IntervalNumber[cells*7];var summaries=new CellSummary[cells];for(var i=0;i<cells;i++)summaries[i]=new();
var transitionStates=new string[cells];var cellStates=new string[cells];var footStates=new string[cells];
var transitions=0;var finite=0;var globalFeet=0;
try
{
    for(BufferOffset i=firstCell;i<=lastCell;i++)
    {
        var status=Bound(program,spine,i,original[i].Parameter,original[i].Parameter,bounds,roots.AsSpan(7*i,7),default,budget);
        if(status!=AlgorithmStatus.Success)throw new Unproven($"node={i} canonical root status={status}");
    }
    var endNode=(lastCell+1)%cells;
    if(endNode<firstCell||endNode>lastCell)
    {
        // Obtain the required boundary witness in the final new cell's end
        // equation. This does not rerun cell0's finite interval/foot gate.
        var status=Bound(program,spine,lastCell,original[lastCell+1].Parameter,original[lastCell+1].Parameter,bounds,roots.AsSpan(7*endNode,7),default,budget);
        Console.WriteLine($"RANGE_END_WITNESS node={endNode} key={nodes[definition.ChartOffset+lastCell+1].Key} from_cell={lastCell} at_native={original[lastCell+1].Parameter:R} status={status}; prior cyclic transition evidence remains separate");
        if(status!=AlgorithmStatus.Success)throw new Unproven($"range end node={endNode} status={status}");
    }
    if(reuseTransitions)Console.WriteLine($"PRIOR_TRANSITIONS count={cells} retained_from_hash_checked_evidence=True none_rerun=True; not counted as new checks");
    else for(BufferOffset i=0;i<cells;i++)
    {
        var next=(i+1)%cells;var a=nodes[definition.ChartOffset+i+1];var b=nodes[definition.ChartOffset+next];
        if(a.Key!=b.Key||!Same(a.Normal,b.Normal)||a.Distance!=b.Distance||!Same(a.NormalDerivative,b.NormalDerivative)||a.DistanceDerivative!=b.DistanceDerivative)
            throw new Unproven($"transition={i}/{next} shared coefficient identity");
        var status=Bound(program,spine,i,original[i+1].Parameter,original[i+1].Parameter,bounds,state,roots.AsSpan(7*next,7),budget);transitionStates[i]=status.ToString();
        Console.WriteLine($"TRANSITION cell={i}/{next} cyclic={next==0} shared_key={a.Key} identical_g_and_gT=True root_in_target_uniqueness_box={status} child_lift=False");
        if(status!=AlgorithmStatus.Success)throw new Unproven($"transition={i}/{next} shared root status={status}");transitions++;
    }
    for(BufferOffset i=firstCell;i<=lastCell;i++)
    {
        var next=(i+1)%cells;
        cellStates[i]="PartialOrUnproven";
        Cover(program,spine,i,original[i].Parameter,original[i+1].Parameter,roots.AsSpan(7*i,7),roots.AsSpan(7*next,7),0,summaries[i],
            childCharts[0].Parameter,childCharts[^1].Parameter,budget);
        cellStates[i]="Success";footStates[i]="Unproven";budget.Context=$"cell={i} finite-foot";
        finite++;Console.WriteLine($"FINITE_CELL cell={i} interval=[{original[i].Parameter:R},{original[i+1].Parameter:R}] whole_cell=Success connected_endpoint_roots=True leaves={summaries[i].Leaves} calls={budget.Count}");
        ProveUniqueFoot(child.Curve,summaries[i].State,childCharts[0].Parameter,childCharts[^1].Parameter,budget);globalFeet++;footStates[i]="Success";
        Console.WriteLine($"FOOT cell={i} whole_cell=UniqueFiniteFoot finite_child=True calls={budget.Count}");
    }
    Console.WriteLine($"CORE_COVERAGE range=[{firstCell},{lastCell}] finite={finite}/{lastCell-firstCell+1} new_transitions={transitions} prior_transitions={(reuseTransitions?cells:0)} unique_finite_foot={globalFeet}/{lastCell-firstCell+1} calls={budget.Count}/{budget.Limit}; P/S and further identity/owner controls remain required");
    Console.WriteLine("QUALIFICATION CoverageUnproven consumer_inverse_not_integrated=True published=False Boolean_not_run=True");
}
catch(Unproven e){Console.WriteLine($"STOP CoverageUnproven reason={e.Message} range=[{firstCell},{lastCell}] finite={finite}/{lastCell-firstCell+1} new_transitions={transitions} prior_transitions={(reuseTransitions?cells:0)} unique_finite_foot={globalFeet}/{lastCell-firstCell+1} calls={budget.Count}/{budget.Limit} published=False Boolean_not_run=True");}
for(var i=0;i<cells;i++)Console.WriteLine($"CELL_STATUS cell={i} in_current_range={i>=firstCell&&i<=lastCell} transition={transitionStates[i]??(reuseTransitions?"PriorEvidenceNotRerun":"NotRun")} finite={cellStates[i]??"NotRunInThisSegment"} finite_foot={footStates[i]??"NotRunInThisSegment"} owner=Unproven leaves={summaries[i].Leaves}");
}

static void Replay(string[] args,bool inspect)
{
    if(args.Length is not (3 or 7))throw new ArgumentException("Range replay requires first-cell,last-cell,prior-log,prior-sha256 together");
    var path=args[1];var expectedHash=args[2];var ranged=args.Length==7;
    using var file=File.OpenRead(PathFromRoot(path));using var reader=new BinaryReader(file);
    var hash=Convert.ToHexStringLower(SHA256.HashData(file));file.Position=0;
    if(!hash.Equals(expectedHash,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("frozen payload hash mismatch");
    if(FiniteProjectionSnapshot.ReadVersion(reader))throw new InvalidDataException("replay requires generated v2");
    var spine=reader.ReadInt32();var first=reader.ReadDouble();var last=reader.ReadDouble();FiniteProjectionSnapshot.Read<IntervalNumber>(reader);
    var surfaces=FiniteProjectionSnapshot.Read<BlendSurfaceInstruction>(reader);var spines=FiniteProjectionSnapshot.ReadSpines(reader,false);
    var charts=FiniteProjectionSnapshot.Read<BlendChartInstruction>(reader);var scalars=FiniteProjectionSnapshot.Read<double>(reader);var nodes=FiniteProjectionSnapshot.Read<SharedPlaneNode>(reader);
    if(reader.ReadString()!="GM unpublished candidate provenance v1")throw new InvalidDataException("provenance version");
    var length=reader.ReadInt32();if(length<0||length>file.Length-file.Position)throw new InvalidDataException("provenance length");var provenance=reader.ReadBytes(length);
    if(file.Position!=file.Length)throw new InvalidDataException("trailing payload bytes");
    var program=new NestedBlendProgram(surfaces,spines,charts,scalars,generatedNodes:nodes);var definition=spines[spine];
    if(definition.MapKind!=SpineMapKind.SharedPlaneGenerated||first!=charts[definition.ChartOffset].Parameter||last!=charts[definition.ChartOffset+definition.ChartCount-1].Parameter)
        throw new InvalidDataException("generated kind or finite range");
    for(var cell=0;cell<definition.ChartCount-1;cell++)if(SpineParameterMap.Prepare(program,spine,cell,out _)!=AlgorithmStatus.Success)throw new InvalidDataException("prepared payload");
    using var identity=JsonDocument.Parse(provenance);
    Console.WriteLine($"REPLAY_INPUT sha256={hash} expected_match=True kind={definition.MapKind} nodes={definition.ChartCount} candidate_preparation=False finite=[{first:R},{last:R}] candidate_generation={identity.RootElement.GetProperty("candidateGeneration").GetInt32()} provenance_sha256={Convert.ToHexStringLower(SHA256.HashData(provenance))}");
    BufferOffset firstCell=0,lastCell=definition.ChartCount-2;
    if(ranged)
    {
        firstCell=int.Parse(Flag(args,"--first-cell="),System.Globalization.CultureInfo.InvariantCulture);lastCell=int.Parse(Flag(args,"--last-cell="),System.Globalization.CultureInfo.InvariantCulture);
        if(firstCell<0||lastCell<firstCell||lastCell>=definition.ChartCount-1)throw new ArgumentOutOfRangeException(nameof(firstCell));
        var prior=File.ReadAllBytes(PathFromRoot(Flag(args,"--prior-log=")));var priorHash=Convert.ToHexStringLower(SHA256.HashData(prior));
        if(!priorHash.Equals(Flag(args,"--prior-sha256="),StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("prior evidence hash");
        if(!System.Text.Encoding.UTF8.GetString(prior).Contains($"REPLAY_INPUT sha256={hash} expected_match=True",StringComparison.Ordinal))throw new InvalidDataException("prior evidence payload identity");
        var keys=string.Join(',',nodes.AsSpan(definition.ChartOffset,definition.ChartCount).ToArray().Select(a=>$"{a.Key}@{a.Parameter:R}"));
        var rolling=surfaces[definition.First].IsBlend?surfaces[definition.First]:surfaces[definition.Second];var child=spines[rolling.Spine];var childCharts=charts.AsSpan(child.ChartOffset,child.ChartCount);
        if(SpineParameterMap.Periodic(child))throw new InvalidDataException("finite child branch changed");
        Console.WriteLine($"SEGMENT_LINK prior_log_sha256={priorHash} prior_payload_identity=True prior_evidence_not_copied_as_new_proof=True range=[{firstCell},{lastCell}] support0={identity.RootElement.GetProperty("support0Tag").GetInt32()}/{identity.RootElement.GetProperty("support0Generation").GetInt32()} support1={identity.RootElement.GetProperty("support1Tag").GetInt32()}/{identity.RootElement.GetProperty("support1Generation").GetInt32()} child=[{childCharts[0].Parameter:R},{childCharts[^1].Parameter:R}] {child.StartType}/{child.EndType}");
        Console.WriteLine($"SEGMENT_NODE_IDENTITY ordered_keys_and_T={keys}");
    }
    if(inspect){Console.WriteLine("INSPECT_ONLY joint_bound_queries=0 proof_queries=0 candidate_bytes_unchanged=True");return;}
    var budget=new ProofBudget(ranged?2048:1024);
    Console.WriteLine($"REPLAY_BUDGET max_queries={budget.Limit} max_depth=8 preparation_queries_not_repeated=78 prior_92d_queries={(ranged?1024:0)} cumulative_ceiling={(ranged?3072:1024)}; no geometry or proof threshold changes");
    Qualify(program,spine,budget,firstCell,lastCell,ranged);
    if(ranged)Console.WriteLine($"SEGMENT_WORK current_calls={budget.Count} prior_92d_calls=1024 cumulative_92d_calls={budget.Count+1024}/3072; historical pre92d failed pass remains separate");
    Environment.ExitCode=1;
}
static string Flag(string[] args,string prefix)=>args.Skip(3).Single(a=>a.StartsWith(prefix,StringComparison.Ordinal))[prefix.Length..];

static void Cover(in NestedBlendProgram program,BufferOffset spine,BufferOffset cell,double first,double last,ReadOnlySpan<IntervalNumber> left,ReadOnlySpan<IntervalNumber> right,
    BufferCount depth,CellSummary summary,double childFirst,double childLast,ProofBudget budget)
{
    Span<IntervalNumber> required=stackalloc IntervalNumber[7],state=stackalloc IntervalNumber[7],bounds=stackalloc IntervalNumber[9];
    for(var i=0;i<7;i++)required[i]=IntervalNumber.Hull(left[i],right[i]);
    var status=Bound(program,spine,cell,first,last,bounds,state,required,budget);var regular=false;var regularityDetail="not_evaluated";
    if(status==AlgorithmStatus.Success)
    {
        status=SpineParameterMap.Prepare(program,spine,cell,out var prepared);if(status!=AlgorithmStatus.Success)throw new Unproven("prepared cell");
        budget.Spend("regularity.gauge");GeneratedPlaneParameterMap.Interval(prepared,new(new(first,last),1),out var normal,out _,out _,out _);
        var position=new IntervalVector(state[0],state[1],state[2]);
        status=SpineParameterMap.Interval(prepared,new(new(first,last),1),position,out var residual);if(status!=AlgorithmStatus.Success)throw new Unproven("regularity residual");
        var speed=-residual.Derivative;
        var norm=normal.Norm().Value;
        regular=norm.Lower>0&&speed.Lower>0&&state[6].Lower>=childFirst&&state[6].Upper<=childLast;
        regularityDetail=$"Nnorm=[{norm.Lower:R},{norm.Upper:R}] minus_gT=[{speed.Lower:R},{speed.Upper:R}] childU=[{state[6].Lower:R},{state[6].Upper:R}] finite_child=[{childFirst:R},{childLast:R}]";
        if(regular)
        {
            summary.Include(state);Console.WriteLine($"LEAF cell={cell} domain=[{first:R},{last:R}] depth={depth} normal_nonzero=True minus_gT=[{speed.Lower:R},{speed.Upper:R}] child=[{state[6].Lower:R},{state[6].Upper:R}] joint_contraction=True endpoint_identity=True");return;
        }
    }
    if(depth==8)throw new Unproven($"cell={cell} finite_piece=[{first:R},{last:R}] depth8 status={status} regularity={regularityDetail}");
    var middle=first+(last-first)*.5;if(!(first<middle&&middle<last))throw new Unproven($"cell={cell} parameter resolution");
    Span<IntervalNumber> mid=stackalloc IntervalNumber[7];status=Bound(program,spine,cell,middle,middle,bounds,mid,default,budget);
    if(status!=AlgorithmStatus.Success)throw new Unproven($"cell={cell} midpoint root status={status}");
    Cover(program,spine,cell,first,middle,left,mid,depth+1,summary,childFirst,childLast,budget);
    Cover(program,spine,cell,middle,last,mid,right,depth+1,summary,childFirst,childLast,budget);
}
static void ProveUniqueFoot(in ParametricSpineCurve curve,ReadOnlySpan<IntervalNumber> state,double first,double last,ProofBudget budget)
{
    var point=new IntervalVector(state[0],state[1],state[2]);var margin=(last-first)/32;
    var lo=Math.Max(first,state[6].Lower-margin);var hi=Math.Min(last,state[6].Upper+margin);
    budget.Spend($"foot.derivative u=[{lo:R},{hi:R}]");Foot(curve,point,new(lo,hi),out _,out var derivative);
    if(!(derivative.Upper<0))throw new Unproven($"nearest-foot derivative window=[{lo:R},{hi:R}] derivative=[{derivative.Lower:R},{derivative.Upper:R}]");
    Sign(curve,point,first,lo,true,0,budget);Sign(curve,point,hi,last,false,0,budget);
}
static void Sign(in ParametricSpineCurve curve,in IntervalVector point,double first,double last,bool positive,BufferCount depth,ProofBudget budget)
{
    if(first==last)return;budget.Spend($"foot.exclusion u=[{first:R},{last:R}] depth={depth}");Foot(curve,point,new(first,last),out var value,out _);
    if(positive?value.Lower>0:value.Upper<0)return;
    if(depth==8)throw new Unproven($"other-foot-unexcluded window=[{first:R},{last:R}] h=[{value.Lower:R},{value.Upper:R}] side={(positive?"left":"right")} depth8");
    var middle=first+(last-first)*.5;if(!(first<middle&&middle<last))throw new Unproven("foot interval resolution");
    Sign(curve,point,first,middle,positive,depth+1,budget);Sign(curve,point,middle,last,positive,depth+1,budget);
}
static void Foot(in ParametricSpineCurve curve,in IntervalVector point,IntervalNumber u,out IntervalNumber value,out IntervalNumber derivative)
{
    var status=SpineParameterMap.Interval(curve,new(u,1),out var center,out var tangent);if(status!=AlgorithmStatus.Success)throw new Unproven("explicit foot interval");
    var second=new IntervalVector(tangent.X.Derivative,tangent.Y.Derivative,tangent.Z.Derivative);
    var delta=point-center;value=IntervalVector.Dot(delta,tangent).Value;
    derivative=(IntervalVector.Dot(delta,second)-IntervalVector.Dot(tangent,tangent)).Value;
}
static AlgorithmStatus Bound(in NestedBlendProgram program,BufferOffset spine,BufferOffset cell,double first,double last,Span<IntervalNumber> bounds,Span<IntervalNumber> state,ReadOnlySpan<IntervalNumber> required,ProofBudget budget)
{
    budget.Context=$"cell={cell} domain=[{first:R},{last:R}]";budget.Spend("joint.bound");var view=CellView(program,spine,cell);
    return JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(first,last,0,0),bounds,capture:state,require:required);
}
static NestedBlendProgram CellView(in NestedBlendProgram program,BufferOffset spine,BufferOffset cell)
{
    var definitions=program.Spines.ToArray();definitions[spine].ChartOffset+=cell;definitions[spine].ChartCount=2;
    return program.WithSpines(definitions);
}
static Snapshot Load(string path)
{
    using var file=File.OpenRead(PathFromRoot(path));using var reader=new BinaryReader(file);
    var hash=Convert.ToHexStringLower(SHA256.HashData(file));file.Position=0;if(!FiniteProjectionSnapshot.ReadVersion(reader))throw new InvalidDataException("single preparation requires original v1");
    var result=new Snapshot{Hash=hash,Spine=reader.ReadInt32(),First=reader.ReadDouble(),Last=reader.ReadDouble(),Witness=FiniteProjectionSnapshot.Read<IntervalNumber>(reader)};
    var at=file.Position;result.ProgramHash=Convert.ToHexStringLower(SHA256.HashData(file));file.Position=at;
    result.Surfaces=FiniteProjectionSnapshot.Read<BlendSurfaceInstruction>(reader);result.Spines=FiniteProjectionSnapshot.ReadSpines(reader,true);
    result.Charts=FiniteProjectionSnapshot.Read<BlendChartInstruction>(reader);result.Scalars=FiniteProjectionSnapshot.Read<double>(reader);
    if(file.Position!=file.Length)throw new InvalidDataException("snapshot trailing bytes");Console.WriteLine($"INPUT path={path} sha256={hash}");return result;
}
static void Write<T>(BinaryWriter writer,T[] data)where T:unmanaged
{writer.Write(Unsafe.SizeOf<T>());writer.Write(data.Length);writer.Write(MemoryMarshal.AsBytes(data.AsSpan()));}
static string PathFromRoot(string value)=>Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Source())!,"..",value));
static string Source([CallerFilePath]string value="")=>value;
static double Dot(in KernelVector3 a,in KernelVector3 b)=>a.X*b.X+a.Y*b.Y+a.Z*b.Z;
static KernelVector3 Sub(in KernelVector3 a,in KernelVector3 b)=>new(){X=a.X-b.X,Y=a.Y-b.Y,Z=a.Z-b.Z};
static KernelVector3 Scale(in KernelVector3 a,double b)=>new(){X=a.X*b,Y=a.Y*b,Z=a.Z*b};
static bool Same(in KernelVector3 a,in KernelVector3 b)=>a.X.Equals(b.X)&&a.Y.Equals(b.Y)&&a.Z.Equals(b.Z);
sealed class Snapshot
{
    internal string Hash="",ProgramHash="";
    internal BufferOffset Spine;
    internal double First,Last;
    internal IntervalNumber[] Witness=[];
    internal BlendSurfaceInstruction[] Surfaces=[];
    internal BlendSpineInstruction[] Spines=[];
    internal BlendChartInstruction[] Charts=[];
    internal double[] Scalars=[];
}
sealed class CellSummary
{
    internal IntervalNumber[] State=new IntervalNumber[7];
    internal BufferCount Leaves;
    internal void Include(ReadOnlySpan<IntervalNumber> state)
    {for(var i=0;i<7;i++)State[i]=Leaves==0?state[i]:IntervalNumber.Hull(State[i],state[i]);Leaves++;}
}
sealed class ProofBudget(BufferCount limit=1024)
{
    internal BufferCount Count;
    internal string Context="none";
    internal readonly BufferCount Limit=limit;
    internal void Spend(string phase){if(Count==Limit)throw new Unproven($"budget{Limit} exhausted at "+phase+" "+Context);Count++;}
}
sealed class Unproven(string message):Exception(message);
