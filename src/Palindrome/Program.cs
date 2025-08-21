internal class Program
{
    public static void Main()
    {
        var text = "arara";

        string newText = "";

        for (int i = text.Length - 1; i >= 0; i--)
        {
            newText += text[i];
        }

        if (newText.Trim().ToLower() == text.Trim().ToLower())
        {
            Console.WriteLine(newText + " = " + text);
        }

    }
}