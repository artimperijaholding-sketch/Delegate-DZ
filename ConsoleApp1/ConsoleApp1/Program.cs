namespace ConsoleApp1
{
    
    internal class Program
    {
        public delegate bool Filter(int a);
        static void Main(string[] args)
        {
            int[] array = { 1,2,3,4,5,6,22,-6,99,123,53,88,101 };
            Filter filter=isEven;
            filter += isOdd;
            filter += isPrime;
            //filter += isFibonacci;

            FilterArray( array, filter);
            
        }
        static void FilterArray(int[] array, Filter filter)
        {
            var res = filter.GetInvocationList();
            for (int j=0;j<filter.GetInvocationList().Length;j++)
            {
                Filter f = (Filter)res[j];   
                Console.WriteLine($"{filter.GetInvocationList()[j].Method.Name};");
                for (int i = 0; i < array.Length; i++)
                {
                    if (f(array[i]))
                    {
                        Console.WriteLine(array[i] + " ");
                    }
                }
                Console.WriteLine();
            }
            
        }
        static bool isEven(int a)
        {
            return a % 2 == 0;
        }
        static bool isOdd(int a)
        {
            return a % 2 !=0;
        }
        static bool isPrime(int a)
        {
            if (a < 2) return false;
            for (int i=2;i*i<=a;i++)
            {
                if (a % i == 0) return false;
            }
            return true;
        }
        static bool isFibonacci(int n)
        {
            if (n < 0) return false;
            int a = 0, b = 0;
            while(a<n)
            {
                int temp = a + b;
                a = b;
                b=temp;
            }
            return a == n;

        }


    }
}
