using Wyrm.Math.ComplexNumbers;
using Wyrm.Math.Matrix;
using Wyrm.Math.Matrix.Base;

namespace Wyrm.Math.TypeFunctions;

internal class DecimalFunctions : CommonComplexDecimalFunctions, ITypeFunctions<decimal, GeneralComplexNumberDecimal, ComplexMatrixDecimal>
{
    public static readonly DecimalFunctions TypeFunctions = new();

    public decimal One() => 1M;
    public decimal Two() => 2M;
    public decimal Three() => 3M;
    public decimal Four() => 4M;
    public decimal Nine() => 9M;
    public decimal TwentySeven() => 27M;
    public decimal NegThird() => -0.33333333333333333M;
    public decimal NegHalf() => -0.5M;
    public decimal NegOne() => -1M;
    public bool Eqz(decimal v) => v == 0M;
    public bool Nez(decimal v) => v != 0M;
    public bool Eq1(decimal v) => v == 1M;
    public bool Ne1(decimal v) => v != 1M;
    public decimal Neg(decimal v) => -v;
    public decimal Add(decimal v1, decimal v2) => v1 + v2;
    public decimal Sub(decimal v1, decimal v2) => v1 - v2;
    public decimal Mul(decimal v1, decimal v2) => v1 * v2;
    public decimal Mul(decimal v1, decimal v2, decimal v3) => v1 * v2 * v3;
    public decimal Mul(decimal v1, decimal v2, decimal v3, decimal v4) => v1 * v2 * v3 * v4;
    public decimal Div(decimal v1, decimal v2) => v1 / v2;
    public decimal Mod(decimal v1, decimal v2) => v1 % v2;
    public GeneralMatrix<decimal> Mul(GeneralMatrix<decimal> m1, GeneralMatrix<decimal> m2) => (new GeneralMatrixDecimal(m1) * new GeneralMatrixDecimal(m2)).Matrix;

    public GeneralComplexNumberDecimal Cast(decimal v) => (GeneralComplexNumberDecimal)v;
    public decimal Abs(GeneralComplexNumberDecimal v) => v.Abs();
    public GeneralComplexNumberDecimal Add(decimal v1, GeneralComplexNumberDecimal v2) => v1 + v2;
    public GeneralComplexNumberDecimal Add(decimal v1, GeneralComplexNumberDecimal v2, GeneralComplexNumberDecimal v3) => v1 + v2 + v3;
    public GeneralComplexNumberDecimal Sub(decimal v1, GeneralComplexNumberDecimal v2) => v1 - v2;
    public GeneralComplexNumberDecimal Mul(decimal v1, GeneralComplexNumberDecimal v2) => v1 * v2;
    public GeneralComplexNumberDecimal Div(decimal v1, GeneralComplexNumberDecimal v2) => v1 / v2;
    public GeneralComplexNumberDecimal Div(GeneralComplexNumberDecimal v1, decimal v2) => v1 / v2;
    public GeneralComplexNumberDecimal Sqrt(decimal v) => v.Sqrti();
    public decimal SmallestViableFraction(GeneralComplexNumberDecimal[] v)
    {
        var candidates = v.SelectMany<GeneralComplexNumberDecimal, decimal>(x => [x.Real.Abs() % 1M, x.Imaginary.Abs() % 1M]).Where(x => x != 0M);
        if (candidates.Any() && candidates.All(v => v >= 0.01M && decimal.IsInteger(1M / v)))
            return candidates.Min();
        return 0M;
    }
    public GeneralMatrix<GeneralComplexNumberDecimal> CopyAs(GeneralMatrix<decimal> m) => new(m.Columns, [.. m.Values.Select(x => (GeneralComplexNumberDecimal)x)]);
    public GeneralMatrix<GeneralComplexNumberDecimal> Sub(GeneralMatrix<decimal> m1, GeneralMatrix<GeneralComplexNumberDecimal> m2) => ((ComplexMatrixDecimal)new GeneralMatrixDecimal(m1) - new ComplexMatrixDecimal(m2)).Matrix;
    public GeneralMatrix<GeneralComplexNumberDecimal> Mul(GeneralComplexNumberDecimal v, GeneralMatrix<decimal> m) => (v * (ComplexMatrixDecimal)new GeneralMatrixDecimal(m)).Matrix;
    public GeneralMatrix<GeneralComplexNumberDecimal> Div(GeneralMatrix<GeneralComplexNumberDecimal> m, decimal v) => (new ComplexMatrixDecimal(m) / (GeneralComplexNumberDecimal)v).Matrix;
}
