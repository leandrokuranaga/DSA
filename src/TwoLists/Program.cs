public class Program
{
    public static void Main()
    {
        var firstArray = new int[] { 1, 2, 3, 4, 5 };
        var secondArray = new int[] { 2, 3, 4, 6, 8, 9, 10 };

        List<int> doesNotContainInFirstArray = [];

        var secondArrayOrganized = new Dictionary<int, int>();

        for (int i = 0; i < secondArray.Length; i++)
        {
            if (!secondArrayOrganized.ContainsKey(secondArray[i]))
            {
                secondArrayOrganized.Add(secondArray[i], 0);
            }
        }

        for (int i = 0; i < firstArray.Length; i++)
        {
            if (!secondArrayOrganized.ContainsKey(firstArray[i]))
            {
                doesNotContainInFirstArray.Add(firstArray[i]);
            }
        }

        foreach (var numbersInSecondArray in doesNotContainInFirstArray)
        {
            Console.WriteLine(numbersInSecondArray);
        }
    }
}