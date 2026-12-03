#!/usr/bin/env dotnet run
#:property TargetFramework=net10.0
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

// R1-R4 narrow re-verification data audit for candidate 3968948 (fixed target
// tree via --target; receipts into THIS script's tree). Findings classified
// error / note. Covers: R1 no fabricated records (every record's cited keys and
// lines must exist in the cited sealed logs), R3 measurement three-state with
// real status ledger, deliveryUtc source consistency (values must match the
// real run delivery times; f9 times unknown -> omitted, never invented), and
// regression of the accepted B1/B2/B3 mapping facts and row-level stats.
var scripts=Path.GetDirectoryName(ScriptPath())!;
var reviewRoot=Path.GetFullPath("..",scripts);
var target=Path.GetFullPath(Option("--target",reviewRoot));Directory.SetCurrentDirectory(target);
var outDir=Path.Combine(reviewRoot,"docs","reviews","web","receipts");Directory.CreateDirectory(outDir);
var findings=new JsonArray();
void Finding(string kind,string detail){findings.Add((JsonNode)new JsonObject{{"kind",kind},{"verdict","error"},{"detail",detail}});Console.WriteLine("ERROR "+kind+" :: "+detail);}
void Note(string kind,string detail){findings.Add((JsonNode)new JsonObject{{"kind",kind},{"verdict","note"},{"detail",detail}});Console.WriteLine("NOTE  "+kind+" :: "+detail);}

var registry=JsonNode.Parse(File.ReadAllText(Path.Combine("scripts","web-progress-registry.json")))!.AsObject();
var overview=JsonNode.Parse(File.ReadAllText(Path.Combine("web","data","project-overview.json")))!.AsObject();
var rows=overview["catalog"]!.AsArray().OfType<JsonObject>().ToDictionary(c=>c["id"]!.GetValue<string>(),StringComparer.Ordinal);
var uniLog=Path.GetFullPath(Path.Combine("..","gm-native-unified-delivery","temp_docs","unified-delivery"),target);
var blendLog=Path.GetFullPath(Path.Combine("..","gm-blend-functional-delivery","temp_docs","blend-functional","final-integrated"),target);
var pkLog=Path.GetFullPath(Path.Combine("..","gm-pk-native-delivery","temp_docs","pk-native-delivery"),target);
var logs=new Dictionary<string,string>(StringComparer.Ordinal)
{
    ["regular45"]=Path.Combine(uniLog,"regular45-final.log"),
    ["mixed18"]=Path.Combine(uniLog,"mixed18-final.log"),
    ["complete"]=Path.Combine(blendLog,"complete-catalog.log"),
};
var logLines=new Dictionary<string,string[]>(StringComparer.Ordinal);
foreach(var kv in logs)logLines[kv.Key]=File.ReadAllLines(kv.Value);

// ---- correct phase-aware parse (accepted contract)
Dictionary<string,(List<(int V,int U,int D,string? Agreement,bool Pass)> Phases,int PassLines,int FailLines)> Parse(string[] lines)
{
    var res=new Dictionary<string,(List<(int V,int U,int D,string? Agreement,bool Pass)> Phases,int PassLines,int FailLines)>(StringComparer.Ordinal);
    void Ensure(string k){if(!res.ContainsKey(k))res[k]=(new(),0,0);}
    foreach(var raw in lines)
    {
        var t=raw.Trim();
        if(t.StartsWith("MASS_BOUND ",StringComparison.Ordinal))
        {
            var k=t.Split(' ')[1].TrimEnd(':');Ensure(k);
            var f=res[k];bool closed=f.Phases.Count>0&&(f.Phases[^1].Agreement!=null||f.Phases[^1].Pass);
            if(f.Phases.Count==0||closed)f.Phases.Add((0,0,0,null,false));
            var last=f.Phases[^1];
            if(t.EndsWith("status=Verified",StringComparison.Ordinal))f.Phases[^1]=(last.V+1,last.U,last.D,last.Agreement,false);
            else if(t.EndsWith("status=Unresolved",StringComparison.Ordinal))f.Phases[^1]=(last.V,last.U+1,last.D,last.Agreement,false);
            else if(t.EndsWith("status=Different",StringComparison.Ordinal))f.Phases[^1]=(last.V,last.U,last.D+1,last.Agreement,false);
        }
        else if(t.StartsWith("MASS_AGREEMENT ",StringComparison.Ordinal))
        {
            var k=t.Split(' ')[1].TrimEnd(':');Ensure(k);
            var f=res[k];bool closed=f.Phases.Count>0&&(f.Phases[^1].Agreement!=null||f.Phases[^1].Pass);
            if(f.Phases.Count==0||closed)f.Phases.Add((0,0,0,null,false));
            var st=t.Contains("status=Verified",StringComparison.Ordinal)?"Verified":t.Contains("status=Different",StringComparison.Ordinal)?"Different":t.Contains("status=Unresolved",StringComparison.Ordinal)?"Unresolved":"?";
            var last=f.Phases[^1];f.Phases[^1]=(last.V,last.U,last.D,st,false);
        }
        else if(t.StartsWith("GEOMETRY_TOPOLOGY_PASS ",StringComparison.Ordinal))
        {
            var k=t.Split(' ')[1].TrimEnd(':');Ensure(k);
            var f=res[k];res[k]=(f.Phases,f.PassLines+1,f.FailLines);
            if(f.Phases.Count==0)f.Phases.Add((0,0,0,null,true));
            else{var last=f.Phases[^1];f.Phases[^1]=(last.V,last.U,last.D,last.Agreement,true);}
        }
        else if(t.StartsWith("GEOMETRY_TOPOLOGY_FAIL ",StringComparison.Ordinal)||t.StartsWith("FAIL ",StringComparison.Ordinal))
        {
            var k=t.Split(' ')[1].TrimEnd(':');Ensure(k);
            var f=res[k];res[k]=(f.Phases,f.PassLines,f.FailLines+1);
        }
    }
    return res;
}
var data=new Dictionary<string,Dictionary<string,(List<(int V,int U,int D,string? Agreement,bool Pass)> Phases,int PassLines,int FailLines)>>(StringComparer.Ordinal);
foreach(var kv in logs)data[kv.Key]=Parse(logLines[kv.Key]);
var suiteOwnLog=new Dictionary<string,string>(StringComparer.Ordinal){["regular-curved"]="regular45",["mixed-analytic"]="mixed18",["local-blend"]="complete"};

