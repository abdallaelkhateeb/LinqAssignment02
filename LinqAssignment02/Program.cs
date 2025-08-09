using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace LinqAssignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators
            #region Q1
            //1. Get first Product out of Stock 
            //var result = ListGenerators.ProductList.First(Product => Product.UnitsInStock == 0);
            //result.print(); 
            #endregion



            #region Q2
            // 2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var result = ListGenerators.ProductList.FirstOrDefault(Product => Product.UnitPrice > 1000);
            //result?.print(); 
            #endregion


            #region Q3
            //3. Retrieve the second number greater than 5 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(x => x > 5).Skip(1).FirstOrDefault();
            //result.print();


            #endregion


            #endregion


            #region LINQ - Aggregate Operators

            #region Q1
            //1. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count(x => x % 2 != 0);
            //result.print();


            #endregion

            #region Q2
            //2. Return a list of customers and how many orders each has.
            //var result = ListGenerators.CustomerList
            //    .Select(customer => new { customer.CustomerName, OrderCount = customer.Orders.Length });

            //result.print();

            #endregion

            #region Q3
            //3. Return a list of categories and how many products each has
            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Select(group => new { Category = group.Key, ProductCount = group.Count() });
            //result.print();
            #endregion

            #region Q4
            //4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Sum();
            //result.print();

            #endregion

            #region Q5
            //5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = System.IO.File.ReadAllLines("dictionary_english.txt");
            //var result = words.Sum(word => word.Length);
            //result.print();


            #endregion

            #region Q6
            //6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = System.IO.File.ReadAllLines("dictionary_english.txt");
            //var result = words.Min(word => word.Length);
            //result.print();

            #endregion

            #region Q7
            //7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = System.IO.File.ReadAllLines("dictionary_english.txt");
            //var result = words.Max(word => word.Length);
            //result.print();

            #endregion

            #region Q8
            //8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = System.IO.File.ReadAllLines("dictionary_english.txt");
            //var result = words.Average(word => word.Length);
            //result.print();


            #endregion

            #region Q9
            //9. Get the total units in stock for each product category
            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Select(group => new { Category = group.Key, TotalUnitsInStock = group.Sum(product => product.UnitsInStock) });

            //result.print();



            #endregion



            #region Q10
            //10. Get the cheapest price among each category's products
            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Select(group => new { Category = group.Key, CheapestPrice = group.Min(product => product.UnitPrice) });
            //result.print();


            #endregion

            #region Q11
            //11. Get the products with the cheapest price in each category (Use Let)
            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Select(group => new
            //    {
            //        Category = group.Key,
            //        CheapestProduct = group.OrderBy(product => product.UnitPrice).FirstOrDefault()
            //    });
            //result.print();



            #endregion

            #region Q12
            //12. Get the most expensive price among each category's products.
            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Select(group => new { Category = group.Key, MostExpensivePrice = group.Max(product => product.UnitPrice) });
            //result.print();



            #endregion

            #region Q13
            //13. Get the products with the most expensive price in each category.
            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Select(group => new
            //    {
            //        Category = group.Key,
            //        MostExpensiveProduct = group.OrderByDescending(product => product.UnitPrice).FirstOrDefault()
            //    });
            //result.print();



            #endregion

            #region Q14
            //14. Get the average price of each category's products.
            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Select(group => new { Category = group.Key, AveragePrice = group.Average(product => product.UnitPrice) });
            //result.print();



            #endregion
            #endregion


            #region LINQ - Set Operators


            #region Q1
            //1. Find the unique Category names from Product List
            //var result = ListGenerators.ProductList
            //    .Select(product => product.Category)
            //    .Distinct();
            //result.print();

            #endregion

            #region Q2
            //2. Produce a Sequence containing the unique first letter from both product and customer names.
            //var result = ListGenerators.ProductList
            //    .Select(product => product.ProductName[0])
            //    .Union(ListGenerators.CustomerList.Select(customer => customer.CustomerName[0]))
            //    .Distinct();
            //result.print();

            #endregion

            #region Q3
            //3. Create one sequence that contains the common first letter from both product and customer names.
            //var result = ListGenerators.ProductList
            //    .Select(product => product.ProductName[0])
            //    .Intersect(ListGenerators.CustomerList.Select(customer => customer.CustomerName[0]));
            //result.print();


            #endregion

            #region Q4
            //4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            //var result = ListGenerators.ProductList
            //    .Select(product => product.ProductName[0])
            //    .Except(ListGenerators.CustomerList.Select(customer => customer.CustomerName[0]));
            //result.print();


            #endregion

            #region Q5
            //5. Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            //var result = ListGenerators.ProductList
            //    .Select(product => product.ProductName.Substring(product.ProductName.Length - 3))
            //    .Concat(ListGenerators.CustomerList.Select(customer => customer.CustomerName.Substring(customer.CustomerName.Length - 3)));
            //result.print();

            #endregion

            #endregion


            #region LINQ - Partitioning Operators



            #region Q1
            //1. Get the first 3 orders from customers in Washington
            //var result = ListGenerators.CustomerList
            //    .Where(customer => customer.State == "WA")
            //    .SelectMany(customer => customer.Orders)
            //    .Take(3);
            //result.print();



            #endregion

            #region Q2
            //2. Get all but the first 2 orders from customers in Washington.
            //var result = ListGenerators.CustomerList
            //    .Where(customer => customer.State == "WA")
            //    .SelectMany(customer => customer.Orders)
            //    .Skip(2);
            //result.print();




            #endregion

            #region Q3
            //3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((number, index) => number >= index);
            //result.print();


            #endregion

            #region Q4
            //4.Get the elements of the array starting from the first element divisible by 3.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile(number => number % 3 != 0);
            //result.print();




            #endregion

            #region Q5
            //5. Get the elements of the array starting from the first element less than its position.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile((number, index) => number >= index);   
            //result.print();

            #endregion
            #endregion

            #region LINQ - Quantifiers



            #region Q1
            //1. Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            //string[] words = System.IO.File.ReadAllLines("dictionary_english.txt");
            //var result = words.Any(word => word.Contains("ei"));
            //result.print();





            #endregion

            #region Q2
            //2. Return a grouped a list of products only for categories that have at least one product that is out of stock.
            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Where(group => group.Any(product => product.UnitsInStock == 0))
            //    .Select(group => new { Category = group.Key, Products = group.ToList() });
            //result.print();


            #endregion

            #region Q3
            //3. Return a grouped a list of products only for categories that have all of their products in stock.

            //var result = ListGenerators.ProductList
            //    .GroupBy(product => product.Category)
            //    .Where(group => group.All(product => product.UnitsInStock > 0))
            //    .Select(group => new { Category = group.Key, Products = group.ToList() });
            //result.print();


            #endregion


            #endregion


            #region LINQ - Grouping Operators




            #region Q1
            //// Use group by to partition a list of numbers by their remainder when divided by 5
            // List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            // var result = numbers
            //     .GroupBy(number => number % 5)
            //     .Select(group => new { Remainder = group.Key, Numbers = group.ToList() });
            // result.print();

            #endregion

            #region Q2
            //Uses group by to partition a list of words by their first letter. Use dictionary_english.txt for Input
            //string[] words = System.IO.File.ReadAllLines("dictionary_english.txt");
            //var result = words
            //    .GroupBy(word => word[0])
            //    .Select(group => new { FirstLetter = group.Key, Words = group.ToList() });
            //result.print();




            #endregion

            #region Q3
            //Consider this Array as an Input
            //String[] Arr = { "from", "salt", "earn", " last", "near", "form" };
            //Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            //var result = Arr
            //    .GroupBy(word => new string(word.OrderBy(c => c).ToArray()))
            //    .Select(group => new { Key = group.Key, Words = group.ToList() });
            //result.print();



            #endregion


            #endregion


            #region LINQ -  Transformation Operators

            #region Q1
            //1. Return a sequence of just the names of a list of products.
            //var result = ListGenerators.ProductList
            //    .Select(product => product.ProductName);
            //result.print();



            #endregion

            #region Q2
            //2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            // String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = words
            //    .Select(word => new
            //    {
            //        UpperCase = word.ToUpper(),
            //        LowerCase = word.ToLower()
            //    });
            //result.print();


            #endregion

            #region Q3
            //3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var result = ListGenerators.ProductList
            //    .Select(product => new
            //    {
            //        product.ProductName,
            //        product.Category,
            //        Price = product.UnitPrice,
            //        product.UnitsInStock
            //    });
            //result.print();

            #endregion

            #region Q4
            //4. Determine if the value of int in an array match their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr
            //    .Select((number, index) => new { Number = number, MatchesPosition = number == index });
            //result.print();


            #endregion


            #endregion
            //
        }
    }
}
