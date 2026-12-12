using Wyrm.Math.ComplexNumbers;
using Wyrm.Math.Matrix;
using Wyrm.Math.Matrix.Base;

namespace Wyrm.Math.TypeFunctions;

internal class GeneralComplexNumberDoubleFunctions : CommonComplexDoubleFunctions, ITypeFunctions<GeneralComplexNumberDouble, GeneralComplexNumberDouble, ComplexMatrixDouble>
{
    public static readonly GeneralComplexNumberDoubleFunctions TypeFunctions = new();

    private static readonly GeneralComplexNumberDouble OneValue = new(1D, 0D);
    private static readonly GeneralComplexNumberDouble TwoValue = new(2D, 0D);
    private static readonly GeneralComplexNumberDouble ThreeValue = new(3D, 0D);
    private static readonly GeneralComplexNumberDouble FourValue = new(4D, 0D);
    private static readonly GeneralComplexNumberDouble NineValue = new(9D, 0D);
    private static readonly GeneralComplexNumberDouble TwentySevenValue = new(27D, 0D);
    private static readonly GeneralComplexNumberDecimal NegThirdValue = new(-0.33333333333333333M, 0M);
    private static readonly GeneralComplexNumberDouble NegHalfValue = new(-0.5D, 0D);
    private static readonly GeneralComplexNumberDouble NegOneValue = new(-1D, 0D);

    public GeneralComplexNumberDouble One() => OneValue;
    public GeneralComplexNumberDouble Two() => TwoValue;
    public GeneralComplexNumberDouble Three() => ThreeValue;
    public GeneralComplexNumberDouble Four() => FourValue;
    public GeneralComplexNumberDouble Nine() => NineValue;
    public GeneralComplexNumberDouble TwentySeven() => TwentySevenValue;
    public GeneralComplexNumberDouble NegThird() => NegThirdValue;
    public GeneralComplexNumberDouble NegHalf() => NegHalfValue;
    public GeneralComplexNumberDouble NegOne() => NegOneValue;
    public bool Nez(GeneralComplexNumberDouble v) => v != ZeroValue;
    public bool Eq1(GeneralComplexNumberDouble v) => v == OneValue;
    public bool Ne1(GeneralComplexNumberDouble v) => v != OneValue;
    public GeneralComplexNumberDouble Neg(GeneralComplexNumberDouble v) => -v;
    public GeneralComplexNumberDouble Add(GeneralComplexNumberDouble v1, GeneralComplexNumberDouble v2, GeneralComplexNumberDouble v3) => v1 + v2 + v3;
    public GeneralComplexNumberDouble Mul(GeneralComplexNumberDouble v1, GeneralComplexNumberDouble v2, GeneralComplexNumberDouble v3) => v1 * v2 * v3;
    public GeneralComplexNumberDouble Mul(GeneralComplexNumberDouble v1, GeneralComplexNumberDouble v2, GeneralComplexNumberDouble v3, GeneralComplexNumberDouble v4) => v1 * v2 * v3 * v4;
    public GeneralComplexNumberDouble Mod(GeneralComplexNumberDouble v1, GeneralComplexNumberDouble v2) => (GeneralComplexNumberDouble)(v1.Real % v2.Real);

    public GeneralComplexNumberDouble Cast(GeneralComplexNumberDouble v) => v;
    public GeneralComplexNumberDouble Abs(GeneralComplexNumberDouble v) => (GeneralComplexNumberDouble)v.Abs();
    public GeneralComplexNumberDouble SmallestViableFraction(GeneralComplexNumberDouble[] v)
    {
        var candidates = v.SelectMany<GeneralComplexNumberDouble, double>(x => [x.Real.Abs().Round(15) % 1D, x.Imaginary.Abs().Round(15) % 1D]).Where(x => x != 0D);
        if (candidates.Any() && candidates.All(v => v >= 0.01 && (double.IsInteger(1D / v) || double.IsInteger(2D / v))))
            return (GeneralComplexNumberDouble)candidates.Min();
        return ZeroValue;
    }
    public GeneralMatrix<GeneralComplexNumberDouble> CopyAs(GeneralMatrix<GeneralComplexNumberDouble> m) => new(m.Columns, [.. m.Values]);
    public GeneralMatrix<GeneralComplexNumberDouble> Mul(GeneralComplexNumberDouble v, GeneralMatrix<GeneralComplexNumberDouble> m) => (v * new ComplexMatrixDouble(m)).Matrix;
}
