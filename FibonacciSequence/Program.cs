namespace FibonacciSequence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int count = 10;
            for (int i = 0; i < count; i++)
            {
                Console.Write(Fibonacci(i) + " ");
            }


        }

        private static int Fibonacci(int n)
        {
            if(n <= 1)
            {
                return n;
            }

            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }
    }
}
