using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basics___Syntax
{
    public class TCS : Infosys
    {
        public void Reversastring()
        {
            try
            {
                string Name = "Gurdeep";
                string NewString = string.Empty;
                for (int i = Name.Length - 1; i >= 0; i--)
                {
                    NewString += Name[i];
                }
                Console.WriteLine("Resverse a String " + NewString);
            }
            catch (Exception ex)
            {

            }

        }
        public void Resversestr()
        {
            string Name = "My Name is Gurdeep";
            //string[] ResverseName = Name.Split(' ');
            string NewString = string.Empty;
            for (int i = Name.Length - 1; i >= 0; i--)
            {
                NewString += Name[i];

            }
            Console.WriteLine("String Resverse:" + NewString);
        }

        public void palindrome()
        {
            string str = "madam";
            string Name = string.Empty;
            int i = str.Length - 1;
            while (i >= 0)
            {
                Name += str[i];
                i--;
            }
            Console.WriteLine("palindrome string " + Name);
        }

        //Find Duplicate ELement in Array
        public void DuplicateElement()
        {
            int[] arr = [1, 1, 2, 3, 4, 4, 5];
            HashSet<int> hash = new HashSet<int>();
            List<int> Duplicate = new List<int>();
            for (int i = 0; i < arr.Length; i++)
            {
                if (!hash.Add(arr[i]))
                {
                    if (hash.Contains(arr[i]))
                    {
                        Duplicate.Add(arr[i]);
                    }
                }

            }
            Console.WriteLine("Duplicate Element" + string.Join(",", Duplicate));
            Console.WriteLine("Remove Repeated Element" + string.Join(",", hash));
        }

        public void largestSecondLargestNumber()
        {
            int[] arr = [1, 2, 3, 4, 4, 3, 3, 9, 8];
            int Largest = int.MinValue;
            int SecondLargest = int.MinValue;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > Largest)
                {
                    SecondLargest = Largest;
                    Largest = arr[i];
                }
                else if (arr[i] > SecondLargest && arr[i] != Largest)
                {
                    SecondLargest = arr[i];
                }

            }
            Console.WriteLine($"Largest Number: {Largest}");
            if (SecondLargest == int.MinValue)
            {
                Console.WriteLine("Second largest is not found");
            }
            else
            {
                Console.WriteLine($"Second largest:{SecondLargest}");
            }
        }
        // Count frequency of characters in string
        public void CountFrequency()
        {
            string Name = "Gurdeep";
            Dictionary<char, int> keyValuePairs = new Dictionary<char, int>();
            foreach (char chars in Name)
            {
                if (keyValuePairs.ContainsKey(chars))
                {
                    keyValuePairs[chars]++;

                }
                else
                {
                    keyValuePairs.Add(chars, 1);
                }
            }

            Console.WriteLine("Character frequency");
            foreach (var item in keyValuePairs)
            {
                Console.WriteLine($"Character:{item.Key} Value:{item.Value}");
            }

            List<char> ints = new List<char>();
            
            for (int i = 0; i < Name.Length; i++)
            {
                int Count = 1;
                if (ints.Contains(Name[i]))
                {
                    Count++;
                }
                if (!ints.Contains(Name[i]))
                {
                    ints.Add(Name[i]);
                }

               
                Console.WriteLine($"Character: {Name[i]} value {Count}");

            }


        }

        public void TCSSwapTwoNumber()
        {
            int first = 4;
            int Second = 3;

            Console.WriteLine($"First Number:{first} Second Number {Second}");
            first += Second;
            Second = first - Second;
            first = first - Second;

            Console.WriteLine($"After Swap First Number:{first} Second Number {Second}");

        }
        public void TCSFibonacciSeries()
        {
            int First = 0, Second = 1, Last = 10, third;
            
            for (int i = 0; i < Last; i++)
            {
                Console.WriteLine("Fibonacci series" + First, Second);
                third = First + Second;
                First = Second;
                Second = third;

               
            }

        }

        public void TCSPrimeNumber()
        {
            int numb= 32;
            bool Prime = false;
            if (numb>=2)
            {
                Prime = false;
            }
            for (int i = 2; i < Math.Sqrt(numb); i++)
            {
                if (numb%i==0)
                {
                    Prime = false;
                }
                else
                {
                    Prime = true;
                    break;
                }
            }

            Console.WriteLine(Prime ? "Prime Number" : "Not a Prime number");
        }

        public void TCSResverseString()
        {
            string Name = "Gurdeep";
            string ResersveString = string.Empty;
            for (int i = Name.Length-1; i >=0; i--)
            {
                ResersveString += Name[i];
            }
            Console.WriteLine($"Resersve String: {ResersveString}");
        }
    }
}
