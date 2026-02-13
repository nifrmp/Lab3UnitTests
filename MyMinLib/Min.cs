namespace MyMinLib;

public static class MinTools
{
    public static double Min(double a, double b)
    {
        return (a < b) ? a : b;
    }

    public static double Min(double a, double b, double c)
    {
        double m = (a < b) ? a : b;
        return (m < c) ? m : c;
    }
}
