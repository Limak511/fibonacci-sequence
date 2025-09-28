namespace FibonacciSequence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            long previousNumber = 0;
            long currentNumber = 1;
            long n = 0;

            do
            {
                //Console.Clear();
                Console.Write("How many numbers of Fibonacci sequence do you want to write: ");
            } while (!long.TryParse(Console.ReadLine(), out n));

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(previousNumber);
                var nextNumber = currentNumber + previousNumber;
                previousNumber = currentNumber;
                currentNumber = nextNumber;
            }
        }
    }
}