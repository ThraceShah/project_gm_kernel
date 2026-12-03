using ProjectGmKernel.Native.Computation;
using ProjectGmKernel.Native.Geometry.Evaluation;
using ProjectGmKernel.Native.Runtime;
using Xunit;

namespace KernelTests;

public class NestedBranchCoverageTests
{
    private static NestedBlendProgram CreateLineProgram(out BlendChartInstruction[] charts, double yOffset = 0, double tangentDirection = 1)
    {
        var x = new KernelVector3 { X = 1 };
        var y = new KernelVector3 { Y = 1 };
        var z = new KernelVector3 { Z = 1 };
        BlendSurfaceInstruction[] surfaces =
        [
            new() { Analytic = new(SurfaceClass.Plane, default, x, y), NormalSense = 1 },
            new() { Analytic = new(SurfaceClass.Plane, default, z, x), NormalSense = 1 },
            new() { Analytic = new(SurfaceClass.Plane, new() { X = -0.2 }, x, y), NormalSense = 1 },
            new() { Analytic = new(SurfaceClass.Plane, new() { Z = -0.2 }, z, x), NormalSense = 1 },
            new() { IsBlend = true, First = 2, Second = 3, Spine = 0, Range0 = 0.2, Range1 = 0.2, NormalSense = 1 }
        ];
        BlendSpineInstruction[] spines =
        [
            new() { First = 0, Second = 1, ChartOffset = 0, ChartCount = 3 }
        ];
        charts =
        [
            new() { Position = new() { Y = yOffset }, Parameter = 0, Scale = 1, Chord = new() { Y = tangentDirection } },
            new() { Position = new() { Y = yOffset + 0.5 * tangentDirection }, Parameter = 0.5, Scale = 1, Chord = new() { Y = tangentDirection } },
            new() { Position = new() { Y = yOffset + 1.0 * tangentDirection }, Parameter = 1.0, Scale = 1, Chord = new() { Y = tangentDirection } }
        ];
        return new NestedBlendProgram(surfaces, spines, charts);
    }

    [Fact]
    public void EquivalentBranch_WithMatchingStations_CertifiesCoverage()
    {
        var origProg = CreateLineProgram(out var origCharts);
        var compProg = CreateLineProgram(out _);

        double[] stations = [0.1, 0.4, 0.9];
        double[] parameters = [0.1, 0.4, 0.9];
        var map = new KernelRuntime.NestedBranchStationMap(stations, parameters);

        var certified = map.CertifyBranchCoverage(origProg, 0, compProg, 0, origCharts, 0.1, 0.9);
        Assert.True(certified);
    }

    [Fact]
    public void TrimmedCell_WithMismatchedCompiledProgram_RejectsCoverage()
    {
        // Trim strictly within one CHART cell (e.g. [0.1, 0.4] inside [0, 0.5])
        // Orig charts have no interior anchors in [0.1, 0.4].
        var origProg = CreateLineProgram(out var origCharts, yOffset: 0);
        // Compiled program has an offset in Y (mismatched position)
        var compProg = CreateLineProgram(out _, yOffset: 0.05);

        double[] stations = [0.1, 0.4];
        double[] parameters = [0.1, 0.4];
        var map = new KernelRuntime.NestedBranchStationMap(stations, parameters);

        var certified = map.CertifyBranchCoverage(origProg, 0, compProg, 0, origCharts, 0.1, 0.4);
        Assert.False(certified);
    }

