internal class Program
{
    public static void Main()
    {
        var numbers = new int[] { 1, 2, 2, 3, 1 };

        var numbersWithoutDuplicate = new HashSet<int>(numbers);

        foreach (var numbersResult in numbersWithoutDuplicate)
        {
            Console.WriteLine(numbersResult);
        }
    }
}