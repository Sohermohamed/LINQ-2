using static ASSLINQ.ListGenerators;
using System.Collections.Generic;
using ASSLINQ;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Security.Cryptography;
using System.Numerics;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Collections.Concurrent;
using System.Runtime.Intrinsics.X86;
using static System.Net.Mime.MediaTypeNames;
using System.Diagnostics.Metrics;
using System.Collections;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System;
using System.Runtime.Intrinsics.Arm;
using System.Xml;
using System.Threading;
using System.Runtime.InteropServices;
namespace LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators

            #region Q1
            //1.Get first Product out of Stock

            //fluent syntax
            var firstOutOfStock = ProductList.Where(p => p.UnitsInStock == 0).FirstOrDefault();

            //query syntax
            firstOutOfStock = (from p in ProductList
                               where p.UnitsInStock == 0
                               select p).FirstOrDefault();

            Console.WriteLine(firstOutOfStock);

            #endregion

            #region Q2
            //2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            //fluent syntax
            var firstPriceyProduct = ProductList.Where(p => p.UnitPrice > 1000).FirstOrDefault();

            //query syntax
            firstPriceyProduct = (from p in ProductList
                                  where p.UnitPrice > 1000
                                  select p).FirstOrDefault();

            Console.WriteLine(firstPriceyProduct);

            #endregion

            #region Q3
            //3.Retrieve the second number greater than 5
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var secondNumberGreaterThan5 = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();

            //query syntax
            secondNumberGreaterThan5 = (from n in Arr
                                        where n > 5
                                        select n).Skip(1).FirstOrDefault();

            Console.WriteLine(secondNumberGreaterThan5);

            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region Q1
            //1.Uses Count to get the number of odd numbers in the array
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var oddNumberCount = arr.Count(n => n % 2 != 0);

            //query syntax
            oddNumberCount = (from n in arr
                              where n % 2 != 0
                              select n).Count();

            Console.WriteLine(oddNumberCount);
            #endregion

            #region Q2
            //2.Return a list of customers and how many orders each has.

            //fluent syntax
            var customerOrderCounts = CustomerList.Select(c => new
            {
                c.CustomerID,
                OrderCount = c.Orders.Count()
            });

            //query syntax
            customerOrderCounts = from c in CustomerList
                                  select new
                                  {
                                      c.CustomerID,
                                      OrderCount = c.Orders.Count()
                                  };

            foreach (var item in customerOrderCounts)
            {
                Console.WriteLine($"CustomerID: {item.CustomerID}, OrderCount: {item.OrderCount}");
            }

            #endregion

            #region Q3
            //3.Return a list of categories and how many products each has

            //fluent syntax
            var categoryProductCounts = ProductList.GroupBy(p => p.Category)
                                                   .Select(g => new
                                                   {
                                                       Category = g.Key,
                                                       ProductCount = g.Count()
                                                   });

            //query syntax
            categoryProductCounts = from p in ProductList
                                    group p by p.Category into g
                                    select new
                                    {
                                        Category = g.Key,
                                        ProductCount = g.Count()
                                    };

            foreach (var item in categoryProductCounts)
            {
                Console.WriteLine($"Category: {item.Category}, ProductCount: {item.ProductCount}");
            }

            #endregion

            #region Q4
            //4.Get the total of the numbers in an array.
            int[] arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var total = arr1.Sum();

            //query syntax
            total = (from n in arr1
                     select n).Sum();

            Console.WriteLine(total);

            #endregion

            #region Q5

            //5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            string[] words = System.IO.File.ReadAllLines("dictionary_english.txt");

            //fluent syntax
            var totalCharacters = words.Sum(w => w.Length);

            //query syntax
            totalCharacters = (from w in words
                               select w.Length).Sum();

            Console.WriteLine(totalCharacters);

            #endregion

            #region Q6
            //6.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            string[] words3 = System.IO.File.ReadAllLines("dictionary_english.txt");

            //fluent syntax
            var shortestWordLength = words3.Min(w => w.Length);

            //query syntax
            shortestWordLength = (from w in words3
                                  select w.Length).Min();

            Console.WriteLine(shortestWordLength);

            #endregion

            #region Q7
            //7.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            string[] words4 = System.IO.File.ReadAllLines("dictionary_english.txt");

            //fluent syntax
            var longestWordLength = words4.Max(w => w.Length);

            //query syntax
            longestWordLength = (from w in words4
                                 select w.Length).Max();

            Console.WriteLine(longestWordLength);



            #endregion

            #region Q8
            //8.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            string[] words5 = System.IO.File.ReadAllLines("dictionary_english.txt");

            //fluent syntax
            var averageWordLength = words5.Average(w => w.Length);

            //query syntax
            averageWordLength = (from w in words5
                                 select w.Length).Average();

            Console.WriteLine(averageWordLength);

            #endregion

            #region Q9
            //9.Get the total units in stock for each product category.

            //fluent syntax
            var totalUnitsInStockByCategory = ProductList.GroupBy(p => p.Category)
                                                        .Select(g => new
                                                        {
                                                            Category = g.Key,
                                                            TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
                                                        });

            //query syntax
            totalUnitsInStockByCategory = from p in ProductList
                                          group p by p.Category into g
                                          select new
                                          {
                                              Category = g.Key,
                                              TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
                                          };


            foreach (var item in totalUnitsInStockByCategory)
            {
                Console.WriteLine($"Category: {item.Category}, TotalUnitsInStock: {item.TotalUnitsInStock}");
            }
            #endregion

            #region Q10
            //10.Get the cheapest price among each category's products

            //fluent syntax
            var cheapestPriceByCategory = ProductList.GroupBy(p => p.Category)
                                                    .Select(g => new
                                                    {
                                                        Category = g.Key,
                                                        CheapestPrice = g.Min(p => p.UnitPrice)
                                                    });

            //query syntax
            cheapestPriceByCategory = from p in ProductList
                                      group p by p.Category into g
                                      select new
                                      {
                                          Category = g.Key,
                                          CheapestPrice = g.Min(p => p.UnitPrice)
                                      };

            #endregion

            #region Q11
            //11.Get the products with the cheapest price in each category(Use Let)

            //query syntax
            var productsWithCheapestPriceByCategory = from p in ProductList
                                                      group p by p.Category into g
                                                      let cheapestPrice = g.Min(p => p.UnitPrice)
                                                      select new
                                                      {
                                                          Category = g.Key,
                                                          Products = g.Where(p => p.UnitPrice == cheapestPrice).ToList()
                                                      };

            foreach (var item in productsWithCheapestPriceByCategory)
            {
                Console.WriteLine($"Category: {item.Category}");

                foreach (var product in item.Products)
                {
                    Console.WriteLine($"\tProductID: {product.ProductID}, ProductName: {product.ProductName}, UnitPrice: {product.UnitPrice}");
                }
            }

            #endregion

            #region Q12
            //12.Get the most expensive price among each category's products.

            //fluent syntax
            var mostExpensivePriceByCategory = ProductList.GroupBy(p => p.Category)
                                                         .Select(g => new
                                                         {
                                                             Category = g.Key,
                                                             MostExpensivePrice = g.Max(p => p.UnitPrice)
                                                         });
            //query syntax
            mostExpensivePriceByCategory = from p in ProductList
                                           group p by p.Category into g
                                           select new
                                           {
                                               Category = g.Key,
                                               MostExpensivePrice = g.Max(p => p.UnitPrice)
                                           };

            foreach (var item in mostExpensivePriceByCategory)
            {
                Console.WriteLine($"Category: {item.Category}, MostExpensivePrice: {item.MostExpensivePrice}");
            }
            #endregion

            #region Q13
            //13.Get the products with the most expensive price in each category.
            //query syntax
            var productsWithMostExpensivePriceByCategory = from p in ProductList
                                                           group p by p.Category into g
                                                           let mostExpensivePrice = g.Max(p => p.UnitPrice)
                                                           select new
                                                           {
                                                               Category = g.Key,
                                                               Products = g.Where(p => p.UnitPrice == mostExpensivePrice).ToList()
                                                           };
            foreach (var item in productsWithMostExpensivePriceByCategory)
            {
                Console.WriteLine($"Category: {item.Category}");
                foreach (var product in item.Products)
                {
                    Console.WriteLine($"\tProductID: {product.ProductID}, ProductName: {product.ProductName}, UnitPrice: {product.UnitPrice}");
                }
            }
                #endregion

            #region Q14
                //14.Get the average price of each category's products.

                //fluent syntax
                var averagePriceByCategory = ProductList.GroupBy(p => p.Category)
                                                        .Select(g => new
                                                        {
                                                            Category = g.Key,
                                                            AveragePrice = g.Average(p => p.UnitPrice)
                                                        });
                //query syntax
                averagePriceByCategory = from p in ProductList
                                         group p by p.Category into g
                                         select new
                                         {
                                             Category = g.Key,
                                             AveragePrice = g.Average(p => p.UnitPrice)
                                         };
                foreach (var element in averagePriceByCategory)
                {
                    Console.WriteLine($"Category: {element.Category}, AveragePrice: {element.AveragePrice}");
                }

                #endregion

           #endregion

            #region LINQ - Set Operators

                #region Q1
                //1.Find the unique Category names from Product List

                //fluent syntax
                var uniqueCategories = ProductList.Select(p => p.Category).Distinct();

            foreach (var category in uniqueCategories)
            {
                Console.WriteLine(category);
            }

            #endregion

            #region Q2
            //2.Produce a Sequence containing the unique first letter from both product and customer names.

            //fluent syntax
            var uniqueFirstLetters = ProductList.Select(p => p.ProductName[0])
                                                .Union(CustomerList.Select(c => c.CustomerName[0]));
            foreach (var letter in uniqueFirstLetters)
            {
                Console.WriteLine(letter);
            }

            #endregion

            #region Q3
            //3.Create one sequence that contains the common first letter from both product and customer names.

            //fluent syntax
            var commonFirstLetters = ProductList.Select(p => p.ProductName[0])
                                                .Intersect(CustomerList.Select(c => c.CustomerName[0]));

            foreach (var letter in commonFirstLetters)
            {
                Console.WriteLine(letter);
            }

            #endregion

            #region Q4
            //4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.

            //fluent syntax
            var productFirstLettersNotInCustomers = ProductList.Select(p => p.ProductName[0])
                                                               .Except(CustomerList.Select(c => c.CustomerName[0]));

            foreach (var letter in productFirstLettersNotInCustomers)
            {
                Console.WriteLine(letter);
            }

            #endregion

            #region Q5
            //5.Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates

            //fluent syntax
            var lastThreeChars = ProductList.Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName)
                                            .Concat(CustomerList.Select(c => c.CustomerName.Length >= 3 ? c.CustomerName.Substring(c.CustomerName.Length - 3) : c.CustomerName));

            foreach (var str in lastThreeChars)
            {
                Console.WriteLine(str);
            }

            #endregion

            #endregion

            #region LINQ - Partitioning Operators

            #region Q1
            //1.Get the first 3 orders from customers in Washington

            //fluent syntax
            var first3OrdersFromWashington = CustomerList.Where(c => c.Region == "WA")
                                                        .SelectMany(c => c.Orders)
                                                        .Take(3);
            //query syntax
            first3OrdersFromWashington = (from c in CustomerList
                                          where c.Region == "WA"
                                          from o in c.Orders
                                          select o).Take(3);

            foreach (var order in first3OrdersFromWashington)
            {
                Console.WriteLine(order);
            }
            #endregion

            #region Q2
            //2.Get all but the first 2 orders from customers in Washington.

            //fluent syntax
            var allButFirst2OrdersFromWashington = CustomerList.Where(c => c.Region == "WA")
                                                               .SelectMany(c => c.Orders)
                                                               .Skip(2);

            foreach (var order in allButFirst2OrdersFromWashington)
            {
                Console.WriteLine(order);
            }

            #endregion

            #region Q3
            //3.Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
             int[] numbers1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var res = numbers1.TakeWhile((n, index) => n >= index);

            foreach (var number in res)
            {
                Console.WriteLine(number);
            }

            #endregion

            #region Q4
            //4.Get the elements of the array starting from the first element divisible by 3.
            int[] numbers2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var result2 = numbers2.SkipWhile(n => n % 3 != 0);

            foreach (var number in result2)
            {
                Console.WriteLine(number);
            }

            #endregion

            #region Q5
            //5.Get the elements of the array starting from the first element less than its position.
             int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var result1 = numbers.SkipWhile((n, index) => n >= index);

            foreach (var number in result1)
            {
                Console.WriteLine(number);
            }

            #endregion

            #endregion

            #region LINQ - Quantifiers

            #region Q1
            //1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.

            string[] words1 = System.IO.File.ReadAllLines("dictionary_english.txt");
            //fluent syntax
            var containsEi = words1.Any(w => w.Contains("ei"));

            //query syntax
            containsEi = (from w in words1
                          where w.Contains("ei")
                          select w).Any();

            Console.WriteLine(containsEi);

            #endregion

            #region Q2
            //2.Return a grouped a list of products only for categories that have at least one product that is out of stock.

            //query syntax
            var categoriesWithOutOfStockProducts = from p in ProductList
                                                   group p by p.Category
                                                   into g
                                                   where g.Any(p => p.UnitsInStock == 0)
                                                   select new
                                                   { category = g.Key,
                                                     products = g.ToList() 

                                                   };

            foreach (var item in categoriesWithOutOfStockProducts)
            {
                Console.WriteLine($"Category: {item.category}");
                foreach (var product in item.products)
                {
                    Console.WriteLine($"\tProductID: {product.ProductID}, ProductName: {product.ProductName}, UnitsInStock: {product.UnitsInStock}");
                }
            }

            #endregion

            #region Q3
            //3.Return a grouped a list of products only for categories that have all of their products in stock.

            //query syntax
            var categoriesWithAllProductsInStock = from p in ProductList
                                                   group p by p.Category
                                                   into g
                                                   where g.All(p => p.UnitsInStock > 0)
                                                   select new
                                                   {
                                                       category = g.Key,
                                                       products = g.ToList()
                                                   };
            foreach (var item in categoriesWithAllProductsInStock)
            {
                Console.WriteLine($"Category: {item.category}");
                foreach (var product in item.products)
                {
                    Console.WriteLine($"\tProductID: {product.ProductID}, ProductName: {product.ProductName}, UnitsInStock: {product.UnitsInStock}");
                }
            }


            #endregion

            #endregion

            #region LINQ – Grouping Operators

            #region Q1
            //Use group by to partition a list of numbers by their remainder when divided by 5
            List<int> numbers3 = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //fluent syntax
            var groupedByRemainder = numbers3.GroupBy(n => n % 5);

            //query syntax
            groupedByRemainder = from n in numbers3
                                 group n by n % 5;

            foreach (var group in groupedByRemainder)
            {
                Console.WriteLine($"Numbers with a remainder of {group.Key} when divided by 5:");
                foreach (var number in group)
                {
                    Console.WriteLine(number);
                }
            }
            #endregion

            #region Q2
            // Uses group by to partition a list of words by their first letter.
            //Use dictionary_english.txt for Input
            string[] words2 = System.IO.File.ReadAllLines("dictionary_english.txt");

            //fluent syntax
            var groupedByFirstLetter = words2.GroupBy(w => w[0]);

            //query syntax
            groupedByFirstLetter = from w in words2
                                   group w by w[0];

            foreach (var group in groupedByFirstLetter)
            {
                Console.WriteLine($"Words that start with the letter '{group.Key}':");
                foreach (var word in group)
                {
                    Console.WriteLine(word);
                }
            }

            #endregion

            #region Q3
            //Consider this Array as an Input
            //Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            string[] arr2 = { "from", "salt", "earn", " last", "near", "form" };
            var result = arr2.GroupBy(w => w, new CustomComparer());
            foreach (var group in result)
            {
                foreach (var word in group)
                {
                    Console.WriteLine(word);
                }
                Console.WriteLine("....");
            }
            #endregion

            #endregion
        }
    }
    internal class CustomComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            if (x == null || y == null) return false;

            var charArrayX = x.ToCharArray();
            var charArrayY = y.ToCharArray();

            Array.Sort(charArrayX);
            Array.Sort(charArrayY);

            return new string(charArrayX) == new string(charArrayY);
        }
        
        public int GetHashCode(string obj)
        {
            if (obj == null) return 0;

            var charArray = obj.ToCharArray();
            Array.Sort(charArray);

            string sorted = new string(charArray);
            return sorted.GetHashCode(StringComparison.Ordinal);
        }
    }
}
