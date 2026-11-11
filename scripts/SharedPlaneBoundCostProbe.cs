#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property UseFiniteProjectionSnapshot=true
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;

if(args.Length!=1)throw new ArgumentException("Frozen v2 shared-plane candidate (project-relative)");
using var file=File.OpenRead(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Source())!,"..",args[0])));using var reader=new BinaryReader(file);
Console.WriteLine($"INPUT sha256={Convert.ToHexStringLower(SHA256.HashData(file))} read_only=True candidate_preparation=False");file.Position=0;
if(FiniteProjectionSnapshot.ReadVersion(reader))throw new InvalidDataException("requires explicit v2");
var spine=reader.ReadInt32();reader.ReadDouble();reader.ReadDouble();FiniteProjectionSnapshot.Read<IntervalNumber>(reader);
var surfaces=FiniteProjectionSnapshot.Read<BlendSurfaceInstruction>(reader);var spines=FiniteProjectionSnapshot.ReadSpines(reader,false);
var charts=FiniteProjectionSnapshot.Read<BlendChartInstruction>(reader);var scalars=FiniteProjectionSnapshot.Read<double>(reader);var nodes=FiniteProjectionSnapshot.Read<SharedPlaneNode>(reader);
if(reader.ReadString()!="GM unpublished candidate provenance v1")throw new InvalidDataException("identity block");
var length=reader.ReadInt32();if(length<0||length>file.Length-file.Position)throw new InvalidDataException("identity length");reader.ReadBytes(length);
if(file.Position!=file.Length)throw new InvalidDataException("trailing payload");
var definition=spines[spine];var cell=1;var first=charts[definition.ChartOffset+cell].Parameter;var last=charts[definition.ChartOffset+cell+1].Parameter;
var normal0=surfaces[definition.First];var normal1=surfaces[definition.Second];var rolling=normal0.IsBlend?normal0:normal1;var plane=normal0.IsBlend?normal1:normal0;
var child=spines[rolling.Spine].Curve;
if(!normal0.IsBlend||normal1.IsBlend||plane.Analytic.Kind!=SurfaceClass.Plane||plane.IsBSpline||child.Kind is not (CurveClass.Circle or CurveClass.Ellipse)
    ||Math.Abs(rolling.Range0)!=Math.Abs(rolling.Range1)||rolling.NormalSense!=1||plane.NormalSense!=1)throw new Exception("probe supports this frozen seven-state equation layout only");
