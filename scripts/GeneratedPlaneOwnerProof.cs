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
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

internal enum OwnerDiagnosticStage
{
    FrozenInputVerified, FrozenProgramSupportVerified, FrozenSourceRecordVerified,
    SourceRootPremiseInherited, InverseUnproven, InverseInteriorProven,
    AdjacentNodeEnclosureProven, FiniteUseResolved, FrozenAssociationVerified,
    LiveIdentityUnavailable, SourceMathUnproven, FrozenRecordMismatch,
    SupportMismatch, FiniteUseUnproven, BudgetUnproven
}

internal enum DiagnosticSide { Interior, Left, Right, Either }
internal readonly record struct DiagnosticNativeRepresentation(IntervalNumber Native,BufferOffset Cell,DiagnosticSide Side,BufferOffset? NodeKey);
internal readonly record struct DiagnosticFiniteUse(double First,double Last,KernelSense Sense,bool IncludeFirst,bool IncludeLast,DiagnosticSide RequestedSide);
internal sealed record DiagnosticStation(OwnerDiagnosticStage Stage,string Reason,List<DiagnosticNativeRepresentation> Representations,
    bool CompleteCellEnumeration,bool SourceRootPremiseInherited,OwnerDiagnosticStage LiveStage);
internal sealed class OwnerProofBudget
{
    internal BufferCount Count;
    internal const BufferCount Limit=512;
    internal void Spend(string stage)
    {if(Count==Limit)throw new OwnerProofLimit(stage);Count++;Console.WriteLine($"PROOF_CALL n={Count}/{Limit} stage={stage}");}
}
internal sealed class OwnerProofLimit(string stage):Exception("owner diagnostic512 exhausted at "+stage);

internal static class GeneratedOwnerMath
{
    internal sealed record SourceFact(string Label,OwnerFrozenSnapshot Geometry,IntervalNumber[] FullState,bool Inherited,
        FrozenSourceTrace? ExpectedTrace=null,FrozenSourceTrace? SuppliedTrace=null,BufferOffset? CertifiedNode=null);

