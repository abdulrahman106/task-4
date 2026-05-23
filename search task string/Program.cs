namespace search_task_string
{
    internal class Program
    {
        static void CheckVowels(string text)
        {
            text = text.ToLower();

            if (!(text.Contains("a") || text.Contains("e") || text.Contains("i") || text.Contains("o") || text.Contains("u")))

            {
                throw new Exception("String not contain vowels");
            }

            Console.WriteLine("String contains vowels");
        }

        static void Main()
        {
            CheckVowels("Hello");   
            CheckVowels("gym");
        }
    }
    }