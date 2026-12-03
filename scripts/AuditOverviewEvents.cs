#!/usr/bin/env dotnet run
#:property TargetFramework=net10.0
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

// R2 narrow re-verification of the 3968948 event contract (isolated derived
// events; producer run from the --target tree; outputs only under
// temp_docs/396-reverify/events). Fixtures carry the CURRENT mandatory
// identity (registry parametersDefinition + source deep-equal, complete
// lastVerified with real hex commit/tree/known host/exit/evidence) so positive
// tests exercise the real contract, and negatives differ in exactly one field.
// Assertions are unchanged from the original requirements; names describe the
// current contract. Covers: row+summary together, catalog fixed, new-fail vs
// old-green, Windows/unknown/empty host, never-verified first evidence binds a
// family, wrong parameters and wrong source rejected (fail claims too),
// missing/empty identity rejected, same-utc dual-dimension both apply, events
// predating base deliveryUtc rejected (and newer apply), dimension/status
// pairing incl. legitimate query pass, currentVersion enum, empty-evidence
// green rejected, cross-family evidence listed in history without cross-sign.
var scripts=Path.GetDirectoryName(ScriptPath())!;
var reviewRoot=Path.GetFullPath("..",scripts);
var target=Path.GetFullPath(Option("--target",reviewRoot));Directory.SetCurrentDirectory(target);
var producer=Path.Combine(target,"scripts","BuildProjectOverview.cs");
var tmpDir=Path.Combine(reviewRoot,"temp_docs","396-reverify","events");Directory.CreateDirectory(tmpDir);
var outDir=Path.Combine(reviewRoot,"docs","reviews","web","receipts");Directory.CreateDirectory(outDir);
var tests=new JsonArray();var findings=new JsonArray();
void Finding(string s){findings.Add((JsonNode)new JsonObject{{"verdict","error"},{"detail",s}});Console.WriteLine("ERROR "+s);}

(string stdout,int exit) RunProducer(string? eventsPath,string outputPath,bool verify=false)
{
    var psi=new ProcessStartInfo("dotnet"){WorkingDirectory=target};
    psi.Environment["MSBUILDDISABLENODEREUSE"]="1";
    psi.ArgumentList.Add("run");psi.ArgumentList.Add(producer);
    if(eventsPath!=null){psi.ArgumentList.Add("--events");psi.ArgumentList.Add(eventsPath);}
    psi.ArgumentList.Add("--output");psi.ArgumentList.Add(outputPath);
    if(verify)psi.ArgumentList.Add("--verify");
    psi.RedirectStandardOutput=true;psi.RedirectStandardError=true;
    using var p=Process.Start(psi)!;var stdout=p.StandardOutput.ReadToEnd();p.WaitForExit();
    return (stdout,p.ExitCode);
}
string WriteEvents(string name,JsonArray events){var p=Path.Combine(tmpDir,name+".events.json");File.WriteAllText(p,events.ToJsonString());return p;}

// real per-suite execution identities (accepted commits) for first-evidence rows
var suiteReal=new Dictionary<string,(string commit,string tree,string host)>(StringComparer.Ordinal)
{
    ["local-blend"]=("60be7216d646a296d7fd2d0b30b5f336a46a6a66","Native 60be","q2 Linux x64"),
    ["regular-curved"]=("4b2405e3945929c5bb93677a68b0ee79e430b2f3","Native 133f56ac","q2 Linux x64"),
    ["mixed-analytic"]=("4b2405e3945929c5bb93677a68b0ee79e430b2f3","Native 133f56ac","q2 Linux x64"),
    ["short-edge"]=("f9c59201c0b9c5d103dee45124e3f43ca59a0921","Native f9","q2 Linux x64"),
};
var registry=JsonNode.Parse(File.ReadAllText(Path.Combine("scripts","web-progress-registry.json")))!.AsObject();
var registryRows=registry["cases"]!.AsArray().OfType<JsonObject>().ToDictionary(c=>c["id"]!.GetValue<string>(),StringComparer.Ordinal);
var committedRows=JsonNode.Parse(File.ReadAllText(Path.Combine("web","data","project-overview.json")))!.AsObject()["catalog"]!.AsArray().OfType<JsonObject>().ToDictionary(c=>c["id"]!.GetValue<string>(),StringComparer.Ordinal);

