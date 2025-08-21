using System.Text;

public static class Program
{
    public static void Main()
    {
        string characters = "A1, B2, C3$";

        // A1 B2 C3$
        var formatedCharacters = characters.Split(", ");

        //7
        var totalCharacters = formatedCharacters.Count();

        var newCharactersFormatted = new StringBuilder();

        for (int i = totalCharacters - 1; i >= 0; i--)
        {   // 1ST C3$ 2ND B2 3RD A1
            var partialCharacters = formatedCharacters[i];

            var separatedWordFormatted = "";

            // 1ST $ 2ND 3 3RD C
            for (int j = partialCharacters.Length - 1; j >= 0; j--)
            {
                separatedWordFormatted += partialCharacters[j];
            }

            // $C3
            newCharactersFormatted.Append(separatedWordFormatted);

            // $C3, B2, A1
            if (i > 0)
                newCharactersFormatted.Append(", ");
        }

        Console.WriteLine(newCharactersFormatted);
    }
}