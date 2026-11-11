using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

internal readonly record struct ProvenUseDomain(BufferOffset Cell,double First,double Last,DiagnosticSide NodeSide);
internal readonly record struct LocalNodeIncidence(double Native,BufferOffset Cell,DiagnosticSide ParameterSide,ProvenUseDomain Domain);
internal sealed record LocalUseScope(string Label,BufferOffset SharedNodeKey,string CandidateSha256,string Full7Digest,
    List<LocalNodeIncidence> Incidences,List<ProvenUseDomain> ProvenUseDomains)
{
    internal bool CompleteCarrierEnumeration=>false;
    internal string LiveOwner=>"LiveIdentityUnavailable";
}
internal readonly record struct LocalUseOutcome(string Status,string Reason,List<LocalNodeIncidence> Selected,bool CompleteCarrierEnumeration=false);
internal sealed class NodeUseUnproven(string message):Exception(message);

internal static class GeneratedNodeUseProof
{
    internal static LocalUseScope Certify(OwnerFrozenSnapshot candidate,BufferOffset node,string label,OwnerProofBudget budget)
    {
        var definition=candidate.Spines[candidate.Spine];var cells=definition.ChartCount-1;
        if(node<0||node>=cells)throw new ArgumentOutOfRangeException(nameof(node));
        var nodes=candidate.Nodes.AsSpan(definition.ChartOffset,definition.ChartCount);var original=nodes[node];
        var canonicalCell=node;var t=original.Parameter;var program=candidate.Program;
        budget.Spend(label+".prepare_canonical");var status=SpineParameterMap.Prepare(program,candidate.Spine,canonicalCell,out _);
        if(status!=AlgorithmStatus.Success)throw new NodeUseUnproven(label+" canonical preparation");
        var source=new IntervalNumber[7];var bounds=new IntervalNumber[9];var view=GeneratedOwnerMath.CellView(candidate,canonicalCell);
        budget.Spend(label+".node_capture");status=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,candidate.Spine,new(t,t,0,0),bounds,capture:source);
        if(status!=AlgorithmStatus.Success)throw new NodeUseUnproven(label+" node existence unproved");
        var rootOperation=budget.Count;
        var rolling=candidate.Surfaces[definition.First].IsBlend?candidate.Surfaces[definition.First]:candidate.Surfaces[definition.Second];var child=candidate.Spines[rolling.Spine];
        var childCharts=candidate.Charts.AsSpan(child.ChartOffset,child.ChartCount);
        budget.Spend(label+".finite_child_binding");
        if(SpineParameterMap.Periodic(child)||source[6].Lower<childCharts[0].Parameter||source[6].Upper>childCharts[^1].Parameter)
            throw new NodeUseUnproven(label+" finite child branch; no lift permitted");
        var digest=Convert.ToHexStringLower(SHA256.HashData(MemoryMarshal.AsBytes(source.AsSpan())));
        var result=new LocalUseScope(label,original.Key,candidate.Sha256,digest,[],[]);
        Console.WriteLine($"CERTIFIED_NODE_FIXTURE label={label} node_key={original.Key} native={t:R} source_existence=RealJointNodeCapture operation={rootOperation} full7_digest={digest} child_U=[{source[6].Lower:R},{source[6].Upper:R}] finite_child=True live_owner=LiveIdentityUnavailable");
        for(var axis=0;axis<7;axis++)Console.WriteLine($"CERTIFIED_NODE_STATE label={label} axis={axis} interval=[{source[axis].Lower:R},{source[axis].Upper:R}]");
        foreach(var side in new[]{DiagnosticSide.Right,DiagnosticSide.Left})
        {
            var cell=side==DiagnosticSide.Right?node:node==0?cells-1:node-1;
            var native=node==0&&side==DiagnosticSide.Left?candidate.Last:t;
            budget.Spend(label+".prepare."+side);status=SpineParameterMap.Prepare(program,candidate.Spine,cell,out var prepared);
            if(status!=AlgorithmStatus.Success)throw new NodeUseUnproven(label+" side preparation");
            var endpoint=side==DiagnosticSide.Right?prepared.First:prepared.Last;
            budget.Spend(label+".shared_equation_C1."+side);
            if(endpoint.Key!=original.Key||!Same(endpoint.Normal,original.Normal)||endpoint.Distance!=original.Distance
                ||!Same(endpoint.NormalDerivative,original.NormalDerivative)||endpoint.DistanceDerivative!=original.DistanceDerivative)
                throw new NodeUseUnproven(label+" shared record/g/gT identity mismatch");
            if(side==DiagnosticSide.Left)
            {
                var captured=new IntervalNumber[7];view=GeneratedOwnerMath.CellView(candidate,cell);budget.Spend(label+".same_full7_node_require."+side);
                status=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,candidate.Spine,new(native,native,0,0),bounds,capture:captured,require:source);
                if(status!=AlgorithmStatus.Success)throw new NodeUseUnproven(label+" peer full7 same-equation association unproved");
            }
            var first=prepared.First.Parameter;var last=prepared.Last.Parameter;
            var fixedPoint=new IntervalVector(source[0],source[1],source[2]);var leaves=new List<(double First,double Last)>();
            Monotone(prepared,first,last,0,fixedPoint,budget,label+"."+side,leaves);
            if(leaves.Count==0||leaves[0].First!=first||leaves[^1].Last!=last)throw new NodeUseUnproven("local partial domain coverage");
            for(var i=1;i<leaves.Count;i++)if(leaves[i-1].Last!=leaves[i].First)throw new NodeUseUnproven("local partial partition gap");
            var domain=new ProvenUseDomain(cell,first,last,side);result.ProvenUseDomains.Add(domain);result.Incidences.Add(new(native,cell,side,domain));
            Console.WriteLine($"PROVEN_USE_DOMAIN label={label} cell={cell} domain=[{first:R},{last:R}] node_native={native:R} parameter_side={side} fixed_XYZ_derivatives_zero=True strict_partial_T_and_certified_endpoint=True leaves={leaves.Count} complete_carrier_enumeration=False");
        }
        Console.WriteLine($"LOCAL_USE_SCOPE label={label} node_key={original.Key} incidences={result.Incidences.Count} same_physical_node=SharedRecordAndRealFull7Uniqueness complete_carrier_enumeration=False all_global_aliases_known=False D2=NotRun live_owner=LiveIdentityUnavailable");
        return result;
    }

    private static void Monotone(in SpineParameterCell prepared,double first,double last,BufferCount depth,in IntervalVector fixedPoint,
        OwnerProofBudget budget,string label,List<(double First,double Last)> leaves)
    {
        budget.Spend(label+".fixed_XYZ_partial_T.depth"+depth);
        var status=SpineParameterMap.Interval(prepared,new(new(first,last),1),fixedPoint,out var residual);
        Console.WriteLine($"LOCAL_PARTIAL label={label} domain=[{first:R},{last:R}] depth={depth} status={status} derivative=[{residual.Derivative.Lower:R},{residual.Derivative.Upper:R}]");
        if(status!=AlgorithmStatus.Success)throw new NodeUseUnproven(label+" partial residual unavailable");
        if(residual.Derivative.Upper<0){leaves.Add((first,last));return;}
        if(depth==8||residual.Derivative.Lower>0)throw new NodeUseUnproven(label+" nonzero oriented partial not proved within depth8");
        var middle=first+(last-first)*.5;if(!(first<middle&&middle<last))throw new NodeUseUnproven(label+" parameter resolution");
        Monotone(prepared,first,middle,depth+1,fixedPoint,budget,label,leaves);Monotone(prepared,middle,last,depth+1,fixedPoint,budget,label,leaves);
    }

    internal static LocalUseOutcome Resolve(LocalUseScope scope,DiagnosticFiniteUse use,OwnerProofBudget budget,string label,double? requestedNative=null)
    {
        budget.Spend(label+".local_finite_use");
        if(!(use.First<use.Last)||use.Sense is not (1 or -1))return new("UseUnproven","increasing bounds or sense invalid",[]);
        bool Eligible(LocalNodeIncidence root)=>root.Native>=use.First&&root.Native<=use.Last
            &&(root.Native!=use.First||use.IncludeFirst)&&(root.Native!=use.Last||use.IncludeLast);
        var known=scope.Incidences.Where(Eligible).ToList();
        if(requestedNative.HasValue&&!known.Any(a=>a.Native==requestedNative.Value))
            return new("AliasRejected","requested exact native representative is outside use or excluded; no period rewrite",[]);
        if(!requestedNative.HasValue&&known.Select(a=>a.Native).Distinct().Count()>1)
            return new("KnownRepresentativesAmbiguous","at least two certified native representatives; other global aliases not enumerated",known);
        if(!Covered(scope.ProvenUseDomains,use.First,use.Last))return new("ScopeUnproven","use extends outside proven local domains; no absence claim",[]);
        if(known.Count==0)return new("NoPreimageInProvenUse","certified node excluded and strict local uniqueness rules out other preimages",[]);
        if(requestedNative.HasValue)known=known.Where(a=>a.Native==requestedNative.Value).ToList();
        var selected=new List<LocalNodeIncidence>();
        foreach(var root in known)
        {
            // Parameter side is independent of traversal sense.
            var required=root.Native==use.First?DiagnosticSide.Right:root.Native==use.Last?DiagnosticSide.Left:DiagnosticSide.Either;
            if(required!=DiagnosticSide.Either&&root.ParameterSide!=required)continue;
            if(use.RequestedSide!=DiagnosticSide.Either&&root.ParameterSide!=use.RequestedSide)continue;
            selected.Add(root);
        }
        if(selected.Count==0)return new("ParameterSideRejected","requested side contradicts increasing-parameter use boundary",[]);
        return new("LocalUseResolved","position/parameter-side resolved only within listed ProvenUseDomain; live identity unavailable",selected);
    }
    private static bool Covered(List<ProvenUseDomain> domains,double first,double last)
    {
        var covered=first;
        foreach(var domain in domains.OrderBy(a=>a.First))
        {if(domain.Last<=covered)continue;if(domain.First>covered)return false;covered=domain.Last;if(covered>=last)return true;}
        return false;
    }
    private static bool Same(in KernelVector3 a,in KernelVector3 b)=>a.X.Equals(b.X)&&a.Y.Equals(b.Y)&&a.Z.Equals(b.Z);
}