var program=new NestedBlendProgram(surfaces,spines,charts,scalars,generatedNodes:nodes);
var definitions=(BlendSpineInstruction[])spines.Clone();definitions[spine].ChartOffset+=cell;definitions[spine].ChartCount=2;var view=program.WithSpines(definitions);
if(SpineParameterMap.Prepare(view,spine,0,out var prepared)!=AlgorithmStatus.Success)throw new Exception("prepared cell");
var center=first+(last-first)*.5;var calls=0;
Span<IntervalNumber> bounds=stackalloc IntervalNumber[9],pointState=stackalloc IntervalNumber[7];
calls++;var pointStatus=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(center,center,0,0),bounds,capture:pointState);
if(pointStatus!=AlgorithmStatus.Success)throw new Exception("diagnostic midpoint not certified");
var state=new double[7];for(var i=0;i<7;i++)state[i]=pointState[i].Midpoint;
var pointBoxes=state.Select(a=>new IntervalNumber(a)).ToArray();var jacobian=Jacobian(prepared,plane.Analytic,child,Math.Abs(rolling.Range0),pointBoxes,new(center));
var lu=jacobian.Select(a=>a.Midpoint).ToArray();var inverse=new double[49];var pivots=new int[7];
if(SmallLinearSolve.LuFactorize(lu,7,pivots)!=AlgorithmStatus.Success)throw new Exception("diagnostic point LU");
for(var column=0;column<7;column++)
{
    var rhs=new double[7];rhs[column]=1;if(SmallLinearSolve.LuSolveInPlace(lu,7,pivots,rhs)!=AlgorithmStatus.Success)throw new Exception("diagnostic inverse");
    for(var row=0;row<7;row++)inverse[7*row+column]=rhs[row];
}
SpineParameterMap.Scalar(prepared,center,new(){X=state[0],Y=state[1],Z=state[2]},out _,out _,out var dt);
var derivative=new double[7];for(var i=0;i<7;i++)derivative[i]=-inverse[7*i+2]*dt;
var derivativeScale=derivative.Max(a=>Math.Abs(a));
Console.WriteLine($"POINT cell=1 T={center:R} native_cell=[{first:R},{last:R}] gT={dt:R} reconstructed_point_LU=Regular; midpoint diagnostics are not full-domain proof");
foreach(var divisor in new[]{1,8,32,64,128})
{
    var half=(last-first)*.5/divisor;var a=divisor==1?first:center-half;var b=divisor==1?last:center+half;
    Span<IntervalNumber> left=stackalloc IntervalNumber[7],right=stackalloc IntervalNumber[7],required=stackalloc IntervalNumber[7],capture=stackalloc IntervalNumber[7];
    calls++;var ls=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(a,a,0,0),bounds,capture:left);
    calls++;var rs=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(b,b,0,0),bounds,capture:right);
    if(ls!=AlgorithmStatus.Success||rs!=AlgorithmStatus.Success)throw new Exception("diagnostic endpoint");
    for(var i=0;i<7;i++)required[i]=IntervalNumber.Hull(left[i],right[i]);
    calls++;var plain=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(a,b,0,0),bounds,capture:capture);
    calls++;var connected=JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(a,b,0,0),bounds,require:required);
    Console.WriteLine($"ACTUAL cell=1 domain=[{a:R},{b:R}] width={b-a:R} divisor={divisor} plain={plain} endpoint_connected={connected}");
    if(plain==AlgorithmStatus.Success)
    {
        GeneratedPlaneParameterMap.Interval(prepared,new(new(a,b),1),out var n,out var d,out _,out _);
        var pos=new IntervalVector(capture[0],capture[1],capture[2]);var gT=(IntervalVector.Dot(n,pos)-d).Derivative;
        Console.WriteLine($"ACTUAL_REGULARITY N_norm=[{n.Norm().Value.Lower:R},{n.Norm().Value.Upper:R}] gT=[{gT.Lower:R},{gT.Upper:R}] childU=[{capture[6].Lower:R},{capture[6].Upper:R}]");
    }
    var pointVariables=state.Select(v=>new IntervalDual(v,0)).ToArray();var pointPosition=new IntervalVector(pointVariables[0],pointVariables[1],pointVariables[2]);
    SpineParameterMap.Interval(prepared,new(new(a,b),1),pointPosition,out var split);var combined=Combined(prepared,new(new(a,b),1),pointPosition);
    Console.WriteLine($"GAUGE_CENTER split_F=[{split.Value.Lower:R},{split.Value.Upper:R}] combined_F=[{combined.Value.Lower:R},{combined.Value.Upper:R}] width_ratio={(split.Value.Upper-split.Value.Lower)/(combined.Value.Upper-combined.Value.Lower):R} split_gT=[{split.Derivative.Lower:R},{split.Derivative.Upper:R}] combined_gT=[{combined.Derivative.Lower:R},{combined.Derivative.Upper:R}]");
    for(var expansion=0;expansion<6;expansion++)
    {
        var boxes=new IntervalNumber[7];var factor=Math.ScaleB(1,expansion);
        for(var i=0;i<7;i++)
        {
            var radius=factor*(2*Math.Max(Math.Abs(derivative[i]),.1*derivativeScale)*half+1e-10*(1+Math.Abs(state[i])));
            boxes[i]=new(Math.BitDecrement(state[i]-radius),Math.BitIncrement(state[i]+radius));
        }
        var matrix=Jacobian(prepared,plane.Analytic,child,Math.Abs(rolling.Range0),boxes,new(a,b));
        if(matrix.Any(v=>!v.Finite)){Console.WriteLine($"MODEL divisor={divisor} expansion={expansion} jacobian=Nonfinite; no conclusion");continue;}
        var remainder=new IntervalNumber[49];var contraction=0.0;
        for(var row=0;row<7;row++)
        {
            var norm=0.0;
            for(var column=0;column<7;column++)
            {
                IntervalNumber value=row==column?1:0;for(var k=0;k<7;k++)value-=inverse[row*7+k]*matrix[k*7+column];
                remainder[row*7+column]=value;norm+=value.Magnitude*(boxes[column].Upper-boxes[column].Lower)/(boxes[row].Upper-boxes[row].Lower);
            }
            contraction=Math.Max(contraction,norm);
        }
        var centerSplit=Residual(prepared,plane.Analytic,child,Math.Abs(rolling.Range0),pointVariables,new(new(a,b),0));
        var centerCombined=(IntervalDual[])centerSplit.Clone();centerCombined[2]=Combined(prepared,new(new(a,b),0),pointPosition);
        var splitOutside=Outside(state,boxes,inverse,remainder,centerSplit);var combinedOutside=Outside(state,boxes,inverse,remainder,centerCombined);
        Console.WriteLine($"MODEL divisor={divisor} expansion={expansion} contraction={contraction:R} contraction_below_.9={contraction<.9} split_outside_rows={splitOutside} combined_outside_rows={combinedOutside} same_J=True reconstructed_not_internal_trace=True");
    }
}
Console.WriteLine($"DIAGNOSTIC_ONLY joint_queries={calls}/21 fixed_subdomains=5 algebraic_expansion_pairs=30 candidate_unchanged=True no_full_coverage_claim=True");

