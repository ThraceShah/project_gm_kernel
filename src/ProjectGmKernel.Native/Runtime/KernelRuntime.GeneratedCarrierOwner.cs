using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;

namespace ProjectGmKernel.Native.Runtime;

internal static unsafe partial class KernelRuntime
{
    internal enum GeneratedOwnerInputState:byte
    { Unavailable,CommandExpired,CarrierExpired,SupportExpired,OwnerExpired,OccurrenceMismatch,FiniteUseMismatch,
        NativeAliasMismatch,SourceWitnessUnavailable,ProgramUnavailable,ProgramChanged,GeometryChanged,LiveInputVerified }
    internal enum GeneratedOwnerCapability:byte { Unavailable,GeneratedPayloadUnbound }
    internal enum OwnerParameterSide:byte { Interior,Left,Right }
    internal struct GeneratedOwnerPreview
    {
        internal GeneratedOwnerInputState Input;
        internal GeneratedOwnerCapability Capability;
        internal CommandLifetimeId Command;
        internal CurveTag Source,Target;
        internal EntityGeneration SourceGeneration,TargetGeneration;
        internal FaceSlot Face;
        internal EdgeSlot Edge;
        internal FinSlot Fin;
        internal BufferOffset InputEdge,InputCoedge;
        internal BoundaryRootWitnessId Witness;
        internal byte Certificate;
        internal double First,Last;
        internal KernelSense Sense;
        internal OwnerParameterSide ParameterSide;
        internal bool CurrentSourceFull7;
        internal bool GeneratedReady=>false;
    }
    [ThreadStatic] internal static Action<GeneratedOwnerPreview>? TraceGeneratedOwnerPreview;
    private readonly struct OwnerSupportIdentity(SurfTag tag,SurfaceSlot slot,EntityGeneration generation)
    {
        internal readonly SurfTag Tag=tag;
        internal readonly SurfaceSlot Slot=slot;
        internal readonly EntityGeneration Generation=generation;
    }

    // These spans are borrowed only while the command and geometry revision
    // remain current. No generated tag, program block or reusable handle exists.
    private readonly ref struct GeneratedCarrierOwner
    {
        internal readonly CommandLifetimeId Command;
        internal readonly long GeometryEpoch;
        internal readonly RegularBoundaryRoot Root;
        internal readonly SheetCutCurve Cut;
        internal readonly FiniteBoundaryUse Use;
        internal readonly LoopSlot Loop;
        internal readonly EntityGeneration LoopGeneration,TargetGeneration,CuttingGeneration;
        internal readonly CurveSlot SourceSlot,TargetSlot;
        internal readonly SurfaceSlot ContactSlot,CuttingSlot;
        internal readonly SupportChartCertificate ContactCertificate,CuttingCertificate;
        internal readonly NestedBlendProgram SourceProgram,TargetProgram;
        internal readonly BlendSpineIndex SourceSpine,TargetSpine;
        internal readonly ReadOnlySpan<IntervalNumber> SourceWitness;
        internal readonly ReadOnlySpan<OwnerSupportIdentity> Supports;
        internal readonly bool Full7;
        internal readonly ParametricSpineCurve SourceExplicit,TargetExplicit;
        internal readonly bool SourceIsExplicit,TargetIsExplicit;

        internal GeneratedCarrierOwner(in RegularBoundaryRoot root,in SheetCutCurve cut,in FiniteBoundaryUse use,
            in NestedBlendProgram sourceProgram,BlendSpineIndex sourceSpine,in NestedBlendProgram targetProgram,
            BlendSpineIndex targetSpine,ReadOnlySpan<IntervalNumber> witness,bool full7,ReadOnlySpan<OwnerSupportIdentity> supports)
        {
            Command=Dispatcher.OwnerCommand;GeometryEpoch=GeometryEvaluationCache.ModelGeometryEpoch;
            Root=root;Cut=cut;Use=use;Loop=Fins[use.SourceFin].Loop;LoopGeneration=Loops[Loop].Header.Generation;
            SourceSlot=GetCurveSlotByTag(root.Curve);TargetSlot=GetCurveSlotByTag(cut.Curve);
            ContactSlot=GetSurfaceSlotByTag(root.ContactSurface);CuttingSlot=GetSurfaceSlotByTag(root.CuttingSurface);
            TargetGeneration=Curves[TargetSlot].Header.Generation;CuttingGeneration=Surfaces[CuttingSlot].Header.Generation;
            TryCertifySupportChart(root.ContactSurface,root.ContactSurface,out ContactCertificate);
            TryCertifySupportChart(root.CuttingSurface,root.CuttingSurface,out CuttingCertificate);
            SourceProgram=sourceProgram;TargetProgram=targetProgram;SourceSpine=sourceSpine;TargetSpine=targetSpine;
            SourceWitness=witness;Full7=full7;Supports=supports;
            SourceIsExplicit=TryReadExplicitSpineCurve(Curves[SourceSlot],out SourceExplicit);
            TargetIsExplicit=TryReadExplicitSpineCurve(Curves[TargetSlot],out TargetExplicit);
        }
    }

