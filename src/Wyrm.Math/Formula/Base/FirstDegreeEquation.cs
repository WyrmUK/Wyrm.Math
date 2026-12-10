using Wyrm.Math.TypeFunctions;

namespace Wyrm.Math.Formula.Base;

internal static class FirstDegreeEquation<T1, T2> where T1 : struct where T2 : struct
{
    public static T2 Root(T1 a, T1 b, ITypeFunctions<T1, T2> funcs)
    {
        return funcs.Cast(funcs.Div(funcs.Neg(b), a));
    }
}
