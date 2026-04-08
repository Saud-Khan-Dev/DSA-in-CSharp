namespace DSA_Implentaion.DP;

public class Memoization
{
  private Dictionary<int, int> _alreadyCalculated = new();


  public int ClimebStairs(int n)
  {
    if (_alreadyCalculated.ContainsKey(n)) return _alreadyCalculated[n];

    if (n == 1) return 1;
    if (n == 2) return 2;

    int result = ClimebStairs(n - 1) + ClimebStairs(n - 2);
    _alreadyCalculated.Add(n, result);
    return result;
  }
}