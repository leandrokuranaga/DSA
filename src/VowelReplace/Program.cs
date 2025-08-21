internal class Program
{
    public static void Main()
    {
        var text = "Hello World";

        string newTxt = "";

        foreach (var character in text)
        {
            if (isVowel(character))
            {
                newTxt += "*";
            }
            if (!isVowel(character))
            {
                newTxt += character;
            }
        }

        Console.WriteLine(newTxt);
    }

    public static bool isVowel(char characterParameter)
    {
        var vowels = new char[] { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };

        foreach (var vowel in vowels)
        {
            if (characterParameter == vowel)
            {
                return true;
            }
        }
        return false;
    }
}