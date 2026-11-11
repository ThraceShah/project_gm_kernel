global using DiagnosticCurveTag=System.Int32;
global using DiagnosticGeneration=System.Int32;
global using DiagnosticWitnessId=System.Int32;
global using DiagnosticCertificateKind=System.Int32;
using System.Buffers.Binary;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

internal enum OwnerDiagnosticStage
{
    FrozenInputVerified, FrozenProgramSupportVerified, FrozenSourceRecordVerified,
    SourceRootPremiseInherited, InverseUnproven, InverseInteriorProven,
    AdjacentNodeEnclosureProven, FiniteUseResolved, FrozenAssociationVerified,
    LiveIdentityUnavailable
}
internal readonly record struct FrozenSourceTrace(DiagnosticCurveTag Source,DiagnosticGeneration Generation,
    DiagnosticCurveTag Target,string Occurrence,DiagnosticCertificateKind Certificate,DiagnosticWitnessId Witness,
    string Supports,string NativeRoot,string RawRecord,string RecordSha256,string TraceSha256);
internal readonly record struct FrozenAssociationCheckpoint(string Label,string CandidateSha256,string SourceSnapshotSha256,
    string CapturedTargetProgramSha256,string CommonSupportSha256,string FullSevenStateSha256,FrozenSourceTrace SourceTrace,
    OwnerDiagnosticStage ProgramStage,OwnerDiagnosticStage SourceStage,OwnerDiagnosticStage InverseStage,OwnerDiagnosticStage LiveStage,
    bool IndependentSourceCurveProgramAvailable);

internal sealed class OwnerFrozenSnapshot
{
    internal string Sha256="",CapturedProgramSha256="";
    internal BufferOffset Spine;
    internal double First,Last;
    internal IntervalNumber[] Witness=[];
    internal BlendSurfaceInstruction[] Surfaces=[];
    internal BlendSpineInstruction[] Spines=[];
    internal BlendChartInstruction[] Charts=[];
    internal double[] Scalars=[];
    internal SharedPlaneNode[] Nodes=[];
    internal byte[] Provenance=[];
    internal NestedBlendProgram Program=>new(Surfaces,Spines,Charts,Scalars,generatedNodes:Nodes);
}

