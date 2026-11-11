#!/usr/bin/env dotnet run
using System.Buffers.Binary;
using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

// Fixed original evidence only; no Native load or mathematical query.
// This checker exit status is NOT the unavailable original process status.
var here=Path.GetDirectoryName(Source())!;var root=Path.GetFullPath("../../..",here);
var evidence=Path.GetFullPath(args.Length==0?"../../../temp_docs/node-use-d15-review":args[0],here);
var log=Text("logs/generated-node-use-once.log","cb6d30529fb74af508c1459fa26f528f0651e56daaa0a45e8dbdb4c54a9dab34");
var first=Text("logs/generated-owner-diagnostic-once.log","9d2d31f80a5e9b27a4856a5f0979966faa233f90f989fd67ada0662392467130");
var second=Text("logs/generated-owner-continuation-once.log","fd2d05ff6c3698f0540aafc0556b90bdc8e69fc3d4ddb25c3cf6fd831efa6304");
Read("frozen/shared-plane-candidate-once.bin","5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26");
var old=Regex.Matches(first+second,@"(?m)^PROOF_CALL n=(\d+)/512 stage=(.*)$");var calls=Regex.Matches(log,@"(?m)^PROOF_CALL n=(\d+)/512 stage=(.*)$");
Check(old.Count==383&&calls.Count==40,"383+40 ledger");for(var i=0;i<old.Count;i++)Check(int.Parse(old[i].Groups[1].Value)==i+1,"old sequence");for(var i=0;i<calls.Count;i++)Check(int.Parse(calls[i].Groups[1].Value)==i+384,"new sequence");
Check(!Regex.IsMatch(log,@"(?m)^STOP ")&&log.TrimEnd().EndsWith("live_owner=LiveIdentityUnavailable",StringComparison.Ordinal),"no STOP and complete final record");
Check(log.Contains("NODE_GATE_COMPLETE added_operations=40 prior_operations=383 cumulative_operations=423/512",StringComparison.Ordinal),"internal completion marker only");
var native=Regex.Match(second,@"(?m)^CONTINUATION_BRANCH .*node_keys_and_T=(.*)$").Groups[1].Value.Split(',').Select(s=>D(s.Split('@')[1])).ToArray();Check(native.Length==40,"accepted node parameter identity");
var domains=new Dictionary<string,(double First,double Last,string Side,int Cell)>{["node38.Right"]=(native[38],native[39],"Right",38),["node38.Left"]=(native[37],native[38],"Left",37),["cyclic0.Right"]=(native[0],native[1],"Right",0),["cyclic0.Left"]=(native[38],native[39],"Left",38)};
foreach(var (fixture,digest) in new[]{("node38","d47b553825763fd4244b037fdb3be243b68cdbaac84b18c64219054114b21fde"),("cyclic0","f6380058e42804a585663d680439da310ad56d86d5a744a3606687d697a4f7a2")})
{
    var state=Regex.Matches(log,@"(?m)^CERTIFIED_NODE_STATE label="+fixture+@" axis=(\d) interval=\[([^,]+),([^\]]+)\]$");Check(state.Count==7,"seven node coordinates");var bytes=new byte[112];
    for(var i=0;i<7;i++){var row=state[i];Check(int.Parse(row.Groups[1].Value)==i,"ordered full7");var lo=D(row.Groups[2].Value);var hi=D(row.Groups[3].Value);Check(double.IsFinite(lo)&&double.IsFinite(hi)&&lo<=hi,"finite node interval");BinaryPrimitives.WriteDoubleLittleEndian(bytes.AsSpan(16*i),lo);BinaryPrimitives.WriteDoubleLittleEndian(bytes.AsSpan(16*i+8),hi);if(i==6)Check(lo>=Math.PI/2&&hi<=3*Math.PI/2,"original finite child U");}
    Check(Convert.ToHexStringLower(SHA256.HashData(bytes))==digest,"node full7 digest from printed intervals");
    Check(log.Contains("full7_digest="+digest,StringComparison.Ordinal)&&log.Contains($"LOCAL_USE_SCOPE label={fixture}",StringComparison.Ordinal),"recorded node scope");
}
var partials=Regex.Matches(log,@"(?m)^LOCAL_PARTIAL label=(\S+) domain=\[([^,]+),([^\]]+)\] depth=(\d+) status=Success derivative=\[([^,]+),([^\]]+)\]$");Check(partials.Count==4,"four whole-cell partial bounds");
foreach(Match row in partials){var key=row.Groups[1].Value;Check(domains.TryGetValue(key,out var domain),"known partial domain");Check(D(row.Groups[2].Value)==domain.First&&D(row.Groups[3].Value)==domain.Last&&row.Groups[4].Value=="0","entire cell depth0");Check(D(row.Groups[5].Value)<=D(row.Groups[6].Value)&&D(row.Groups[6].Value)<0,"strict negative partialT");}
var proven=Regex.Matches(log,@"(?m)^PROVEN_USE_DOMAIN label=(\S+) cell=(\d+) domain=\[([^,]+),([^\]]+)\] .*parameter_side=(\S+) fixed_XYZ_derivatives_zero=True .*leaves=1 complete_carrier_enumeration=False$");Check(proven.Count==4,"four proven local domains");
foreach(Match row in proven){var d=domains[row.Groups[1].Value+"."+row.Groups[5].Value];Check(int.Parse(row.Groups[2].Value)==d.Cell&&D(row.Groups[3].Value)==d.First&&D(row.Groups[4].Value)==d.Last,"local scope exact domain");}
var uses=Regex.Matches(log,@"(?m)^NODE_USE label=(\S+) (.*)$");Check(uses.Count==20&&uses.Select(m=>m.Groups[1].Value).Distinct().Count()==20,"20 distinct controls");
var expectedCounts=new Dictionary<string,int>{{"LocalUseResolved",8},{"ParameterSideRejected",4},{"NoPreimageInProvenUse",4},{"AliasRejected",2},{"KnownRepresentativesAmbiguous",1},{"ScopeUnproven",1}};
foreach(var (status,count) in expectedCounts)Check(uses.Count(m=>m.Groups[2].Value.Contains("status="+status+" ",StringComparison.Ordinal))==count,"control class "+status);
foreach(Match use in uses)
{
    var body=use.Groups[2].Value;Check(body.Contains("complete_carrier_enumeration=False live_owner=LiveIdentityUnavailable",StringComparison.Ordinal),"no global/live upgrade");
    if(body.Contains("status=LocalUseResolved ",StringComparison.Ordinal))
    {
        var m=Regex.Match(body,@"use=\[([^,]+),([^\]]+)\] sense=(-?1) include_first=(True|False) include_last=(True|False) requested_side=(Left|Right).*selected=T=([^,]+),cell=(\d+),side=(Left|Right)");Check(m.Success,"resolved endpoint incidence");var lo=D(m.Groups[1].Value);var hi=D(m.Groups[2].Value);var at=D(m.Groups[7].Value);var side=m.Groups[9].Value;
        Check(lo<hi&&m.Groups[6].Value==side&&(at==lo?side=="Right"&&m.Groups[4].Value=="True":at==hi&&side=="Left"&&m.Groups[5].Value=="True"),"increasing-parameter endpoint side independent of sense");
    }
}
Check(log.Contains("status=KnownRepresentativesAmbiguous reason=at least two certified native representatives; other global aliases not enumerated",StringComparison.Ordinal),"known aliases only");
Check(log.Contains("status=ScopeUnproven reason=use extends outside proven local domains; no absence claim",StringComparison.Ordinal),"remote no-absence claim");
Console.WriteLine("NODE_MATH_RECORDS 2 actual node full7 digests,4 whole domains/strict fixedXYZ partials,20 endpoint/side/alias controls;383+40=423,remaining89");