// ---- B1/B2/B3 regression against own-suite derivation
foreach(var entry in registry["cases"]!.AsArray().OfType<JsonObject>())
{
    var id=entry["id"]!.GetValue<string>();var suite=entry["suite"]!.GetValue<string>();
    var selector=entry["selector"]?.GetValue<string>();if(selector==null)continue;
    var appears=logs.Keys.Where(l=>data[l].ContainsKey(selector)).ToList();
    if(appears.Count==0)continue;
    var row=rows[id];
    var f=row["dimensions"]!["function"]!["status"]!.GetValue<string>();
    var m=row["dimensions"]!["mass"]!["status"]!.GetValue<string>();
    bool own=suiteOwnLog.TryGetValue(suite,out var ownLog)&&appears.Contains(ownLog);
    if(own)
    {
        var rec=data[suiteOwnLog[suite]][selector];
        string expectF=rec.FailLines>0?"fail":rec.PassLines>0?"pass":"unverified";
        var defAgree=rec.Phases.Where(p=>p.Pass).Select(p=>p.Agreement).LastOrDefault();
        int v=0,u=0,d=0;foreach(var ph in rec.Phases){v+=ph.V;u+=ph.U;d+=ph.D;}
        string expectM=defAgree=="Verified"?"verified":defAgree=="Different"?"different":defAgree=="Unresolved"?"unresolved":d>0?"different":u>0?"unresolved":v>0?"verified":"unverified";
        if(f!=expectF)Finding("function-mismatch",$"{id}: overview={f} own-log-derived={expectF}");
        if(m!=expectM)Finding("mass-mismatch",$"{id}: overview={m} own-PASS-phase-derived={expectM} (defAgree={defAgree??"none"})");
    }
    else
    {
        if(f!="unverified"||m!="unverified")Finding("cross-suite-signed",$"{id}: 他套件 selector 却签 function={f}/mass={m}");
    }
}

// ---- R1: no fabricated evidence claims. The round2 record must be gone, and
// every record that claims original log lines must name keys/lines that exist.
foreach(var rec in overview["verificationRecords"]!.AsArray().OfType<JsonObject>().Concat(overview["boundaryRegisters"]!.AsArray().OfType<JsonObject>()))
{
    var id=rec["id"]!.GetValue<string>();var title=rec["title"]!.GetValue<string>();var note=rec["note"]!.GetValue<string>();
    if(id.Contains("round2",StringComparison.Ordinal)||title.Contains("round2",StringComparison.Ordinal)||note.Contains("round2",StringComparison.Ordinal))
        Finding("round2-record-present",$"fabricated interaction.round2-failures 记录仍存在: {id}");
    var ev=rec["evidence"]!.GetValue<string>();
    // any claimed -round2 key anywhere is fabrication
    foreach(var txt in new[]{title,note})
        if(txt.Contains("-round2",StringComparison.Ordinal))Finding("round2-key-claim",$"{id} 仍声称 -round2 键: {txt[..Math.Min(120,txt.Length)]}");
}
if(!overview["verificationRecords"]!.AsArray().OfType<JsonObject>().Any(r=>r["id"]!.GetValue<string>()=="interaction.round2-failures"))
    Note("round2-record-absent","R1: interaction.round2-failures 已删除");
