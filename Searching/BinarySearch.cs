namespace DSA_Implentaion.Searching;

public class BinarySearch
{
    public bool Search(int[] nums, int key)
    {

        int low = 0;
        int high = nums.Length - 1;



        while (low < high)
        {
            int mid = (low + high) / 2;


            if (nums[mid] == key)
            {
                return true;
            }

            if (nums[mid] < key)
            {
                low = mid + 1;
            }

            else
            {
                high = mid - 1;
            }
        }


        return false;
    }
}