    private readonly struct OwnerUseSelection(double first,double last,KernelSense sense,bool includeFirst,bool includeLast,
        OwnerParameterSide side,double native)
    {
        internal readonly double First=first,Last=last,Native=native;
        internal readonly KernelSense Sense=sense;
        internal readonly bool IncludeFirst=includeFirst,IncludeLast=includeLast;
        internal readonly OwnerParameterSide Side=side;
        internal static OwnerUseSelection From(in FiniteBoundaryUse use,in RegularBoundaryRoot root)
            =>new(use.First,use.Last,use.Forward!=0?1:-1,true,true,root.Root.NativeEnd switch
                {FiniteNativeEnd.First=>OwnerParameterSide.Right,FiniteNativeEnd.Last=>OwnerParameterSide.Left,_=>OwnerParameterSide.Interior},root.Root.Parameter);
    }

    private static GeneratedOwnerPreview ValidateGeneratedOwner(scoped in GeneratedCarrierOwner owner,
        in RegularBoundaryRoot root,in OwnerUseSelection selection)
    {
        var result=new GeneratedOwnerPreview{Command=owner.Command,Source=owner.Root.Curve,Target=owner.Cut.Curve,
            SourceGeneration=owner.Use.Generation,TargetGeneration=owner.TargetGeneration,Face=owner.Use.Source,Edge=owner.Use.SourceEdge,
            Fin=owner.Use.SourceFin,InputEdge=owner.Root.InputEdge,InputCoedge=owner.Root.InputCoedge,Witness=owner.Root.Witness,
            Certificate=owner.Root.Certified,First=selection.First,Last=selection.Last,Sense=selection.Sense,ParameterSide=selection.Side};
        result.Input=ValidateGeneratedOwnerInput(owner,root,selection);
        if(result.Input==GeneratedOwnerInputState.LiveInputVerified)
        {
            result.Capability=GeneratedOwnerCapability.GeneratedPayloadUnbound;
            result.CurrentSourceFull7=owner.Full7;
        }
        return result;
    }

