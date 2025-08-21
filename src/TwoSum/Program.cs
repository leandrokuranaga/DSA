internal class Program
{
    public static void Main()
    {
        int[] nums = { 2, 7, 11, 15 };
        int target = 9;

        var mapa = new Dictionary<int, int>(); 

        for (int i = 0; i < nums.Length; i++)
        {
            int complemento = target - nums[i];

            if (mapa.ContainsKey(complemento))
            {
                Console.WriteLine($"Par encontrado: ({complemento}, {nums[i]})");
                return;
            }

            if (!mapa.ContainsKey(nums[i]))
                mapa[nums[i]] = i;
        }

        Console.WriteLine("Nenhum par encontrado.");
    }
}