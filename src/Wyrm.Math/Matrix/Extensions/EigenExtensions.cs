using Wyrm.Math.Formula.Base;
using Wyrm.Math.Matrix.Base;
using Wyrm.Math.TypeFunctions;

namespace Wyrm.Math.Matrix.Extensions;

internal static class EigenExtensions
{
    public static ICollection<EigenPair<T2, T3>> Eigenvectors<T1, T2, T3>(this GeneralMatrix<T1> matrix, ITypeFunctions<T1, T2, T3> funcs) where T1 : struct where T2 : struct where T3 : struct
    {
        if (!matrix.IsSquare()) throw new ArgumentException("Matrix isn't square.");

        var eigenvalues = matrix.Rows switch
        {
            0 => [],
            1 => [funcs.Cast(matrix[0, 0])],
            2 => matrix.QuadraticAlgorithm(funcs),
            3 => matrix.CubicAlgorithm(funcs),
            _ => matrix.QrAlgorithm(funcs)
        };

        return matrix.Rows switch
        {
            0 => [],
            1 => [new EigenPair<T2, T3>(eigenvalues.First(), funcs.ComplexMatrix(new GeneralMatrix<T2>([[funcs.Cast(funcs.One())]]))) ],
            2 => matrix.SimpleCayleyHamiltonVectors(eigenvalues.ElementAt(0), eigenvalues.ElementAt(1), funcs),
            3 => matrix.TrebleCayleyHamiltonVectors(eigenvalues.ElementAt(0), eigenvalues.ElementAt(1), eigenvalues.ElementAt(2), funcs),
            _ => matrix.GeneralCayleyHamiltonVectors(eigenvalues, funcs)
        };
    }