    private static GeneratedOwnerInputState ValidateGeneratedOwnerInput(scoped in GeneratedCarrierOwner owner,
        in RegularBoundaryRoot root,in OwnerUseSelection selection)
    {
        // Lifetime and live pools precede every dereference of borrowed programs.
        if(owner.Command==0||Dispatcher.OwnerCommand!=owner.Command||!IsSessionStarted)return GeneratedOwnerInputState.CommandExpired;
        var use=owner.Use;
        if(GetCurveSlotByTag(owner.Root.Curve)!=owner.SourceSlot||GetCurveSlotByTag(owner.Cut.Curve)!=owner.TargetSlot
            ||!Curves.IsAlive(owner.SourceSlot)||!Curves.IsAlive(owner.TargetSlot)
            ||Curves[owner.SourceSlot].Header.Generation!=use.Generation||Curves[owner.TargetSlot].Header.Generation!=owner.TargetGeneration)
            return GeneratedOwnerInputState.CarrierExpired;
        if(GetSurfaceSlotByTag(owner.Root.ContactSurface)!=owner.ContactSlot||GetSurfaceSlotByTag(owner.Root.CuttingSurface)!=owner.CuttingSlot
            ||!owner.ContactCertificate.Current||!owner.CuttingCertificate.Current
            ||Surfaces[owner.ContactSlot].Header.Generation!=use.SurfaceGeneration
            ||Surfaces[owner.CuttingSlot].Header.Generation!=owner.CuttingGeneration)return GeneratedOwnerInputState.SupportExpired;
        foreach(var dependency in owner.Supports)
            if(GetSurfaceSlotByTag(dependency.Tag)!=dependency.Slot||!Surfaces.IsAlive(dependency.Slot)
                ||Surfaces[dependency.Slot].Header.Generation!=dependency.Generation)return GeneratedOwnerInputState.SupportExpired;
        if(!Faces.IsAlive(use.Source)||!Edges.IsAlive(use.SourceEdge)||!Fins.IsAlive(use.SourceFin)||!Loops.IsAlive(owner.Loop)
            ||Faces[use.Source].Header.Generation!=use.SourceFaceGeneration||Edges[use.SourceEdge].Header.Generation!=use.SourceEdgeGeneration
            ||Fins[use.SourceFin].Header.Generation!=use.SourceFinGeneration||Loops[owner.Loop].Header.Generation!=owner.LoopGeneration)
            return GeneratedOwnerInputState.OwnerExpired;
        var fin=Fins[use.SourceFin];var edge=Edges[use.SourceEdge];
        if(fin.Edge!=use.SourceEdge||fin.Loop!=owner.Loop||Loops[owner.Loop].Face!=use.Source
            ||Faces[use.Source].SurfTag!=use.Surface||edge.CurveTag!=use.Carrier||!SameOwnerRoot(owner.Root,root))
            return GeneratedOwnerInputState.OccurrenceMismatch;
        var reversed=LocalSenseSign(use.FaceSense)*LocalSenseSign(use.SurfaceSense)<0;
        if((fin.Sense=='+')!=((use.Forward!=0)!=reversed)||Curves[owner.SourceSlot].Sense!=use.CurveSense
            ||Surfaces[owner.ContactSlot].Sense!=use.SurfaceSense||NormalizeLocalSense(Faces[use.Source].Orientation)!=use.FaceSense
            ||!TryProfileEdgeRange(edge,out var first,out var last)||first!=use.First||last!=use.Last
            ||selection.First!=use.First||selection.Last!=use.Last||!(selection.First<selection.Last)
            ||selection.Sense!=(use.Forward!=0?1:-1)||!selection.IncludeFirst||!selection.IncludeLast)
            return GeneratedOwnerInputState.FiniteUseMismatch;
        var expected=OwnerUseSelection.From(use,root);
        if(selection.Native!=expected.Native||selection.Side!=expected.Side)return GeneratedOwnerInputState.NativeAliasMismatch;
        if(root.Root.Lower<use.First||root.Root.Upper>use.Last||root.Root.Lower>root.Root.Upper
            ||root.Root.Parameter<root.Root.Lower||root.Root.Parameter>root.Root.Upper||root.Witness==0||root.Certified==0)
            return GeneratedOwnerInputState.SourceWitnessUnavailable;
        // Rollback can restore the same slots/generations and free a block.
        // Never inspect the spans after that revision has changed.
        if(owner.GeometryEpoch!=GeometryEvaluationCache.ModelGeometryEpoch)return GeneratedOwnerInputState.GeometryChanged;
        if(owner.SourceWitness.Length!=(owner.Full7?7:3))return GeneratedOwnerInputState.SourceWitnessUnavailable;
        foreach(var component in owner.SourceWitness)if(!component.Finite)return GeneratedOwnerInputState.SourceWitnessUnavailable;
        if(!owner.SourceIsExplicit&&(uint)owner.SourceSpine>=(uint)owner.SourceProgram.Spines.Length
            ||!owner.TargetIsExplicit&&(uint)owner.TargetSpine>=(uint)owner.TargetProgram.Spines.Length)return GeneratedOwnerInputState.ProgramUnavailable;
        // The current compiler has no generated-node storage path. Preserve
        // that refusal and never relabel an OriginalChart as a live provider.
        if(owner.SourceProgram.HasGeneratedMaps||owner.TargetProgram.HasGeneratedMaps)return GeneratedOwnerInputState.ProgramUnavailable;
        var checkpoint=CommandScratch.ThreadArenaOffset;
        try
        {
            if(owner.SourceIsExplicit)
            {
                if(!TryReadExplicitSpineCurve(Curves[owner.SourceSlot],out var source)||!SameOwnerExplicit(source,owner.SourceExplicit))return GeneratedOwnerInputState.ProgramChanged;
            }
            else
            {
                var compiler=new NestedProgramCompiler();
                if(!compiler.Ready||compiler.Spine(root.Curve,out var sourceSpine)!=AlgorithmStatus.Success)return GeneratedOwnerInputState.ProgramUnavailable;
                if(sourceSpine!=owner.SourceSpine||!SameBlendSupportProgram(compiler.View,owner.SourceProgram))return GeneratedOwnerInputState.ProgramChanged;
            }
            CommandScratch.ThreadArenaOffset=checkpoint;
            if(owner.TargetIsExplicit)
            {
                if(!TryReadExplicitSpineCurve(Curves[owner.TargetSlot],out var target)||!SameOwnerExplicit(target,owner.TargetExplicit))return GeneratedOwnerInputState.ProgramChanged;
            }
            else
            {
                var compiler=new NestedProgramCompiler();
                if(!compiler.Ready||compiler.Spine(owner.Cut.Curve,out var targetSpine)!=AlgorithmStatus.Success)return GeneratedOwnerInputState.ProgramUnavailable;
                if(targetSpine!=owner.TargetSpine||!SameBlendSupportProgram(compiler.View,owner.TargetProgram))return GeneratedOwnerInputState.ProgramChanged;
            }
        }
        finally{CommandScratch.ThreadArenaOffset=checkpoint;}
        return GeneratedOwnerInputState.LiveInputVerified;
    }