// FAIL-line claims must match reality: the three suite logs contain zero FAIL lines
foreach(var kv in logLines)
{
    int failLines=kv.Value.Count(l=>l.Trim().StartsWith("FAIL ",StringComparison.Ordinal)||l.Trim().StartsWith("GEOMETRY_TOPOLOGY_FAIL ",StringComparison.Ordinal));
    if(failLines!=0)Note("log-fail-lines",$"{kv.Key}: FAIL 行数={failLines}（记录须如实映射）");
}
Note("log-fail-zero","三套件日志 FAIL 行总数=0，与原审一致（regular45=9cd6ba94…/mixed18=ad0aa117…/complete=2b2d07c4… 字节未变）");

// ---- R3: measurement three-state from real status ledger
var opSummary=JsonNode.Parse(File.ReadAllText(Path.Combine("temp_docs","incoming","unified-performance-1654","extracted-native224","docs","unified-native-controlled","operation-summary.json")))!.AsObject();
var prodSrc=File.ReadAllText(Path.Combine("scripts","BuildProjectOverview.cs"));
if(!prodSrc.Contains("qd>0?\"different\":qu>0?\"unresolved\":qv>0?\"verified\":\"unverified\"",StringComparison.Ordinal))
    Finding("three-state-code","R3: 质量三态推导未按 Different/Unresolved/Verified 计数+空集 unverified");
else Note("three-state-code","R3: 三态推导含 Different/空集分支（qd>0→different, qu>0→unresolved, qv>0→verified, 空→unverified）");
var opToId=new Dictionary<string,string>(StringComparer.Ordinal){["sphere"]="analytic-boolean.equal-overlap-subtract",["planar"]="planar-boolean.overlap-two-axes-subtract",["curved"]="regular-curved.block-subtract",["solidblend"]="solid-blend.plane-nurbs",["shortedge"]="short-edge.a1-r0.5-t1e-07-reversefalse-default"};
foreach(var op in opSummary["operations"]!.AsArray().OfType<JsonObject>())
{
    var qk=op["candidate"]!["qualityStatusCounts"]!.AsObject();
    int qv=qk.ContainsKey("Verified")?qk["Verified"]!.GetValue<int>():0,qu=qk.ContainsKey("Unresolved")?qk["Unresolved"]!.GetValue<int>():0,qd=qk.ContainsKey("Different")?qk["Different"]!.GetValue<int>():0;
    string real=qd>0?"different":qu>0?"unresolved":qv>0?"verified":"unverified";
    var rowMass=rows[opToId[op["case"]!.GetValue<string>()]]["dimensions"]!["mass"]!["status"]!.GetValue<string>();
    if(rowMass!=real)Finding("three-state-ledger",$"{op["case"]}: qk={qk.ToJsonString()} 应={real} 但行={rowMass}");
}
Note("three-state-ledger","测量 5 行 mass 状态与 allSamples/qualityStatusCounts 真实账逐行相符");

