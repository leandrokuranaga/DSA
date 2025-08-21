namespace Fibonacci
{
    public class Program
    {
        public static void Main()
        {
            int amount = 2;

            int firstNumber = 0;
            int secondNumber = 1;

            Console.Write($"{firstNumber}, {secondNumber}");

            for (int i = 2; i < amount; i++)
            {
                int next = firstNumber + secondNumber;
                Console.Write($", {next}");

                firstNumber = secondNumber;
                secondNumber = next;
            }
        }
    }
}
