#!/usr/bin/env dotnet run
#:property TargetFramework=net10.0
// BCL-only audit of existing raw evidence, not a geometry or qualification oracle.
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
var here=Path.GetDirectoryName(Here())!;
var root=Path.GetFullPath("../../../..",here);
var data=Path.Combine(root,"temp_docs/operation-capture-bd7-review/full-data");
var result=new JsonArray();
foreach(var file in Directory.EnumerateFiles(Path.Combine(data,"runs"),"manifest.json",SearchOption.AllDirectories).Order())
{
    var runRoot=Path.GetDirectoryName(file)!;var manifest=Read(file);var runId=manifest["run"]!["id"]!.GetValue<string>();
    var cases=new JsonArray();
    foreach(var c in manifest["cases"]!.AsArray().Where(c=>c!["execution"]?["attempted"]?.GetValue<bool>()==true))
    {
        var caseId=c!["id"]!.GetValue<string>();var samples=new JsonArray();
        foreach(var execution in Directory.EnumerateFiles(Path.Combine(runRoot,"cases",caseId),"execution.json",SearchOption.AllDirectories).Order())
        {
            var sampleDir=Path.GetDirectoryName(execution)!;var e=Read(execution);var captureFile=Path.Combine(sampleDir,"capture.json");var cap=File.Exists(captureFile)?Read(captureFile):null;
            var row=new JsonObject{["sampleId"]=Path.GetFileName(sampleDir),["executionSha256"]=Hash(execution),["exitCode"]=e["exitCode"]?.DeepClone(),["timedOut"]=e["timedOut"]?.DeepClone(),["processElapsedMs"]=e["processElapsedMs"]?.DeepClone(),["logSha256"]=Hash(Path.Combine(sampleDir,"oracle.log")),["logHashMatchesExecution"]=Hash(Path.Combine(sampleDir,"oracle.log"))==e["logSha256"]!.GetValue<string>(),["sourceHashes"]=e["sourceHashes"]!.DeepClone(),["captureExists"]=cap!=null};
            if(cap!=null)
            {
                row["captureSha256"]=Hash(captureFile);row["checkCount"]=cap["checks"]!.AsArray().Count;row["captureErrorCount"]=cap["captureErrors"]!.AsArray().Count;row["checkVersion"]=cap["checkVersion"]?.DeepClone();row["checkDefinition"]=cap["checkDefinition"]!.DeepClone();
                var sums=new JsonObject();foreach(var side in new[]{"gm","pk"})sums[side]=cap["timings"]!.AsArray().Where(t=>t!["kernel"]!.GetValue<string>()==side).Sum(t=>t!["ms"]!.GetValue<double>());row["rawApiSums"]=sums;
            }
            samples.Add(row);
        }
        var operations=new JsonArray();
        foreach(var op in c["operations"]!.AsArray())
        {
            var row=new JsonObject();foreach(var key in new[]{"operationId","ordinal","stepRef","sampleId","api","status","primaryStatus","returns","timing","inputProvenance","inputHashes","outputHashes","entityReferences","options","parameterHash"})row[key]=op![key]?.DeepClone();
            row["primaryCount"]=op!["primaryChecks"]!.AsArray().Count;
            row["allCheckOwnersMatch"]=new[]{"primaryChecks","auxiliaryChecks","representationContracts"}.All(cat=>op[cat]!.AsArray().All(ch=>ch!["owner"]!.GetValue<string>()==op["operationId"]!.GetValue<string>()));
            row["parameterHashMatchesSnapshot"]=Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(op["options"]!.ToJsonString())))==op["parameterHash"]!.GetValue<string>();operations.Add(row);
        }
        var caseRow=new JsonObject();foreach(var key in new[]{"id","status","scenarioStatus","legacyExitCode","scenarioWallElapsedMs","scenarioCapturedApiMs","samples","performance","execution"})caseRow[key]=c[key]?.DeepClone();caseRow["operations"]=operations;caseRow["rawSamples"]=samples;cases.Add(caseRow);
    }
    result.Add(new JsonObject{["runId"]=runId,["manifestSha256"]=Hash(file),["runCommit"]=manifest["run"]!["commit"]!.DeepClone(),["provenance"]=manifest["run"]!["provenance"]!.DeepClone(),["cases"]=cases});
}
Console.WriteLine(result.ToJsonString(new System.Text.Json.JsonSerializerOptions{WriteIndented=true}));
static JsonNode Read(string p)=>JsonNode.Parse(File.ReadAllText(p))!;
static string Hash(string p)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(p)));
static string Here([CallerFilePath]string p="")=>p;
