#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property AllowUnsafeBlocks=true
using ProjectGmKernel.Native.Runtime;
using ProjectGmKernel.Native.Generated;
using System.Runtime.CompilerServices;
using C=ProjectGmKernel.Native.Runtime.KernelRuntime.GeneratedOwnerControl;
using S=ProjectGmKernel.Native.Runtime.KernelRuntime.GeneratedOwnerInputState;

unsafe
{
    var schema=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(ScriptPath())!,"../third_party/parasolid/schema"));
    Environment.SetEnvironmentVariable("P_SCHEMA",schema);
    foreach(var control in Enum.GetValues<C>())
    {
        var start=new PK_SESSION_start_o_s{o_t_version=1};Check(KernelRuntime.SessionStart(&start),"session start");
        try
        {
            var basis=new PK_AXIS2_sf_s();basis.axis.coord[2]=basis.ref_direction.coord[0]=1;
            int body;Check(KernelRuntime.BodyCreateSolidBlock(4,4,4,&basis,&body),"block");
            var definition=new PK_PLANE_sf_s();
            definition.basis_set.axis.coord[0]=definition.basis_set.ref_direction.coord[1]=1;
            int cutting;Check(KernelRuntime.PlaneCreate(&definition,&cutting),"cutting plane");
            var registrations=0;var entry=default(KernelRuntime.GeneratedOwnerPreview);
            KernelRuntime.TraceGeneratedOwnerPreview=value=>{registrations++;entry=value;};
            var error=KernelRuntime.TestGeneratedOwnerFixture(body,cutting,control,out var result);
            Console.WriteLine($"FIXTURE_ENTRY control={control} error={error} stage={result.Stage} initial={result.Initial.Input} entry={entry.Input} registrations={registrations}");
            Require(error==(control==C.FailedCommand?ParasolidConstants.PK_ERROR_cant_do_intersect:0),"current fixture "+control+" error="+error);
            var expected=control switch
            {C.None=>S.LiveInputVerified,C.Occurrence or C.Witness=>S.OccurrenceMismatch,C.Trim or C.Sense=>S.FiniteUseMismatch,
                C.Alias or C.Side=>S.NativeAliasMismatch,C.RecycleTarget or C.RollbackTarget=>S.CarrierExpired,
                C.RecycleSupport=>S.SupportExpired,C.RecycleFin=>S.OwnerExpired,C.FailedCommand=>S.CommandExpired,_=>throw new Exception("control")};
            Require(result.Initial.Input==S.LiveInputVerified,"initial live identity");
            Require(registrations==1&&entry.Input==S.LiveInputVerified&&entry.Command==result.Initial.Command,"actual NativeCutLocator preview entrance");
            Require(result.Initial.Capability==KernelRuntime.GeneratedOwnerCapability.GeneratedPayloadUnbound&&!result.Initial.GeneratedReady,"generated remains unbound");
            Require(result.Result.Input==expected,"rejection layer "+control+" actual="+result.Result.Input);
            Require(!KernelRuntime.TestGeneratedOwnerCommandCurrent(result.Initial.Command),"command borrow expired on dispatch completion");
            if(control is C.RecycleTarget or C.RecycleSupport or C.RecycleFin)
                Require(result.ReusedSlot&&result.NewGeneration>result.OldGeneration,"actual allocator slot reuse and generation advance");
            if(control is C.RollbackTarget or C.FailedCommand)Require(result.TargetRemovedAfterRollback,"real undo removed the target before a stale borrow could inspect it");
            Console.WriteLine($"LIVE_PREVIEW control={control} initial={result.Initial.Input} result={result.Result.Input} capability={result.Initial.Capability} generated_ready={result.Initial.GeneratedReady} command={result.Initial.Command} expired_after_dispatch=True source={result.Initial.Source}/{result.Initial.SourceGeneration} target={result.Initial.Target}/{result.Initial.TargetGeneration} face={result.Initial.Face} edge={result.Initial.Edge} fin={result.Initial.Fin} input_edge={result.Initial.InputEdge} input_coedge={result.Initial.InputCoedge} witness={result.Initial.Witness} cert={result.Initial.Certificate} use=[{result.Initial.First:R},{result.Initial.Last:R}] sense={result.Initial.Sense} side={result.Initial.ParameterSide} full7={result.Initial.CurrentSourceFull7} locator_error={result.LocatorError} handled={result.Handled} slot_reused={result.ReusedSlot} old_gen={result.OldGeneration} new_gen={result.NewGeneration}");
        }
        finally{KernelRuntime.TraceGeneratedOwnerPreview=null;Check(KernelRuntime.SessionStop(),"session stop");}
    }
    Console.WriteLine("LIVE_PREVIEW_COMPLETE controls=12 source=CurrentExplicitPlaneRoot full7=False generated_payload=Unbound no_frozen_input=True no_PK_or_Boolean=True");
}
static void Check(int error,string stage){if(error!=0)throw new Exception(stage+" error="+error);}
static void Require(bool value,string stage){if(!value)throw new Exception(stage);}
static string ScriptPath([CallerFilePath]string path="")=>path;
