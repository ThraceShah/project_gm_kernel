#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property UseFiniteProjectionSnapshot=true
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

if(args.Length!=2)throw new ArgumentException("Original frozen P and S paths (project-relative)");
var p=Load(args[0]);var s=Load(args[1]);
if(p.Spine!=s.Spine||p.First!=s.First||p.Last!=s.Last||!Same(p.Surfaces,s.Surfaces)||!Same(p.Spines,s.Spines)||!Same(p.Charts,s.Charts)||!Same(p.Scalars,s.Scalars))throw new Exception("P/S program mismatch");
if(p.Spines.Any(a=>a.MapKind!=SpineMapKind.OriginalChart))throw new Exception("legacy map conversion");
var program=new NestedBlendProgram(p.Surfaces,p.Spines,p.Charts,p.Scalars);
Check("A0_P",KernelRuntime.TestLocateSharedChart(program,p.Spine,p.First,p.Last,p.Witness,out _),67);
Check("A0_S",KernelRuntime.TestLocateSharedChart(program,p.Spine,p.First,p.Last,s.Witness,out _),0);
var phase=(IntervalNumber[])s.Witness.Clone();phase[6]+=.01;
Check("A0_wrong_phase",KernelRuntime.TestLocateSharedChart(program,p.Spine,p.First,p.Last,phase,out _),157);
Check("A0_excluded_trim",KernelRuntime.TestLocateSharedChart(program,p.Spine,p.First,p.First+(p.Last-p.First)*.5,s.Witness,out _),67);
Reject("unknown_version",r=>FiniteProjectionSnapshot.ReadVersion(r),w=>w.Write("GM finite projection v999"));
Reject("wrong_element_size",r=>FiniteProjectionSnapshot.ReadSpines(r,true),w=>{w.Write(1);w.Write(1);w.Write((byte)0);});
Reject("negative_count",r=>FiniteProjectionSnapshot.Read<double>(r),w=>{w.Write(8);w.Write(-1);});
Reject("truncated_array",r=>FiniteProjectionSnapshot.Read<double>(r),w=>{w.Write(8);w.Write(2);w.Write(1.0);});
var generated=(BlendSpineInstruction[])p.Spines.Clone();generated[p.Spine].MapKind=SpineMapKind.SharedPlaneGenerated;
using(var stream=new MemoryStream())using(var writer=new BinaryWriter(stream))
{
    try{FiniteProjectionSnapshot.WriteLegacySpines(writer,generated);throw new Exception("generated serialized as v1");}
    catch(InvalidDataException){Console.WriteLine("DECODER generated_as_legacy=Rejected");}
}
Console.WriteLine("A0_AND_DECODER Pass; original snapshot bytes unchanged");
static void Check(string name,int actual,int expected)
{Console.WriteLine($"{name} error={actual} expected={expected}");if(actual!=expected)throw new Exception(name);}
static void Reject(string name,Action<BinaryReader> read,Action<BinaryWriter> write)
{
    using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))write(writer);stream.Position=0;
    using var reader=new BinaryReader(stream);
    try{read(reader);}catch(Exception e)when(e is InvalidDataException or EndOfStreamException){Console.WriteLine($"DECODER {name}=Rejected/{e.GetType().Name}");return;}
    throw new Exception(name+" accepted");
}
static bool Same<T>(T[] a,T[] b)where T:unmanaged=>MemoryMarshal.AsBytes(a.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(b.AsSpan()));
static Snapshot Load(string path)
{
    using var file=File.OpenRead(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Source())!,"..",path)));using var reader=new BinaryReader(file);
    Console.WriteLine($"INPUT path={path} sha256={Convert.ToHexStringLower(SHA256.HashData(file))}");file.Position=0;
    if(!FiniteProjectionSnapshot.ReadVersion(reader))throw new InvalidDataException("A0 requires frozen v1");
    var data=new Snapshot{Spine=reader.ReadInt32(),First=reader.ReadDouble(),Last=reader.ReadDouble(),Witness=FiniteProjectionSnapshot.Read<IntervalNumber>(reader),
        Surfaces=FiniteProjectionSnapshot.Read<BlendSurfaceInstruction>(reader),Spines=FiniteProjectionSnapshot.ReadSpines(reader,true),Charts=FiniteProjectionSnapshot.Read<BlendChartInstruction>(reader),Scalars=FiniteProjectionSnapshot.Read<double>(reader)};
    if(file.Position!=file.Length)throw new InvalidDataException("trailing snapshot bytes");return data;
}
static string Source([CallerFilePath]string value="")=>value;
sealed class Snapshot
{
    internal BufferOffset Spine;
    internal double First,Last;
    internal IntervalNumber[] Witness=[];
    internal BlendSurfaceInstruction[] Surfaces=[];
    internal BlendSpineInstruction[] Spines=[];
    internal BlendChartInstruction[] Charts=[];
    internal double[] Scalars=[];
}
