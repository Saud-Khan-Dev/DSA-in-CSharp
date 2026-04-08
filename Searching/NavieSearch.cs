namespace DSA_Implentaion.Searching;

public class NavieSearch
{
    public bool Search(string longString, string shortString)
    {
        for (int i = 0; i < longString.Length; i++)
        {
            for (int j = 0; j < shortString.Length; j++)
            {
                if (longString[i + j] != shortString[j])
                    break;
                if (j == shortString.Length - 1)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