JsonObject CaseUpdate(string catalogId,string dimension,string status,string evidence,string utc,string note,
    string? host=null,string? commit=null,string? currentVersion=null,JsonNode? parametersOverride=null,
    bool omitIdentity=false,bool emptyIdentity=false,string? sourceOverride=null,bool omitLastVerified=false)
{
    var reg=registryRows.TryGetValue(catalogId,out var rg)?rg:null;
    var o=new JsonObject{{"kind","case-update"},{"catalogId",catalogId},{"dimension",dimension},{"status",status},{"utc",JsonValue.Create(utc)},{"note",JsonValue.Create(note)}};
    if(!omitIdentity&&reg!=null)o["identity"]=emptyIdentity?new JsonObject():new JsonObject{
        {"parameters",parametersOverride??reg["parameters"]!.DeepClone()},
        {"source",JsonValue.Create(sourceOverride??reg["source"]!.GetValue<string>())}};
    else if(!omitIdentity)o["identity"]=emptyIdentity?new JsonObject():new JsonObject{{"parameters",parametersOverride??new JsonObject()},{"source",JsonValue.Create(sourceOverride??"unknown")}};
    var row=committedRows.TryGetValue(catalogId,out var rw)?rw:null;
    var realLv=row?["dimensions"]?[dimension]?["lastVerified"];
    bool realCommit=realLv?["commit"]?.GetValue<string>() is string cc&&System.Text.RegularExpressions.Regex.IsMatch(cc,"^[0-9a-f]{7,40}$")&&cc!="0000000"&&cc!="audit0000";
    var suite=(commit:"4b2405e3945929c5bb93677a68b0ee79e430b2f3",tree:"Native 133f56ac",host:"q2 Linux x64");
    if(reg!=null&&suiteReal.TryGetValue(reg["suite"]!.GetValue<string>(),out var sr))suite=sr;
    var lv=new JsonObject{
        {"commit",JsonValue.Create(commit??(realCommit?realLv!["commit"]!.GetValue<string>():suite.commit))},
        {"tree",JsonValue.Create(realCommit?realLv!["tree"]!.GetValue<string>():suite.tree)},
        {"host",JsonValue.Create(host??(realCommit?realLv!["host"]!.GetValue<string>():suite.host))},
        {"exit",JsonValue.Create("audit-exit")},
        {"evidence",JsonValue.Create(evidence)}};
    if(!omitLastVerified)o["lastVerified"]=lv;
    if(currentVersion!=null)o["currentVersion"]=JsonValue.Create(currentVersion);
    return o;
}
void Test(string name,bool ok,string detail)
{
    tests.Add((JsonNode)new JsonObject{{"name",JsonValue.Create(name)},{"ok",JsonValue.Create(ok)},{"detail",JsonValue.Create(detail)}});
    Console.WriteLine((ok?"PASS ":"FAIL ")+name+" :: "+detail);
    if(!ok)Finding(name+" :: "+detail);
}
JsonArray Catalog(string outP)=>JsonNode.Parse(File.ReadAllText(outP))!.AsObject()["catalog"]!.AsArray();
JsonObject Row(string outP,string id)=>Catalog(outP).OfType<JsonObject>().First(c=>c["id"]!.GetValue<string>()==id);
var committed=JsonNode.Parse(File.ReadAllText(Path.Combine("web","data","project-overview.json")))!.AsObject();
string Norm(JsonObject o){var c=(JsonObject)o.DeepClone();c["generatedAt"]="X";return c.ToJsonString();}