static IntervalDual Combined(in SpineParameterCell cell,IntervalDual t,in IntervalVector point)
{
    var a=cell.First;var b=cell.Last;var h=new IntervalNumber(b.Parameter)-a.Parameter;var x=(t-a.Parameter)/h;
    var f0=IntervalVector.Dot(new IntervalVector(a.Normal),point)-a.Distance;
    var f1=IntervalVector.Dot(new IntervalVector(b.Normal),point)-b.Distance;
    var p0=h*(IntervalVector.Dot(new IntervalVector(a.NormalDerivative),point)-a.DistanceDerivative);
    var p1=h*(IntervalVector.Dot(new IntervalVector(b.NormalDerivative),point)-b.DistanceDerivative);
    var delta=f1-f0;return f0+(p0+(3*delta-2*p0-p1+(-2*delta+p0+p1)*x)*x)*x;
}
static IntervalDual[] Residual(in SpineParameterCell cell,in AnalyticSurface plane,in ParametricSpineCurve curve,double radius,IntervalDual[] state,IntervalDual t)
{
    var point=new IntervalVector(state[0],state[1],state[2]);var foot=new IntervalVector(state[3],state[4],state[5]);
    SpineParameterMap.Interval(curve,state[6],out var center,out var tangent);SpineParameterMap.Interval(cell,t,point,out var gauge);
    var delta=foot-center;
    return [(point-foot).Norm()-radius,IntervalVector.Dot(point-new IntervalVector(plane.Origin),new IntervalVector(plane.Axis)),gauge,
        delta.X,delta.Y,delta.Z,IntervalVector.Dot(point-foot,tangent)];
}
static IntervalNumber[] Jacobian(in SpineParameterCell cell,in AnalyticSurface plane,in ParametricSpineCurve curve,double radius,IntervalNumber[] boxes,IntervalNumber t)
{
    var result=new IntervalNumber[49];var variables=boxes.Select(v=>new IntervalDual(v,0)).ToArray();
    for(var column=0;column<7;column++)
    {
        variables[column]=new(boxes[column],1);var residual=Residual(cell,plane,curve,radius,variables,new(t,0));
        for(var row=0;row<7;row++)result[7*row+column]=residual[row].Derivative;variables[column]=new(boxes[column],0);
    }
    return result;
}
static string Outside(double[] state,IntervalNumber[] boxes,double[] inverse,IntervalNumber[] remainder,IntervalDual[] centerF)
{
    var outside=new List<string>();
    for(var row=0;row<7;row++)
    {
        IntervalNumber image=state[row];for(var k=0;k<7;k++)image-=inverse[7*row+k]*centerF[k].Value;
        for(var k=0;k<7;k++)image+=remainder[7*row+k]*(boxes[k]-state[k]);
        if(!(image.Lower>boxes[row].Lower&&image.Upper<boxes[row].Upper))outside.Add(row.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }
    return outside.Count==0?"none":string.Join(',',outside);
}
static string Source([CallerFilePath]string value="")=>value;