    private static bool SameOwnerExplicit(in ParametricSpineCurve a,in ParametricSpineCurve b)
        =>a.Kind==b.Kind&&ExactVector(a.Origin,b.Origin)&&ExactVector(a.First,b.First)&&ExactVector(a.Second,b.Second);

    private static bool SameOwnerRoot(in RegularBoundaryRoot a,in RegularBoundaryRoot b)
        =>a.Curve==b.Curve&&a.InputEdge==b.InputEdge&&a.InputCoedge==b.InputCoedge&&a.Witness==b.Witness&&a.Certified==b.Certified
            &&a.ContactSurface==b.ContactSurface&&a.CuttingSurface==b.CuttingSurface&&a.ContactSupport==b.ContactSupport&&a.TangentSupport==b.TangentSupport
            &&a.Root.Parameter==b.Root.Parameter&&a.Root.Lower==b.Root.Lower&&a.Root.Upper==b.Root.Upper&&a.Root.Kind==b.Root.Kind
            &&a.Root.Vertex==b.Root.Vertex&&a.Root.NativeEnd==b.Root.NativeEnd&&a.Root.SpatialError==b.Root.SpatialError
            &&ExactVector(a.Root.Point,b.Root.Point)&&a.BlendStation.Lower==b.BlendStation.Lower&&a.BlendStation.Upper==b.BlendStation.Upper
            &&a.Root.TransverseStationary==b.Root.TransverseStationary&&a.ExactPositionAxes==b.ExactPositionAxes;

    private static bool TryGeneratedOwnerUse(in RegularBoundaryView input,ReadOnlySpan<FaceSlot> sources,
        in RegularBoundaryRoot root,out FiniteBoundaryUse use)
    {
        use=default;
        if((uint)root.InputCoedge>=(uint)input.Coedges.Length||(uint)root.InputEdge>=(uint)input.Edges.Length
            ||input.Coedges[root.InputCoedge].Edge!=root.InputEdge||input.Edges[root.InputEdge].Curve!=root.Curve)return false;
        for(var f=0;f<input.Faces.Length;f++)
        {
            var face=input.Faces[f];if(face.Surface!=root.ContactSurface||(uint)f>=(uint)sources.Length||!Faces.IsAlive(sources[f]))continue;
            var live=Faces[sources[f]];var liveLoop=live.FirstLoop;
            for(var l=0;l<face.LoopCount;l++)
            {
                // ReadRegularBoundaries skips vertex loops, preserving all
                // remaining loop/coedge positions. Do the same live walk.
                while(liveLoop>=0&&Loops.IsAlive(liveLoop)&&RegularVertexLoop(liveLoop,out _))liveLoop=Loops[liveLoop].NextInFace;
                if(liveLoop<0||!Loops.IsAlive(liveLoop))return false;
                var loop=input.Loops[face.FirstLoop+l];var record=Loops[liveLoop];
                if(root.InputCoedge>=loop.FirstCoedge&&root.InputCoedge<loop.FirstCoedge+loop.CoedgeCount)
                {
                    if(record.Face!=sources[f]||record.FinCount!=loop.CoedgeCount)return false;
                    var fin=record.FirstFin;
                    for(var k=loop.FirstCoedge;k<root.InputCoedge;k++)
                    {if(!Fins.IsAlive(fin))return false;fin=Fins[fin].NextInLoop;}
                    if(!Fins.IsAlive(fin)||!Edges.IsAlive(Fins[fin].Edge)||Edges[Fins[fin].Edge].CurveTag!=root.Curve)return false;
                    var forward=input.Coedges[root.InputCoedge].Forward;
                    // Input coedges use raw fin sense; the arrangement use is
                    // oriented with the face and support normal relation.
                    if(LocalSenseSign(face.Sense)*LocalSenseSign(Surfaces[GetSurfaceSlotByTag(face.Surface)].Sense)<0)forward^=1;
                    use=FiniteBoundaryUse.Create(face.Surface,input.Edges[root.InputEdge],root.InputEdge,forward,sources[f],Fins[fin].Edge,fin,face.Sense);
                    return true;
                }
                liveLoop=record.NextInFace;
            }
        }
        return false;
    }

