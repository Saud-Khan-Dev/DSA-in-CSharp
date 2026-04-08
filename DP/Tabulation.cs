namespace DSA_Implentaion.DP;

public class Tabulation
{
    private int[]? _alreadyCalculated;

    public int ClimebStairs(int n)
    {
        _alreadyCalculated = new int[n + 1];
        _alreadyCalculated[1] = 1;
        _alreadyCalculated[2] = 2;

        for (int i = 3; i <= n; i++)
        {
            _alreadyCalculated[i] = _alreadyCalculated[i - 1] + _alreadyCalculated[i - 2];
        }
        return _alreadyCalculated[n];
    }
}