using Wyrm.Math.ComplexNumbers;
using Wyrm.Math.Matrix;
using Wyrm.Math.Matrix.Base;

namespace Wyrm.Math.TypeFunctions;

internal class CommonComplexDoubleFunctions : IComplexTypeFunctions<GeneralComplexNumberDouble, ComplexMatrixDouble>
{
    protected static readonly GeneralComplexNumberDouble ZeroValue = new(0D, 0D);
    protected static readonly GeneralComplexNumberDouble EpsilonValue = new(-0.5, 0.86602540378443864676372317075293618347140262690519031402790348); //(-1D + (-3D).Sqrti()) / 2D;
    private const double Tolerance = 1e-16;

    public GeneralComplexNumberDouble Zero() => ZeroValue;
    public GeneralComplexNumberDouble Epsilon() => EpsilonValue;
    public bool Eqz(GeneralComplexNumberDouble v) => v == ZeroValue;
    public bool EqzTol(GeneralComplexNumberDouble v) => v.Round(14) == ZeroValue;
    public bool Ltz(GeneralComplexNumberDouble v) => v.Real < ZeroValue.Real;
    public GeneralComplexNumberDouble Neg(GeneralComplexNumberDouble v) => -v;
    public GeneralComplexNumberDouble Add(GeneralComplexNumberDouble v1, GeneralComplexNumberDouble v2) => v1 + v2;
    public GeneralComplexNumberDouble Sub(GeneralComplexNumberDouble v1, GeneralComplexNumberDouble v2) => v1 - v2;
    public GeneralComplexNumberDouble Mul(GeneralComplexNumberDouble v1, GeneralComplexNumberDouble v2) => v1 * v2;
    public GeneralComplexNumberDouble HalfOf(GeneralComplexNumberDouble v) => v / 2.0;
    public GeneralComplexNumberDouble Div(GeneralComplexNumberDouble v1, GeneralComplexNumberDouble v2) => v1 / v2;
    public GeneralComplexNumberDouble Sqrt(GeneralComplexNumberDouble v) => v.Sqrt();
    public GeneralComplexNumberDouble Cbrt(GeneralComplexNumberDouble v) => v.Cbrt();
    public bool AboveTolerance(GeneralComplexNumberDouble v) => v.Abs() > Tolerance;
    public bool InTolerance(GeneralComplexNumberDouble v) => v.Abs() < Tolerance;

    public GeneralMatrix<GeneralComplexNumberDouble> Add(GeneralMatrix<GeneralComplexNumberDouble> m1, GeneralMatrix<GeneralComplexNumberDouble> m2) => (new ComplexMatrixDouble(m1) + new ComplexMatrixDouble(m2)).Matrix;
    public GeneralMatrix<GeneralComplexNumberDouble> Sub(GeneralMatrix<GeneralComplexNumberDouble> m1, GeneralMatrix<GeneralComplexNumberDouble> m2) => (new ComplexMatrixDouble(m1) - new ComplexMatrixDouble(m2)).Matrix;
    public GeneralMatrix<GeneralComplexNumberDouble> Mul(GeneralMatrix<GeneralComplexNumberDouble> m, GeneralComplexNumberDouble v) => (new ComplexMatrixDouble(m) * v).Matrix;
    public GeneralMatrix<GeneralComplexNumberDouble> Mul(GeneralMatrix<GeneralComplexNumberDouble> m1, GeneralMatrix<GeneralComplexNumberDouble> m2) => (new ComplexMatrixDouble(m1) * new ComplexMatrixDouble(m2)).Matrix;
    public GeneralMatrix<GeneralComplexNumberDouble> Div(GeneralMatrix<GeneralComplexNumberDouble> m, GeneralComplexNumberDouble v) => (new ComplexMatrixDouble(m) / v).Matrix;
    public bool IsInteger(GeneralComplexNumberDouble v) => v.Imaginary == ZeroValue.Imaginary && double.IsInteger(v.Real);

    public ComplexMatrixDouble ComplexMatrix(GeneralMatrix<GeneralComplexNumberDouble> m) => new(m);
}
