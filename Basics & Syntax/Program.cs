using Basics___Syntax;

public class Programs:TCS
{
    public string BasicString()
    {
        string Name = "Hello World";
        return Name;
    }

    public void SwapTwoNumbers()
    {
        //Console.WriteLine("Enter a value");
        //int a = Convert.ToInt16(Console.ReadLine());
        //Console.WriteLine("Enter b value");
        //int b = Convert.ToInt16(Console.ReadLine());
        int a = 3, b = 5;
        int temp;

        temp = a;
        a = b;
        b = temp;
        Console.WriteLine("a value is:" + a + " b value is:" + b);
    }

    public void LargesNumber()
    {
        int a = 50, b = 3, c = 34;
        bool AA = false;
        bool BB = false;
        bool CC = false;
        if (a > b)
        {
            AA = true;
        }
        else if (b > c)
        {
            BB = true;
        }
        else if (c > a)
        {
            CC = true;
        }

        Console.WriteLine("A is:-" + AA + " B is:" + BB + " CC is:" + CC);
    }

    public void OddEven()
    {
        int a = 34;
        if (a % 2 == 0)
        {
            Console.WriteLine("Even");
        }
        else
        {
            Console.WriteLine("Odd");
        }

    }

    public void PrimeNumber()
    {
        int number = 31;
        bool Prime = true;
        if (number <= 2)
        {
            Prime = false;
        }
        for (int i = 2; i < Math.Sqrt(number); i++)
        {
            if (number % i == 0)
            {
                Prime = false;
                break;
            }
        }
        Console.WriteLine(Prime ? "Primenumber" : "Not a Prime Number");
    }

    public void FactorialNumber()
    {
        int a = 5;
        int factnumber = 1;
        for (int i = 2; i <= a; i++)
        {
            factnumber = factnumber * i;
        }
        Console.WriteLine("Fratorial Number {0} is " + factnumber);
    }

    public void Fibonacci()
    {
        int last = 20, a = 0, b = 1, c = 0;
        string Series = null;
        for (int i = 0; i <= last; i++)
        {

            if (string.IsNullOrEmpty(Series))
            {
                Series = a.ToString() + ',' + b.ToString();

            }
            else
            {
                Series += ',' + c.ToString();
            }

            c = a + b;
            a = b;
            b = c;

        }
        Console.WriteLine("Fibonacci is:" + Series);
    }

    public void ResverseNumber()
    {
        int number = 12345;
        int resverse = 0;
        while (number>0)
        {
            resverse = resverse * 10 + number % 10;
            number /= 10;

        }
        Console.WriteLine("Resverse Number is:" + resverse);
    }

    public static void Main()
    {
        Programs programs = new();
        Console.WriteLine(programs.BasicString());

        programs.SwapTwoNumbers();
        programs.LargesNumber();
        programs.OddEven();
        programs.PrimeNumber();
        programs.FactorialNumber();
        programs.Fibonacci();
        programs.ResverseNumber();
        programs.Reversastring();
        programs.Resversestr();
        programs.palindrome();
        programs.DuplicateElement();
        programs.largestSecondLargestNumber();
        programs.MissingNumber();
        programs.CountFrequency();
        programs.TCSSwapTwoNumber();
        programs.TCSFibonacciSeries();
        programs.TCSPrimeNumber();
        programs.TCSResverseString();
    }
}