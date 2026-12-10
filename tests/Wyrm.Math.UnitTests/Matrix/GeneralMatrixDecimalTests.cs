using Shouldly;
using System.Globalization;
using Wyrm.Math.ComplexNumbers;
using Wyrm.Math.Matrix;
using Wyrm.Math.Matrix.Base;
using Wyrm.Math.UnitTests.TestHelpers;

namespace Wyrm.Math.UnitTests.Matrix;

public class GeneralMatrixDecimalTests
{
    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    public void Constructor_Should_Throw_ArgumentOutOfRangeException_If_Parameter_Negative(int columns, int rows)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new GeneralMatrixDecimal(columns, rows));
    }

    [Fact]
    public void Constructor_Should_Create_Empty_Matrix()
    {
        Should.NotThrow(() => new GeneralMatrixDecimal(0, 0))
            .ShouldMatch(new GeneralMatrixDecimal(new GeneralMatrix<decimal>(0, [])));
    }

    [Theory]
    [InlineData(3, 2)]
    public void Constructor_Should_Create_Initialised_Matrix(int columns, int rows)
    {
        new GeneralMatrixDecimal(columns, rows)
            .ShouldMatch(new GeneralMatrixDecimal(new GeneralMatrix<decimal>(columns, new decimal[columns * rows])));
    }

    [Theory]
    [MemberData(nameof(TestMatrixTheoryData))]
    public void Constructor_Should_Create_Populated_Matrix(IEnumerable<IEnumerable<decimal>> values, GeneralMatrixDecimal expected)
    {
        new GeneralMatrixDecimal(values)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestMatrixTheoryData))]
    public void Constructor_Should_Create_Copy_Matrix(IEnumerable<IEnumerable<decimal>> values, GeneralMatrixDecimal expected)
    {
        new GeneralMatrixDecimal(new GeneralMatrixDecimal(values))
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestToStringTheoryData))]
    public void ToString_Should_Return_String_Representation(GeneralMatrixDecimal matrix, string expected)
    {
        matrix.ToString().ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestToStringFormatTheoryData))]
    public void ToString_Format_Should_Return_String_Representation(GeneralMatrixDecimal matrix, string? format, string expected)
    {
        matrix.ToString(format).ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestToStringProviderTheoryData))]
    public void ToString_Provider_Should_Return_String_Representation(GeneralMatrixDecimal matrix, IFormatProvider? provider, string expected)
    {
        matrix.ToString(provider).ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestToStringFormatProviderTheoryData))]
    public void ToString_Format_Provider_Should_Return_String_Representation(GeneralMatrixDecimal matrix, string? format, IFormatProvider? provider, string expected)
    {
        matrix.ToString(format, provider).ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(ParseTestData))]
    public void Parse_Should_Return_Expected(string matrix, GeneralMatrixDecimal expected)
    {
        var result = GeneralMatrixDecimal.Parse(matrix);
        result.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(ParseProviderTestData))]
    public void Parse_Provider_Should_Return_Expected(string matrix, IFormatProvider? provider, GeneralMatrixDecimal expected)
    {
        var result = GeneralMatrixDecimal.Parse(matrix, provider);
        result.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TryParseTestData))]
    public void TryParse_Should_Return_Expected(string matrix, bool expected, GeneralMatrixDecimal expectedNumber)
    {
        var result = GeneralMatrixDecimal.TryParse(matrix, out var actual);
        result.ShouldBe(expected);
        if (result) actual.ShouldBe(expectedNumber);
    }

    [Theory]
    [MemberData(nameof(TryParseProviderTestData))]
    public void TryParse_Provider_Should_Return_Expected(string matrix, IFormatProvider? provider, bool expected, GeneralMatrixDecimal expectedNumber)
    {
        var result = GeneralMatrixDecimal.TryParse(matrix, provider, out var actual);
        result.ShouldBe(expected);
        if (result) actual.ShouldBe(expectedNumber);
    }

    [Theory]
    [MemberData(nameof(ParseProviderTestData))]
    public void Parse_Span_Provider_Should_Return_Expected(string matrix, IFormatProvider? provider, GeneralMatrixDecimal expected)
    {
        var result = GeneralMatrixDecimal.Parse(matrix.AsSpan(), provider);
        result.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TryParseProviderTestData))]
    public void TryParse_Span_Provider_Should_Return_Expected(string matrix, IFormatProvider? provider, bool expected, GeneralMatrixDecimal expectedNumber)
    {
        var result = GeneralMatrixDecimal.TryParse(matrix.AsSpan(), provider, out var actual);
        result.ShouldBe(expected);
        if (result) actual.ShouldBe(expectedNumber);
    }

    [Fact]
    public void ToString_Should_Parse()
    {
        var matrix = new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2], [TestValueNeg2, TestValue]]);
        var str = matrix.ToString();
        var result = GeneralMatrixDecimal.Parse(str);
        result.ShouldBe(matrix);
    }

    [Fact]
    public void GetHashCode_Should_Return_Unique_Value()
    {
        var hashes = TestGeneralMatrixRankTheoryData.ToDictionary(x => x.Data.Item1.GetHashCode(), x => x);
        hashes.Count.ShouldBe(TestGeneralMatrixRankTheoryData.Count);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixEqualityTheoryData))]
    public void Equals_Should_Return_True_When_Matrices_Have_The_Same_Values(GeneralMatrixDecimal matrix1, object? obj, bool expected)
    {
        matrix1.Equals(obj).ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixDecimalEqualityTheoryData))]
    public void Equals_Should_Return_True_When_Decimal_Matrices_Have_The_Same_Values(GeneralMatrixDecimal matrix1, GeneralMatrixDecimal matrix2, bool expected)
    {
        matrix1.Equals(matrix2).ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixEqualityTheoryData))]
    public void Operator_Equals_Should_Return_True_When_Matrices_Have_The_Same_Values(GeneralMatrixDecimal matrix1, object? obj, bool expected)
    {
        (matrix1 == (obj as GeneralMatrixDecimal?)).ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixEqualityTheoryData))]
    public void Operator_Not_Equals_Should_Return_False_When_Matrices_Have_The_Same_Values(GeneralMatrixDecimal matrix1, object? obj, bool expected)
    {
        (matrix1 != (obj as GeneralMatrixDecimal?)).ShouldBe(!expected);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CompareTo_Should_Throw_ArgumentException_If_Wrong_Type_Or_Null(bool isNull)
    {
        var obj = isNull ? null : new object();
        Should.Throw<ArgumentException>(() => new GeneralMatrixDecimal().CompareTo(obj));
    }

    [Theory]
    [InlineData(2, 3, -1, 1)]
    [InlineData(4, 3, -1, -1)]
    [InlineData(3, 2, -1, 1)]
    [InlineData(3, 4, -1, -1)]
    [InlineData(3, 3, 0, -1)]
    [InlineData(3, 3, 8, -1)]
    public void CompareTo_Should_Return_Expected(int rows, int columns, int different, int expected)
    {
        var obj = new GeneralMatrixDecimal(columns, rows);
        if (different >= 0)
        {
            obj.Matrix.Values[different] = 1M;
        }
        new GeneralMatrixDecimal([[0M, 0M, 0M], [0M, 0M, 0M], [0M, 0M, 0M]]).CompareTo(obj).ShouldBe(expected);
    }

    [Fact]
    public void Cast_Should_Cast_To_GeneralMatrixDouble()
    {
        var matrix = new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4], [TestValue5_5, TestValue6_6]]);
        var result = (GeneralMatrixDouble)matrix;
        result.ShouldMatch(new GeneralMatrixDouble([[(double)TestValue1_1, (double)TestValue2_2], [(double)TestValue3_3, (double)TestValue4_4], [(double)TestValue5_5, (double)TestValue6_6]]));
    }

    [Theory]
    [MemberData(nameof(TestMatrixTheoryData))]
    public void Rows_Should_Get_Rows(IEnumerable<IEnumerable<decimal>> values, GeneralMatrixDecimal expected)
    {
        new GeneralMatrixDecimal(values).Rows
            .ShouldBe(expected.Rows);
    }

    [Theory]
    [MemberData(nameof(TestMatrixTheoryData))]
    public void Columns_Should_Get_Columns(IEnumerable<IEnumerable<decimal>> values, GeneralMatrixDecimal expected)
    {
        new GeneralMatrixDecimal(values).Columns
            .ShouldBe(expected.Columns);
    }

    [Theory]
    [MemberData(nameof(TestMatrixTheoryData))]
    public void ArraySetter_Should_Set_ColumnValue(IEnumerable<IEnumerable<decimal>> values, GeneralMatrixDecimal expected)
    {
        var rowIndex = 0;
        foreach (var row in values)
        {
            var colIndex = 0;
            foreach (var value in row)
            {
                expected[colIndex, rowIndex].ShouldBe(value);
                ++colIndex;
            }
            ++rowIndex;
        }
    }

    [Theory]
    [InlineData(2, 3, false)]
    [InlineData(3, 3, true)]
    public void IsSquare_Should_Return_Expected(int columns, int rows, bool expected)
    {
        new GeneralMatrixDouble(columns, rows).IsSquare.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestMatrixTheoryData))]
    public void ToEnumerableOfEnumerable_Should_Get_Values(IEnumerable<IEnumerable<decimal>> expected, GeneralMatrixDecimal matrix)
    {
        var columnCount = expected.Max(v => v.Count());
        matrix.ToEnumerableOfEnumerable()
            .SelectMany(v => v.Select(c => c))
            .ToArray()
            .ShouldBeEquivalentTo(expected
                .SelectMany(v => v.Select(c => c).Concat(new decimal[columnCount - v.Count()]))
                .ToArray());
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixTransposeTheoryData))]
    public void Transpose_Should_Transpose_Matrix(GeneralMatrixDecimal matrix, GeneralMatrixDecimal expected)
    {
        matrix.Transpose()
            .ShouldMatch(expected);
    }

    [Theory]
    [InlineData(2, 3)]
    public void Trace_Should_Throw_ArgumentException_If_Matrix_Not_Square(int columns, int rows)
    {
        Should.Throw<ArgumentException>(() => new GeneralMatrixDecimal(columns, rows).Trace());
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixTraceTheoryData))]
    public void Trace_Should_Return_Trace_Of_Matrix(GeneralMatrixDecimal matrix, decimal expected)
    {
        matrix.Trace().ShouldBe(expected);
    }

    [Theory]
    [InlineData(2, 3)]
    public void Determinant_Should_Throw_ArgumentException_If_Matrix_Not_Square(int columns, int rows)
    {
        Should.Throw<ArgumentException>(() => new GeneralMatrixDecimal(columns, rows).Determinant());
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixDeterminantTheoryData))]
    public void Determinant_Should_Return_Determinant_Of_Matrix(GeneralMatrixDecimal matrix, decimal expected)
    {
        System.Math.Round(matrix.Determinant(), 26).ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixRankTheoryData))]
    public void Rank_Should_Return_Rank_Of_Matrix(GeneralMatrixDecimal matrix, int expected)
    {
        matrix.Rank().ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixRankTheoryData))]
    public void Nullity_Should_Return_Nullity_Of_Matrix(GeneralMatrixDecimal matrix, int expectedRank)
    {
        matrix.Nullity().ShouldBe(matrix.Columns - expectedRank);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixInverseTheoryData))]
    public void Inverse_Should_Return_Inverse_Of_Matrix(GeneralMatrixDecimal m, GeneralMatrixDecimal expected)
    {
        m.Inverse()
            .ShouldMatch(expected);
    }

    [Fact]
    public void Inverse_Should_Throw_Exception()
    {
        Should.Throw<ArgumentException>(() =>
            new GeneralMatrixDecimal([[1M, -2M, 3M], [2M, -3M, 5M], [1M, 1M, 0M]])
                .Inverse());
    }

    [Theory]
    [MemberData(nameof(TestEigenValuesAndVectors))]
    public void Eigenvalues_Should_Return_Eigenvalues(int r, decimal[] m, GeneralComplexNumberDecimal[] expectedValues, ComplexMatrixDecimal[] _)
    {
        var eigenvalues = new GeneralMatrixDecimal(new GeneralMatrix<decimal>(r, m)).Eigenvalues();
        eigenvalues.Select(x => x.Round(15)).ToArray().ShouldBeEquivalentTo(expectedValues);
    }

    [Theory]
    [MemberData(nameof(TestEigenValuesAndVectors))]
    public void Eigenvectors_Should_Return_Eigenvectors(int r, decimal[] m, GeneralComplexNumberDecimal[] _, ComplexMatrixDecimal[] expectedVectors)
    {
        var eigenvaluesAndVectors = new GeneralMatrixDecimal(new GeneralMatrix<decimal>(r, m)).Eigenvectors();
        eigenvaluesAndVectors.Select(x => x.Round(15)).ToArray().ShouldBeEquivalentTo(expectedVectors);
    }

    [Theory]
    [MemberData(nameof(TestEigenValuesAndVectors))]
    public void EigenPairs_Should_Return_EigenPairs(int r, decimal[] m, GeneralComplexNumberDecimal[] expectedValues, ComplexMatrixDecimal[] expectedVectors)
    {
        var eigenvaluesAndVectors = new GeneralMatrixDecimal(new GeneralMatrix<decimal>(r, m)).EigenPairs();
        eigenvaluesAndVectors.Select(x => x.Value.Round(15)).ToArray().ShouldBeEquivalentTo(expectedValues);
        eigenvaluesAndVectors.Select(x => x.Matrix.Round(15)).ToArray().ShouldBeEquivalentTo(expectedVectors);
    }

    [Theory]
    [MemberData(nameof(TestScalarAdditionTheoryData))]
    public void Operator_Add_Should_Add_Decimal_To_Matrix(GeneralMatrixDecimal m, decimal value, GeneralMatrixDecimal expected)
    {
        (m + value)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestScalarAdditionTheoryData))]
    public void Operator_Add_Should_Add_Matrix_To_Decimal(GeneralMatrixDecimal m, decimal value, GeneralMatrixDecimal expected)
    {
        (value + m)
            .ShouldMatch(expected);
    }

    [Theory]
    [InlineData(3, 2, 2, 2)]
    [InlineData(3, 2, 3, 3)]
    public void Operator_Add_Should_Throw_ArgumentException_If_Rows_Or_Columns_Mismatch(int columns1, int rows1, int columns2, int rows2)
    {
        Should.Throw<ArgumentException>(() => new GeneralMatrixDecimal(columns1, rows1) + new GeneralMatrixDecimal(columns2, rows2));
    }

    [Theory]
    [MemberData(nameof(TestAdditionTheoryData))]
    public void Operator_Add_Should_Add_Matrices(GeneralMatrixDecimal m1, GeneralMatrixDecimal m2, GeneralMatrixDecimal expected)
    {
        (m1 + m2)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixTheoryData))]
    public void Operator_Copy_Should_Copy_Matrix(GeneralMatrixDecimal matrix)
    {
        (+matrix)
            .ShouldMatch(matrix);
    }

    [Theory]
    [MemberData(nameof(TestScalarSubtractionTheoryData))]
    public void Operator_Subtract_Should_Subtract_Decimal_From_Matrix(GeneralMatrixDecimal m, decimal value, GeneralMatrixDecimal expected)
    {
        (m - value)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestSubtractionScalarTheoryData))]
    public void Operator_Subtract_Should_Subtract_Matrix_From_Decimal(decimal value, GeneralMatrixDecimal m, GeneralMatrixDecimal expected)
    {
        (value - m)
            .ShouldMatch(expected);
    }

    [Theory]
    [InlineData(3, 2, 2, 2)]
    [InlineData(3, 2, 3, 3)]
    public void Operator_Subtract_Should_Throw_ArgumentException_If_Rows_Or_Columns_Mismatch(int columns1, int rows1, int columns2, int rows2)
    {
        Should.Throw<ArgumentException>(() => new GeneralMatrixDecimal(columns1, rows1) - new GeneralMatrixDecimal(columns2, rows2));
    }

    [Theory]
    [MemberData(nameof(TestSubtractionTheoryData))]
    public void Operator_Subtract_Should_Add_Matrices(GeneralMatrixDecimal m1, GeneralMatrixDecimal m2, GeneralMatrixDecimal expected)
    {
        (m1 - m2)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestGeneralMatrixTheoryData))]
    public void Operator_Negate_Should_Negate_Matrix(GeneralMatrixDecimal matrix)
    {
        (-matrix)
            .ShouldMatch(new GeneralMatrixDecimal(new GeneralMatrix<decimal>(matrix.Columns, [.. matrix.Matrix.Values.Select(v => -v)])));
    }

    [Theory]
    [MemberData(nameof(TestScalarMultiplicationTheoryData))]
    public void Operator_Multiply_Should_Multiply_Decimal_From_Matrix(GeneralMatrixDecimal m, decimal value, GeneralMatrixDecimal expected)
    {
        (m * value)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestScalarMultiplicationTheoryData))]
    public void Operator_Multiply_Should_Multiply_Matrix_From_Decimal(GeneralMatrixDecimal m, decimal value, GeneralMatrixDecimal expected)
    {
        (value * m)
            .ShouldMatch(expected);
    }

    [Theory]
    [InlineData(3, 2, 3, 2)]
    [InlineData(3, 2, 3, 4)]
    public void Operator_Multiply_Should_Throw_ArgumentException_If_Rows_And_Columns_Mismatch(int columns1, int rows1, int columns2, int rows2)
    {
        Should.Throw<ArgumentException>(() => new GeneralMatrixDecimal(columns1, rows1) * new GeneralMatrixDecimal(columns2, rows2));
    }

    [Theory]
    [MemberData(nameof(TestMultiplicationTheoryData))]
    public void Operator_Multiple_Should_Multiple_Matrices(GeneralMatrixDecimal m1, GeneralMatrixDecimal m2, GeneralMatrixDecimal expected)
    {
        (m1 * m2)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestScalarDivisionTheoryData))]
    public void Operator_Divide_Should_Divide_Matrix_By_Decimal(GeneralMatrixDecimal m, decimal value, GeneralMatrixDecimal expected)
    {
        (m / value)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestDivisionScalarTheoryData))]
    public void Operator_Divide_Should_Divide_Decimal_By_Matrix(decimal value, GeneralMatrixDecimal m, GeneralMatrixDecimal expected)
    {
        (value / m)
            .ShouldMatch(expected);
    }

    [Theory]
    [MemberData(nameof(TestMatrixRoundTheoryData))]
    public void Round_Should_Get_Round(GeneralMatrixDecimal z, GeneralMatrixDecimal expected)
    {
        var result = z.Round();
        result.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestMatrixRoundDigitsTheoryData))]
    public void RoundDigits_Should_Get_RoundDigits(GeneralMatrixDecimal z, int digits, GeneralMatrixDecimal expected)
    {
        var result = z.Round(digits);
        result.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestMatrixRoundAlgorithmTheoryData))]
    public void RoundAlgorithm_Should_Get_RoundAlgorithm(GeneralMatrixDecimal z, MidpointRounding algorithm, GeneralMatrixDecimal expected)
    {
        var result = z.Round(algorithm);
        result.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TestMatrixRoundDigitsAlgorithmTheoryData))]
    public void RoundDigitsAlgorithm_Should_Get_RoundDigitsAlgorithm(GeneralMatrixDecimal z, int digits, MidpointRounding algorithm, GeneralMatrixDecimal expected)
    {
        var result = z.Round(digits, algorithm);
        result.ShouldBe(expected);
    }

    #region Test Data

    public const decimal TestValue = 10.1M;
    public const decimal TestValueNeg5_5 = -TestValue5_5;
    public const decimal TestValueNeg5 = -TestValue5;
    public static readonly GeneralComplexNumberDecimal TestValueNeg5i = (GeneralComplexNumberDecimal)TestValueNeg5;
    public const decimal TestValueNeg4 = -TestValue4;
    public static readonly GeneralComplexNumberDecimal TestValueNeg4i = (GeneralComplexNumberDecimal)TestValueNeg4;
    public const decimal TestValueNeg3_3 = -TestValue3_3;
    public const decimal TestValueNeg3 = -TestValue3;
    public static readonly GeneralComplexNumberDecimal TestValueNeg3i = (GeneralComplexNumberDecimal)TestValueNeg3;
    public const decimal TestValueNeg2_2 = -TestValue2_2;
    public const decimal TestValueNeg2 = -TestValue2;
    public static readonly GeneralComplexNumberDecimal TestValueNeg2i = (GeneralComplexNumberDecimal)TestValueNeg2;
    public const decimal TestValueNeg1_1 = -TestValue1_1;
    public const decimal TestValueNeg1 = -TestValue1;
    public static readonly GeneralComplexNumberDecimal TestValueNeg1i = (GeneralComplexNumberDecimal)TestValueNeg1;
    public const decimal TestValue0 = 0.0M;
    public static readonly GeneralComplexNumberDecimal TestValue0i = (GeneralComplexNumberDecimal)TestValue0;
    public const decimal TestValue1 = 1.0M;
    public static readonly GeneralComplexNumberDecimal TestValue1i = (GeneralComplexNumberDecimal)TestValue1;
    public const decimal TestValue1_1 = 1.1M;
    public const decimal TestValue2 = 2.0M;
    public static readonly GeneralComplexNumberDecimal TestValue2i = (GeneralComplexNumberDecimal)TestValue2;
    public const decimal TestValue2_2 = 2.2M;
    public const decimal TestValue3 = 3.0M;
    public static readonly GeneralComplexNumberDecimal TestValue3i = (GeneralComplexNumberDecimal)TestValue3;
    public const decimal TestValue3_3 = 3.3M;
    public const decimal TestValue4 = 4.0M;
    public static readonly GeneralComplexNumberDecimal TestValue4i = (GeneralComplexNumberDecimal)TestValue4;
    public const decimal TestValue4_4 = 4.4M;
    public const decimal TestValue5 = 5.0M;
    public static readonly GeneralComplexNumberDecimal TestValue5i = (GeneralComplexNumberDecimal)TestValue5;
    public const decimal TestValue5_5 = 5.5M;
    public const decimal TestValue6_6 = 6.6M;
    public const decimal TestValue7_7 = 7.7M;
    public const decimal TestValue8 = 8.0M;
    public static readonly GeneralComplexNumberDecimal TestValue8i = (GeneralComplexNumberDecimal)TestValue8;
    public const decimal TestValue8_8 = 8.8M;
    public const decimal TestValue20_2 = 20.2M;

    private static readonly IFormatProvider FormatProvider = new CultureInfo("it-IT");

    public static readonly TheoryData<GeneralMatrixDecimal> TestGeneralMatrixTheoryData =
        new(new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]));

    public static readonly TheoryData<GeneralMatrixDecimal, string> TestToStringTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue], [TestValueNeg1, TestValue2]]), "((1.1|10.1)(-1.0|2.0))" },
            { new GeneralMatrixDecimal([[TestValue1_1], [TestValueNeg1]]), "((1.1)(-1.0))" },
            { new GeneralMatrixDecimal([[TestValue0, TestValueNeg4], [TestValue2, TestValue2]]), "((0.0|-4.0)(2.0|2.0))" }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, string?, string> TestToStringFormatTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue], [TestValueNeg1, TestValue2]]), "#0.00", "((1.10|10.10)(-1.00|2.00))" },
            { new GeneralMatrixDecimal([[TestValue1_1], [TestValueNeg1]]), " #0.00;-#0.00", "(( 1.10)(-1.00))" },
            { new GeneralMatrixDecimal([[TestValue0, TestValueNeg4], [TestValue2, TestValue2]]), "#0.00", "((0.00|-4.00)(2.00|2.00))" }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, IFormatProvider?, string> TestToStringProviderTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue], [TestValueNeg1, TestValue2]]), FormatProvider, "((1,1|10,1)(-1,0|2,0))" },
            { new GeneralMatrixDecimal([[TestValue1_1], [TestValueNeg1]]), FormatProvider, "((1,1)(-1,0))" },
            { new GeneralMatrixDecimal([[TestValue0, TestValueNeg4], [TestValue2, TestValue2]]), FormatProvider, "((0,0|-4,0)(2,0|2,0))" }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, string?, IFormatProvider?, string> TestToStringFormatProviderTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue], [TestValueNeg1, TestValue2]]), "#0.00", FormatProvider, "((1,10|10,10)(-1,00|2,00))" },
            { new GeneralMatrixDecimal([[TestValue1_1], [TestValueNeg1]]), " #0.00;-#0.00", FormatProvider, "(( 1,10)(-1,00))" },
            { new GeneralMatrixDecimal([[TestValue0, TestValueNeg4], [TestValue2, TestValue2]]), "#0.00", FormatProvider, "((0,00|-4,00)(2,00|2,00))" }
        };

    public static readonly TheoryData<string, GeneralMatrixDecimal> ParseTestData = new()
    {
        { "()", new GeneralMatrixDecimal([]) },
        { "2", new GeneralMatrixDecimal([[TestValue2]]) },
        { "2.2", new GeneralMatrixDecimal([[TestValue2_2]]) },
        { "-1.0", new GeneralMatrixDecimal([[TestValueNeg1]]) },
        { "+2.2", new GeneralMatrixDecimal([[TestValue2_2]]) },
        { "((1.1)(2.2))", new GeneralMatrixDecimal([[TestValue1_1],[TestValue2_2]]) },
        { "((+1.1|-2.2)(2.2|-1.1))", new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2],[TestValue2_2, TestValueNeg1_1]]) },
        { "( ( +1.1 | -2.2 ) ( 2.2 | -1.1 ) )", new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2],[TestValue2_2, TestValueNeg1_1]]) }
    };

    public static readonly TheoryData<string, IFormatProvider?, GeneralMatrixDecimal> ParseProviderTestData = new()
    {
        { "()", FormatProvider, new GeneralMatrixDecimal([]) },
        { "2", FormatProvider, new GeneralMatrixDecimal([[TestValue2]]) },
        { "2,2", FormatProvider, new GeneralMatrixDecimal([[TestValue2_2]]) },
        { "-1,0", FormatProvider, new GeneralMatrixDecimal([[TestValueNeg1]]) },
        { "+2,2", FormatProvider, new GeneralMatrixDecimal([[TestValue2_2]]) },
        { "((1,1)(2,2))", FormatProvider, new GeneralMatrixDecimal([[TestValue1_1],[TestValue2_2]]) },
        { "((+1,1|-2,2)(2,2|-1,1))", FormatProvider, new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2],[TestValue2_2, TestValueNeg1_1]]) },
        { "( ( +1,1 | -2,2 ) ( 2,2 | -1,1 ) )", FormatProvider, new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2],[TestValue2_2, TestValueNeg1_1]]) }
    };

    public static readonly TheoryData<string, bool, GeneralMatrixDecimal> TryParseTestData = new()
    {
        { "()", true, new GeneralMatrixDecimal([]) },
        { "( )", true, new GeneralMatrixDecimal([]) },
        { "2", true, new GeneralMatrixDecimal([[TestValue2]]) },
        { "2.2", true, new GeneralMatrixDecimal([[TestValue2_2]]) },
        { "-1.0", true, new GeneralMatrixDecimal([[TestValueNeg1]]) },
        { "+2.2", true, new GeneralMatrixDecimal([[TestValue2_2]]) },
        { "((1.1)(2.2))", true, new GeneralMatrixDecimal([[TestValue1_1],[TestValue2_2]]) },
        { "((+1.1|-2.2)(2.2|-1.1))", true, new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2],[TestValue2_2, TestValueNeg1_1]]) },
        { "( ( +1.1 | -2.2 ) ( 2.2 | -1.1 ) )", true, new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2],[TestValue2_2, TestValueNeg1_1]]) },
        { "", false, new GeneralMatrixDecimal([]) },
        { "(2", false, new GeneralMatrixDecimal([]) },
        { "2)", false, new GeneralMatrixDecimal([]) },
        { "(2)", false, new GeneralMatrixDecimal([]) },
        { "(()(2.2))", false, new GeneralMatrixDecimal([]) },
        { "((1.1)( ))", false, new GeneralMatrixDecimal([]) },
        { "(1.1)(2.2))", false, new GeneralMatrixDecimal([]) },
        { "((1.1(2.2))", false, new GeneralMatrixDecimal([]) },
        { "((1.1)2.2))", false, new GeneralMatrixDecimal([]) },
        { "((1.1)(2.2)", false, new GeneralMatrixDecimal([]) },
        { "((1.1|)(2.2|-1.1))", false, new GeneralMatrixDecimal([]) },
        { "((1.1|-2.2)(|-1.1))", false, new GeneralMatrixDecimal([]) },
        { "((|-2.2)(|-1.1))", false, new GeneralMatrixDecimal([]) }
    };

    public static readonly TheoryData<string, IFormatProvider?, bool, GeneralMatrixDecimal> TryParseProviderTestData = new()
    {
        { "()", FormatProvider, true, new GeneralMatrixDecimal([]) },
        { "( )", FormatProvider, true, new GeneralMatrixDecimal([]) },
        { "2", FormatProvider, true, new GeneralMatrixDecimal([[TestValue2]]) },
        { "2,2", FormatProvider, true, new GeneralMatrixDecimal([[TestValue2_2]]) },
        { "-1,0", FormatProvider, true, new GeneralMatrixDecimal([[TestValueNeg1]]) },
        { "+2,2", FormatProvider, true, new GeneralMatrixDecimal([[TestValue2_2]]) },
        { "((1,1)(2,2))", FormatProvider, true, new GeneralMatrixDecimal([[TestValue1_1],[TestValue2_2]]) },
        { "((+1,1|-2,2)(2,2|-1,1))", FormatProvider, true, new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2],[TestValue2_2, TestValueNeg1_1]]) },
        { "( ( +1,1 | -2,2 ) ( 2,2 | -1,1 ) )", FormatProvider, true, new GeneralMatrixDecimal([[TestValue1_1, TestValueNeg2_2],[TestValue2_2, TestValueNeg1_1]]) },
        { "", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "(2", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "2)", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "(2)", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "(()(2,2))", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "((1,1)( ))", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "(1,1)(2,2))", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "((1,1(2,2))", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "((1,1)2,2))", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "((1,1)(2,2)", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "((1,1|)(2,2|-1,1))", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "((1,1|-2,2)(|-1,1))", FormatProvider, false, new GeneralMatrixDecimal([]) },
        { "((|-2,2)(|-1,1))", FormatProvider, false, new GeneralMatrixDecimal([]) }
    };

    public static readonly TheoryData<GeneralMatrixDecimal, object?, bool> TestGeneralMatrixEqualityTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), null, false },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), TestValue1_1, false },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDouble([[(double)TestValue1_1, (double)TestValue2_2], [(double)TestValue3_3, (double)TestValue4_4]]), false },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue], [TestValue3_3, TestValue4_4, TestValue]]), false },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue5_5]]), false },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), true }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, GeneralMatrixDecimal, bool> TestGeneralMatrixDecimalEqualityTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue], [TestValue3_3, TestValue4_4, TestValue]]), false },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue5_5]]), false },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), true }
        };

    public static readonly TheoryData<IEnumerable<IEnumerable<decimal>>, GeneralMatrixDecimal> TestMatrixTheoryData =
        new()
        {
            { [[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]], new GeneralMatrixDecimal(new GeneralMatrix<decimal>(3, [TestValue1_1, TestValue2_2, TestValue3_3, TestValue4_4, TestValue5_5, TestValue6_6])) },
            { [[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4], [TestValue5_5, TestValue6_6]], new GeneralMatrixDecimal(new GeneralMatrix<decimal>(3, [TestValue1_1, TestValue2_2, TestValue3_3, TestValue4_4, TestValue0, TestValue0, TestValue5_5, TestValue6_6, TestValue0])) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, GeneralMatrixDecimal> TestGeneralMatrixTransposeTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue4_4], [TestValue2_2, TestValue5_5], [TestValue3_3, TestValue6_6]]) },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue4_4], [TestValue2_2, TestValue5_5], [TestValue3_3, TestValue6_6]]) },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue4_4], [TestValue2_2, TestValue5_5], [TestValue3_3, TestValue6_6]]), new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, decimal> TestGeneralMatrixTraceTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), TestValue1_1 + TestValue4_4 }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, decimal> TestGeneralMatrixDeterminantTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), -2.42M },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4, TestValue5_5]]), 10.648M },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue1_1, TestValue1_1], [TestValue1_1, TestValue1_1, TestValue1_1], [TestValue1_1, TestValue1_1, TestValue1_1]]), 0.0M },
            { new GeneralMatrixDecimal([[TestValue0, TestValue0, TestValue1_1], [TestValue3_3, TestValue2_2, TestValue1_1], [TestValue1_1, TestValue2_2, TestValue3_3]]), 5.324M },
            { new GeneralMatrixDecimal([[TestValue2, TestValue3, TestValue4, TestValue0], [TestValue5, TestValue2, TestValue4, TestValue3], [TestValue2, TestValue2, TestValue3, TestValue4], [TestValue5, TestValue3, TestValue2, TestValue4]]), -119.0M }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, int> TestGeneralMatrixRankTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), 2 },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4, TestValue5_5]]), 3 },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue1_1, TestValue1_1], [TestValue1_1, TestValue1_1, TestValue1_1], [TestValue1_1, TestValue1_1, TestValue1_1]]), 1 },
            { new GeneralMatrixDecimal([[TestValue2_2, TestValue3_3, TestValue0], [TestValueNeg2_2, TestValueNeg3_3, TestValue0]]), 1 },
            { new GeneralMatrixDecimal([[TestValue2_2, TestValueNeg2_2], [TestValue3_3, TestValueNeg3_3], [TestValue0, TestValue0]]), 1 },
            { new GeneralMatrixDecimal([[TestValue2, TestValue4_4, TestValue0], [TestValue4, TestValue8_8, TestValue3]]), 2 },
            { new GeneralMatrixDecimal([[TestValue2, TestValue4], [TestValue4_4, TestValue8_8], [TestValue0, TestValue3]]), 2 }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, GeneralMatrixDecimal> TestGeneralMatrixInverseTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDecimal([[-1.8181818181818181818181818182M, 0.9090909090909090909090909091M], [1.3636363636363636363636363636M, -0.4545454545454545454545454545M]]) },
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4, TestValue5_5]]), new GeneralMatrixDecimal([[-0.3409090909090909090909090910M, 0.2272727272727272727272727272M, 0.1136363636363636363636363637M], [-1.5909090909090909090909090908M, -0.4545454545454545454545454545M, 1.1363636363636363636363636363M], [1.4772727272727272727272727271M, 0.2272727272727272727272727272M, -0.7954545454545454545454545453M]]) }
        };

    public static readonly TheoryData<int, decimal[], GeneralComplexNumberDecimal[], ComplexMatrixDecimal[]> TestEigenValuesAndVectors =
        new()
        {
            { 0, [], [], [] },
            { 1, [TestValue0], [TestValue0i], [new ComplexMatrixDecimal([[TestValue1i]])] },
            { 1, [TestValue4], [TestValue4i], [new ComplexMatrixDecimal([[TestValue1i]])] },

            { 2, [TestValue0, TestValue0, TestValue0, TestValue0], [TestValue0i, TestValue0i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue4, TestValue0, TestValue0, TestValue0], [TestValue4i, TestValue0i], [new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]]), new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]])] },
            { 2, [TestValue0, TestValue4, TestValue0, TestValue0], [TestValue0i, TestValue0i], [new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue0, TestValue0, TestValue4, TestValue0], [TestValue0i, TestValue0i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]])] },
            { 2, [TestValue0, TestValue0, TestValue0, TestValue4], [TestValue4i, TestValue0i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue4, TestValue4, TestValue0, TestValue0], [TestValue4i, TestValue0i], [new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]]), new ComplexMatrixDecimal([[TestValueNeg1i], [TestValue1i]])] },
            { 2, [TestValue4, TestValue0, TestValue4, TestValue0], [TestValue4i, TestValue0i], [new ComplexMatrixDecimal([[TestValue1i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]])] },
            { 2, [TestValue4, TestValue0, TestValue0, TestValue4], [TestValue4i, TestValue4i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue0, TestValue4, TestValue4, TestValue0], [TestValueNeg4i, TestValue4i], [new ComplexMatrixDecimal([[TestValueNeg1i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue1i]])] },
            { 2, [TestValue0, TestValue4, TestValue0, TestValue4], [TestValue4i, TestValue0i], [new ComplexMatrixDecimal([[TestValue1i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue0, TestValue0, TestValue4, TestValue4], [TestValue4i, TestValue0i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValueNeg1i], [TestValue1i]])] },
            { 2, [TestValue4, TestValue4, TestValue4, TestValue0], [(GeneralComplexNumberDecimal)(-2.472135954999579M), (GeneralComplexNumberDecimal)6.472135954999579M], [new ComplexMatrixDecimal([[(GeneralComplexNumberDecimal)(-0.618033988749895M)], [TestValue1i]]), new ComplexMatrixDecimal([[(GeneralComplexNumberDecimal)1.618033988749895M], [TestValue1i]])] },
            { 2, [TestValue4, TestValue4, TestValue0, TestValue4], [TestValue4i, TestValue4i], [new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue4, TestValue0, TestValue4, TestValue4], [TestValue4i, TestValue4i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]])] },
            { 2, [TestValue0, TestValue4, TestValue4, TestValue4], [(GeneralComplexNumberDecimal)(-2.472135954999579M), (GeneralComplexNumberDecimal)6.472135954999579M], [new ComplexMatrixDecimal([[(GeneralComplexNumberDecimal)(-1.618033988749895M)], [TestValue1i]]), new ComplexMatrixDecimal([[(GeneralComplexNumberDecimal)0.618033988749895M], [TestValue1i]])] },
            { 2, [TestValue4, TestValue4, TestValue4, TestValue4], [TestValue8i, TestValue0i], [new ComplexMatrixDecimal([[TestValue1i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValueNeg1i], [TestValue1i]])] },
            { 2, [TestValue1, TestValue2, TestValue0, TestValue0], [TestValue1i, TestValue0i], [new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]]), new ComplexMatrixDecimal([[TestValueNeg2i], [TestValue1i]])] },
            { 2, [TestValue1, TestValue0, TestValueNeg3, TestValue0], [TestValue1i, TestValue0i], [new ComplexMatrixDecimal([[TestValueNeg1i], [TestValue3i]]), new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]])] },
            { 2, [TestValue0, TestValue2, TestValueNeg3, TestValue0], [new GeneralComplexNumberDecimal(TestValue0, -2.449489742783178M), new GeneralComplexNumberDecimal(TestValue0, 2.449489742783178M)], [new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(TestValue0, 0.816496580927726M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]]), new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(TestValue0, -0.816496580927726M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]])] },
            { 2, [TestValue1, TestValue0, TestValue0, TestValueNeg4], [TestValueNeg4i, TestValue1i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue0, TestValue2, TestValue0, TestValueNeg4], [TestValueNeg4i, TestValue0i], [new ComplexMatrixDecimal([[TestValueNeg1i], [TestValue2i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue0, TestValue0, TestValueNeg3, TestValueNeg4], [TestValueNeg4i, TestValue0i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValueNeg4i], [TestValue3i]])] },
            { 2, [TestValue1, TestValue2, TestValueNeg3, TestValue0], [new GeneralComplexNumberDecimal(0.5M, -2.39791576165636M), new GeneralComplexNumberDecimal(0.5M, 2.39791576165636M)], [new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(-0.166666666666667M, 0.799305253885453M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]]), new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(-0.166666666666667M, -0.799305253885453M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]])] },
            { 2, [TestValue1, TestValue2, TestValue0, TestValueNeg4], [TestValueNeg4i, TestValue1i], [new ComplexMatrixDecimal([[TestValueNeg2i], [TestValue5i]]), new ComplexMatrixDecimal([[TestValue1i], [TestValue0i]])] },
            { 2, [TestValue1, TestValue0, TestValueNeg3, TestValueNeg4], [TestValueNeg4i, TestValue1i], [new ComplexMatrixDecimal([[TestValue0i], [TestValue1i]]), new ComplexMatrixDecimal([[TestValueNeg5i], [TestValue3i]])] },
            { 2, [TestValue0, TestValue2, TestValueNeg3, TestValueNeg4], [new GeneralComplexNumberDecimal(TestValueNeg2, -1.414213562373095M), new GeneralComplexNumberDecimal(TestValueNeg2, 1.414213562373095M)], [new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(-0.666666666666667M, 0.471404520791032M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]]), new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(-0.666666666666667M, -0.471404520791032M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]])] },
            { 2, [TestValue1, TestValue2, TestValueNeg3, TestValueNeg4], [TestValueNeg2i, TestValueNeg1i], [new ComplexMatrixDecimal([[TestValueNeg2i], [TestValue3i]]), new ComplexMatrixDecimal([[TestValueNeg1i], [TestValue1i]])] },
            { 2, [TestValue4, TestValue3, TestValueNeg2, TestValueNeg3], [TestValueNeg2i, TestValue3i], [new ComplexMatrixDecimal([[TestValueNeg1i], [TestValue2i]]), new ComplexMatrixDecimal([[TestValueNeg3i], [TestValue1i]])] },
            { 2, [TestValueNeg2, TestValueNeg1, TestValue3, TestValueNeg1], [new GeneralComplexNumberDecimal(-1.5M, -1.6583123951777M), new GeneralComplexNumberDecimal(-1.5M, 1.6583123951777M)], [new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(-0.166666666666667M, -0.552770798392567M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]]), new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(-0.166666666666667M, 0.552770798392567M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]])] },
            { 2, [TestValue5_5, TestValue4_4, TestValue3_3, TestValueNeg2_2], [(GeneralComplexNumberDecimal)(-3.766871790987858M), (GeneralComplexNumberDecimal)7.066871790987858M], [new ComplexMatrixDecimal([[(GeneralComplexNumberDecimal)(-0.474809633632684)], [TestValue1i]]), new ComplexMatrixDecimal([[(GeneralComplexNumberDecimal)2.808142966966017M], [TestValue1i]])] },
            { 2, [TestValueNeg5_5, TestValue4_4, TestValueNeg3_3, TestValueNeg2_2], [new GeneralComplexNumberDecimal(-3.85M, -3.434748899119119M), new GeneralComplexNumberDecimal(-3.85M, 3.434748899119119M)], [new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(0.5M, 1.040832999733066M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]]), new ComplexMatrixDecimal([[new GeneralComplexNumberDecimal(0.5M, -1.040832999733066M)], [new GeneralComplexNumberDecimal(TestValue1, TestValue0)]])] }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, decimal, GeneralMatrixDecimal> TestScalarAdditionTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), TestValue20_2, new GeneralMatrixDecimal([[TestValue1_1 + TestValue20_2, TestValue2_2 + TestValue20_2, TestValue3_3 + TestValue20_2], [TestValue4_4 + TestValue20_2, TestValue5_5 + TestValue20_2, TestValue6_6 + TestValue20_2]]) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, GeneralMatrixDecimal, GeneralMatrixDecimal> TestAdditionTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), new GeneralMatrixDecimal([[TestValue2_2, TestValue3_3, TestValue4_4], [TestValue5_5, TestValue6_6, TestValue7_7]]), new GeneralMatrixDecimal([[TestValue1_1 + TestValue2_2, TestValue2_2 + TestValue3_3, TestValue3_3 + TestValue4_4], [TestValue4_4 + TestValue5_5, TestValue5_5 + TestValue6_6, TestValue6_6 + TestValue7_7]]) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, decimal, GeneralMatrixDecimal> TestScalarSubtractionTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), TestValue20_2, new GeneralMatrixDecimal([[TestValue1_1 - TestValue20_2, TestValue2_2 - TestValue20_2, TestValue3_3 - TestValue20_2], [TestValue4_4 - TestValue20_2, TestValue5_5 - TestValue20_2, TestValue6_6 - TestValue20_2]]) }
        };

    public static readonly TheoryData<decimal, GeneralMatrixDecimal, GeneralMatrixDecimal> TestSubtractionScalarTheoryData =
        new()
        {
            { TestValue20_2, new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), new GeneralMatrixDecimal([[TestValue20_2 - TestValue1_1, TestValue20_2 - TestValue2_2, TestValue20_2 - TestValue3_3], [TestValue20_2 - TestValue4_4, TestValue20_2 - TestValue5_5, TestValue20_2 - TestValue6_6]]) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, GeneralMatrixDecimal, GeneralMatrixDecimal> TestSubtractionTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), new GeneralMatrixDecimal([[TestValue2_2, TestValue3_3, TestValue4_4], [TestValue5_5, TestValue6_6, TestValue7_7]]), new GeneralMatrixDecimal([[TestValue1_1 - TestValue2_2, TestValue2_2 - TestValue3_3, TestValue3_3 - TestValue4_4], [TestValue4_4 - TestValue5_5, TestValue5_5 - TestValue6_6, TestValue6_6 - TestValue7_7]]) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, decimal, GeneralMatrixDecimal> TestScalarMultiplicationTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), TestValue20_2, new GeneralMatrixDecimal([[TestValue1_1 * TestValue20_2, TestValue2_2 * TestValue20_2, TestValue3_3 * TestValue20_2], [TestValue4_4 * TestValue20_2, TestValue5_5 * TestValue20_2, TestValue6_6 * TestValue20_2]]) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, GeneralMatrixDecimal, GeneralMatrixDecimal> TestMultiplicationTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2], [TestValue3_3, TestValue4_4]]), new GeneralMatrixDecimal([[TestValue5_5, TestValue6_6], [TestValue7_7, TestValue8_8]]), new GeneralMatrixDecimal([[TestValue1_1 * TestValue5_5 + TestValue2_2 * TestValue7_7, TestValue1_1 * TestValue6_6 + TestValue2_2 * TestValue8_8], [TestValue3_3 * TestValue5_5 + TestValue4_4 * TestValue7_7, TestValue3_3 * TestValue6_6 + TestValue4_4 * TestValue8_8]]) },
            { new GeneralMatrixDecimal([[TestValueNeg1, TestValue2, TestValue3], [TestValue4, TestValue0, TestValue5]]), new GeneralMatrixDecimal([[TestValue5, TestValueNeg1], [TestValueNeg4, TestValue0], [TestValue2, TestValue3]]), new GeneralMatrixDecimal([[TestValueNeg1 * TestValue5 + TestValue2 * TestValueNeg4 + TestValue3 * TestValue2, TestValueNeg1 * TestValueNeg1 + TestValue2 * TestValue0 + TestValue3 * TestValue3], [TestValue4 * TestValue5 + TestValue0 * TestValueNeg4 + TestValue5 * TestValue2, TestValue4 * TestValueNeg1 + TestValue0 * TestValue0 + TestValue5 * TestValue3]]) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, decimal, GeneralMatrixDecimal> TestScalarDivisionTheoryData =
        new()
        {
            { new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), TestValue20_2, new GeneralMatrixDecimal([[TestValue1_1 / TestValue20_2, TestValue2_2 / TestValue20_2, TestValue3_3 / TestValue20_2], [TestValue4_4 / TestValue20_2, TestValue5_5 / TestValue20_2, TestValue6_6 / TestValue20_2]]) }
        };

    public static readonly TheoryData<decimal, GeneralMatrixDecimal, GeneralMatrixDecimal> TestDivisionScalarTheoryData =
        new()
        {
            { TestValue20_2, new GeneralMatrixDecimal([[TestValue1_1, TestValue2_2, TestValue3_3], [TestValue4_4, TestValue5_5, TestValue6_6]]), new GeneralMatrixDecimal([[TestValue20_2 / TestValue1_1, TestValue20_2 / TestValue2_2, TestValue20_2 / TestValue3_3], [TestValue20_2 / TestValue4_4, TestValue20_2 / TestValue5_5, TestValue20_2 / TestValue6_6]]) }
        };

    public static readonly TheoryData<GeneralMatrixDecimal, GeneralMatrixDecimal> TestMatrixRoundTheoryData = new()
    {
        { new GeneralMatrixDecimal([[TestValue1_1], [TestValue2_2]]), new GeneralMatrixDecimal([[TestValue1], [TestValue2]]) },
        { new GeneralMatrixDecimal([[1.5M], [2.5M]]), new GeneralMatrixDecimal([[TestValue2], [TestValue2]]) },
        { new GeneralMatrixDecimal([[TestValueNeg1_1], [TestValueNeg2_2]]), new GeneralMatrixDecimal([[TestValueNeg1], [TestValueNeg2]]) },
        { new GeneralMatrixDecimal([[-1.5M], [-2.5M]]), new GeneralMatrixDecimal([[TestValueNeg2], [TestValueNeg2]]) }
    };

    public static readonly TheoryData<GeneralMatrixDecimal, int, GeneralMatrixDecimal> TestMatrixRoundDigitsTheoryData = new()
    {
        { new GeneralMatrixDecimal([[1.11M], [2.22M]]), 1, new GeneralMatrixDecimal([[1.1M], [2.2M]]) },
        { new GeneralMatrixDecimal([[1.115M], [2.225M]]), 2, new GeneralMatrixDecimal([[1.12M], [2.22M]]) },
        { new GeneralMatrixDecimal([[-1.11M], [-2.22M]]), 1, new GeneralMatrixDecimal([[-1.1M], [-2.2M]]) },
        { new GeneralMatrixDecimal([[-1.115M], [-2.225M]]), 2, new GeneralMatrixDecimal([[-1.12M], [-2.22M]]) }
    };

    public static readonly TheoryData<GeneralMatrixDecimal, MidpointRounding, GeneralMatrixDecimal> TestMatrixRoundAlgorithmTheoryData = new()
    {
        { new GeneralMatrixDecimal([[TestValue1_1], [TestValue2_2]]), MidpointRounding.AwayFromZero, new GeneralMatrixDecimal([[TestValue1], [TestValue2]]) },
        { new GeneralMatrixDecimal([[1.5M], [2.5M]]), MidpointRounding.AwayFromZero, new GeneralMatrixDecimal([[TestValue2], [TestValue3]]) },
        { new GeneralMatrixDecimal([[TestValueNeg1_1], [TestValueNeg2_2]]), MidpointRounding.AwayFromZero, new GeneralMatrixDecimal([[TestValueNeg1], [TestValueNeg2]]) },
        { new GeneralMatrixDecimal([[-1.5M], [-2.5M]]), MidpointRounding.AwayFromZero, new GeneralMatrixDecimal([[TestValueNeg2], [TestValueNeg3]]) }
    };

    public static readonly TheoryData<GeneralMatrixDecimal, int, MidpointRounding, GeneralMatrixDecimal> TestMatrixRoundDigitsAlgorithmTheoryData = new()
    {
        { new GeneralMatrixDecimal([[1.11M], [2.22M]]), 1, MidpointRounding.AwayFromZero, new GeneralMatrixDecimal([[1.1M], [2.2M]]) },
        { new GeneralMatrixDecimal([[1.15M], [2.25M]]), 1, MidpointRounding.AwayFromZero, new GeneralMatrixDecimal([[1.2M], [2.3M]]) },
        { new GeneralMatrixDecimal([[-1.11M], [-2.22M]]), 1, MidpointRounding.AwayFromZero, new GeneralMatrixDecimal([[-1.1M], [-2.2M]]) },
        { new GeneralMatrixDecimal([[-1.15M], [-2.25M]]), 1, MidpointRounding.AwayFromZero, new GeneralMatrixDecimal([[-1.2M], [-2.3M]]) }
    };

    #endregion
}
