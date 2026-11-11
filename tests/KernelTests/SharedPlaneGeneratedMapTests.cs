using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Generated;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

namespace KernelTests;

public class SharedPlaneGeneratedMapTests
{
    [Fact]
    public void PointJacobianColumnsAndNativePartialRetainTheCoefficientMeaning()
    {
        var program=PolynomialProgram();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var cell));
        double[] expected=[1,.25,.0625];
        for(var column=0;column<3;column++)
        {
            var point=new IntervalVector(new(2,column==0?1:0),new(3,column==1?1:0),new(4,column==2?1:0));
            Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(.25,0),point,out var result));
            Assert.InRange(expected[column],result.Derivative.Lower,result.Derivative.Upper);
        }
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(.25,1),new IntervalVector(new KernelVector3{X=2,Y=3,Z=4}),out var partial));
        Assert.InRange(3.8125,partial.Derivative.Lower,partial.Derivative.Upper);
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Gradient(cell,new(.25,1),out var gradient));
        Assert.InRange(1,gradient.Y.Derivative.Lower,gradient.Y.Derivative.Upper);Assert.InRange(.5,gradient.Z.Derivative.Lower,gradient.Z.Derivative.Upper);
    }

    [Fact]
    public void NonfiniteActiveDualsAndUnknownKindsReject()
    {
        var program=PolynomialProgram();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var cell));
        Assert.NotEqual(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(.25,1),new IntervalVector(new(double.NaN,0),new(0,0),new(0,0)),out _));
        Assert.NotEqual(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(.25,1),new IntervalVector(new(2,double.PositiveInfinity),new(3,0),new(4,0)),out _));
        Assert.NotEqual(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(.25,double.PositiveInfinity),new IntervalVector(new KernelVector3{X=2,Y=3,Z=4}),out _));
        var definitions=program.Spines.ToArray();definitions[0].MapKind=(SpineMapKind)255;
        Assert.Equal(AlgorithmStatus.Unsupported,SpineParameterMap.Prepare(program.WithSpines(definitions),0,0,out _));
    }

    [Fact]
    public void CombinedResidualRetainsAllPointAndNativeParameterDerivatives()
    {
        var program=PolynomialProgram();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var cell));
        var point=new IntervalVector(new(.265625,3),new(.125,-2),new(-.25,4));
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(.25,5),point,out var result));
        // N=(1,T,T²), d=T+T³. At T=1/4 the exact rational
        // residual is1/64 and its complete chain derivative is-51/16.
        Assert.InRange(.015625,result.Value.Lower,result.Value.Upper);Assert.InRange(-3.1875,result.Derivative.Lower,result.Derivative.Upper);
        var t=new TaylorJet(.25,1);t[1]=5;var x=new TaylorJet(.265625,1);x[1]=3;var y=new TaylorJet(.125,1);y[1]=-2;var z=new TaylorJet(-.25,1);z[1]=4;
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Series(cell,t,new(x,y,z),out var series));
        Assert.Equal(.015625,series[0]);Assert.Equal(-3.1875,series[1]);
    }

    [Theory]
    [InlineData(0,2,9)]
    [InlineData(1,7,33)]
    public void ExactEndpointResidualIncludesTheSharedNodeChainRule(double parameter,double value,double derivative)
    {
        var program=PolynomialProgram();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var cell));
        var point=new IntervalVector(new(2,-1),new(3,2),new(4,-3));
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(parameter,5),point,out var result));
        Assert.InRange(value,result.Value.Lower,result.Value.Upper);Assert.InRange(derivative,result.Derivative.Lower,result.Derivative.Upper);
    }

    [Fact]
    public void CombinedResidualEnclosesKnownExtremaOverANondegenerateFiniteBox()
    {
        var program=PolynomialProgram();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var cell));
        var point=new IntervalVector(new(new(1,2),-1),new(new(2,3),2),new(new(3,4),-3));
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(new(0,.5),5),point,out var result));
        // g=X+(Y-1)T+ZT²-T³ is increasing in X,Y,Z,T on this box.
        // Its total derivative is5Y-6+(10Z+2)T-18T², also increasing
        // in Y,Z,T here. These rational extrema are not sampled estimates.
        Assert.InRange(1,result.Value.Lower,result.Value.Upper);Assert.InRange(3.875,result.Value.Lower,result.Value.Upper);
        Assert.InRange(4,result.Derivative.Lower,result.Derivative.Upper);Assert.InRange(25.5,result.Derivative.Lower,result.Derivative.Upper);
    }

    [Fact]
    public void NonunitNativeSpanEnclosesTheSamePolynomial()
    {
        var program=PolynomialProgram();var nodes=program.GeneratedNodes.ToArray();var charts=program.Charts.ToArray();
        nodes[0].Parameter=.25;nodes[0].Normal=new(){X=1,Y=.25,Z=.0625};nodes[0].NormalDerivative=new(){Y=1,Z=.5};
        nodes[0].Distance=.265625;nodes[0].DistanceDerivative=1.1875;charts[0].Parameter=.25;
        var shifted=new NestedBlendProgram(program.Surfaces,program.Spines,charts,generatedNodes:nodes);
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(shifted,0,0,out var cell));
        Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Interval(cell,new(.5,1),new IntervalVector(new KernelVector3{X=.625}),out var result));
        Assert.InRange(0,result.Value.Lower,result.Value.Upper);Assert.InRange(-1.75,result.Derivative.Lower,result.Derivative.Upper);
    }

    [Fact]
    public void WrongPositionAndAmbiguousFiniteEndpointsDoNotAcquireTheInteriorRoot()
    {
        var program=Program();Assert.Equal(AlgorithmStatus.Success,SpineParameterMap.Prepare(program,0,0,out var cell));
        Assert.Equal(AlgorithmStatus.Success,GeneratedPlaneParameterMap.Inverse(cell,new IntervalVector(new KernelVector3{X=.365625}),0,1,out var wrong));
        Assert.False(wrong.Lower<=.25&&.25<=wrong.Upper);
        Assert.NotEqual(AlgorithmStatus.Success,GeneratedPlaneParameterMap.Inverse(cell,new IntervalVector(new KernelVector3()),0,1,out _));
        Assert.NotEqual(AlgorithmStatus.Success,GeneratedPlaneParameterMap.Inverse(cell,new IntervalVector(new KernelVector3{X=2}),0,1,out _));
    }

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

    private static NestedBlendProgram PolynomialProgram()
    {
        var program=Program();var nodes=program.GeneratedNodes.ToArray();
        for(var i=0;i<nodes.Length;i++){var t=nodes[i].Parameter;nodes[i].Normal.Z=t*t;nodes[i].NormalDerivative.Z=2*t;}
        return new(program.Surfaces,program.Spines,program.Charts,generatedNodes:nodes);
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