    [Fact]
    public void TwoBranches_SharingEndpoints_DifferingInInterior_RejectsCoverage()
    {
        // Program A: linear segment on Plane(x=0) and Plane(z=0) from (0,0,0) to (0,1,0)
        var origProg = CreateLineProgram(out var origCharts);

        // Program B: circular arc on Cylinder and Plane(z=0) sharing endpoints (0,0,0) and (0,1,0)
        // Cylinder radius 1, axis along Z, centered at (-sqrt(0.75), 0.5, 0)
        var xc = -Math.Sqrt(0.75);
        var zAxis = new KernelVector3 { Z = 1 };
        var xAxis = new KernelVector3 { X = 1 };
        BlendSurfaceInstruction[] surfaces =
        [
            new() { Analytic = new(SurfaceClass.Cylinder, new() { X = xc, Y = 0.5, Z = 0 }, zAxis, xAxis, 1.0), NormalSense = 1 },
            new() { Analytic = new(SurfaceClass.Plane, default, zAxis, xAxis), NormalSense = 1 }
        ];
        BlendSpineInstruction[] spines = [new() { First = 0, Second = 1, ChartOffset = 0, ChartCount = 3 }];
        BlendChartInstruction[] charts =
        [
            new() { Position = new() { X = 0, Y = 0, Z = 0 }, Parameter = 0, Scale = 1, Chord = new() { X = 0.5, Y = Math.Sqrt(0.75) } },
            new() { Position = new() { X = 1 - Math.Sqrt(0.75), Y = 0.5, Z = 0 }, Parameter = 0.5, Scale = 1, Chord = new() { Y = 1 } },
            new() { Position = new() { X = 0, Y = 1.0, Z = 0 }, Parameter = 1.0, Scale = 1, Chord = new() { X = -0.5, Y = Math.Sqrt(0.75) } }
        ];
        var compProg = new NestedBlendProgram(surfaces, spines, charts);

        double[] stations = [0.0, 1.0];
        double[] parameters = [0.0, 1.0];
        var map = new KernelRuntime.NestedBranchStationMap(stations, parameters);

        // At endpoints 0 and 1, both evaluate to (0,0,0) and (0,1,0).
        // But interior quadrature evaluates u=0.25, 0.5, 0.75 and detects the circular arc bow (0.134 != 0),
        // correctly rejecting coverage!
        var certified = map.CertifyBranchCoverage(origProg, 0, compProg, 0, origCharts, 0.0, 1.0);
        Assert.False(certified);
    }

    [Fact]
    public void OppositeBranch_ReversedTangent_RejectsCoverage()
    {
        var origProg = CreateLineProgram(out var origCharts, tangentDirection: 1);
        var compProg = CreateLineProgram(out _, tangentDirection: -1);

        double[] stations = [0.1, 0.9];
        double[] parameters = [0.1, 0.9];
        var map = new KernelRuntime.NestedBranchStationMap(stations, parameters);

        var certified = map.CertifyBranchCoverage(origProg, 0, compProg, 0, origCharts, 0.1, 0.9);
        Assert.False(certified);
    }

    [Fact]
    public void NonMonotonicStations_RejectsCoverage()
    {
        var origProg = CreateLineProgram(out var origCharts);
        var compProg = CreateLineProgram(out _);

        // Non-monotonic stations
        double[] stations = [0.1, 0.5, 0.4];
        double[] parameters = [0.1, 0.3, 0.9];
        var map = new KernelRuntime.NestedBranchStationMap(stations, parameters);

        var certified = map.CertifyBranchCoverage(origProg, 0, compProg, 0, origCharts, 0.1, 0.4);
        Assert.False(certified);
    }

    [Fact]
    public void EmptyInteriorCharts_StillEvaluatesInteriorQuadrature()
    {
        // 2-point chart spanning [0, 1]
        var origProg = CreateLineProgram(out var origCharts);

        // Sub-interval [0.2, 0.3] has 0 interior charts
        double[] stations = [0.2, 0.3];
        double[] parameters = [0.2, 0.3];
        var map = new KernelRuntime.NestedBranchStationMap(stations, parameters);

        // Identical program passes because interior quadrature confirms matching geometry
        var certified = map.CertifyBranchCoverage(origProg, 0, origProg, 0, origCharts, 0.2, 0.3);
        Assert.True(certified);
    }
}
