using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqAssignment02
{
    internal static class Method
    {
        public static void print(this object obj)
        {
            Console.WriteLine(obj);
        }
        public static void print<T>(this IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                Console.WriteLine(item);
            }
        }
    }
}
