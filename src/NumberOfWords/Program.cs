internal class Program
{
    public static void Main()
    {
        var text = "banana";

        var numberOfRepeatedWordsDic = new Dictionary<char, int>();

        for (int i = 0; i < text.Length; i++)
        {
            var letter = text[i];

            if (numberOfRepeatedWordsDic.ContainsKey(letter))
            {
                numberOfRepeatedWordsDic[letter]++;
            }

            if (!numberOfRepeatedWordsDic.ContainsKey(letter))
            {
                numberOfRepeatedWordsDic[letter] = 1;
            }

        }

        foreach (var result in numberOfRepeatedWordsDic)
        {
            Console.WriteLine(result);
        }

    }
}