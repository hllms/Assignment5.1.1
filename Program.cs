namespace Assignment5._1._1
{
    internal class Program
    {
        static bool IsPalindrome(string input)
        {
            string checkWord = input.ToLower();
            for (int i = 0; i <= checkWord.Length / 2; i++)
            {
                if (checkWord[i] != checkWord[checkWord.Length - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }

        static void Main(string[] args)
        {
            int num = 121;

            if (IsPalindrome(num.ToString()))
            {
                Console.WriteLine($"{num} is palindromic.");
            }
            else
            {
                Console.WriteLine($"{num} is not palindromic");
            }
        }
    }
}