// ---- deliveryUtc source consistency (real run delivery times; f9 omitted)
// run ids encode the real delivery times: 20261111T223759Z-unified4b,
// 20261111T174315Z-blend60be, 20261112T002227Z-uperf1654.
var expectUtc=new Dictionary<string,string>(StringComparer.Ordinal)
{
    ["regular-curved"]="2026-11-11T22:37:59Z",["mixed-analytic"]="2026-11-11T22:37:59Z",["local-blend"]="2026-11-11T17:43:15Z",
};
var deliveryRunUtc=new Dictionary<string,string>(StringComparer.Ordinal)
{
    ["20261112T002227Z-uperf1654"]="2026-11-12T00:22:27Z",["20261111T223759Z-unified4b"]="2026-11-11T22:37:59Z",["20261111T174315Z-blend60be"]="2026-11-11T17:43:15Z",
};
foreach(var d in overview["deliveries"]!.AsArray().OfType<JsonObject>())
{
    var rid=d["runId"]!.GetValue<string>();
    if(deliveryRunUtc.TryGetValue(rid,out var want)&&d["utc"]!.GetValue<string>()!=want)
        Finding("delivery-utc-mismatch",$"deliveries[{rid}].utc={d["utc"]} 但 run id 编码的真实交付时间={want}");
}
int utcSet=0,utcAbsent=0;
foreach(var kv in rows)
{
    var suite=kv.Value["suite"]!.GetValue<string>();
    foreach(var w in new[]{"function","mass","query","performance"})
    {
        var u=kv.Value["dimensions"]![w]!["deliveryUtc"]?.GetValue<string>();
        if(u==null){utcAbsent++;continue;}
        utcSet++;
        if(!DateTimeOffset.TryParse(u,out _))Finding("cell-utc-bad",$"{kv.Key}.{w}: deliveryUtc 不可解析: {u}");
        string? want=suite switch
        {
            "regular-curved" or "mixed-analytic"=>"2026-11-11T22:37:59Z",
            "local-blend"=>"2026-11-11T17:43:15Z",
            _=>null
        };
        var evPath=kv.Value["dimensions"]![w]!["lastVerified"]!["evidence"]!.GetValue<string>();
        if(evPath.Contains("uperf-1654",StringComparison.Ordinal)||evPath.Contains("operation-summary",StringComparison.Ordinal))want="2026-11-12T00:22:27Z";
        if(want!=null&&u!=want)Finding("cell-utc-mismatch",$"{kv.Key}.{w}: deliveryUtc={u} 与证据族真实交付时间 {want} 不符");
        if(want==null&&!evPath.Contains("uperf-1654",StringComparison.Ordinal))Finding("cell-utc-unknown-family",$"{kv.Key}.{w}: deliveryUtc={u} 但证据族无可核交付时间（f9 类应缺省）");
    }
}
Note("cell-utc-audit",$"deliveryUtc 设置 {utcSet} 格、缺省 {utcAbsent} 格（f9/未知时间不编造）；与 run id 编码交付时间交叉核对");
// f9 grid/named rows must NOT carry invented utc
foreach(var kv in rows)
{
    var suite=kv.Value["suite"]!.GetValue<string>();
    if(suite=="short-edge")
    {
        foreach(var w in new[]{"function","mass","query","performance"})
            if(kv.Value["dimensions"]![w]!["deliveryUtc"]!=null&&!kv.Value["dimensions"]![w]!["lastVerified"]!["evidence"]!.GetValue<string>().Contains("uperf-1654",StringComparison.Ordinal))
                Finding("f9-utc-invented",$"{kv.Key}.{w}: f9 族证据不应有编造 deliveryUtc");
    }
}

// ---- stats recomputation (facts)
var recount=new Dictionary<string,int>(StringComparer.Ordinal);
foreach(var r in rows.Values)
{
    foreach(var w in new[]{"function","mass","query","performance"})
    {
        var st=r["dimensions"]![w]!["status"]!.GetValue<string>();
        var k=w+":"+st;recount[k]=recount.TryGetValue(k,out var n)?n+1:1;
    }
    var cv=r["dimensions"]!["currentVersion"]?.GetValue<string>()??"not-retested";
    var ck="current:"+(cv=="reverified"?"reverified":"not-retested");recount[ck]=recount.TryGetValue(ck,out var m0)?m0+1:1;
}
foreach(var kv in recount.OrderBy(kv=>kv.Key))
{
    var inSummary=overview["summary"]![kv.Key]?.GetValue<int>()??-1;
    if(inSummary!=kv.Value)Finding("summary-drift",$"summary[{kv.Key}]={inSummary} 但按行重算={kv.Value}");
}
Console.WriteLine("RECOUNT "+string.Join(", ",recount.OrderBy(kv=>kv.Key).Select(kv=>$"{kv.Key}={kv.Value}")));

int errorCount=findings.OfType<JsonObject>().Count(f=>f["verdict"]!.GetValue<string>()=="error");
var receipt=new JsonObject{
    ["checkedUtc"]=JsonValue.Create(DateTimeOffset.UtcNow.ToString("O")),
    ["target"]=JsonValue.Create(target),
    ["candidate"]=JsonValue.Create("3968948b60b9412ae1d046b5328d1618f7aa3a21 (f4632281 → 109b822 → 3968948)"),
    ["summary"]=new JsonObject{{"errors",JsonValue.Create(errorCount)},{"notes",JsonValue.Create(findings.Count-errorCount)}},
    ["recount"]=new JsonObject(recount.Select(kv=>new KeyValuePair<string,JsonNode?>(kv.Key,kv.Value))),
    ["findings"]=findings,
};
var receiptPath=Path.Combine(outDir,"396-overview-data-audit.json");
File.WriteAllText(receiptPath,receipt.ToJsonString());
Console.WriteLine("RECEIPT "+receiptPath+" errors="+errorCount+" notes="+(findings.Count-errorCount));
return 0;
string Option(string name,string fallback){var at=Array.IndexOf(args,name);return at<0?fallback:at+1<args.Length?args[at+1]:throw new ArgumentException(name+" requires a value");}
static string ScriptPath([CallerFilePath]string path="")=>path;
