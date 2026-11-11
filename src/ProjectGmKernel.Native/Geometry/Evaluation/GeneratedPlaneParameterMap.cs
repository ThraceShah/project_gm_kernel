using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Runtime;

namespace ProjectGmKernel.Native.Geometry.Evaluation;

// Every evaluator receives this same prepared pair. Shared endpoint records,
// rather than independently rounded chord planes, define the C1 equation.
internal readonly struct SpineParameterCell(BlendSpineInstruction spine,BlendChartInstruction chart,SharedPlaneNode first=default,SharedPlaneNode last=default)
{
    internal readonly BlendSpineInstruction Spine=spine;
    internal readonly BlendChartInstruction Chart=chart;
    internal readonly SharedPlaneNode First=first,Last=last;
}

internal static class GeneratedPlaneParameterMap
{
    internal static void Series(in SpineParameterCell cell,TaylorJet t,out TaylorVector normal,out TaylorJet distance)
    {
        var a=cell.First;var b=cell.Last;var h=b.Parameter-a.Parameter;var x=(t-a.Parameter)/h;
        var na=TaylorVector.Constant(a.Normal,t.Order);var nb=TaylorVector.Constant(b.Normal,t.Order);
        var pa=TaylorVector.Constant(a.NormalDerivative,t.Order)*h;var pb=TaylorVector.Constant(b.NormalDerivative,t.Order)*h;
        var change=nb-na;var c2=change*3-pa*2-pb;var c3=change*(-2)+pa+pb;
        normal=na+(pa+(c2+c3*x)*x)*x;
        var da=h*a.DistanceDerivative;var db=h*b.DistanceDerivative;var delta=b.Distance-a.Distance;
        distance=a.Distance+(da+((3*delta-2*da-db)+(-2*delta+da+db)*x)*x)*x;
        // Exact nodes share the same value/first derivative; second and higher
        // derivatives still come from this named one-sided Hermite cell.
        if(t[0]==a.Parameter||t[0]==b.Parameter)
        {
            var node=t[0]==a.Parameter?a:b;
            normal.X[0]=node.Normal.X;normal.Y[0]=node.Normal.Y;normal.Z[0]=node.Normal.Z;distance[0]=node.Distance;
            if(t.Order>0)
            {
                normal.X[1]=node.NormalDerivative.X*t[1];normal.Y[1]=node.NormalDerivative.Y*t[1];normal.Z[1]=node.NormalDerivative.Z*t[1];distance[1]=node.DistanceDerivative*t[1];
            }
        }
    }

    internal static void Interval(in SpineParameterCell cell,IntervalDual t,out IntervalVector normal,out IntervalDual distance,
        out IntervalVector normalSecond,out IntervalNumber distanceSecond)
    {
        var a=cell.First;var b=cell.Last;var h=new IntervalNumber(b.Parameter)-a.Parameter;var x=(t-a.Parameter)/h;
        var na=new IntervalVector(a.Normal);var nb=new IntervalVector(b.Normal);
        var pa=new IntervalVector(a.NormalDerivative)*h;var pb=new IntervalVector(b.NormalDerivative)*h;
        var change=nb-na;var c2=change*3-pa*2-pb;var c3=change*(-2)+pa+pb;
        normal=na+(pa+(c2+c3*x)*x)*x;
        var da=h*a.DistanceDerivative;var db=h*b.DistanceDerivative;var delta=new IntervalNumber(b.Distance)-a.Distance;
        var d2=3*delta-2*da-db;var d3=-2*delta+da+db;
        distance=a.Distance+(da+(d2+d3*x)*x)*x;
        var u=x.Value;var hh=h*h;
        normalSecond=(c2*2+c3*(6*u))/hh;distanceSecond=(2*d2+6*d3*u)/hh;
        if(t.Value.Lower==t.Value.Upper&&(t.Value.Lower==a.Parameter||t.Value.Lower==b.Parameter))
        {
            var node=t.Value.Lower==a.Parameter?a:b;
            normal=new(new(node.Normal.X,node.NormalDerivative.X*t.Derivative),new(node.Normal.Y,node.NormalDerivative.Y*t.Derivative),new(node.Normal.Z,node.NormalDerivative.Z*t.Derivative));
            distance=new(node.Distance,node.DistanceDerivative*t.Derivative);
        }
    }

    // This isolates the same polynomial g(X,T), not the original affine map.
    // Strict endpoint signs and a nonzero derivative prove interior ownership
    // for every point in the supplied box. Ambiguous shared endpoints reject.
    internal static AlgorithmStatus Inverse(in SpineParameterCell cell,in IntervalVector point,double first,double last,out IntervalNumber root)
    {
        root=default;
        // Source derivatives describe a different parameter. Inversion fixes
        // XYZ and differentiates only the target native T.
        var position=new IntervalVector(point.X.Value,point.Y.Value,point.Z.Value);
        if(first<cell.First.Parameter||last>cell.Last.Parameter||!(first<last)||!position.Finite)return AlgorithmStatus.InvalidInput;
        var domain=new IntervalNumber(first,last);
        Interval(cell,new(domain,1),out var n,out var d,out _,out _);
        var derivative=(IntervalVector.Dot(n,position)-d).Derivative;
        if(!derivative.Finite||derivative.ContainsZero)return AlgorithmStatus.NotConverged;
        Interval(cell,new(first,0),out n,out d,out _,out _);var left=(IntervalVector.Dot(n,position)-d).Value;
        Interval(cell,new(last,0),out n,out d,out _,out _);var right=(IntervalVector.Dot(n,position)-d).Value;
        if(!(left.Lower>0&&right.Upper<0||left.Upper<0&&right.Lower>0))return AlgorithmStatus.NotConverged;
        for(var iteration=0;iteration<48;iteration++)
        {
            var middle=domain.Midpoint;Interval(cell,new(middle,0),out n,out d,out _,out _);
            var image=new IntervalNumber(middle)-(IntervalVector.Dot(n,position)-d).Value/derivative;
            var lo=Math.Max(domain.Lower,image.Lower);var hi=Math.Min(domain.Upper,image.Upper);
            if(lo>hi)return AlgorithmStatus.NotConverged;
            if(lo==domain.Lower&&hi==domain.Upper)break;
            domain=new(lo,hi);Interval(cell,new(domain,1),out n,out d,out _,out _);derivative=(IntervalVector.Dot(n,position)-d).Derivative;
            if(!derivative.Finite||derivative.ContainsZero)return AlgorithmStatus.NotConverged;
        }
        root=domain;return AlgorithmStatus.Success;
    }
}
