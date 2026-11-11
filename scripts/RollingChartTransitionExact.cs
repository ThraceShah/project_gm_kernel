#!/usr/bin/env dotnet run
#:project ../src/ProjectGmKernel.Native/ProjectGmKernel.Native.csproj
#:property AssemblyName=BooleanOperationOracle
#:property UseFiniteProjectionSnapshot=true
global using BlendSpineIndex=System.Int32;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ProjectGmKernel.Native.Runtime;
using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Computation.Numerics;
using ProjectGmKernel.Native.Geometry.Evaluation;

// Three exact affine planes give a necessary common endpoint position.
// Excluding that rational point from a certified endpoint tube disproves the
// common root. Inclusion is inconclusive and never certifies a transition.
if(args.Length!=1)throw new ArgumentException("Project-relative frozen candidate snapshot");
var path=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Source())!,"..",args[0]));
using var file=File.OpenRead(path);using var reader=new BinaryReader(file);
Console.WriteLine($"SNAPSHOT sha256={Convert.ToHexStringLower(SHA256.HashData(file))}");file.Position=0;
if(!FiniteProjectionSnapshot.ReadVersion(reader))throw new InvalidDataException("old affine transition checker accepts only v1 OriginalChart");
var spine=reader.ReadInt32();reader.ReadDouble();reader.ReadDouble();Read<IntervalNumber>(reader);
var surfaces=Read<BlendSurfaceInstruction>(reader);var spines=FiniteProjectionSnapshot.ReadSpines(reader,legacy:true);
var charts=Read<BlendChartInstruction>(reader);var scalars=Read<double>(reader);
var definition=spines[spine];var frames=charts.AsSpan(definition.ChartOffset,definition.ChartCount);
var plane=surfaces[definition.First].IsBlend?surfaces[definition.Second]:surfaces[definition.First];
if(plane.IsBlend||plane.IsBSpline||plane.Analytic.Kind!=SurfaceClass.Plane||Math.Abs(plane.NormalSense)!=1)throw new Exception("requires exact analytic plane");
var rolling=surfaces[definition.First].IsBlend?surfaces[definition.First]:surfaces[definition.Second];
var explicitSpine=spines[rolling.Spine].Curve;
if(!rolling.IsBlend||Math.Abs(rolling.NormalSense)!=1||!(Math.Abs(rolling.Range0)>0)||!double.IsFinite(rolling.Range0)
    ||Math.Abs(rolling.Range0)!=Math.Abs(rolling.Range1)||explicitSpine.Kind is not (CurveClass.Circle or CurveClass.Ellipse))throw new Exception("requires constant-radius explicit conic rolling support");