var dll=Read("runtime/ProjectGmKernel.Native.dll","693b48ee45d2d0a018227649a66fee1b586e745e04a57c55163986e0819763a3");var pdb=Read("runtime/ProjectGmKernel.Native.pdb","1d8b66a589cd6dcb0375802bf8eccef89c3da0e2f70e71bfef06ae6d7e34c939");
using var binary=new MemoryStream(dll);using var pe=new PEReader(binary);using var symbols=new MemoryStream(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(symbols);var meta=pe.GetMetadataReader();Check(meta.GetGuid(meta.GetModuleDefinition().Mvid)==new Guid("2f3e3377-0a8a-40c2-981c-f96fc27721e6"),"recorded MVID");
var pm=provider.GetMetadataReader();var id=pm.DebugMetadataHeader!.Id.ToArray();var entry=pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);Check(cv.Guid==new Guid(id.AsSpan(0,16))&&entry.Stamp==BitConverter.ToUInt32(id,16)&&cv.Age==1,"DLL/PDB pair");
var matched=0;foreach(var handle in pm.Documents){var doc=pm.GetDocument(handle);var path=pm.GetString(doc.Name).Replace('\\','/');var i=path.IndexOf("/src/",StringComparison.Ordinal);if(i<0||path.Contains("/obj/",StringComparison.Ordinal)||path.Contains("/bin/",StringComparison.Ordinal))continue;var bytes=File.ReadAllBytes(Path.Combine(root,path[(i+1)..]));var expected=pm.GetBlobBytes(doc.Hash);Check(expected.AsSpan().SequenceEqual(expected.Length==32?SHA256.HashData(bytes):SHA1.HashData(bytes)),"fixed source checksum");matched++;}Check(matched==326,"326 source documents");
Console.WriteLine("CHECKER_PASS recorded Native/PDB326;zero joint/proof calls;original external process exit remains UNCONFIRMED;live owner unavailable");
byte[] Read(string path,string expected){var bytes=File.ReadAllBytes(Path.Combine(evidence,path));Check(Convert.ToHexStringLower(SHA256.HashData(bytes))==expected,"hash "+path);return bytes;}
string Text(string path,string expected)=>Encoding.UTF8.GetString(Read(path,expected));
static double D(string value)=>double.Parse(value,CultureInfo.InvariantCulture);
static void Check(bool value,string reason){if(!value)throw new Exception(reason);}
static string Source([CallerFilePath]string p="")=>p;
