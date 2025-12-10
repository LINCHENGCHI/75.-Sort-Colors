namespace _75._Sort_Colors
{
    internal class Program
    {
        public class Solution
        {
            public void SortColors(int[] nums)
            {
                for (int i = 0; i < nums.Length; i++)
                    for (int j = 0; j < nums.Length - 1; j++)
                        if (nums[j] > nums[j + 1])
                            (nums[j], nums[j + 1]) = (nums[j + 1], nums[j]); // tuple swap
            }
        }

        static void Main(string[] args)
        {
            int[] nums = { 2, 0, 2, 1, 1, 0 }; // 插入輸入

            Solution solution = new Solution();
            solution.SortColors(nums); // 呼叫排序

            Console.WriteLine("排序後的 nums：");
            foreach (var num in nums)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
    }
}

//LeetCode解
/*
class Solution {
public:
    void sortColors(vector<int>& nums) {
        int n = nums.size();  // vector 沒有 Length，要用 size()

        for (int i = 0; i < n - 1; i++) {

            for (int j = 0; j < n - 1; j++) {

                if (nums[j] > nums[j + 1]) {
                    int temp = nums[j];
                    nums[j] = nums[j + 1];
                    nums[j + 1] = temp;
                }
            }
        }
    }
};
*/
//LeetCode極簡
/*
class Solution {
public:
    void sortColors(vector<int>& nums) {
        for (int i = 0; i < nums.size(); i++)
            for (int j = 0; j < nums.size() - 1; j++)
                if (nums[j] > nums[j+1])
                    swap(nums[j], nums[j+1]);
    }
};

*/