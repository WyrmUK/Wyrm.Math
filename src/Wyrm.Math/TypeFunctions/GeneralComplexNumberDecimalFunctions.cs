using Wyrm.Math.ComplexNumbers;
using Wyrm.Math.Matrix;
using Wyrm.Math.Matrix.Base;

namespace Wyrm.Math.TypeFunctions;

internal class GeneralComplexNumberDecimalFunctions : CommonComplexDecimalFunctions, ITypeFunctions<GeneralComplexNumberDecimal, GeneralComplexNumberDecimal, ComplexMatrixDecimal>
{
    public static readonly GeneralComplexNumberDecimalFunctions TypeFunctions = new();

    private static readonly GeneralComplexNumberDecimal OneValue = new(1M, 0M);
    private static readonly GeneralComplexNumberDecimal TwoValue = new(2M, 0M);
    private static readonly GeneralComplexNumberDecimal ThreeValue = new(3M, 0M);
    private static readonly GeneralComplexNumberDecimal FourValue = new(4M, 0M);
    private static readonly GeneralComplexNumberDecimal NineValue = new(9M, 0M);
    private static readonly GeneralComplexNumberDecimal TwentySevenValue = new(27M, 0M);
    private static readonly GeneralComplexNumberDecimal NegThirdValue = new(-0.33333333333333333333333333333M, 0M);
    private static readonly GeneralComplexNumberDecimal NegHalfValue = new(-0.5M, 0M);
    private static readonly GeneralComplexNumberDecimal NegOneValue = new(-1M, 0M);

    public GeneralComplexNumberDecimal One() => OneValue;
    public GeneralComplexNumberDecimal Two() => TwoValue;
    public GeneralComplexNumberDecimal Three() => ThreeValue;
    public GeneralComplexNumberDecimal Four() => FourValue;
    public GeneralComplexNumberDecimal Nine() => NineValue;
    public GeneralComplexNumberDecimal TwentySeven() => TwentySevenValue;
    public GeneralComplexNumberDecimal NegThird() => NegThirdValue;
    public GeneralComplexNumberDecimal NegHalf() => NegHalfValue;
    public GeneralComplexNumberDecimal NegOne() => NegOneValue;
    public bool Nez(GeneralComplexNumberDecimal v) => v != ZeroValue;
    public bool Eq1(GeneralComplexNumberDecimal v) => v == OneValue;
    public bool Ne1(GeneralComplexNumberDecimal v) => v != OneValue;
    public GeneralComplexNumberDecimal Neg(GeneralComplexNumberDecimal v) => -v;
    public GeneralComplexNumberDecimal Add(GeneralComplexNumberDecimal v1, GeneralComplexNumberDecimal v2, GeneralComplexNumberDecimal v3) => v1 + v2 + v3;
    public GeneralComplexNumberDecimal Mul(GeneralComplexNumberDecimal v1, GeneralComplexNumberDecimal v2, GeneralComplexNumberDecimal v3) => v1 * v2 * v3;
    public GeneralComplexNumberDecimal Mul(GeneralComplexNumberDecimal v1, GeneralComplexNumberDecimal v2, GeneralComplexNumberDecimal v3, GeneralComplexNumberDecimal v4) => v1 * v2 * v3 * v4;
    public GeneralComplexNumberDecimal Mod(GeneralComplexNumberDecimal v1, GeneralComplexNumberDecimal v2) => (GeneralComplexNumberDecimal)(v1.Real % v2.Real);

    public GeneralComplexNumberDecimal Cast(GeneralComplexNumberDecimal v) => v;
    public GeneralComplexNumberDecimal Abs(GeneralComplexNumberDecimal v) => (GeneralComplexNumberDecimal)v.Abs();
    public GeneralComplexNumberDecimal SmallestViableFraction(GeneralComplexNumberDecimal[] v)
    {
        var candidates = v.SelectMany<GeneralComplexNumberDecimal, decimal>(x => [x.Real.Abs().Round(15) % 1M, x.Imaginary.Abs().Round(15) % 1M]).Where(x => x != 0M);
        if (candidates.Any() && candidates.All(v => v >= 0.01M && (decimal.IsInteger(1M / v) || decimal.IsInteger(2M / v))))
            return (GeneralComplexNumberDecimal)candidates.Min();
        return ZeroValue;
    }
    public GeneralMatrix<GeneralComplexNumberDecimal> CopyAs(GeneralMatrix<GeneralComplexNumberDecimal> m) => new(m.Columns, [.. m.Values]);
    public GeneralMatrix<GeneralComplexNumberDecimal> Mul(GeneralComplexNumberDecimal v, GeneralMatrix<GeneralComplexNumberDecimal> m) => (v * new ComplexMatrixDecimal(m)).Matrix;
}
