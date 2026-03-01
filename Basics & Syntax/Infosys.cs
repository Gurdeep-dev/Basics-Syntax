using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basics___Syntax
{
    public class Infosys
    {
        // Find missing number in array
        public void MissingNumber()
        {
            int[] arr = { 1, 2, 3, 4,5, 6, 7, 8 ,10 };
            int n = 0;
            
            int sum = 0;
            int difference = 0;
            int largestnumber = int.MinValue;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i]>largestnumber)
                {
                    n = arr[i];
                }
                sum += arr[i];
            }
            int Missingnumber = n * (n + 1) / 2;

            difference =  Missingnumber-sum;
            Console.WriteLine("Missing Number " + difference);
            }
    }
}
