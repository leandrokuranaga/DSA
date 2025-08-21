internal class Program
{
    private static void Main(string[] args)
    {
        var txt = "Olá mundo bonito";

        var formatedText = txt.Trim()
            .Split();

        string newText = "";

        for (int i = formatedText.Length - 1; i >= 0; i--) 
        {
            newText += formatedText[i];

            if (i != 0) 
            {
                newText += " ";
            }
        }

        Console.WriteLine(newText);
    }
}