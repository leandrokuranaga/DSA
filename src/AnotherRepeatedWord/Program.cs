internal class Program
{
    public static void Main()
    {
        var text = "o rato roeu a roupa do rato";

        var formatedText = text.Trim().Split();

        var storeText = new Dictionary<string, int>();

        foreach (var individualText in formatedText)
        {
            if (storeText.ContainsKey(individualText))
            {
                storeText[individualText]++;
            }
            else
            {
                storeText[individualText] = 1;
            }
        }

        foreach (var positionsAndValues in storeText)
        {
            Console.WriteLine(positionsAndValues);
        }
    }
}