    private static ICollection<T2> QuadraticAlgorithm<T1, T2>(this GeneralMatrix<T1> matrix, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct =>
        Quadratic<T1, T2>.Roots(funcs.One(), funcs.Neg(matrix.Trace(funcs)), matrix.Determinant(funcs), funcs);

    private static ICollection<T2> CubicAlgorithm<T1, T2>(this GeneralMatrix<T1> matrix, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        var trace = matrix.Trace(funcs);
        var sqrC = funcs.Mul(funcs.NegHalf(), funcs.Sub(funcs.Mul(trace, trace), funcs.Mul(matrix, matrix).Trace(funcs)));
        return Cubic<T1, T2>.Roots(funcs.NegOne(), trace, sqrC, matrix.Determinant(funcs), funcs);
    }

    private static List<T2> QrAlgorithm<T1, T2>(this GeneralMatrix<T1> matrix, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        var matrixB = funcs.CopyAs(matrix);

        for (var iteration = 0; iteration < 1000; ++iteration)
        {
            if (matrixB.IsConvergent(funcs)) break;

            var (Q, R) = matrixB.QrDecomposition(funcs);
            matrixB = funcs.Mul(R, Q);
        }

        return [.. Enumerable.Range(0, matrix.Columns).Select(x => matrixB[x, x])];
    }

    private static bool IsConvergent<T1, T2>(this GeneralMatrix<T2> matrix, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        for (var row = 0; row < matrix.Rows; ++row)
        {
            for (var col = 0; col < matrix.Columns; ++col)
            {
                if (col == row) continue;
                if (funcs.AboveTolerance(matrix[col, row])) return false;
            }
        }
        return true;
    }

    private static (GeneralMatrix<T2> Q, GeneralMatrix<T2> R) QrDecomposition<T1, T2>(this GeneralMatrix<T2> matrix, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        var q = new GeneralMatrix<T2>(matrix.Columns, [..matrix.Values]);

        for (var col = 1; col < matrix.Columns; ++col)
        {
            var u = q.Column(col);
            var v = q.Column(col);

            for (var qCol = col - 1; qCol >= 0; --qCol)
            {
                var uk = q.Column(qCol);
                var p = funcs.Mul(uk, funcs.Div(uk.DotProduct(v, funcs), uk.DotProduct(uk, funcs)));
                u = funcs.Sub(u, p);
            }

            for (var row = 0; row < matrix.Rows; ++row)
            {
                q[col, row] = u[0, row];
            }
        }

        for (var qCol = 0; qCol < matrix.Columns; ++qCol)
        {
            var u = q.Column(qCol);
            var magnitude = funcs.Sqrt(u.DotProduct(u, funcs));

            for (var row = 0; row < matrix.Rows; ++row)
            {
                q[qCol, row] = funcs.Div(u[0, row], magnitude);
            }
        }

        var r = funcs.Mul(q.Transpose(), matrix);

        return (q, r);
    }

    private static T2 DotProduct<T1, T2>(this GeneralMatrix<T2> matrix1, GeneralMatrix<T2> matrix2, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        return Enumerable.Range(0, matrix1.Values.Length)
            .Select(x => funcs.Mul(matrix1.Values[x], matrix2.Values[x]))
            .Aggregate(funcs.Add);
    }

    private static List<EigenPair<T2, T3>> SimpleCayleyHamiltonVectors<T1, T2, T3>(this GeneralMatrix<T1> matrix, T2 eigenvalue0, T2 eigenvalue1, ITypeFunctions<T1, T2, T3> funcs) where T1 : struct where T2 : struct where T3 : struct =>
        [
            new EigenPair<T2, T3>(eigenvalue0, matrix.SimpleCayleyHamiltonVector(eigenvalue1, funcs)),
            new EigenPair<T2, T3>(eigenvalue1, matrix.SimpleCayleyHamiltonVector(eigenvalue0, funcs))
        ];

    private static T3 SimpleCayleyHamiltonVector<T1, T2, T3>(this GeneralMatrix<T1> matrix, T2 eigenvalue, ITypeFunctions<T1, T2, T3> funcs) where T1 : struct where T2 : struct where T3 : struct
    {
        var term = CayleyHamiltonTerm(matrix, eigenvalue, funcs);
        return funcs.ComplexMatrix(term.FirstNonZeroColumn(funcs).Normalise(funcs));
    }

    private static List<EigenPair<T2, T3>> TrebleCayleyHamiltonVectors<T1, T2, T3>(this GeneralMatrix<T1> matrix, T2 eigenvalue0, T2 eigenvalue1, T2 eigenvalue2, ITypeFunctions<T1, T2, T3> funcs) where T1 : struct where T2 : struct where T3 : struct =>
        [
            new EigenPair<T2, T3>(eigenvalue0, matrix.TrebleCayleyHamiltonVector(eigenvalue1, eigenvalue2, funcs)),
            new EigenPair<T2, T3>(eigenvalue1, matrix.TrebleCayleyHamiltonVector(eigenvalue0, eigenvalue2, funcs)),
            new EigenPair<T2, T3>(eigenvalue2, matrix.TrebleCayleyHamiltonVector(eigenvalue0, eigenvalue1, funcs))
        ];

    private static T3 TrebleCayleyHamiltonVector<T1, T2, T3>(this GeneralMatrix<T1> matrix, T2 eigenvalue0, T2 eigenvalue1, ITypeFunctions<T1, T2, T3> funcs) where T1 : struct where T2 : struct where T3 : struct
    {
        var term1 = CayleyHamiltonTerm(matrix, eigenvalue0, funcs);
        var term2 = CayleyHamiltonTerm(matrix, eigenvalue1, funcs);
        var term = funcs.Mul(term1, term2);

        return funcs.ComplexMatrix(term.FirstNonZeroColumn(funcs).Normalise(funcs));
    }

    private static List<EigenPair<T2, T3>> GeneralCayleyHamiltonVectors<T1, T2, T3>(this GeneralMatrix<T1> matrix, ICollection<T2> eigenvalues, ITypeFunctions<T1, T2, T3> funcs) where T1 : struct where T2 : struct where T3 : struct
    {
        var eigenPairs = new List<EigenPair<T2, T3>>();
        for (var index = 0; index < eigenvalues.Count; ++index)
        {
            var eigenvalue = eigenvalues.ElementAt(index);
            var altEigenvalues = new List<T2>();
            for (var alt = 0; alt < eigenvalues.Count; ++alt)
            {
                if (alt == index) continue;
                altEigenvalues.Add(eigenvalues.ElementAt(alt));
            }
            eigenPairs.Add(new EigenPair<T2, T3>(eigenvalue, matrix.GeneralCayleyHamiltonVector(altEigenvalues, funcs)));
        }
        return eigenPairs;
    }

    private static T3 GeneralCayleyHamiltonVector<T1, T2, T3>(this GeneralMatrix<T1> matrix, IList<T2> eigenvalues, ITypeFunctions<T1, T2, T3> funcs) where T1 : struct where T2 : struct where T3 : struct
    {
        var term = CayleyHamiltonTerm(matrix, eigenvalues[0], funcs);
        for (var index = 1; index < eigenvalues.Count; ++index)
        {
            term = funcs.Mul(term, CayleyHamiltonTerm(matrix, eigenvalues[index], funcs));
        }
        return funcs.ComplexMatrix(term.FirstNonZeroColumn(funcs).Normalise(funcs));
    }

    /*
    static double[,] Identity(int n)
    {
        double[,] I = new double[n, n];
        for (int i = 0; i < n; i++) I[i, i] = 1;
        return I;
    }

    static double[,] Subtract(double[,] A, double[,] B)
    {
        int n = A.GetLength(0);
        double[,] R = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                R[i, j] = A[i, j] - B[i, j];
        return R;
    }

    static double[,] Scale(double[,] A, double s)
    {
        int n = A.GetLength(0);
        double[,] R = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                R[i, j] = A[i, j] * s;
        return R;
    }

    static double[,] Multiply(double[,] A, double[,] B)
    {
        int n = A.GetLength(0);
        double[,] R = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                double sum = 0;
                for (int k = 0; k < n; k++)
                    sum += A[i, k] * B[k, j];
                R[i, j] = sum;
            }
        return R;
    }

    static double[] MultiplyVec(double[,] A, double[] v)
    {
        int n = A.GetLength(0);
        double[] r = new double[n];
        for (int i = 0; i < n; i++)
        {
            double sum = 0;
            for (int j = 0; j < n; j++)
                sum += A[i, j] * v[j];
            r[i] = sum;
        }
        return r;
    }
    */

    /*
    static void Main()
    {
        double[,] A = {
            { 1, 2, 3 },
            { 2, 4, 5 },
            { 3, 5, 6 }
        };

        double[] eigenvalues = { 11.3448, -0.515729, 0.170915 };

        Console.WriteLine("Eigenvectors via Cayley–Hamilton projection:");
        foreach (var lambda in eigenvalues)
        {
            var v = FindEigenvector(A, eigenvalues, lambda);
            Console.Write($"λ = {lambda}: ");
            foreach (var x in v) Console.Write($"{x:F4} ");
            Console.WriteLine();
        }
    }
    */
    private static List<EigenPair<T2, T3>> CayleyHamiltonVectors<T1, T2, T3>(this GeneralMatrix<T1> matrix, ICollection<T2> eigenvalues, ITypeFunctions<T1, T2, T3> funcs) where T1 : struct where T2 : struct where T3 : struct
    {
        var eigenValueVectors = new List<EigenPair<T2, T3>>();
        for (var index = 0; index < eigenvalues.Count; ++index)
        {
            var eigenvalue = eigenvalues.ElementAt(index);
            var eigenvector = matrix.CayleyHamiltonVector(eigenvalues, eigenvalue, funcs);
            eigenValueVectors.Add(new EigenPair<T2, T3>(eigenvalues.ElementAt(index), funcs.ComplexMatrix(eigenvector.Normalise(funcs))));
        }
        return eigenValueVectors;
    }

    /*
    static double[] FindEigenvector(double[,] A, double[] eigenvalues, double lambda)
    {
        int n = A.GetLength(0);
        double[,] P = Identity(n);

        for (int j = 0; j < eigenvalues.Length; j++)
        {
            if (Math.Abs(eigenvalues[j] - lambda) < 1e-12) continue;
            double[,] term = Subtract(A, Scale(Identity(n), eigenvalues[j]));
            double denom = lambda - eigenvalues[j];
            term = Scale(term, 1.0 / denom);
            P = Multiply(P, term);
        }

        // Apply projection to a random vector
        double[] v = new double[n];
        Random rnd = new Random();
        for (int i = 0; i < n; i++) v[i] = rnd.NextDouble();

        v = MultiplyVec(P, v);
        return Normalize(v);
    }
    */
    private static GeneralMatrix<T2> CayleyHamiltonVector<T1, T2>(this GeneralMatrix<T1> matrix, ICollection<T2> eigenvalues, T2 eigenvalue, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        var projection = funcs.CopyAs(matrix.IdentityMatrix(funcs));

        for (var j = 0; j < eigenvalues.Count; ++j)
        {
            var termEigenvalue = eigenvalues.ElementAt(j);
            var factor = funcs.Sub(eigenvalue, termEigenvalue);
            if (funcs.InTolerance(factor)) continue;

            var term = matrix.CayleyHamiltonTerm(termEigenvalue, funcs);
            term = funcs.Div(term, factor);
            projection = funcs.Mul(projection, term);
        }

        var vector = projection.ApplyProjection(funcs);
        return vector.NormaliseVector(funcs);
    }

    private static GeneralMatrix<T2> CayleyHamiltonTerm<T1, T2>(this GeneralMatrix<T1> matrix, T2 eigenvalue, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct =>
        funcs.Sub(matrix, funcs.Mul(eigenvalue, matrix.IdentityMatrix(funcs)));

    private static GeneralMatrix<T2> ApplyProjection<T1, T2>(this GeneralMatrix<T2> projection, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        var vector = new GeneralMatrix<T2>(1, projection.Columns);

        for (int row = 0; row < projection.Columns; ++row)
        {
            var e = new GeneralMatrix<T2>(1, projection.Columns);
            e[0, row] = funcs.Cast(funcs.One());

            var newProjection = funcs.Mul(projection, e);
            vector = funcs.Add(vector, newProjection);
        }
        return vector;
    }

    /*
    static double[] NormaliseVector(double[] v)
    {
        double norm = 0;
        foreach (var x in v) norm += x * x;
        norm = Math.Sqrt(norm);
        if (norm > 1e-12)
            for (int i = 0; i < v.Length; i++) v[i] /= norm;
        return v;
    }
    */
    private static GeneralMatrix<T2> NormaliseVector<T1, T2>(this GeneralMatrix<T2> vector, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        var normal = funcs.Zero();
        foreach (var val in vector.Values)
        {
            normal = funcs.Add(normal, funcs.Mul(val, val));
        }
        normal = funcs.Sqrt(normal);
        if (funcs.AboveTolerance(normal))
        {
            vector = funcs.Div(vector, normal);
        }
        return vector;
    }

    private static GeneralMatrix<T2> FirstNonZeroColumn<T1, T2>(this GeneralMatrix<T2> matrix, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        for (var col = 0; col < matrix.Columns; ++col)
        {
            var column = matrix.Column(col);
            if (column.Values.All(funcs.Eqz)) continue;

            return column;
        }
        return matrix.Column(0);
    }

    private static GeneralMatrix<T2> Column<T2>(this GeneralMatrix<T2> matrix, int column) where T2 : struct
    {
        var values = Enumerable.Range(0, matrix.Rows)
            .Select(r => matrix[column, r])
            .ToArray();
        return new GeneralMatrix<T2>(1, values);
    }

    private static GeneralMatrix<T2> Normalise<T1, T2>(this GeneralMatrix<T2> matrix, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        if (matrix.Values.All(funcs.IsInteger))
        {
            var intDivisor = matrix.LargestDivisor(funcs);
            if (funcs.Eqz(intDivisor)) return matrix;

            if (funcs.Ltz(matrix.Values[matrix.Rows - 1]))
            {
                intDivisor = funcs.Neg(intDivisor);
            }
            var normalised = funcs.Div(matrix, intDivisor);
            return funcs.Eq1(intDivisor)
                ? matrix
                : funcs.Div(matrix, intDivisor);
        }

        var divisor = matrix.Values[matrix.Rows - 1];
        return funcs.Eqz(divisor)
            ? matrix
            : funcs.Div(matrix, divisor);
    }

    private static T1 LargestDivisor<T1, T2>(this GeneralMatrix<T2> matrix, ITypeFunctions<T1, T2> funcs) where T1 : struct where T2 : struct
    {
        var divisors = matrix.Values.Select(funcs.Abs).Distinct().ToList();
        if (divisors.Count == 1) return divisors[0];
        while (divisors.All(funcs.Nez))
        {
            var index = divisors.IndexOf(divisors.Min());
            var divisor = divisors[index];
            for (var val = 0; val < divisors.Count; ++val)
            {
                if (val == index) continue;
                divisors[val] = funcs.Mod(divisors[val], divisor);
            }
        }
        return divisors.First(funcs.Nez);
    }
}
