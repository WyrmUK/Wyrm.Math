using Wyrm.Math.ComplexNumbers;
using Wyrm.Math.Formula.Base;
using Wyrm.Math.TypeFunctions;

namespace Wyrm.Math.Formula;

/// <summary>
/// First Degree Equation formulae.
/// </summary>
public static class FirstDegreeEquation
{
    /// <summary>
    /// Calculate root of a first degree equation of form ax + b = 0.
    /// </summary>
    /// <param name="a">Coefficient of x term.</param>
    /// <param name="b">Constant.</param>
    /// <returns>The root.</returns>
    /// <exception cref="DivideByZeroException">Thrown if a is 0).</exception>
    public static GeneralComplexNumberDecimal Root(decimal a, decimal b) =>
        FirstDegreeEquation<decimal, GeneralComplexNumberDecimal>.Root(a, b, DecimalFunctions.TypeFunctions);

    /// <summary>
    /// Calculate root of a first degree equation of form ax + b = 0.
    /// </summary>
    /// <param name="a">Coefficient of x term.</param>
    /// <param name="b">Constant.</param>
    /// <returns>The root.</returns>
    /// <exception cref="DivideByZeroException">Thrown if a is 0).</exception>
    public static GeneralComplexNumberDouble Root(double a, double b) =>
        FirstDegreeEquation<double, GeneralComplexNumberDouble>.Root(a, b, DoubleFunctions.TypeFunctions);

    /// <summary>
    /// Calculate root of a first degree equation of form ax + b = 0.
    /// </summary>
    /// <param name="a">Coefficient of x term.</param>
    /// <param name="b">Constant.</param>
    /// <returns>The root.</returns>
    /// <exception cref="DivideByZeroException">Thrown if a is 0).</exception>
    public static GeneralComplexNumberDecimal Root(GeneralComplexNumberDecimal a, GeneralComplexNumberDecimal b) =>
        FirstDegreeEquation<GeneralComplexNumberDecimal, GeneralComplexNumberDecimal>.Root(a, b, GeneralComplexNumberDecimalFunctions.TypeFunctions);

    /// <summary>
    /// Calculate root of a first degree equation of form ax + b = 0.
    /// </summary>
    /// <param name="a">Coefficient of x term.</param>
    /// <param name="b">Constant.</param>
    /// <returns>The root.</returns>
    /// <exception cref="DivideByZeroException">Thrown if a is 0).</exception>
    public static GeneralComplexNumberDouble Root(GeneralComplexNumberDouble a, GeneralComplexNumberDouble b) =>
        FirstDegreeEquation<GeneralComplexNumberDouble, GeneralComplexNumberDouble>.Root(a, b, GeneralComplexNumberDoubleFunctions.TypeFunctions);
}
