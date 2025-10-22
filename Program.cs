namespace _22_10_2025_2;

class Program
{
    internal class Program
    {
        static int factorial()
        {
            int prod = 1;
            for (int i = 1; i < 10; i++)
            {
                if (Even(i) == true)
                {
                    prod = prod * i;
                }

            }

            return prod;

        }
        static int Squares()
        {
            int sum = 0;
            for (int i = 0; i <= 10; i++)
            {
                if (Even(i) == false)
                {
                    sum = sum + (i * i);
                }

            }
            return sum;
        }
        static bool Even(int n)
        {
            if (n % 2 == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        static int Fminusquare()
        {
            int f = factorial();
            int s = Squares();
            return f - s;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Fminusquare());
        }
    }
}