    internal static SourceFact NodeFixture(OwnerFrozenSnapshot candidate,BufferOffset node,string label,OwnerProofBudget budget)
    {
        var definition=candidate.Spines[candidate.Spine];var chart=candidate.Charts[definition.ChartOffset+node];
        var witness=new IntervalNumber[7];var bounds=new IntervalNumber[9];budget.Spend(label+".certified_node_source");
        var view=CellView(candidate,node);
        var status=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,candidate.Spine,new(chart.Parameter,chart.Parameter,0,0),bounds,capture:witness);
        if(status!=AlgorithmStatus.Success)throw new InvalidDataException("certified node fixture unavailable");
        return new(label,candidate,witness,false,CertifiedNode:node);
    }

    internal static DiagnosticStation Locate(OwnerFrozenSnapshot candidate,SourceFact source,OwnerProofBudget budget)
    {
        if(source.ExpectedTrace!=source.SuppliedTrace)return Failed(OwnerDiagnosticStage.FrozenRecordMismatch,"independent frozen source record mismatch",source);
        if(GeneratedOwnerInput.SupportDigest(candidate)!=GeneratedOwnerInput.SupportDigest(source.Geometry))return Failed(OwnerDiagnosticStage.SupportMismatch,"independent common-support digest mismatch",source);
        var consistency=CheckSource(candidate,source.FullState,budget,source.Label);
        if(consistency!=null)return Failed(OwnerDiagnosticStage.SourceMathUnproven,consistency,source);
        if(source.Inherited&&!MemoryMarshal.AsBytes(source.FullState.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(source.Geometry.Witness.AsSpan())))
            return Failed(OwnerDiagnosticStage.FrozenRecordMismatch,"full7 differs from the pinned captured source-root premise",source);
        // Source existence comes from the accepted frozen source certificate,
        // or a new certified-node fixture. Residual zero containment above is
        // only a consistency check and is never its replacement.
        if(!source.Inherited&&!source.CertifiedNode.HasValue)return Failed(OwnerDiagnosticStage.SourceMathUnproven,"source root existence premise missing",source);
        var program=candidate.Program;var definition=candidate.Spines[candidate.Spine];var charts=candidate.Charts.AsSpan(definition.ChartOffset,definition.ChartCount);
        var roots=new List<DiagnosticNativeRepresentation>();var unresolved=false;
        for(BufferOffset cell=0;cell<charts.Length-1;cell++)
        {
            budget.Spend(source.Label+".prepare.cell"+cell);var status=SpineParameterMap.Prepare(program,candidate.Spine,cell,out var prepared);
            if(status!=AlgorithmStatus.Success){unresolved=true;Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state=PrepareUnproven status={status}");continue;}
            Scan(cell,prepared,charts[cell].Parameter,charts[cell+1].Parameter,0);
        }
        var stage=unresolved||roots.Count==0?OwnerDiagnosticStage.InverseUnproven:
            roots.Any(a=>a.NodeKey.HasValue)?OwnerDiagnosticStage.AdjacentNodeEnclosureProven:OwnerDiagnosticStage.InverseInteriorProven;
        Console.WriteLine($"ENUMERATION source={source.Label} cells={charts.Length-1} unresolved={unresolved} retained_representations={roots.Count} stage={stage} live=LiveIdentityUnavailable inherited_source_root_premise={source.Inherited}");
        return new(stage,unresolved?"some compatible finite domain remains unproved":roots.Count==0?"no proven association":"all compatible cells considered",roots,!unresolved,source.Inherited,OwnerDiagnosticStage.LiveIdentityUnavailable);

        void Scan(BufferOffset cell,SpineParameterCell prepared,double first,double last,BufferCount depth)
        {
            var point=new IntervalVector(source.FullState[0],source.FullState[1],source.FullState[2]);budget.Spend(source.Label+".partial.cell"+cell+".depth"+depth);
            var status=SpineParameterMap.Interval(prepared,new(new(first,last),1),point,out var residual);
            if(status!=AlgorithmStatus.Success){unresolved=true;Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state=ResidualUnproven");return;}
            if(!residual.Value.ContainsZero){Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} domain=[{first:R},{last:R}] state=GaugeExcluded");return;}
            if(source.CertifiedNode.HasValue)
            {
                var node=source.CertifiedNode.Value;var cells=definition.ChartCount-1;
                var own=node==0?cell==0||cell==cells-1:cell==node-1||cell==node;
                if(own)
                {
                    var t=node==0?(cell==0?candidate.First:candidate.Last):candidate.Charts[definition.ChartOffset+node].Parameter;
                    if(t>=first&&t<=last)
                    {
                        var endpoint=node==0?(cell==0?prepared.First:prepared.Last):cell==node?prepared.First:prepared.Last;
                        var original=candidate.Nodes[definition.ChartOffset+node];
                        if(endpoint.Key!=original.Key||!Same(endpoint.Normal,original.Normal)||endpoint.Distance!=original.Distance
                            ||!Same(endpoint.NormalDerivative,original.NormalDerivative)||endpoint.DistanceDerivative!=original.DistanceDerivative)
                        {unresolved=true;Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state=SharedNodeEquationMismatch");return;}
                        Branch(cell,new(t),cell==node?DiagnosticSide.Right:node==0&&cell==0?DiagnosticSide.Right:DiagnosticSide.Left,endpoint.Key);return;
                    }
                }
            }
            budget.Spend(source.Label+".inverse.cell"+cell);status=GeneratedPlaneParameterMap.Inverse(prepared,point,first,last,out var root);
            if(status==AlgorithmStatus.Success){Branch(cell,root,DiagnosticSide.Interior,null);return;}
            // Monotone endpoint exclusion is a genuine finite-domain proof.
            // A failed Inverse itself is not treated as exclusion.
            if(!residual.Derivative.ContainsZero)
            {
                budget.Spend(source.Label+".endpoint_pair.cell"+cell);
                SpineParameterMap.Interval(prepared,new(first,0),point,out var a);SpineParameterMap.Interval(prepared,new(last,0),point,out var b);
                if(a.Value.Lower>0&&b.Value.Lower>0||a.Value.Upper<0&&b.Value.Upper<0)
                {Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state=MonotoneEndpointExcluded");return;}
                // No source-box snap to a node or subinterval boundary.
                unresolved=true;Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} domain=[{first:R},{last:R}] state=EndpointOrAdjacentEnclosureUnproven inverse={status}");return;
            }
            if(depth==8){unresolved=true;Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state=RootMultiplicityUnproven depth8");return;}
            var middle=first+(last-first)*.5;if(!(first<middle&&middle<last)){unresolved=true;return;}
            Scan(cell,prepared,first,middle,depth+1);Scan(cell,prepared,middle,last,depth+1);
        }
        void Branch(BufferOffset cell,IntervalNumber native,DiagnosticSide side,BufferOffset? key)
        {
            var bounds=new IntervalNumber[9];var captured=new IntervalNumber[7];var view=CellView(candidate,cell);
            budget.Spend(source.Label+".target_full7.cell"+cell);
            var status=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,candidate.Spine,new(native.Lower,native.Upper,0,0),bounds,capture:captured);
            if(status!=AlgorithmStatus.Success){unresolved=true;Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state=TargetJointUnproven status={status}");return;}
            for(var axis=0;axis<7;axis++)if(Separated(captured[axis],source.FullState[axis]))
            {Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state=FullSevenStateBranchExcluded axis={axis}");return;}
            budget.Spend(source.Label+".shared_equation_uniqueness.cell"+cell);
            status=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,candidate.Spine,new(native.Lower,native.Upper,0,0),bounds,require:source.FullState);
            if(status!=AlgorithmStatus.Success){unresolved=true;Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state=FullSevenStateContainmentUnproven status={status}");return;}
            roots.Add(new(native,cell,side,key));Console.WriteLine($"CELL_ASSOC source={source.Label} cell={cell} state={(key.HasValue?"CertifiedSharedNode":"InverseInteriorProven")} native=[{native.Lower:R},{native.Upper:R}] side={side} node_key={key?.ToString()??"none"} common_support_and_foot_premise=True source_root_premise={(source.Inherited?"InheritedAcceptedFrozenCertificate":"CertifiedNodeFixture")}");
        }
    }

    internal static DiagnosticStation ResolveUse(DiagnosticStation station,DiagnosticFiniteUse use,OwnerProofBudget budget,string label)
    {
        budget.Spend(label+".finite_use");
        if(!station.CompleteCellEnumeration||station.Stage==OwnerDiagnosticStage.InverseUnproven)return station with{Stage=OwnerDiagnosticStage.FiniteUseUnproven,Reason="incomplete carrier inverse enumeration"};
        if(!(use.First<use.Last)||use.Sense is not (1 or -1))return station with{Stage=OwnerDiagnosticStage.FiniteUseUnproven,Reason="invalid declared diagnostic use"};
        var selected=new List<DiagnosticNativeRepresentation>();var ambiguous=false;var sideConflict=false;
        foreach(var root in station.Representations)
        {
            if(root.Native.Upper<use.First||root.Native.Lower>use.Last)continue;
            if(root.Native.Lower<use.First||root.Native.Upper>use.Last){ambiguous=true;continue;}
            var singleton=root.Native.Lower==root.Native.Upper;var t=root.Native.Lower;
            if(singleton&&(t==use.First&&!use.IncludeFirst||t==use.Last&&!use.IncludeLast))continue;
            if(root.Side!=DiagnosticSide.Interior)
            {
                var needed=t==use.First?DiagnosticSide.Right:t==use.Last?DiagnosticSide.Left:use.Sense>0?DiagnosticSide.Right:DiagnosticSide.Left;
                if(root.Side!=needed)continue;
                if(use.RequestedSide!=DiagnosticSide.Either&&use.RequestedSide!=root.Side){sideConflict=true;continue;}
            }
            selected.Add(root);
        }
        if(ambiguous||selected.Count==0)return station with{Stage=OwnerDiagnosticStage.FiniteUseUnproven,Reason=ambiguous?"root enclosure crosses finite-use boundary":sideConflict?"param side conflicts with explicit use":"certified root excluded by finite use",Representations=selected};
        if(selected.Select(a=>(a.Native.Lower,a.Native.Upper)).Distinct().Count()!=1)
            return station with{Stage=OwnerDiagnosticStage.FiniteUseUnproven,Reason="cyclic two-native-representative ownership ambiguous",Representations=selected};
        return station with{Stage=OwnerDiagnosticStage.FiniteUseResolved,Reason="declared diagnostic finite use and side resolved; live identity unavailable",Representations=selected};
    }

    internal static bool NamedNodeD2(OwnerFrozenSnapshot candidate,SourceFact source,OwnerProofBudget budget)
    {
        if(!source.CertifiedNode.HasValue)return false;var complete=true;var node=source.CertifiedNode.Value;var definition=candidate.Spines[candidate.Spine];var cells=definition.ChartCount-1;
        foreach(var side in new[]{DiagnosticSide.Left,DiagnosticSide.Right})
        {
            var cell=side==DiagnosticSide.Right?node:node==0?cells-1:node-1;
            var t=node==0&&side==DiagnosticSide.Left?candidate.Last:candidate.Charts[definition.ChartOffset+node].Parameter;
            var view=CellView(candidate,cell);
            foreach(var axis in new[]{new KernelVector3{X=1},new KernelVector3{Y=1},new KernelVector3{Z=1}})
            {
                budget.Spend(source.Label+".named_D2."+side);
                var status=JointNestedBlendEvaluation.BoundSpineProjectedAcceleration(view,candidate.Spine,new(t,t,0,0),axis,out var value);
                complete&=status==AlgorithmStatus.Success;
                Console.WriteLine($"NODE_D2 source={source.Label} side={side} cell={cell} T={t:R} axis=({axis.X},{axis.Y},{axis.Z}) status={status} bound=[{value.Lower:R},{value.Upper:R}] no_average=True");
            }
        }
        return complete;
    }
    internal static NestedBlendProgram CellView(OwnerFrozenSnapshot candidate,BufferOffset cell)
    {
        var definitions=(BlendSpineInstruction[])candidate.Spines.Clone();definitions[candidate.Spine].ChartOffset+=cell;definitions[candidate.Spine].ChartCount=2;
        return candidate.Program.WithSpines(definitions);
    }
    private static string? CheckSource(OwnerFrozenSnapshot candidate,ReadOnlySpan<IntervalNumber> source,OwnerProofBudget budget,string label)
    {
        budget.Spend(label+".common_seven_state_consistency");if(source.Length!=7)return "full7 length";
        for(var i=0;i<7;i++)if(!source[i].Finite)return "nonfinite full7";
        var definition=candidate.Spines[candidate.Spine];var first=candidate.Surfaces[definition.First];var second=candidate.Surfaces[definition.Second];
        var rolling=first.IsBlend?first:second;var plane=first.IsBlend?second:first;var child=candidate.Spines[rolling.Spine];
        if(!rolling.IsBlend||plane.IsBlend||plane.IsBSpline||plane.Analytic.Kind!=SurfaceClass.Plane||Math.Abs(rolling.Range0)!=Math.Abs(rolling.Range1)
            ||child.Curve.Kind is not (CurveClass.Circle or CurveClass.Ellipse)||SpineParameterMap.Periodic(child))return "unsupported frozen common-equation layout";
        var childCharts=candidate.Charts.AsSpan(child.ChartOffset,child.ChartCount);
        if(source[6].Lower<childCharts[0].Parameter||source[6].Upper>childCharts[^1].Parameter)return "finite child branch not wholly contained; no periodic lift";
        var status=SpineParameterMap.Interval(child.Curve,new(source[6],0),out var exact,out var tangent);if(status!=AlgorithmStatus.Success)return "explicit child unproved";
        var center=new IntervalVector(source[3],source[4],source[5]);var point=new IntervalVector(source[0],source[1],source[2]);
        var delta=center-exact;if(!delta.X.Value.ContainsZero||!delta.Y.Value.ContainsZero||!delta.Z.Value.ContainsZero)return "explicit child phase/center constraint excluded";
        if(!IntervalVector.Dot(point-center,tangent).Value.ContainsZero)return "finite foot stationarity excluded";
        if(!((point-center).Norm().Value-Math.Abs(rolling.Range0)).ContainsZero)return "rolling support equation excluded";
        if(!IntervalVector.Dot(point-new IntervalVector(plane.Analytic.Origin),new IntervalVector(plane.Analytic.Axis)).Value.ContainsZero)return "plane support equation excluded";
        return null;
    }
    private static bool Separated(IntervalNumber a,IntervalNumber b)=>a.Upper<b.Lower||b.Upper<a.Lower;
    private static bool Same(in KernelVector3 a,in KernelVector3 b)=>a.X.Equals(b.X)&&a.Y.Equals(b.Y)&&a.Z.Equals(b.Z);
    private static DiagnosticStation Failed(OwnerDiagnosticStage stage,string reason,SourceFact source)=>new(stage,reason,[],false,source.Inherited,OwnerDiagnosticStage.LiveIdentityUnavailable);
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
