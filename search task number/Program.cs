namespace search_task_number
{
    internal class Program
    {
      


            static void Main()
            {
                List<int> numbers = new List<int>();

                Console.WriteLine("Enter 5 numbers");

                for (int i = 0; i < 5; i++)
                {
                    int num = Convert.ToInt32(Console.ReadLine());

                    if (numbers.Contains(num))
                    {
                        throw new Exception("Duplicate number found");
                    }

                    numbers.Add(num);
                }

                Console.WriteLine("No duplicates");
            }
        }
    }
    