internal static class GeneratedOwnerInput
{
    internal static string Root=>Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Source())!,".."));
    internal static string PathFromRoot(string path)=>Path.GetFullPath(Path.Combine(Root,path));
    private static string Source([CallerFilePath]string value="")=>value;
    internal static OwnerFrozenSnapshot Load(string path,bool generated)
    {
        using var file=File.OpenRead(PathFromRoot(path));using var reader=new BinaryReader(file);
        var sha=Convert.ToHexStringLower(SHA256.HashData(file));file.Position=0;
        var legacy=FiniteProjectionSnapshot.ReadVersion(reader);if(legacy==generated)throw new InvalidDataException("unexpected source/candidate snapshot kind");
        var data=new OwnerFrozenSnapshot{Sha256=sha,Spine=reader.ReadInt32(),First=reader.ReadDouble(),Last=reader.ReadDouble(),Witness=FiniteProjectionSnapshot.Read<IntervalNumber>(reader)};
        var at=file.Position;data.CapturedProgramSha256=Convert.ToHexStringLower(SHA256.HashData(file));file.Position=at;
        data.Surfaces=FiniteProjectionSnapshot.Read<BlendSurfaceInstruction>(reader);data.Spines=FiniteProjectionSnapshot.ReadSpines(reader,legacy);
        data.Charts=FiniteProjectionSnapshot.Read<BlendChartInstruction>(reader);data.Scalars=FiniteProjectionSnapshot.Read<double>(reader);
        if(generated)
        {
            data.Nodes=FiniteProjectionSnapshot.Read<SharedPlaneNode>(reader);
            if(reader.ReadString()!="GM unpublished candidate provenance v1")throw new InvalidDataException("provenance version");
            var count=reader.ReadInt32();if(count<0||count>file.Length-file.Position)throw new InvalidDataException("provenance length");data.Provenance=reader.ReadBytes(count);
        }
        if(file.Position!=file.Length||data.Witness.Length!=7||data.Spine<0||data.Spine>=data.Spines.Length)throw new InvalidDataException("snapshot extent");
        var root=data.Spines[data.Spine];if(root.ChartOffset<0||root.ChartCount<2||root.ChartOffset>data.Charts.Length-root.ChartCount)throw new InvalidDataException("root charts");
        if(data.First!=data.Charts[root.ChartOffset].Parameter||data.Last!=data.Charts[root.ChartOffset+root.ChartCount-1].Parameter
            ||root.MapKind!=(generated?SpineMapKind.SharedPlaneGenerated:SpineMapKind.OriginalChart))throw new InvalidDataException("root map/domain");
        return data;
    }
    internal static FrozenSourceTrace Trace(string snapshotPath,string tracePath,string expectedTraceHash)
    {
        var bytes=File.ReadAllBytes(PathFromRoot(tracePath));var hash=Convert.ToHexStringLower(SHA256.HashData(bytes));
        if(!hash.Equals(expectedTraceHash,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("independent frozen trace hash mismatch");
        var lines=Encoding.UTF8.GetString(bytes).Split('\n');var capture="CAPTURE PROJECTION "+Path.GetFileName(snapshotPath)+" ";
        var indices=Enumerable.Range(0,lines.Length).Where(i=>lines[i].StartsWith(capture,StringComparison.Ordinal)).ToArray();
        if(indices.Length!=1||indices[0]==0)throw new InvalidDataException("unambiguous capture provenance missing");
        var line=lines[indices[0]-1].TrimEnd('\r');if(!line.StartsWith("BOOLEAN SOURCE ROOT ",StringComparison.Ordinal))throw new InvalidDataException("source record not adjacent to capture");
        var fields=line.Split(' ',StringSplitOptions.RemoveEmptyEntries);string Field(string name)=>fields.Single(a=>a.StartsWith(name+"=",StringComparison.Ordinal))[(name.Length+1)..];
        var source=Field("curve").Split('/');var fileParts=Path.GetFileNameWithoutExtension(snapshotPath).Split('-');
        var tag=Number(source[0]);var generation=Number(source[1]);var target=Number(Field("target"));
        if(fileParts.Length!=4||tag!=Number(fileParts[2])||target!=Number(fileParts[1]))throw new InvalidDataException("capture/source record identity mismatch");
        return new(tag,generation,target,Field("occurrence"),Number(Field("certificate")),Number(Field("witness")),Field("supports"),Field("native"),line,
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(line))),hash);
        static BufferOffset Number(string value)=>int.Parse(value,System.Globalization.CultureInfo.InvariantCulture);
    }
    internal static string SupportDigest(OwnerFrozenSnapshot snapshot)
    {
        using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,Encoding.UTF8,true))
        {
            writer.Write(MemoryMarshal.AsBytes(snapshot.Surfaces.AsSpan()));writer.Write(MemoryMarshal.AsBytes(snapshot.Scalars.AsSpan()));
            var root=snapshot.Spines[snapshot.Spine];writer.Write(root.First);writer.Write(root.Second);
            foreach(var index in new[]{root.First,root.Second})
            {
                var support=snapshot.Surfaces[index];if(!support.IsBlend)continue;
                var child=snapshot.Spines[support.Spine];writer.Write((BufferOffset)child.Curve.Kind);
                Vector(child.Curve.Origin);Vector(child.Curve.First);Vector(child.Curve.Second);writer.Write(child.Sense);
                writer.Write((byte)child.StartType);writer.Write((byte)child.EndType);
                writer.Write(snapshot.Charts[child.ChartOffset].Parameter);writer.Write(snapshot.Charts[child.ChartOffset+child.ChartCount-1].Parameter);
            }
            void Vector(KernelVector3 value){writer.Write(value.X);writer.Write(value.Y);writer.Write(value.Z);}
        }
        return Convert.ToHexStringLower(SHA256.HashData(stream.ToArray()));
    }
    internal static FrozenAssociationCheckpoint Association(string label,OwnerFrozenSnapshot candidate,OwnerFrozenSnapshot source,FrozenSourceTrace trace)
    {
        var a=SupportDigest(candidate);var b=SupportDigest(source);
        if(a!=b||candidate.Spine!=source.Spine||candidate.First!=source.First||candidate.Last!=source.Last)throw new InvalidDataException("independent frozen program/support mismatch");
        return new(label,candidate.Sha256,source.Sha256,source.CapturedProgramSha256,a,
            Convert.ToHexStringLower(SHA256.HashData(MemoryMarshal.AsBytes(source.Witness.AsSpan()))),trace,
            OwnerDiagnosticStage.FrozenProgramSupportVerified,OwnerDiagnosticStage.SourceRootPremiseInherited,
            OwnerDiagnosticStage.InverseUnproven,OwnerDiagnosticStage.LiveIdentityUnavailable,false);
    }
    internal static void LoadedRuntimeIdentity()
    {
        var assembly=typeof(KernelRuntime).Assembly;var dll=assembly.Location;var pdb=Path.ChangeExtension(dll,".pdb");
        if(string.IsNullOrEmpty(dll))throw new InvalidDataException("diagnostic requires separate loaded DLL/PDB files");
        using var binary=File.OpenRead(dll);var dllHash=Convert.ToHexStringLower(SHA256.HashData(binary));binary.Position=0;using var pe=new PEReader(binary);
        var module=pe.GetMetadataReader();if(module.GetGuid(module.GetModuleDefinition().Mvid)!=assembly.ManifestModule.ModuleVersionId)throw new InvalidDataException("loaded module/file MVID mismatch");
        var entry=pe.ReadDebugDirectory().Single(a=>a.Type==DebugDirectoryEntryType.CodeView);var codeView=pe.ReadCodeViewDebugDirectoryData(entry);
        using var pdbFile=File.OpenRead(pdb);var pdbHash=Convert.ToHexStringLower(SHA256.HashData(pdbFile));pdbFile.Position=0;
        using var provider=MetadataReaderProvider.FromPortablePdbStream(pdbFile);var metadata=provider.GetMetadataReader();var id=metadata.DebugMetadataHeader!.Id;
        var pair=codeView.Guid==new Guid(id.AsSpan(0,16))&&entry.Stamp==BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4))&&codeView.Age==1;
        if(!pair)throw new InvalidDataException("loaded DLL/PDB pair mismatch");
        var matched=0;var skipped=0;
        foreach(var handle in metadata.Documents)
        {
            var document=metadata.GetDocument(handle);var path=metadata.GetString(document.Name);var relative=Path.GetRelativePath(Root,path).Replace('\\','/');
            if(!relative.StartsWith("src/ProjectGmKernel.Native/",StringComparison.Ordinal)||relative.StartsWith("src/ProjectGmKernel.Native/obj/",StringComparison.Ordinal)
                ||relative.StartsWith("src/ProjectGmKernel.Native/bin/",StringComparison.Ordinal)){skipped++;continue;}
            if(!File.Exists(path))throw new InvalidDataException("native source unavailable: "+relative);
            var algorithm=metadata.GetGuid(document.HashAlgorithm);var bytes=File.ReadAllBytes(path);
            var actual=algorithm==new Guid("8829d00f-11b8-4213-878b-770e8597ac16")?SHA256.HashData(bytes):
                algorithm==new Guid("ff1816ec-aa5e-4d10-87f7-6f4963833460")?SHA1.HashData(bytes):throw new InvalidDataException("native source checksum algorithm");
            if(!actual.AsSpan().SequenceEqual(metadata.GetBlobBytes(document.Hash)))throw new InvalidDataException("loaded source mismatch: "+relative);matched++;
        }
        if(matched==0)throw new InvalidDataException("no local native source checksums verified");
        Console.WriteLine($"LOADED_NATIVE dll={Path.GetRelativePath(Root,dll)} sha256={dllHash} mvid={assembly.ManifestModule.ModuleVersionId} loaded_file_mvid_match=True pdb_sha256={pdbHash} codeview_guid={codeView.Guid} stamp={entry.Stamp} age={codeView.Age} pdb_pair={pair} native_source_checksums={matched} external_generated_skipped={skipped}");
    }
}
