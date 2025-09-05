using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace foreachn
{
    /*
     * foreach is one of the looping concept to fetch the elements from collection.
     * using foreach we can fetch the elements from collection
     * without using initilization,condition,itteration incement/decrement
     * syntax:
     * foreach(<datatype> <varibalename> in collection)
     * {
     * }
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            //var ar="abc";
            //Console.WriteLine(ar);
            //Console.WriteLine(ar.GetType());
            int[] a=new int[] {10,20,30,40,50};
            //foreach (var item in collection)
            //{

            //}
            foreach(int i in a)
            {
                Console.WriteLine(i);
            }
            /*
             * Advantage of foreach:
             * faster execution
             *
             */

        }
    }
}
