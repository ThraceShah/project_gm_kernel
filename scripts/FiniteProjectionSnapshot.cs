global using BlendSurfaceIndex=System.Int32;
global using BufferOffset=System.Int32;
global using BufferCount=System.Int32;
global using KernelSense=System.Int32;
global using SplineDegree=System.Int32;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

// Diagnostic decoder for our own frozen instructions, not a vendor ABI.
// V1 predates MapKind. Convert fields explicitly; never reinterpret its old
// padding as a new discriminator and never rewrite the original snapshot.
internal static class FiniteProjectionSnapshot
{
    internal static bool ReadVersion(BinaryReader reader)=>reader.ReadString() switch
    {"GM finite projection v1"=>true,"GM finite projection v2"=>false,_=>throw new InvalidDataException("snapshot version")};
    internal static BlendSpineInstruction[] ReadSpines(BinaryReader reader,bool legacy)
    {
        if(!legacy)return Read<BlendSpineInstruction>(reader);
        var old=Read<LegacySpineInstruction>(reader);var result=new BlendSpineInstruction[old.Length];
        for(var i=0;i<old.Length;i++)
        {
            var a=old[i];result[i]=new(){Curve=a.Curve,First=a.First,Second=a.Second,ChartOffset=a.ChartOffset,ChartCount=a.ChartCount,
                StartType=a.StartType,EndType=a.EndType,Sense=a.Sense,ChordalError=a.ChordalError,AngularError=a.AngularError,
                SpineScalarOffset=a.SpineScalarOffset,SpineDegree=a.SpineDegree,MapKind=SpineMapKind.OriginalChart};
        }
        return result;
    }
    internal static void WriteLegacySpines(BinaryWriter writer,ReadOnlySpan<BlendSpineInstruction> spines)
    {
        var values=new LegacySpineInstruction[spines.Length];
        for(var i=0;i<spines.Length;i++)
        {
            var a=spines[i];if(a.MapKind!=SpineMapKind.OriginalChart)throw new InvalidDataException("generated map cannot use v1");
            values[i]=new(){Curve=a.Curve,First=a.First,Second=a.Second,ChartOffset=a.ChartOffset,ChartCount=a.ChartCount,
                StartType=a.StartType,EndType=a.EndType,Sense=a.Sense,ChordalError=a.ChordalError,AngularError=a.AngularError,
                SpineScalarOffset=a.SpineScalarOffset,SpineDegree=a.SpineDegree};
        }
        writer.Write(Unsafe.SizeOf<LegacySpineInstruction>());writer.Write(values.Length);writer.Write(MemoryMarshal.AsBytes(values.AsSpan()));
    }
    internal static T[] Read<T>(BinaryReader reader)where T:unmanaged
    {
        var size=reader.ReadInt32();var count=reader.ReadInt32();
        if(size!=Unsafe.SizeOf<T>()||count<0)throw new InvalidDataException("snapshot layout mismatch");
        if((long)size*count>reader.BaseStream.Length-reader.BaseStream.Position)throw new EndOfStreamException();
        var bytes=reader.ReadBytes(checked(size*count));if(bytes.Length!=size*count)throw new EndOfStreamException();
        return MemoryMarshal.Cast<byte,T>(bytes).ToArray();
    }
    private struct LegacySpineInstruction
    {
        internal ParametricSpineCurve Curve;
        internal BlendSurfaceIndex First,Second;
        internal BufferOffset ChartOffset;
        internal BufferCount ChartCount;
        internal LimitType StartType,EndType;
        internal KernelSense Sense;
        internal double ChordalError,AngularError;
        internal BufferOffset SpineScalarOffset;
        internal SplineDegree SpineDegree;
    }
}
