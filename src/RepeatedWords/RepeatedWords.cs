public class RepeatedWords
{
    public static void Main()
    {
        var test = " The quick brown fox jumped over the lazy dog, and as the fox leaped, the dog barked loudly, creating a lively scene in the quiet forest. ";

        var formatedText = test.Trim()
                                .Split()
                                .Select(x => x.Replace(",", "").Replace(".", ""));

        var wordsAndAppearenceInSentence = new Dictionary<string, int>();

        foreach (var word in formatedText)
        {
            if (wordsAndAppearenceInSentence.ContainsKey(word))
            {
                wordsAndAppearenceInSentence[word]++;
            }
            else
            {
                wordsAndAppearenceInSentence[word] = 1;
            }
        }
        foreach (var words in wordsAndAppearenceInSentence)
        {
            Console.WriteLine(words);
        }
    }
}