var program=new NestedBlendProgram(surfaces,spines,charts,scalars);
// Positive rational-solve and negative interval-containment controls.
var unit=new Rational[,]{ {new(1),new(0),new(0)}, {new(0),new(1),new(0)}, {new(0),new(0),new(1)} };
var control=Solve(unit,[new(1),new(2),new(3)]);
if(control==null||!control[0].Inside(new(1))||!control[1].Inside(new(2))||!control[2].Inside(new(3))||control[0].Inside(new(2)))throw new Exception("exact arithmetic control failed");
var circle=new ParametricSpineCurve{Kind=CurveClass.Circle,First=new(){X=1},Second=new(){Y=1}};
if(!MayLieOnTube(circle,.5,[Rational.From(1.5),new(0),new(0)])||MayLieOnTube(circle,.5,[Rational.From(1.6),new(0),new(0)]))throw new Exception("tube necessary-condition control failed");
Console.WriteLine("EXACT_CONTROL identity_planes=Pass wrong_interval=Rejected exact_tube_point=NotExcluded wrong_radius_point=Excluded");
var disproved=0;var unproven=0;var cells=frames.Length-1;
Span<IntervalNumber> bounds=stackalloc IntervalNumber[9],left=stackalloc IntervalNumber[7],right=stackalloc IntervalNumber[7];
for(BufferOffset cell=0;cell<cells;cell++)
{
    var next=(cell+1)%cells;var leftT=frames[cell+1].Parameter;var rightT=next==0?frames[0].Parameter:leftT;
    var a=frames[cell];var b=frames[next];var matrix=new Rational[3,3];
    var ca=Coordinates(a.Chord);var cb=Coordinates(b.Chord);var cp=Coordinates(plane.Analytic.Axis);
    for(BufferOffset axis=0;axis<3;axis++){matrix[0,axis]=ca[axis];matrix[1,axis]=cb[axis];matrix[2,axis]=cp[axis];}
    Rational[] rhs=[Dot(ca,a.Position)+(Rational.From(leftT)-Rational.From(a.Parameter))/Rational.From(a.Scale),
        Dot(cb,b.Position)+(Rational.From(rightT)-Rational.From(b.Parameter))/Rational.From(b.Scale),Dot(cp,plane.Analytic.Origin)];
    var common=Solve(matrix,rhs);
    var leftStatus=BoundCell(program,spine,cell,leftT,bounds,left);var rightStatus=BoundCell(program,spine,next,rightT,bounds,right);
    var excluded=false;
    if(common!=null&&leftStatus==AlgorithmStatus.Success&&rightStatus==AlgorithmStatus.Success)
        for(BufferOffset axis=0;axis<3;axis++)
        {
            var inLeft=common[axis].Inside(left[axis]);var inRight=common[axis].Inside(right[axis]);
            excluded|=!inLeft||!inRight;
            Console.WriteLine($"EXACT_POINT cell={cell}/{next} axis={axis} value={common[axis]} in_left={inLeft} in_right={inRight}");
        }
    var tubeExcluded=common!=null&&!MayLieOnTube(explicitSpine,Math.Abs(rolling.Range0),common);
    if(excluded||tubeExcluded)disproved++;else unproven++;
    Console.WriteLine($"EXACT_TRANSITION cell={cell}/{next} cyclic={next==0} affine_rank={(common==null?"Singular":"Full")} left={leftStatus} right={rightStatus} outside_endpoint_tube={excluded} conic_tube_necessary_condition_excluded={tubeExcluded} status={(excluded||tubeExcluded?"CommonRootDisproved":"CommonRootUnproven")}");
}
Console.WriteLine($"QUALIFICATION CoverageUnproven common_root_disproved={disproved} common_root_unproven={unproven} cells={cells} changed_program=False");
Environment.ExitCode=1;
static AlgorithmStatus BoundCell(in NestedBlendProgram program,BlendSpineIndex spine,BufferOffset cell,double t,Span<IntervalNumber> bounds,Span<IntervalNumber> capture)
{
    Span<BlendSpineInstruction> definitions=stackalloc BlendSpineInstruction[program.Spines.Length];program.Spines.CopyTo(definitions);
    definitions[spine].ChartOffset+=cell;definitions[spine].ChartCount=2;
    var view=new NestedBlendProgram(program.Surfaces,definitions,program.Charts,program.Scalars);
    return JointNestedBlendEvaluation.BoundSharedSpineWitness(view,spine,new(t,t,0,0),bounds,capture:capture);
}
static Rational[] Coordinates(in KernelVector3 vector)=>[Rational.From(vector.X),Rational.From(vector.Y),Rational.From(vector.Z)];
static Rational Dot(Rational[] a,in KernelVector3 b)=>a[0]*Rational.From(b.X)+a[1]*Rational.From(b.Y)+a[2]*Rational.From(b.Z);
static bool MayLieOnTube(in ParametricSpineCurve curve,double radius,Rational[] point)
{
    // C(u)=O+A*cos(u)+B*sin(u). At any finite z=tan(u/2),
    // squared distance minus r^2 is q(z)/(1+z^2)^2. Distance r and
    // stationarity imply q=q'=0. A constant exact polynomial gcd therefore
    // excludes every finite real station, without transcendental rounding.
    // The omitted u=pi station is checked separately. A nonconstant gcd is
    // only a necessary condition, possibly complex, and never a positive proof.
    var o=Coordinates(curve.Origin);var a=Coordinates(curve.First);var b=Coordinates(curve.Second);
    var q=new Rational[]{new(0),new(0),new(0),new(0),new(0)};var infinityStationary=new Rational(0);
    for(BufferOffset axis=0;axis<3;axis++)
    {
        var d=point[axis]-o[axis];var n0=d-a[axis];var n1=new Rational(-2)*b[axis];var n2=d+a[axis];
        q[0]+=n0*n0;q[1]+=new Rational(2)*n0*n1;q[2]+=n1*n1+new Rational(2)*n0*n2;
        q[3]+=new Rational(2)*n1*n2;q[4]+=n2*n2;infinityStationary+=n2*b[axis];
    }
    var squared=Rational.From(radius)*Rational.From(radius);q[0]-=squared;q[2]-=new Rational(2)*squared;q[4]-=squared;
    if(q[4].Zero&&infinityStationary.Zero)return true;
    var derivative=new Rational[]{q[1],new Rational(2)*q[2],new Rational(3)*q[3],new Rational(4)*q[4]};
    var p=Trim(q);var r=Trim(derivative);
    if(p.Length==0)return true;
    while(r.Length!=0){var remainder=Remainder(p,r);p=r;r=remainder;}
    return p.Length>1;
}
static Rational[] Trim(Rational[] coefficients)
{
    var count=coefficients.Length;while(count>0&&coefficients[count-1].Zero)count--;
    return coefficients[..count];
}
static Rational[] Remainder(Rational[] dividend,Rational[] divisor)
{
    var result=(Rational[])dividend.Clone();
    for(BufferOffset i=result.Length-1;i>=divisor.Length-1;i--)
    {
        var factor=result[i]/divisor[^1];
        for(BufferOffset j=0;j<divisor.Length;j++)result[i-divisor.Length+1+j]-=factor*divisor[j];
    }
    return Trim(result);
}
static Rational[]? Solve(Rational[,] a,Rational[] rhs)
{
    var determinant=Determinant(a);if(determinant.Zero)return null;var answer=new Rational[3];
    for(BufferOffset axis=0;axis<3;axis++)
    {
        var replaced=(Rational[,])a.Clone();for(BufferOffset row=0;row<3;row++)replaced[row,axis]=rhs[row];
        answer[axis]=Determinant(replaced)/determinant;
    }
    // Check the exact answer in the original equations, independently of
    // interval bounds and decimal presentation.
    for(BufferOffset row=0;row<3;row++)
        if(!(a[row,0]*answer[0]+a[row,1]*answer[1]+a[row,2]*answer[2]-rhs[row]).Zero)throw new Exception("Cramer residual");
    return answer;
}
static Rational Determinant(Rational[,] a)=>a[0,0]*(a[1,1]*a[2,2]-a[1,2]*a[2,1])-a[0,1]*(a[1,0]*a[2,2]-a[1,2]*a[2,0])+a[0,2]*(a[1,0]*a[2,1]-a[1,1]*a[2,0]);
static string Source([CallerFilePath]string value="")=>value;
static T[] Read<T>(BinaryReader reader)where T:unmanaged
{
    var size=reader.ReadInt32();var count=reader.ReadInt32();if(size!=Unsafe.SizeOf<T>())throw new Exception("snapshot layout mismatch");
    var bytes=reader.ReadBytes(checked(size*count));if(bytes.Length!=size*count)throw new EndOfStreamException();return MemoryMarshal.Cast<byte,T>(bytes).ToArray();
}
readonly struct Rational
{
    readonly BigInteger numerator,denominator;
    internal Rational(long value):this(new BigInteger(value),BigInteger.One){}
    Rational(BigInteger n,BigInteger d)
    {
        if(d.IsZero)throw new DivideByZeroException();if(d.Sign<0){n=-n;d=-d;}
        var gcd=BigInteger.GreatestCommonDivisor(n,d);numerator=n/gcd;denominator=d/gcd;
    }
    internal bool Zero=>numerator.IsZero;
    internal static Rational From(double value)
    {
        if(!double.IsFinite(value))throw new ArgumentException("nonfinite dyadic");
        var bits=BitConverter.DoubleToUInt64Bits(value);var exponent=(BufferOffset)((bits>>52)&2047);var fraction=bits&0xfffffffffffffUL;
        var n=new BigInteger(exponent==0?fraction:fraction|(1UL<<52));if((bits>>63)!=0)n=-n;
        var shift=exponent==0?-1074:exponent-1075;
        return shift>=0?new(n<<shift,BigInteger.One):new(n,BigInteger.One<<-shift);
    }
    internal bool Inside(in IntervalNumber interval)=>(this-From(interval.Lower)).numerator.Sign>=0&&(From(interval.Upper)-this).numerator.Sign>=0;
    public static Rational operator +(Rational a,Rational b)=>new(a.numerator*b.denominator+b.numerator*a.denominator,a.denominator*b.denominator);
    public static Rational operator -(Rational a,Rational b)=>new(a.numerator*b.denominator-b.numerator*a.denominator,a.denominator*b.denominator);
    public static Rational operator *(Rational a,Rational b)=>new(a.numerator*b.numerator,a.denominator*b.denominator);
    public static Rational operator /(Rational a,Rational b)=>new(a.numerator*b.denominator,a.denominator*b.numerator);
    public override string ToString()=>$"{numerator}/{denominator}";
}
