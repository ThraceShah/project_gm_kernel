#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property AllowUnsafeBlocks=true
#:property UseFiniteProjectionSnapshot=true
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ProjectGmKernel.Native.Runtime;
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Bounds;
using ProjectGmKernel.Native.Geometry.Evaluation;

if(args.Length==0)throw new ArgumentException("Provide a project-relative projection snapshot path");
var path=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Source())!,"..",args[0]));
using var file=File.OpenRead(path);using var reader=new BinaryReader(file);
Console.WriteLine($"SNAPSHOT sha256={Convert.ToHexStringLower(SHA256.HashData(file))}");file.Position=0;
var legacy=FiniteProjectionSnapshot.ReadVersion(reader);
var spine=reader.ReadInt32();var first=reader.ReadDouble();var last=reader.ReadDouble();
var witness=Read<IntervalNumber>(reader);var surfaces=Read<BlendSurfaceInstruction>(reader);
var spines=FiniteProjectionSnapshot.ReadSpines(reader,legacy);var charts=Read<BlendChartInstruction>(reader);var scalars=Read<double>(reader);
var generatedNodes=legacy?[]:Read<SharedPlaneNode>(reader);
var negative=args.Contains("--wrong-phase")||args.Contains("--exclude-root");
if(args.Contains("--wrong-phase"))witness[6]+=.01;
if(args.Contains("--exclude-root"))last=first+(last-first)*.5;
var program=new NestedBlendProgram(surfaces,spines,charts,scalars,generatedNodes:generatedNodes);var watch=Stopwatch.StartNew();
var definition=spines[spine];var anchors=charts.AsSpan(definition.ChartOffset,definition.ChartCount);
var closed=anchors[0].Position.X==anchors[^1].Position.X&&anchors[0].Position.Y==anchors[^1].Position.Y&&anchors[0].Position.Z==anchors[^1].Position.Z;
Console.WriteLine($"CARRIER charts={definition.ChartCount} start={definition.StartType} end={definition.EndType} same_terminal_position={closed} chordal_error={definition.ChordalError:R}");
var transition=args.FirstOrDefault(a=>a.StartsWith("--transition-cell="));
if(transition!=null)
{
    var cell=int.Parse(transition["--transition-cell=".Length..],System.Globalization.CultureInfo.InvariantCulture);
    if(cell<0||cell+2>=anchors.Length)throw new ArgumentOutOfRangeException(nameof(cell));
    var knot=anchors[cell+1].Parameter;
    Span<IntervalNumber> left=stackalloc IntervalNumber[7],right=stackalloc IntervalNumber[7],self=stackalloc IntervalNumber[7];
    var leftStatus=BoundNativeCell(program,spine,cell,knot,left);
    var rightStatus=BoundNativeCell(program,spine,cell+1,knot,right);
    var selfStatus=BoundNativeCell(program,spine,cell,knot,self);
    var sameCell=leftStatus==AlgorithmStatus.Success&&selfStatus==AlgorithmStatus.Success;
    if(sameCell)for(var i=0;i<7;i++)sameCell&=left[i].Lower==self[i].Lower&&left[i].Upper==self[i].Upper;
    Console.WriteLine($"TRANSITION_ONLY cell={cell}/{cell+1} knot={knot:R} left={leftStatus} right={rightStatus} identical_equation_positive={sameCell}");
    var physicalGap=false;
    if(leftStatus==AlgorithmStatus.Success&&rightStatus==AlgorithmStatus.Success)
        for(var i=0;i<7;i++)
        {
            var separated=left[i].Upper<right[i].Lower||right[i].Upper<left[i].Lower;
            if(i<3)physicalGap|=separated;
            Console.WriteLine($"ENDPOINT {i} left=[{left[i].Lower:R},{left[i].Upper:R}] right=[{right[i].Lower:R},{right[i].Upper:R}] separated={separated}");
        }
    Span<IntervalNumber> required=stackalloc IntervalNumber[7];
    var requireLeft=BoundNativeCell(program,spine,cell,knot,required,witness);
    var requireRight=BoundNativeCell(program,spine,cell+1,knot,required,witness);
    var position=new IntervalVector(witness[0],witness[1],witness[2]);
    var leftGauge=Gauge(anchors[cell],position);var rightGauge=Gauge(anchors[cell+1],position);
    Console.WriteLine($"SOURCE_GAUGE left=[{leftGauge.Lower:R},{leftGauge.Upper:R}] contains_knot={leftGauge.Lower<=knot&&knot<=leftGauge.Upper} right=[{rightGauge.Lower:R},{rightGauge.Upper:R}] contains_knot={rightGauge.Lower<=knot&&knot<=rightGauge.Upper}");
    Console.WriteLine($"INITIAL_BOX_REQUIRE left={requireLeft} right={requireRight}; these statuses alone do not prove the source gauge premise");
    Console.WriteLine($"TRANSITION_ONLY physical_gap={physicalGap}; whole finite atlas remains unqualified");
    Environment.ExitCode=args.Contains("--transition-self-control")?(sameCell?0:1):(physicalGap?1:2);return;
}
var error=KernelRuntime.TestLocateSharedChart(program,spine,first,last,witness,out var result);
Console.WriteLine($"ACTUAL projection error={error} station=[{result.Lower:R},{result.Upper:R}] ms={watch.Elapsed.TotalMilliseconds:R} domain=[{first:R},{last:R}] expected_rejection={negative}");
for(var i=0;i<witness.Length;i++)Console.WriteLine($"WITNESS {i} [{witness[i].Lower:R},{witness[i].Upper:R}]");
if(args.Contains("--details"))
{
    var data=spines[spine];var native=charts.AsSpan(data.ChartOffset,data.ChartCount);
    Span<IntervalNumber> bounds=stackalloc IntervalNumber[9],captured=stackalloc IntervalNumber[7];
    var point=new IntervalVector(witness[0],witness[1],witness[2]);
    for(var i=0;i<native.Length-1;i++)
    {
        var frame=native[i];var a=Math.Max(first,frame.Parameter);var b=Math.Min(last,native[i+1].Parameter);
        var projected=frame.Parameter+frame.Scale*IntervalVector.Dot(new IntervalVector(frame.Chord),point-new IntervalVector(frame.Position)).Value;
        Console.WriteLine($"FRAME {i} native=[{a:R},{b:R}] position=({frame.Position.X:R},{frame.Position.Y:R},{frame.Position.Z:R}) chord=({frame.Chord.X:R},{frame.Chord.Y:R},{frame.Chord.Z:R}) scale={frame.Scale:R} projected=[{projected.Lower:R},{projected.Upper:R}]");
        var lo=Math.Max(a,projected.Lower);var hi=Math.Min(b,projected.Upper);if(hi<lo)continue;
        var box=new SurfaceParameterBox(lo,hi,0,0);
        var status=JointNestedBlendEvaluation.BoundSpine(program,spine,box,bounds);
        Console.WriteLine($"CELL {i} status={status}");if(status!=AlgorithmStatus.Success)continue;
        for(var j=0;j<3;j++)Console.WriteLine($"POSITION {j} [{bounds[j].Lower:R},{bounds[j].Upper:R}] source=[{witness[j].Lower:R},{witness[j].Upper:R}] separated={bounds[j].Upper<witness[j].Lower||witness[j].Upper<bounds[j].Lower}");
        status=JointNestedBlendEvaluation.BoundSharedSpineWitness(program,spine,box,bounds,capture:captured);
        Console.WriteLine($"CAPTURE status={status}");
        if(status==AlgorithmStatus.Success)for(var j=3;j<7;j++)Console.WriteLine($"STATE {j} [{captured[j].Lower:R},{captured[j].Upper:R}] source=[{witness[j].Lower:R},{witness[j].Upper:R}]");
    }
}
Environment.ExitCode=negative?(error!=0?0:1):(error==0?0:1);
static string Source([CallerFilePath]string value="")=>value;
static IntervalNumber Gauge(in BlendChartInstruction frame,in IntervalVector point)
    =>frame.Parameter+frame.Scale*IntervalVector.Dot(new IntervalVector(frame.Chord),point-new IntervalVector(frame.Position)).Value;
static AlgorithmStatus BoundNativeCell(in NestedBlendProgram program,int spine,int cell,double station,Span<IntervalNumber> capture,
    ReadOnlySpan<IntervalNumber> required=default)
{
    Span<BlendSpineInstruction> definitions=stackalloc BlendSpineInstruction[program.Spines.Length];program.Spines.CopyTo(definitions);
    definitions[spine].ChartOffset+=cell;definitions[spine].ChartCount=2;
    var view=program.WithSpines(definitions);
    Span<IntervalNumber> bounds=stackalloc IntervalNumber[9];
    return JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(station,station,0,0),bounds,capture:capture,require:required);
}
static T[] Read<T>(BinaryReader reader)where T:unmanaged
{
    var size=reader.ReadInt32();var count=reader.ReadInt32();if(size!=Unsafe.SizeOf<T>())throw new Exception("snapshot layout mismatch");
    return MemoryMarshal.Cast<byte,T>(reader.ReadBytes(checked(size*count))).ToArray();
}
