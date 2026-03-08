namespace SimKinema2D.Services;

public interface IFunctionEvaluator
{
    double Evaluate(string functionOrValue, double t);
}
