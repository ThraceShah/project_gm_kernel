#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property AllowUnsafeBlocks=true
#:property UseFiniteProjectionSnapshot=true
global using BlendSpineIndex=System.Int32;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ProjectGmKernel.Native.Runtime;
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Bounds;
using ProjectGmKernel.Native.Geometry.Evaluation;

// One unpublished preparation, never a density/point-projection retry loop.
// A separated endpoint tube disproves this candidate's transition. Overlapping
// tubes do not prove a common root and remain explicitly unqualified.
if(args.Length!=3)throw new ArgumentException("P snapshot, S snapshot, new candidate output (project-relative)");
var source=Load(args[0]);var control=Load(args[1]);
if(source.Spine!=control.Spine||!ProgramHash(source).SequenceEqual(ProgramHash(control)))throw new Exception("P/S program mismatch");
var spine=source.Spine;var definition=source.Spines[spine];
var original=source.Charts.AsSpan(definition.ChartOffset,definition.ChartCount);
var first=source.Surfaces[definition.First];var second=source.Surfaces[definition.Second];
var rolling=first.IsBlend?first:second;var plane=first.IsBlend?second:first;
if(first.IsBlend==second.IsBlend||plane.IsBSpline||plane.Analytic.Kind!=SurfaceClass.Plane
    ||Math.Abs(rolling.Range0)!=Math.Abs(rolling.Range1)
    ||source.Spines[rolling.Spine].Curve.Kind is not (CurveClass.Circle or CurveClass.Ellipse)
    ||definition.StartType!=LimitType.Help||definition.EndType!=LimitType.Help
    ||!Same(original[0].Position,original[^1].Position))throw new Exception("outside unpublished closed plane/explicit-rolling candidate scope");
