using Wyrm.Math.ComplexNumbers;
using Wyrm.Math.Matrix;
using Wyrm.Math.Matrix.Base;

namespace Wyrm.Math.TypeFunctions;

internal class CommonComplexDecimalFunctions : IComplexTypeFunctions<GeneralComplexNumberDecimal, ComplexMatrixDecimal>
{
    protected static readonly GeneralComplexNumberDecimal ZeroValue = new(0M, 0M);
    protected static readonly GeneralComplexNumberDecimal EpsilonValue = new(-0.5M, 0.86602540378443864676372317075293618347140262690519031402790348M); //(-1M + (-3M).Sqrti()) / 2M;
    private const decimal Tolerance = 1e-16M;

    public GeneralComplexNumberDecimal Zero() => ZeroValue;
    public GeneralComplexNumberDecimal Epsilon() => EpsilonValue;
    public bool Eqz(GeneralComplexNumberDecimal v) => v == ZeroValue;
    public bool EqzTol(GeneralComplexNumberDecimal v) => v.Round(15) == ZeroValue;
    public bool Ltz(GeneralComplexNumberDecimal v) => v.Real < ZeroValue.Real;
    public GeneralComplexNumberDecimal Neg(GeneralComplexNumberDecimal v) => -v;
    public GeneralComplexNumberDecimal Add(GeneralComplexNumberDecimal v1, GeneralComplexNumberDecimal v2) => v1 + v2;
    public GeneralComplexNumberDecimal Sub(GeneralComplexNumberDecimal v1, GeneralComplexNumberDecimal v2) => v1 - v2;
    public GeneralComplexNumberDecimal Mul(GeneralComplexNumberDecimal v1, GeneralComplexNumberDecimal v2) => v1 * v2;
    public GeneralComplexNumberDecimal HalfOf(GeneralComplexNumberDecimal v) => v / 2M;
    public GeneralComplexNumberDecimal Div(GeneralComplexNumberDecimal v1, GeneralComplexNumberDecimal v2) => v1 / v2;
    public GeneralComplexNumberDecimal Sqrt(GeneralComplexNumberDecimal v) => v.Sqrt();
    public GeneralComplexNumberDecimal Cbrt(GeneralComplexNumberDecimal v) => v.Cbrt();
    public bool AboveTolerance(GeneralComplexNumberDecimal v) => v.Abs() > Tolerance;
    public bool InTolerance(GeneralComplexNumberDecimal v) => v.Abs() < Tolerance;

    public GeneralMatrix<GeneralComplexNumberDecimal> Add(GeneralMatrix<GeneralComplexNumberDecimal> m1, GeneralMatrix<GeneralComplexNumberDecimal> m2) => (new ComplexMatrixDecimal(m1) + new ComplexMatrixDecimal(m2)).Matrix;
    public GeneralMatrix<GeneralComplexNumberDecimal> Sub(GeneralMatrix<GeneralComplexNumberDecimal> m1, GeneralMatrix<GeneralComplexNumberDecimal> m2) => (new ComplexMatrixDecimal(m1) - new ComplexMatrixDecimal(m2)).Matrix;
    public GeneralMatrix<GeneralComplexNumberDecimal> Mul(GeneralMatrix<GeneralComplexNumberDecimal> m, GeneralComplexNumberDecimal v) => (new ComplexMatrixDecimal(m) * v).Matrix;
    public GeneralMatrix<GeneralComplexNumberDecimal> Mul(GeneralMatrix<GeneralComplexNumberDecimal> m1, GeneralMatrix<GeneralComplexNumberDecimal> m2) => (new ComplexMatrixDecimal(m1) * new ComplexMatrixDecimal(m2)).Matrix;
    public GeneralMatrix<GeneralComplexNumberDecimal> Div(GeneralMatrix<GeneralComplexNumberDecimal> m, GeneralComplexNumberDecimal v) => (new ComplexMatrixDecimal(m) / v).Matrix;
    public bool IsInteger(GeneralComplexNumberDecimal v) => v.Imaginary == 0M && decimal.IsInteger(v.Real);

    public ComplexMatrixDecimal ComplexMatrix(GeneralMatrix<GeneralComplexNumberDecimal> m) => new(m);
}
