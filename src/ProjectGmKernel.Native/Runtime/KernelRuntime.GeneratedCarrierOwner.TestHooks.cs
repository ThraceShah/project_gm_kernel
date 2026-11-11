#if KERNEL_TEST_HOOKS
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Generated;

namespace ProjectGmKernel.Native.Runtime;

internal static unsafe partial class KernelRuntime
{
    internal enum GeneratedOwnerControl:byte
    { None,Occurrence,Witness,Trim,Sense,Alias,Side,RecycleTarget,RecycleSupport,RecycleFin,RollbackTarget,FailedCommand }
    internal struct GeneratedOwnerFixtureResult
    {
        internal GeneratedOwnerPreview Initial,Result;
        internal BufferOffset Stage;
        internal int LocatorError;
        internal bool Handled,ReusedSlot,TargetRemovedAfterRollback;
        internal EntityGeneration OldGeneration,NewGeneration;
    }
    internal static bool TestGeneratedOwnerCommandCurrent(CommandLifetimeId command)
        =>command!=0&&Dispatcher.OwnerCommand==command;

    internal static int TestGeneratedOwnerFixture(BodyTag body,SurfTag cutting,GeneratedOwnerControl control,out GeneratedOwnerFixtureResult result)
    {
        var command=new GeneratedOwnerFixtureCommand{Body=body,Cutting=cutting,Control=control};
        var error=Dispatch(ApiId.GeneratedStub,ConcurrencyKind.Exclusive,AccessKind.GlobalWrite,ref command,body);
        result=command.Result;
        if(control==GeneratedOwnerControl.FailedCommand)
        {
            result.TargetRemovedAfterRollback=GetCurveSlotByTag(result.Initial.Target)<0;
            result.Result=result.Initial;
            // Only the scalar lifetime gate can be queried after dispatch:
            // the borrowed descriptor itself cannot escape Run's stack.
            result.Result.Input=TestGeneratedOwnerCommandCurrent(result.Initial.Command)
                ?GeneratedOwnerInputState.LiveInputVerified:GeneratedOwnerInputState.CommandExpired;
        }
        return error;
    }
    private struct GeneratedOwnerFixtureCommand:IKernelCommand
    {
        internal BodyTag Body;
        internal SurfTag Cutting;
        internal GeneratedOwnerControl Control;
        internal GeneratedOwnerFixtureResult Result;
        public int Execute()
        {
            var session=State.Session;var release=EnsureCommandScratch();
            try{return Run();}
            finally{if(release)ReleaseCommandScratch(session);}
        }
        private int Run()
        {
            Span<BodyTag> bodies=stackalloc BodyTag[1]{Body};Span<KernelVector3> points=stackalloc KernelVector3[32];
            Span<VertexSlot> vertices=stackalloc VertexSlot[32];Span<ModelingEdge> edges=stackalloc ModelingEdge[32];
            Span<EdgeSlot> originals=stackalloc EdgeSlot[32];Span<ModelingCoedge> coedges=stackalloc ModelingCoedge[64];
            Span<ModelingLoop> loops=stackalloc ModelingLoop[16];Span<ModelingFace> faces=stackalloc ModelingFace[16];
            Span<FaceSlot> sources=stackalloc FaceSlot[16];Span<BufferOffset> owners=stackalloc BufferOffset[16],offsets=stackalloc BufferOffset[2];
            Result.Stage=1;var error=ReadRegularBoundaries(bodies,points,vertices,edges,originals,coedges,loops,faces,sources,owners,offsets,
                out _,out var ne,out var nc,out var nl,out var nf);if(error!=0)return error;
            var input=new RegularBoundaryView(edges[..ne],coedges[..nc],loops[..nl],faces[..nf]);
            Span<RegularBoundaryRoot> roots=stackalloc RegularBoundaryRoot[32];var count=0;
            Result.Stage=2;for(var face=0;face<nf&&count==0;face++)
            {error=RegularBoundarySurfaceRoots(input,face,Cutting,roots,ref count);if(error!=0)return error;}
            if(count==0||roots[0].Certified!=ExplicitPlaneCertificate)return ParasolidConstants.PK_ERROR_bad_parameter;
            var root=roots[0];var currentRoot=root;
            Result.Stage=3;if(!TryGeneratedOwnerUse(input,sources[..nf],root,out var use))return ParasolidConstants.PK_ERROR_bad_loop;
            var undoBoundary=State.Session->UndoEntryCount;
            Span<SheetCutCurve> cuts=stackalloc SheetCutCurve[4];
            Result.Stage=4;error=PrepareRegularSupportCuts(root.ContactSurface,Cutting,cuts,out var n,out _);if(error!=0)return error;
            if(n!=1)return ParasolidConstants.PK_ERROR_bad_parameter;var cut=cuts[0];
            // Exercise the real locator entrance with current boundary/use
            // data. Its old geometric result is recorded independently.
            Result.Stage=5;error=LocateCertifiedCut(cut,root,out _,out _,out var handled,input,sources[..nf]);
            Result.LocatorError=error;Result.Handled=handled;if(error!=0||!handled)return error!=0?error:ParasolidConstants.PK_ERROR_bad_parameter;
            Result.Stage=6;
            var radius=new IntervalNumber(-root.Root.SpatialError,root.Root.SpatialError);
            Span<IntervalNumber> witness=stackalloc IntervalNumber[3]{root.Root.Point.X+radius,root.Root.Point.Y+radius,root.Root.Point.Z+radius};
            var owner=new GeneratedCarrierOwner(root,cut,use,default,-1,default,-1,witness,false,default);
            Result.Stage=7;var selection=OwnerUseSelection.From(use,root);Result.Initial=ValidateGeneratedOwner(owner,root,selection);
            if(Result.Initial.Input!=GeneratedOwnerInputState.LiveInputVerified)return ParasolidConstants.PK_ERROR_bad_parameter;
            switch(Control)
            {
                case GeneratedOwnerControl.Occurrence:currentRoot.InputCoedge++;break;
                case GeneratedOwnerControl.Witness:currentRoot.Witness++;break;
                case GeneratedOwnerControl.Trim:selection=new(use.First,Math.BitDecrement(use.Last),selection.Sense,true,true,selection.Side,selection.Native);break;
                case GeneratedOwnerControl.Sense:selection=new(use.First,use.Last,-selection.Sense,true,true,selection.Side,selection.Native);break;
                case GeneratedOwnerControl.Alias:selection=new(use.First,use.Last,selection.Sense,true,true,selection.Side,Math.BitIncrement(selection.Native));break;
                case GeneratedOwnerControl.Side:selection=new(use.First,use.Last,selection.Sense,true,true,OwnerParameterSide.Left,selection.Native);break;
                case GeneratedOwnerControl.RecycleTarget:
                    var curveSlot=GetCurveSlotByTag(cut.Curve);var line=new PK_LINE_sf_s();error=LineAsk(cut.Curve,&line);if(error!=0)return error;
                    Result.OldGeneration=Curves[curveSlot].Header.Generation;
                    FinalReleaseEntity(PoolKind.Curve,curveSlot,cut.Curve,knownAlive:true);
                    CurveTag replacement;error=LineCreate(&line,&replacement);if(error!=0)return error;
                    var replacementSlot=GetCurveSlotByTag(replacement);Result.ReusedSlot=replacementSlot==curveSlot;
                    Result.NewGeneration=Curves[replacementSlot].Header.Generation;break;
                case GeneratedOwnerControl.RecycleSupport:
                    var surfaceSlot=GetSurfaceSlotByTag(Cutting);var plane=new PK_PLANE_sf_s();error=PlaneAsk(Cutting,&plane);if(error!=0)return error;
                    Result.OldGeneration=Surfaces[surfaceSlot].Header.Generation;
                    FinalReleaseEntity(PoolKind.Surface,surfaceSlot,Cutting,knownAlive:true);
                    SurfTag replacementSurface;error=PlaneCreate(&plane,&replacementSurface);if(error!=0)return error;
                    var replacementSurfaceSlot=GetSurfaceSlotByTag(replacementSurface);Result.ReusedSlot=replacementSurfaceSlot==surfaceSlot;
                    Result.NewGeneration=Surfaces[replacementSurfaceSlot].Header.Generation;break;
                case GeneratedOwnerControl.RecycleFin:
                    Result.OldGeneration=Fins[use.SourceFin].Header.Generation;
                    FinalReleaseEntity(PoolKind.Fin,use.SourceFin,Fins[use.SourceFin].Header.Tag,knownAlive:true);
                    if(!Fins.TryAllocate(out var replacementFin))return ParasolidConstants.PK_ERROR_memory_full;
                    Result.ReusedSlot=replacementFin==use.SourceFin;Result.NewGeneration=Fins[replacementFin].Header.Generation;break;
                case GeneratedOwnerControl.RollbackTarget:
                    // The real command undo engine replays the newly created
                    // target, while the test keeps the scoped borrow on stack.
                    UndoCommandEffects(State.Session,undoBoundary);State.Session->DiscardUndoFrom(undoBoundary);
                    Result.TargetRemovedAfterRollback=GetCurveSlotByTag(cut.Curve)<0;break;
                case GeneratedOwnerControl.FailedCommand:
                    return ParasolidConstants.PK_ERROR_cant_do_intersect; // dispatcher performs the actual command rollback
            }
            Result.Result=ValidateGeneratedOwner(owner,currentRoot,selection);
            return 0;
        }
    }
}
#endif