var count=original.Length;var positions=new KernelVector3[count];var tangents=new KernelVector3[count];var uv=new double[4*count];
var program=source.View;var motion=0.0;
Span<IntervalNumber> bounds=stackalloc IntervalNumber[9],state=stackalloc IntervalNumber[7];
Span<KernelVector3> jet=stackalloc KernelVector3[2];Span<double> contacts=stackalloc double[4];
for(BufferOffset i=0;i<count-1;i++)
{
    var definitions=(BlendSpineInstruction[])source.Spines.Clone();definitions[spine].ChartOffset+=i;definitions[spine].ChartCount=2;
    var cell=new NestedBlendProgram(source.Surfaces,definitions,source.Charts,source.Scalars);var t=original[i].Parameter;
    var status=JointNestedBlendEvaluation.BoundSharedSpineWitness(cell,spine,new(t,t,0,0),bounds,capture:state);
    Console.WriteLine($"PREPARE node={i} canonical_cell={i} status={status}");
    if(status!=AlgorithmStatus.Success)throw new Exception("one bounded preparation failed before map construction");
    positions[i]=new(){X=state[0].Midpoint,Y=state[1].Midpoint,Z=state[2].Midpoint};
    status=JointNestedBlendEvaluation.EvaluateSpine(cell,spine,t,1,jet);
    if(status!=AlgorithmStatus.Success)throw new Exception("candidate tangent unavailable");
    var length=Math.Sqrt(jet[1].X*jet[1].X+jet[1].Y*jet[1].Y+jet[1].Z*jet[1].Z);
    tangents[i]=new(){X=jet[1].X/length,Y=jet[1].Y/length,Z=jet[1].Z/length};
    status=JointNestedBlendEvaluation.BoundSpineAnchor(cell,spine,t,bounds,contacts);
    if(status!=AlgorithmStatus.Success)throw new Exception("candidate paired UV unavailable");
    contacts.CopyTo(uv.AsSpan(4*i,4));
    var previous=i==0?count-2:i-1;
    var left=(new IntervalVector(original[i].Position)-new IntervalVector(original[previous].Position)).Norm().Value;
    var right=(new IntervalVector(original[i+1].Position)-new IntervalVector(original[i].Position)).Norm().Value;
    var moved=(new IntervalVector(positions[i])-new IntervalVector(original[i].Position)).Norm().Value;
    var rootMotion=(new IntervalVector(state[0],state[1],state[2])-new IntervalVector(original[i].Position)).Norm().Value;
    if(!moved.Finite||!rootMotion.Finite||Math.Max(moved.Upper,rootMotion.Upper)>=(.5*new IntervalNumber(Math.Min(left.Lower,right.Lower))).Lower)
        throw new Exception("candidate leaves disjoint seed repair neighborhood");
    motion=Math.Max(motion,moved.Upper);
}
// This supplies a periodic seed, not a cyclic root/transition certificate.
positions[^1]=positions[0];tangents[^1]=tangents[0];uv.AsSpan(0,4).CopyTo(uv.AsSpan(4*(count-1),4));
var parameters=new double[count];var scales=new double[count-1];var chords=new KernelVector3[count-1];
var map=OriginalChartParameterMap.Build(positions,tangents,0,1,parameters,scales,chords,out var cells,out var failure);
Console.WriteLine($"PREPARE map={map} failure={failure} cells={cells} motion_upper={motion:R} attempts=1");
if(map!=AlgorithmStatus.Success)throw new Exception("single candidate map rejected");
var candidate=source.Copy();
for(BufferOffset i=0;i<count;i++)
{
    ref var frame=ref candidate.Charts[definition.ChartOffset+i];
    frame.Position=positions[i];frame.Parameter=parameters[i];frame.Scale=i<count-1?scales[i]:1;frame.Chord=i<count-1?chords[i]:default;
    frame.FirstU=uv[4*i];frame.FirstV=uv[4*i+1];frame.SecondU=uv[4*i+2];frame.SecondV=uv[4*i+3];
}
candidate.Spines[spine].ChordalError=(new IntervalNumber(definition.ChordalError)+motion).Upper;
candidate.First=parameters[0];candidate.Last=parameters[^1];
Save(candidate,args[2]);Console.WriteLine($"CANDIDATE program_sha256={Convert.ToHexStringLower(ProgramHash(candidate))} finite=[{candidate.First:R},{candidate.Last:R}] published=False");
program=candidate.View;
var pError=KernelRuntime.TestLocateSharedChart(program,spine,candidate.First,candidate.Last,source.Witness,out var p);
var sError=KernelRuntime.TestLocateSharedChart(program,spine,candidate.First,candidate.Last,control.Witness,out var s);
Console.WriteLine($"CANDIDATE P error={pError} station=[{p.Lower:R},{p.Upper:R}] S error={sError} station=[{s.Lower:R},{s.Upper:R}] strict_S_before_P={pError==0&&sError==0&&s.Upper<p.Lower}");
var frames=candidate.Charts.AsSpan(definition.ChartOffset,count);var tubeSuccess=0;var tubeUnproven=0;
for(BufferOffset cell=0;cell<cells;cell++)
{
    var calls=0;var leaves=0;var status=CoverCell(program,spine,cell,frames[cell].Parameter,frames[cell+1].Parameter,0,ref calls,ref leaves);
    if(status)tubeSuccess++;else tubeUnproven++;
    Console.WriteLine($"FINITE_CELL cell={cell} whole_declared_interval_tube={(status?"Success":"Unproven")} bound_calls={calls} certified_leaves={leaves} global_branch_coverage=Unproven");
}
var disjoint=0;var unresolved=0;Span<IntervalNumber> leftState=stackalloc IntervalNumber[7],rightState=stackalloc IntervalNumber[7];
for(BufferOffset cell=0;cell<cells;cell++)
{
    var next=(cell+1)%cells;var cyclic=next==0;
    var leftStatus=BoundCell(program,spine,cell,frames[cell+1].Parameter,frames[cell+1].Parameter,bounds,leftState);
    var rightStation=cyclic?frames[0].Parameter:frames[cell+1].Parameter;
    var rightStatus=BoundCell(program,spine,next,rightStation,rightStation,bounds,rightState);
    var gap=false;
    if(leftStatus==AlgorithmStatus.Success&&rightStatus==AlgorithmStatus.Success)
        for(BufferOffset axis=0;axis<3;axis++)gap|=leftState[axis].Upper<rightState[axis].Lower||rightState[axis].Upper<leftState[axis].Lower;
    if(gap)disjoint++;else unresolved++;
    Console.WriteLine($"TRANSITION cell={cell}/{next} cyclic={cyclic} left={leftStatus} right={rightStatus} status={(gap?"DisjointPhysicalRoots":"CommonRootUnproven")}");
    if(leftStatus==AlgorithmStatus.Success&&rightStatus==AlgorithmStatus.Success)
        for(BufferOffset axis=0;axis<7;axis++)Console.WriteLine($"TRANSITION_STATE cell={cell}/{next} axis={axis} left=[{leftState[axis].Lower:R},{leftState[axis].Upper:R}] right=[{rightState[axis].Lower:R},{rightState[axis].Upper:R}]");
}
Console.WriteLine($"QUALIFICATION CoverageUnproven finite_tubes={tubeSuccess}/{cells} finite_tubes_unproven={tubeUnproven} disjoint_transitions={disjoint} common_root_unproven={unresolved} published=False Boolean_not_run=True");
Environment.ExitCode=1;

