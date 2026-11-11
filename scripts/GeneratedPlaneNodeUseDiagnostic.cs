#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property AllowUnsafeBlocks=true
#:property UseFiniteProjectionSnapshot=true
#:property UseGeneratedPlaneOwnerProof=true
#:property UseGeneratedPlaneNodeUseProof=true
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

if(args.Length!=3||args[0] is not ("--inspect" or "--diagnose"))throw new ArgumentException("--inspect/--diagnose frozen-candidate expected-sha");
GeneratedOwnerInput.LoadedRuntimeIdentity();var candidate=GeneratedOwnerInput.Load(args[1],true);
if(!candidate.Sha256.Equals(args[2],StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("candidate hash");
var prior187=Read("temp_docs/contract-sol/generated-owner-diagnostic-once.log","9d2d31f80a5e9b27a4856a5f0979966faa233f90f989fd67ada0662392467130");
var prior196=Read("temp_docs/contract-sol/generated-owner-continuation-once.log","fd2d05ff6c3698f0540aafc0556b90bdc8e69fc3d4ddb25c3cf6fd831efa6304");
var count=0;foreach(var line in prior187.Concat(prior196).Where(a=>a.StartsWith("PROOF_CALL ",StringComparison.Ordinal)))
{count++;if(!line.StartsWith($"PROOF_CALL n={count}/512 ",StringComparison.Ordinal))throw new InvalidDataException("cumulative prior ledger");}
if(count!=383)throw new InvalidDataException("fixed prior383 count");
Read("temp_docs/contract-sol/shared-plane-frozen-92d-replay.log","743a04bf3e13592e118dce3c4549fee792636af0524a8791ea937cace4a4e394");
Read("temp_docs/contract-sol/shared-plane-frozen-92d-remaining-range.log","e24d7bd8f13fa8066fd7f5f88a67e813257e5ee5b132797062f23d484b52366a");
Check("temp_docs/contract-sol/frozen-projection/projection-801-517-8.bin","f6dacaa07c99bc467c7915718d8e4f9ff20280362e001377f3c466963c768d79");
Check("temp_docs/contract-sol/frozen-projection/projection-801-208-3.bin","eff6fabced8f5c63088226b892b1c9d9e1537ee05b03c8b085e6bc2986f28b09");
Check("temp_docs/contract-sol/frozen-projection.log","3f03e3811706a18bbfd31dde907223aeccb3f2a3ab15b2a8ac0c46a85714e494");
Check("scripts/GeneratedPlaneOwnerDiagnostic.cs","f6cfffc19b2da9877afd0770dfd1ff72eb862689a39f6233fdee486145ed4134");
Check("scripts/GeneratedPlaneOwnerProof.cs","a1ca9cf2458cb975ec8a17a7d452d25b17195c2125f29e1e57c0c373cccbc046");
Check("scripts/GeneratedPlaneOwnerContinuation.cs","f15e82b6ebfa487e279f73ec3c9f7516b691775dc9c791189bd810867d6dc59b");
using var identity=JsonDocument.Parse(candidate.Provenance);var definition=candidate.Spines[candidate.Spine];var offset=definition.ChartOffset;
var k=candidate.Nodes[offset+38].Parameter;var last=candidate.Last;
Console.WriteLine($"NODE_GATE_IDENTITY candidate_sha256={candidate.Sha256} source_tree_checked_externally=93e64aa744d1532fed895cf478aa40b734590d16 prior_ledger=383/512 remaining=129 support_digest={GeneratedOwnerInput.SupportDigest(candidate)} source_P={identity.RootElement.GetProperty("sourcePSha256").GetString()} source_S={identity.RootElement.GetProperty("sourceSSha256").GetString()} inherited_original_source_premise_not_upgraded=True");
Console.WriteLine($"NODE_GATE_SCOPE node38={k:R} cells=37/38 cyclic_key0_native={candidate.First:R}/{last:R} cells=0/38 complete_carrier_enumeration=False no_candidate_preparation=True D2=NotRun live_owner=LiveIdentityUnavailable");
if(args[0]=="--inspect"){Console.WriteLine("INSPECT_ONLY added_proof_operations=0 cumulative_operations=383/512");return;}
var budget=new OwnerProofBudget{Count=383};
try
{
    var node=GeneratedNodeUseProof.Certify(candidate,38,"node38",budget);
    var left=new DiagnosticFiniteUse(candidate.Charts[offset+37].Parameter,k,1,false,true,DiagnosticSide.Left);
    var right=new DiagnosticFiniteUse(k,last,1,true,false,DiagnosticSide.Right);
    foreach(var sense in new[]{1,-1})
    {
        Test("node38_left_"+sense,node,left with{Sense=sense},"LocalUseResolved");
        Test("node38_right_"+sense,node,right with{Sense=sense},"LocalUseResolved");
    }
    Test("node38_wrong_side_left",node,left with{RequestedSide=DiagnosticSide.Right},"ParameterSideRejected");
    Test("node38_wrong_side_right",node,right with{RequestedSide=DiagnosticSide.Left},"ParameterSideRejected");
    Test("node38_excluded_upper",node,left with{IncludeLast=false},"NoPreimageInProvenUse");
    Test("node38_excluded_lower",node,right with{IncludeFirst=false},"NoPreimageInProvenUse");
    var cyclic=GeneratedNodeUseProof.Certify(candidate,0,"cyclic0",budget);
    var start=new DiagnosticFiniteUse(candidate.First,candidate.Charts[offset+1].Parameter,1,true,false,DiagnosticSide.Right);
    var end=new DiagnosticFiniteUse(k,last,1,false,true,DiagnosticSide.Left);
    foreach(var sense in new[]{1,-1})
    {
        Test("cyclic_start_"+sense,cyclic,start with{Sense=sense},"LocalUseResolved");
        Test("cyclic_end_"+sense,cyclic,end with{Sense=sense},"LocalUseResolved");
    }
    Test("cyclic_two_known_aliases",cyclic,new(candidate.First,last,1,true,true,DiagnosticSide.Either),"KnownRepresentativesAmbiguous");
    Test("cyclic_end_claimed_as_start",cyclic,start,"AliasRejected",last);
    Test("cyclic_start_claimed_as_end",cyclic,end,"AliasRejected",candidate.First);
    Test("cyclic_wrong_start_side",cyclic,start with{RequestedSide=DiagnosticSide.Left},"ParameterSideRejected");
    Test("cyclic_wrong_end_side",cyclic,end with{RequestedSide=DiagnosticSide.Right},"ParameterSideRejected");
    Test("cyclic_start_excluded",cyclic,start with{IncludeFirst=false},"NoPreimageInProvenUse");
    Test("cyclic_end_excluded",cyclic,end with{IncludeLast=false},"NoPreimageInProvenUse");
    Test("cyclic_remote_unproved_use",cyclic,new(candidate.Charts[offset+10].Parameter,candidate.Charts[offset+11].Parameter,1,true,true,DiagnosticSide.Either),"ScopeUnproven");
    Console.WriteLine($"NODE_GATE_COMPLETE added_operations={budget.Count-383} prior_operations=383 cumulative_operations={budget.Count}/512 scopes=LocalUseScope/ProvenUseDomain complete_carrier_enumeration=False D2=NotRun material_runtime_PK_Boolean=NotRun live_owner=LiveIdentityUnavailable");
}
catch(OwnerProofLimit e){Console.WriteLine($"STOP Partial cumulative_operations={budget.Count}/512 added={budget.Count-383} reason={e.Message} later_controls=NotRun live_owner=LiveIdentityUnavailable");Environment.ExitCode=1;}
catch(NodeUseUnproven e){Console.WriteLine($"STOP LocalUseUnproven cumulative_operations={budget.Count}/512 added={budget.Count-383} reason={e.Message} later_controls=NotRun live_owner=LiveIdentityUnavailable");Environment.ExitCode=1;}

void Test(string label,LocalUseScope scope,DiagnosticFiniteUse use,string expected,double? requestedNative=null)
{
    var result=GeneratedNodeUseProof.Resolve(scope,use,budget,label,requestedNative);
    Console.WriteLine($"NODE_USE label={label} scope={scope.Label} use=[{use.First:R},{use.Last:R}] sense={use.Sense} include_first={use.IncludeFirst} include_last={use.IncludeLast} requested_side={use.RequestedSide} requested_native={requestedNative?.ToString("R")??"none"} status={result.Status} reason={result.Reason} selected={string.Join(';',result.Selected.Select(a=>$"T={a.Native:R},cell={a.Cell},side={a.ParameterSide}"))} complete_carrier_enumeration={result.CompleteCarrierEnumeration} live_owner=LiveIdentityUnavailable");
    if(result.Status!=expected)throw new NodeUseUnproven(label+" expected "+expected+" but "+result.Status);
}
static string[] Read(string path,string expected)
{var bytes=File.ReadAllBytes(GeneratedOwnerInput.PathFromRoot(path));if(Convert.ToHexStringLower(SHA256.HashData(bytes))!=expected)throw new InvalidDataException("evidence hash: "+path);return Encoding.UTF8.GetString(bytes).Split('\n');}
static void Check(string path,string expected){Read(path,expected);}