    private static void PreviewGeneratedCarrierOwner(in SheetCutCurve cut,in RegularBoundaryRoot root,in RegularBoundaryView input,
        ReadOnlySpan<FaceSlot> sources,in NestedBlendProgram sourceProgram,BlendSpineIndex sourceSpine,
        in NestedBlendProgram targetProgram,BlendSpineIndex targetSpine,ReadOnlySpan<IntervalNumber> witness)
    {
        if(TraceGeneratedOwnerPreview==null)return;
        if(!TryGeneratedOwnerUse(input,sources,root,out var use))
        {TraceGeneratedOwnerPreview(new(){Input=GeneratedOwnerInputState.OccurrenceMismatch,Source=root.Curve,Target=cut.Curve});return;}
        var checkpoint=CommandScratch.ThreadArenaOffset;
        try
        {
            var source=new NestedProgramCompiler();
            if(!source.Ready||source.Spine(root.Curve,out var liveSourceSpine)!=AlgorithmStatus.Success)
            {TraceGeneratedOwnerPreview(new(){Input=GeneratedOwnerInputState.ProgramUnavailable,Source=root.Curve,Target=cut.Curve});return;}
            if(liveSourceSpine!=sourceSpine||!SameBlendSupportProgram(source.View,sourceProgram))
            {TraceGeneratedOwnerPreview(new(){Input=GeneratedOwnerInputState.ProgramChanged,Source=root.Curve,Target=cut.Curve});return;}
            Span<OwnerSupportIdentity> supports=stackalloc OwnerSupportIdentity[NestedSurfaceLimit*2];var count=0;
            foreach(var tag in source.SurfaceTags)CaptureOwnerSupport(tag,supports,ref count);
            CommandScratch.ThreadArenaOffset=checkpoint;
            var target=new NestedProgramCompiler();
            if(!target.Ready||target.Spine(cut.Curve,out var liveTargetSpine)!=AlgorithmStatus.Success)
            {TraceGeneratedOwnerPreview(new(){Input=GeneratedOwnerInputState.ProgramUnavailable,Source=root.Curve,Target=cut.Curve});return;}
            if(liveTargetSpine!=targetSpine||!SameBlendSupportProgram(target.View,targetProgram))
            {TraceGeneratedOwnerPreview(new(){Input=GeneratedOwnerInputState.ProgramChanged,Source=root.Curve,Target=cut.Curve});return;}
            foreach(var tag in target.SurfaceTags)CaptureOwnerSupport(tag,supports,ref count);
            CommandScratch.ThreadArenaOffset=checkpoint;
            var owner=new GeneratedCarrierOwner(root,cut,use,sourceProgram,sourceSpine,targetProgram,targetSpine,witness,witness.Length==7,supports[..count]);
            TraceGeneratedOwnerPreview(ValidateGeneratedOwner(owner,root,OwnerUseSelection.From(use,root)));
        }
        finally{CommandScratch.ThreadArenaOffset=checkpoint;}
    }

    private static void CaptureOwnerSupport(SurfTag tag,Span<OwnerSupportIdentity> supports,ref BufferCount count)
    {
        if(tag<=0)return; // compiler-only offset instruction, not a live surface
        var slot=GetSurfaceSlotByTag(tag);supports[count++]=new(tag,slot,Surfaces[slot].Header.Generation);
    }

    private static void PreviewExplicitGeneratedOwner(in SheetCutCurve cut,in RegularBoundaryRoot root,
        scoped in RegularBoundaryView input,scoped ReadOnlySpan<FaceSlot> sources)
    {
        if(TraceGeneratedOwnerPreview==null)return;
        if(!TryGeneratedOwnerUse(input,sources,root,out var use))
        {TraceGeneratedOwnerPreview(new(){Input=GeneratedOwnerInputState.OccurrenceMismatch,Source=root.Curve,Target=cut.Curve});return;}
        var error=new IntervalNumber(-root.Root.SpatialError,root.Root.SpatialError);
        Span<IntervalNumber> witness=stackalloc IntervalNumber[3]{root.Root.Point.X+error,root.Root.Point.Y+error,root.Root.Point.Z+error};
        var owner=new GeneratedCarrierOwner(root,cut,use,default,-1,default,-1,witness,false,default);
        TraceGeneratedOwnerPreview(ValidateGeneratedOwner(owner,root,OwnerUseSelection.From(use,root)));
    }
}
