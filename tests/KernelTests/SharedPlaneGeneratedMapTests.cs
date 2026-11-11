using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Generated;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

namespace KernelTests;

public class SharedPlaneGeneratedMapTests
{
    [Fact]
    public void FixedPositionInverseIgnoresCarriedSourceDerivatives()
    {
        var program=Program();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var cell));
        var position=new IntervalVector(new KernelVector3{X=.265625});
        Assert.Equal(AlgorithmStatus.Success,GeneratedPlaneParameterMap.Inverse(cell,position,0,1,out var baseline));
        var source=new IntervalVector(new IntervalDual(.265625,1e100),new IntervalDual(0,-1e100),new IntervalDual(0,1e100));
        Assert.Equal(AlgorithmStatus.Success,GeneratedPlaneParameterMap.Inverse(cell,source,0,1,out var carried));
        Assert.InRange(.25,carried.Lower,carried.Upper);Assert.Equal(baseline.Lower,carried.Lower);Assert.Equal(baseline.Upper,carried.Upper);
    }

    [Fact]
    public void MalformedChartRangesRejectBeforeIndexing()
    {
        var program=Program();var definitions=program.Spines.ToArray();
        definitions[0].ChartOffset=-1;Assert.Equal(AlgorithmStatus.InvalidInput,SpineParameterMap.Prepare(program.WithSpines(definitions),0,0,out _));
        definitions[0].ChartOffset=int.MaxValue;Assert.Equal(AlgorithmStatus.InvalidInput,SpineParameterMap.Prepare(program.WithSpines(definitions),0,0,out _));
        definitions[0].ChartOffset=0;definitions[0].ChartCount=int.MaxValue;Assert.Equal(AlgorithmStatus.InvalidInput,SpineParameterMap.Prepare(program.WithSpines(definitions),0,0,out _));
        definitions[0].ChartCount=-1;Assert.Equal(AlgorithmStatus.InvalidInput,SpineParameterMap.Prepare(program.WithSpines(definitions),0,0,out _));
    }

    [Fact]
    public void ScalarSeriesIntervalAndFiniteInverseUseTheSameMovingPlane()
    {
        var program=Program();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var cell));
        var point=new KernelVector3{X=.625};
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Scalar(cell,.5,point,out var value,out var gradient,out var dt));
        Assert.Equal(0,value);Assert.Equal(1,gradient.X);Assert.Equal(.5,gradient.Y);Assert.Equal(-1.75,dt);
        var t=TaylorJet.Variable(.5,2);var path=new TaylorVector(t+t*t*t,new(0,2),new(0,2));
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Series(cell,t,path,out var residual));
        for(var i=0;i<=2;i++)Assert.InRange(Math.Abs(residual[i]),0,1e-14);
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(new(.49,.51),1),new IntervalVector(point),out var interval));
        Assert.InRange(value,interval.Value.Lower,interval.Value.Upper);Assert.InRange(dt,interval.Derivative.Lower,interval.Derivative.Upper);
        Assert.Equal(AlgorithmStatus.Success,GeneratedPlaneParameterMap.Inverse(cell,new IntervalVector(point),0,1,out var root));
        Assert.InRange(.5,root.Lower,root.Upper);Assert.InRange(root.Upper-root.Lower,0,1e-12);
        Assert.NotEqual(AlgorithmStatus.Success,GeneratedPlaneParameterMap.Inverse(cell,new IntervalVector(point),.6,1,out _));
        Assert.NotEqual(AlgorithmStatus.Success,SpineParameterMap.Scalar(cell.Spine,cell.Chart,.5,point,out _,out _,out _));
    }

    [Fact]
    public void SharedNodeHasIdenticalValueAndD1ButNamedOneSidedD2()
    {
        var program=Program();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var left));
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,1,out var right));
        GeneratedPlaneParameterMap.Series(left,TaylorJet.Variable(1,2),out var ln,out var ld);
        GeneratedPlaneParameterMap.Series(right,TaylorJet.Variable(1,2),out var rn,out var rd);
        Assert.Equal(left.Last.Key,right.First.Key);
        for(var i=0;i<2;i++){Assert.Equal(ln.X[i],rn.X[i]);Assert.Equal(ln.Y[i],rn.Y[i]);Assert.Equal(ld[i],rd[i]);}
        Assert.Equal(6,2*ld[2]);Assert.Equal(12,2*rd[2]);
        Span<KernelVector3> jets=stackalloc KernelVector3[3];
        Assert.Equal(AlgorithmStatus.Success,JointNestedBlendEvaluation.EvaluateSpine(program,0,.5,2,jets));
        Assert.InRange(Math.Abs(jets[0].X-.625),0,1e-12);Assert.InRange(Math.Abs(jets[1].X-1.75),0,1e-12);Assert.InRange(Math.Abs(jets[2].X-3),0,1e-12);
        Assert.Equal(AlgorithmStatus.Success,JointNestedBlendEvaluation.BoundSpineProjectedAcceleration(program,0,new(.5,.5,0,0),new(){X=1},out var acceleration));
        Assert.InRange(3,acceleration.Lower,acceleration.Upper);Assert.InRange(acceleration.Upper-acceleration.Lower,0,1e-9);
        var definitions=program.Spines.ToArray();definitions[0].ChartCount=2;
        var leftView=program.WithSpines(definitions);
        Assert.Equal(AlgorithmStatus.Success,JointNestedBlendEvaluation.BoundSpineProjectedAcceleration(leftView,0,new(1,1,0,0),new(){X=1},out var leftD2));
        definitions[0].ChartOffset=1;var rightView=program.WithSpines(definitions);
        Assert.Equal(AlgorithmStatus.Success,JointNestedBlendEvaluation.BoundSpineProjectedAcceleration(rightView,0,new(1,1,0,0),new(){X=1},out var rightD2));
        Assert.InRange(6,leftD2.Lower,leftD2.Upper);Assert.InRange(12,rightD2.Lower,rightD2.Upper);Assert.True(leftD2.Upper<rightD2.Lower);
    }

    [Fact]
    public void MissingPayloadAndDegenerateNormalRejectRatherThanFallBackToOldChart()
    {
        var program=Program();var lost=new NestedBlendProgram(program.Surfaces,program.Spines,program.Charts);
        Assert.Equal(AlgorithmStatus.Unsupported,SpineParameterMap.Prepare(lost,0,0,out _));
        var nodes=program.GeneratedNodes.ToArray();nodes[0].Normal=default;
        var invalid=new NestedBlendProgram(program.Surfaces,program.Spines,program.Charts,generatedNodes:nodes);
        Assert.Equal(AlgorithmStatus.InvalidInput,SpineParameterMap.Prepare(invalid,0,0,out _));
        nodes=program.GeneratedNodes.ToArray();for(var i=0;i<nodes.Length;i++){nodes[i].Normal=new(){Z=1};nodes[i].NormalDerivative=default;nodes[i].Distance=nodes[i].DistanceDerivative=0;}
        invalid=new(program.Surfaces,program.Spines,program.Charts,generatedNodes:nodes);
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(invalid,0,0,out _));
        Span<IntervalNumber> bounds=stackalloc IntervalNumber[9];
        Assert.NotEqual(AlgorithmStatus.Success,JointNestedBlendEvaluation.BoundSharedSpineWitness(invalid,0,new(.5,.5,0,0),bounds));
        for(var i=0;i<nodes.Length;i++){nodes[i].Normal=new(){X=1};nodes[i].NormalDerivative=default;}
        invalid=new(program.Surfaces,program.Spines,program.Charts,generatedNodes:nodes);
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(invalid,0,0,out var zeroSpeed));
        Assert.NotEqual(AlgorithmStatus.Success,GeneratedPlaneParameterMap.Inverse(zeroSpeed,new IntervalVector(default(KernelVector3)),0,1,out _));
    }

    [Fact]
    public unsafe void GeneratedMapsCannotBindIntoRuntimeOrExportAsOriginalChart()
    {
        var program=Program();var curve=123;var surface=123;
        Assert.Equal(ParasolidConstants.PK_ERROR_not_implemented,KernelRuntime.BindNestedBlendSpine(1,2,program,0,&curve));Assert.Equal(0,curve);
        Assert.Equal(ParasolidConstants.PK_ERROR_not_implemented,KernelRuntime.BindNestedBlend(1,2,3,program,0,&surface));Assert.Equal(0,surface);
    }

    private static NestedBlendProgram Program()
    {
        BlendSurfaceInstruction[] surfaces=[new(){Analytic=new(SurfaceClass.Plane,default,new(){Z=1},new(){X=1}),NormalSense=1},new(){Analytic=new(SurfaceClass.Plane,default,new(){Y=1},new(){X=1}),NormalSense=1}];
        BlendSpineInstruction[] spines=[new(){First=0,Second=1,ChartCount=3,StartType=LimitType.Artificial,EndType=LimitType.Artificial,MapKind=SpineMapKind.SharedPlaneGenerated}];
        BlendChartInstruction[] charts=[new(){Parameter=0,Scale=-4,Chord=new(){X=99}},new(){Parameter=1,Position=new(){X=2}},new(){Parameter=2,Position=new(){X=11}}];
        SharedPlaneNode[] nodes=[new(){Key=0,Parameter=0,Normal=new(){X=1},NormalDerivative=new(){Y=1},Distance=0,DistanceDerivative=1},
            new(){Key=1,Parameter=1,Normal=new(){X=1,Y=1},NormalDerivative=new(){Y=1},Distance=2,DistanceDerivative=4},
            new(){Key=2,Parameter=2,Normal=new(){X=1,Y=2},NormalDerivative=new(){Y=1},Distance=11,DistanceDerivative=13}];
        return new(surfaces,spines,charts,generatedNodes:nodes);
    }
}
