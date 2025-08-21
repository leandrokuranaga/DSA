internal class Program
{
    public static void Main()
    {
        var a = "Roma";
        var b = "Amor";

        var formatedA = a.Trim().ToLower();
        var formatedB = b.Trim().ToLower();

        bool isAnagramResult = IsAnagram(formatedA, formatedB);

        Console.WriteLine(isAnagramResult ? "Is anagram" : "Not anagram");
    }

    private static bool IsAnagram(string str1, string str2)
    {
        if (str1.Length != str2.Length)
            return false;

        char[] a1 = ManualSort(str1.ToCharArray());
        char[] a2 = ManualSort(str2.ToCharArray());

        Array.Sort(a1);

        for (int i = 0; i < a1.Length; i++)
        {
            if (a1[i] != a2[i])
                return false;
        }

        return true;
    }
    private static char[] ManualSort(char[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    char temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
        return arr;
    }

}