// T0 baseline regeneration matches committed overview
{
    var outP=Path.Combine(tmpDir,"out-baseline.json");
    var r=RunProducer(null,outP);
    var fresh=JsonNode.Parse(File.ReadAllText(outP))!.AsObject();
    Test("T0 baseline regeneration matches committed overview",string.Equals(Norm(committed),Norm(fresh),StringComparison.Ordinal),$"exit={r.exit}");
}
// T1 row and summary counters move together
{
    var targetId="regular-curved.block-unite";
    var outP=Path.Combine(tmpDir,"out-t1.json");
    var ev=WriteEvents("t1",new JsonArray{CaseUpdate(targetId,"function","fail","docs/audit-evidence.md","2026-11-12T10:00:00Z","isolated: flip to fail")});
    var r=RunProducer(ev,outP);
    var fresh=JsonNode.Parse(File.ReadAllText(outP))!.AsObject();
    int failRows=fresh["catalog"]!.AsArray().Count(c=>c["dimensions"]!["function"]!["status"]!.GetValue<string>()=="fail");
    int summaryFail=fresh["summary"]!["function:fail"]!.GetValue<int>();
    Test("T1 event row change and summary counters move together",failRows==summaryFail&&failRows==1,$"failRows={failRows} summary.function:fail={summaryFail}");
}
// T2 catalog fixed
{
    var outP=Path.Combine(tmpDir,"out-t2.json");
    var ev=WriteEvents("t2",new JsonArray{CaseUpdate("no-such-case","function","pass","x","2026-11-12T10:00:00Z","isolated: unknown id"),new JsonObject{{"kind","delivery"},{"runId","audit"},{"label","audit"},{"commit","audit"},{"utc","2026-11-12T10:00:00Z"},{"note","isolated"}}});
    var r=RunProducer(ev,outP);
    Test("T2 catalog fixed at 463",Catalog(outP).Count==463,$"catalog={Catalog(outP).Count}");
}
// T3 new failure not overwritten by appended old green
{
    var targetId="local-blend.block-all-fillet";
    var outP=Path.Combine(tmpDir,"out-t3.json");
    var ev=WriteEvents("t3",new JsonArray{
        CaseUpdate(targetId,"function","fail","temp_docs/new-failure.log","2026-11-12T11:00:00Z","isolated: real NEW failure"),
        CaseUpdate(targetId,"function","pass","temp_docs/old-green.log","2026-11-12T10:59:00Z","isolated: OLD green appended later"),
    });
    var r=RunProducer(ev,outP);
    var st=Row(outP,targetId)["dimensions"]!["function"]!["status"]!.GetValue<string>();
    Test("T3 later-appended old green cannot overwrite a real new failure",st=="fail",$"row.function={st}");
}
// T4a Windows has no provenance chain: rejected
{
    var targetId="planar-boolean.overlap-two-axes-subtract";
    var outP=Path.Combine(tmpDir,"out-t4a.json");
    var ev=WriteEvents("t4a",new JsonArray{CaseUpdate(targetId,"mass","verified","temp_docs/win.log","2026-11-12T12:00:00Z","isolated: Windows claim",host:"Windows arm64")});
    var r=RunProducer(ev,outP);
    var row=Row(outP,targetId)["dimensions"]!["mass"]!;
    Test("T4a Windows claim rejected (Mac row unchanged)",row["status"]!.GetValue<string>()=="verified"&&row["lastVerified"]!["host"]!.GetValue<string>().Contains("Mac",StringComparison.Ordinal),$"mass={row["status"]} host={row["lastVerified"]!["host"]}");
}
// T4b unknown/empty host rejected (formerly bypassed)
{
    var targetId="local-blend.block-single-chamfer";
    var outP=Path.Combine(tmpDir,"out-t4b.json");
    var ev=WriteEvents("t4b",new JsonArray{
        CaseUpdate(targetId,"mass","unresolved","temp_docs/unknown-host.log","2026-11-12T12:10:00Z","isolated: empty host claim",host:""),
        CaseUpdate(targetId,"function","fail","temp_docs/unknown-host2.log","2026-11-12T12:11:00Z","isolated: unknown host claim",host:"mystery-box"),
    });
    var r=RunProducer(ev,outP);
    var row=Row(outP,targetId)["dimensions"]!;
    Test("T4b unknown/empty host events rejected (row unchanged)",row["mass"]!["status"]!.GetValue<string>()=="verified"&&row["function"]!["status"]!.GetValue<string>()=="pass",$"mass={row["mass"]!["status"]} function={row["function"]!["status"]}");
}
// T4c never-verified row binds its platform family at first real evidence
{
    var targetId="nested-evaluation.depth3-sequential-D0";
    var outP=Path.Combine(tmpDir,"out-t4c.json");
    var ev=WriteEvents("t4c",new JsonArray{CaseUpdate(targetId,"function","pass","temp_docs/linux-evidence.log","2026-11-12T12:20:00Z","isolated: first real evidence",host:"q2 Linux x64")});
    var r=RunProducer(ev,outP);
    var row=Row(outP,targetId)["dimensions"]!["function"]!;
    Test("T4c never-verified row accepts first real evidence (family bound)",row["status"]!.GetValue<string>()=="pass",$"function={row["status"]} host={row["lastVerified"]!["host"]}");
}
// T4d wrong parameters rejected (fail claim cannot falsely sign another case)
{
    var targetId="local-blend.cylinder-rim-fillet";
    var outP=Path.Combine(tmpDir,"out-t4d.json");
    var ev=WriteEvents("t4d",new JsonArray{CaseUpdate(targetId,"function","fail","temp_docs/other-params.log","2026-11-12T12:30:00Z","isolated: explicitly different parameters",parametersOverride:new JsonObject{{"radius",JsonValue.Create(9.0)},{"tolerance",JsonValue.Create(0.001)}})});
    var r=RunProducer(ev,outP);
    var st=Row(outP,targetId)["dimensions"]!["function"]!["status"]!.GetValue<string>();
    Test("T4d wrong-parameter identity rejected even for fail claims",st!="fail",$"function={st}");
}
// T4h missing identity rejected
{
    var targetId="local-blend.cylinder-rim-fillet";
    var outP=Path.Combine(tmpDir,"out-t4h.json");
    var ev=WriteEvents("t4h",new JsonArray{CaseUpdate(targetId,"function","fail","temp_docs/no-id.log","2026-11-12T12:35:00Z","isolated: identity omitted",omitIdentity:true)});
    var r=RunProducer(ev,outP);
    Test("T4h missing identity block rejected (row unchanged)",Row(outP,targetId)["dimensions"]!["function"]!["status"]!.GetValue<string>()!="fail",$"");
}
// T4i empty identity {} rejected
{
    var targetId="local-blend.cylinder-rim-fillet";
    var outP=Path.Combine(tmpDir,"out-t4i.json");
    var ev=WriteEvents("t4i",new JsonArray{CaseUpdate(targetId,"function","fail","temp_docs/empty-id.log","2026-11-12T12:36:00Z","isolated: empty identity",emptyIdentity:true)});
    var r=RunProducer(ev,outP);
    Test("T4i empty identity block rejected (row unchanged)",Row(outP,targetId)["dimensions"]!["function"]!["status"]!.GetValue<string>()!="fail",$"");
}
// T4j wrong source rejected
{
    var targetId="local-blend.cylinder-rim-fillet";
    var outP=Path.Combine(tmpDir,"out-t4j.json");
    var ev=WriteEvents("t4j",new JsonArray{CaseUpdate(targetId,"function","fail","temp_docs/wrong-src.log","2026-11-12T12:37:00Z","isolated: wrong source",sourceOverride:"scripts/NotTheRealOracle.cs")});
    var r=RunProducer(ev,outP);
    Test("T4j wrong-source identity rejected (row unchanged)",Row(outP,targetId)["dimensions"]!["function"]!["status"]!.GetValue<string>()!="fail",$"");
}
// T4e same-utc different-dimension events both apply
{
    var targetId="local-blend.prism-all-fillet";
    var outP=Path.Combine(tmpDir,"out-t4e.json");
    var ev=WriteEvents("t4e",new JsonArray{
        CaseUpdate(targetId,"function","fail","temp_docs/ev-f.log","2026-11-12T12:40:00Z","isolated: function claim"),
        CaseUpdate(targetId,"mass","unresolved","temp_docs/ev-m.log","2026-11-12T12:40:00Z","isolated: mass claim, SAME utc"),
    });
    var r=RunProducer(ev,outP);
    var row=Row(outP,targetId)["dimensions"]!;
    Test("T4e same-utc different-dimension events both apply",row["function"]!["status"]!.GetValue<string>()=="fail"&&row["mass"]!["status"]!.GetValue<string>()=="unresolved",$"function={row["function"]!["status"]} mass={row["mass"]!["status"]}");
}
// T4f event predating base deliveryUtc rejected; newer applies
{
    var targetId="short-edge.a1-r0.5-t1e-07-reversefalse-default"; // base deliveryUtc 2026-11-12T00:22:27Z (1654)
    var outP=Path.Combine(tmpDir,"out-t4f.json");
    var ev=WriteEvents("t4f",new JsonArray{CaseUpdate(targetId,"function","fail","temp_docs/ancient.log","2026-11-01T00:00:00Z","isolated: predates base deliveryUtc",host:"Mac M4 / macOS 27.2")});
    var r=RunProducer(ev,outP);
    var st=Row(outP,targetId)["dimensions"]!["function"]!["status"]!.GetValue<string>();
    Test("T4f event predating base deliveryUtc rejected",st!="fail",$"function={st} (base deliveryUtc=2026-11-12T00:22:27Z)");
    var outP2=Path.Combine(tmpDir,"out-t4f2.json");
    var ev2=WriteEvents("t4f2",new JsonArray{CaseUpdate(targetId,"function","unverified","temp_docs/newer.log","2026-11-12T01:00:00Z","isolated: newer than base applies",host:"Mac M4 / macOS 27.2")});
    var r2=RunProducer(ev2,outP2);
    var st2=Row(outP2,targetId)["dimensions"]!["function"]!["status"]!.GetValue<string>();
    var utc2=Row(outP2,targetId)["dimensions"]!["function"]!["deliveryUtc"]?.GetValue<string>();
    Test("T4f2 event newer than base deliveryUtc applies and records its utc",st2=="unverified"&&utc2!=null,$"function={st2} deliveryUtc={utc2}");
}
// T4g dimension/status pairing
{
    var targetId="analytic-boolean.equal-overlap-subtract";
    var outP=Path.Combine(tmpDir,"out-t4g.json");
    var ev=WriteEvents("t4g",new JsonArray{CaseUpdate(targetId,"function","observed","temp_docs/bogus2.md","2026-11-12T12:50:00Z","isolated: observed is performance-only",host:"Mac M4 / macOS 27.2")});
    var r=RunProducer(ev,outP);
    Test("T4g dimension/status pairing enforced",Row(outP,targetId)["dimensions"]!["function"]!["status"]!.GetValue<string>()!="observed",$"");
}
// T4k legitimate query-pass evidence accepted
{
    var targetId="mixed-analytic.seam-unite";
    var outP=Path.Combine(tmpDir,"out-t4k.json");
    var ev=WriteEvents("t4k",new JsonArray{CaseUpdate(targetId,"query","pass","temp_docs/query-pass.log","2026-11-12T14:00:00Z","isolated: real query pass evidence")});
    var r=RunProducer(ev,outP);
    Test("T4k legitimate query-pass accepted on query dimension",Row(outP,targetId)["dimensions"]!["query"]!["status"]!.GetValue<string>()=="pass",$"");
}
// T5 empty-evidence green rejected
{
    var targetId="mixed-analytic.seam-intersect";
    var outP=Path.Combine(tmpDir,"out-t5.json");
    var ev=WriteEvents("t5",new JsonArray{CaseUpdate(targetId,"mass","verified","","2026-11-12T13:00:00Z","isolated: green without evidence")});
    var r=RunProducer(ev,outP);
    var vr=RunProducer(ev,Path.Combine(tmpDir,"out-t5-verify.json"),verify:true);
    Test("T5 empty-evidence green rejected and recorded",Row(outP,targetId)["dimensions"]!["mass"]!["status"]!.GetValue<string>()=="unresolved"&&vr.stdout.Contains("green without evidence",StringComparison.Ordinal),$"verifyFlags={vr.stdout.Contains("green without evidence")}");
}
// T6 bad dimension/status/utc rejected
{
    var targetId="analytic-boolean.equal-overlap-subtract";
    var outP=Path.Combine(tmpDir,"out-t6.json");
    var ev=WriteEvents("t6",new JsonArray{CaseUpdate(targetId,"geometry","great","temp_docs/bogus.md","not-a-timestamp","isolated: garbage",host:"Mac M4 / macOS 27.2")});
    var r=RunProducer(ev,outP);
    var dims=Row(outP,targetId)["dimensions"]!.AsObject();
    Test("T6 unknown dimension/status/utc rejected",!dims.ContainsKey("geometry")&&dims["function"]!["status"]!.GetValue<string>()=="pass",$"");
}
// T7 events entry delivered
{
    Test("T7 claimed update entry delivered",File.Exists(Path.Combine("web","data","overview-events.json")),$"{File.ReadAllText(Path.Combine("web","data","overview-events.json")).Trim()}");
}
// T8 currentVersion enum
{
    var targetId="local-blend.oblique-single-fillet";
    var outP=Path.Combine(tmpDir,"out-t8.json");
    var ev=WriteEvents("t8",new JsonArray{CaseUpdate(targetId,"mass","unresolved","temp_docs/ev8.log","2026-11-12T13:10:00Z","isolated: arbitrary currentVersion",currentVersion:"everything-fine-v99")});
    var r=RunProducer(ev,outP);
    var cv=Row(outP,targetId)["dimensions"]!["currentVersion"]?.GetValue<string>()??"";
    Test("T8 currentVersion enum enforced (arbitrary string rejected)",cv=="reverified"||cv=="not-retested",$"currentVersion='{cv}'");
}
// T9 cross-family evidence listed in history without cross-signing cells
{
    var targetId="local-blend.block-all-chamfer"; // Linux chain
    var outP=Path.Combine(tmpDir,"out-t9.json");
    var ev=WriteEvents("t9",new JsonArray{CaseUpdate(targetId,"mass","verified","temp_docs/mac-ev.log","2026-11-12T15:00:00Z","isolated: Mac evidence for a Linux-chained row",host:"Mac M4 / macOS 27.2")});
    var r=RunProducer(ev,outP);
    var row=Row(outP,targetId);
    var mass=row["dimensions"]!["mass"]!;
    bool cellUntouched=mass["status"]!.GetValue<string>()=="verified"&&mass["lastVerified"]!["host"]!.GetValue<string>().Contains("Linux",StringComparison.OrdinalIgnoreCase);
    bool histListed=row["history"]!.AsArray().Any(h=>h["label"]!.GetValue<string>().Contains("平台证据分列",StringComparison.Ordinal));
    Test("T9 cross-family evidence: history only, no cell cross-sign",cellUntouched&&histListed,$"cellHost={mass["lastVerified"]!["host"]} histListed={histListed}");
}

int errorCount=findings.Count;
var receipt=new JsonObject{
    ["checkedUtc"]=JsonValue.Create(DateTimeOffset.UtcNow.ToString("O")),
    ["target"]=JsonValue.Create(target),
    ["candidate"]=JsonValue.Create("3968948b60b9412ae1d046b5328d1618f7aa3a21"),
    ["isolation"]=JsonValue.Create("all outputs under temp_docs/396-reverify/events; target tree read-only; fixtures carry registry parameters+source identity and real lastVerified"),
    ["tests"]=tests,
    ["findings"]=findings,
};
var receiptPath=Path.Combine(outDir,"396-overview-events-audit.json");
File.WriteAllText(receiptPath,receipt.ToJsonString());
Console.WriteLine("RECEIPT "+receiptPath+" tests="+tests.Count+" failures="+errorCount);
return 0;
string Option(string name,string fallback){var at=Array.IndexOf(args,name);return at<0?fallback:at+1<args.Length?args[at+1]:throw new ArgumentException(name+" requires a value");}
static string ScriptPath([CallerFilePath]string path="")=>path;
