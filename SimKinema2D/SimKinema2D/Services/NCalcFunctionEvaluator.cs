using NCalc;
using System;
using System.Collections.Concurrent;

namespace SimKinema2D.Services;

public class NCalcFunctionEvaluator : IFunctionEvaluator
{

    public double Evaluate(string functionOrValue, double t)
    {
        if (string.IsNullOrWhiteSpace(functionOrValue))
        {
            Console.WriteLine($"[NCalc] functionOrValue is empty!");
            return 0;
        }

        if (double.TryParse(functionOrValue, out double constant))
        {
            Console.WriteLine($"[NCalc] '{functionOrValue}' parsed as constant {constant}");
            return constant;
        }

        try
        {
            var expr = new Expression(functionOrValue);
            expr.Parameters["pi"] = Math.PI;
            expr.Parameters["e"] = Math.E;

            expr.EvaluateFunction += (name, args) =>
            {
                if (name.Equals("sin", StringComparison.OrdinalIgnoreCase))
                    args.Result = Math.Sin(Convert.ToDouble(args.EvaluateParameters(System.Threading.CancellationToken.None)[0]));
                else if (name.Equals("cos", StringComparison.OrdinalIgnoreCase))
                    args.Result = Math.Cos(Convert.ToDouble(args.EvaluateParameters(System.Threading.CancellationToken.None)[0]));
                else if (name.Equals("tan", StringComparison.OrdinalIgnoreCase))
                    args.Result = Math.Tan(Convert.ToDouble(args.EvaluateParameters(System.Threading.CancellationToken.None)[0]));
                else if (name.Equals("abs", StringComparison.OrdinalIgnoreCase))
                    args.Result = Math.Abs(Convert.ToDouble(args.EvaluateParameters(System.Threading.CancellationToken.None)[0]));
            };

            expr.Parameters["t"] = t;
            
            var result = expr.Evaluate();
            if (result is IConvertible convertible)
            {
                var dResult = convertible.ToDouble(null);
                Console.WriteLine($"[NCalc] Evaluated '{functionOrValue}' @ t={t:F2} => {dResult}");
                return dResult;
            }
                
            Console.WriteLine($"[NCalc] '{functionOrValue}' result not convertible!");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[NCalc Error] f(t)='{functionOrValue}': {ex.Message}");
            return 0;
        }
    }
}