static bool CoverCell(in NestedBlendProgram program,BlendSpineIndex spine,BufferOffset cell,double first,double last,BufferCount depth,ref BufferCount calls,ref BufferCount leaves)
{
    Span<IntervalNumber> bounds=stackalloc IntervalNumber[9];calls++;
    var status=BoundCell(program,spine,cell,first,last,bounds);
    if(status==AlgorithmStatus.Success){leaves++;return true;}
    if(depth==8||status is not AlgorithmStatus.NotConverged)return false;
    var middle=first+(last-first)*.5;if(!(first<middle&&middle<last))return false;
    var left=CoverCell(program,spine,cell,first,middle,depth+1,ref calls,ref leaves);
    var right=CoverCell(program,spine,cell,middle,last,depth+1,ref calls,ref leaves);
    return left&&right;
}
static AlgorithmStatus BoundCell(in NestedBlendProgram program,BlendSpineIndex spine,BufferOffset cell,double first,double last,Span<IntervalNumber> bounds,Span<IntervalNumber> capture=default)
{
    Span<BlendSpineInstruction> definitions=stackalloc BlendSpineInstruction[program.Spines.Length];program.Spines.CopyTo(definitions);
    definitions[spine].ChartOffset+=cell;definitions[spine].ChartCount=2;
    var view=new NestedBlendProgram(program.Surfaces,definitions,program.Charts,program.Scalars);
    return JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(first,last,0,0),bounds,capture:capture);
}
static bool Same(in KernelVector3 a,in KernelVector3 b)=>a.X==b.X&&a.Y==b.Y&&a.Z==b.Z;
static string Source([CallerFilePath]string value="")=>value;
static string PathFromRoot(string value)=>Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Source())!,"..",value));
static Snapshot Load(string name)
{
    using var file=File.OpenRead(PathFromRoot(name));using var reader=new BinaryReader(file);
    Console.WriteLine($"INPUT path={name} sha256={Convert.ToHexStringLower(SHA256.HashData(file))}");file.Position=0;
    if(!FiniteProjectionSnapshot.ReadVersion(reader))throw new InvalidDataException("old candidate preparation accepts only original v1 input");
    return new(){Spine=reader.ReadInt32(),First=reader.ReadDouble(),Last=reader.ReadDouble(),Witness=Read<IntervalNumber>(reader),
        Surfaces=Read<BlendSurfaceInstruction>(reader),Spines=FiniteProjectionSnapshot.ReadSpines(reader,legacy:true),Charts=Read<BlendChartInstruction>(reader),Scalars=Read<double>(reader)};
}
static T[] Read<T>(BinaryReader reader)where T:unmanaged
{
    var size=reader.ReadInt32();var count=reader.ReadInt32();if(size!=Unsafe.SizeOf<T>())throw new Exception("snapshot layout mismatch");
    var data=reader.ReadBytes(checked(size*count));if(data.Length!=size*count)throw new EndOfStreamException();
    return MemoryMarshal.Cast<byte,T>(data).ToArray();
}
static byte[] ProgramHash(Snapshot data)
{
    using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    hash.AppendData(MemoryMarshal.AsBytes(data.Surfaces.AsSpan()));hash.AppendData(MemoryMarshal.AsBytes(data.Spines.AsSpan()));
    hash.AppendData(MemoryMarshal.AsBytes(data.Charts.AsSpan()));hash.AppendData(MemoryMarshal.AsBytes(data.Scalars.AsSpan()));return hash.GetHashAndReset();
}
static void Save(Snapshot data,string name)
{
    using(var file=new FileStream(PathFromRoot(name),FileMode.CreateNew))
    using(var writer=new BinaryWriter(file))
    {
        writer.Write("GM finite projection v1");writer.Write(data.Spine);writer.Write(data.First);writer.Write(data.Last);
        Write(writer,data.Witness);Write(writer,data.Surfaces);FiniteProjectionSnapshot.WriteLegacySpines(writer,data.Spines);Write(writer,data.Charts);Write(writer,data.Scalars);
    }
    using var saved=File.OpenRead(PathFromRoot(name));Console.WriteLine($"FROZEN path={name} sha256={Convert.ToHexStringLower(SHA256.HashData(saved))}");
}
static void Write<T>(BinaryWriter writer,T[] data)where T:unmanaged
{writer.Write(Unsafe.SizeOf<T>());writer.Write(data.Length);writer.Write(MemoryMarshal.AsBytes(data.AsSpan()));}
sealed class Snapshot
{
    internal BlendSpineIndex Spine;
    internal double First,Last;
    internal IntervalNumber[] Witness=[];
    internal BlendSurfaceInstruction[] Surfaces=[];
    internal BlendSpineInstruction[] Spines=[];
    internal BlendChartInstruction[] Charts=[];
    internal double[] Scalars=[];
    internal NestedBlendProgram View=>new(Surfaces,Spines,Charts,Scalars);
    internal Snapshot Copy()=>new(){Spine=Spine,First=First,Last=Last,Witness=(IntervalNumber[])Witness.Clone(),Surfaces=(BlendSurfaceInstruction[])Surfaces.Clone(),
        Spines=(BlendSpineInstruction[])Spines.Clone(),Charts=(BlendChartInstruction[])Charts.Clone(),Scalars=(double[])Scalars.Clone()};
}
