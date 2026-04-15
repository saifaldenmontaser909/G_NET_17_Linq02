using LINQ.DataSources;
using LINQ.Models;

namespace G_NET_17_Linq02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ProductList = Source.ProductList;
            var CustomerList = Source.CustomerList;

      
            // ══════════════════════════════════════════════════════════════
            #region Q01 – Top 3 most expensive products
            // ══════════════════════════════════════════════════════════════

            //var result = ProductList
            //    .OrderByDescending(p => p.UnitPrice)
            //    .Take(3);

            //Console.WriteLine("=== Q01: Top 3 Most Expensive Products ===");
            //foreach (var p in result)
            //    Console.WriteLine(p);

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q02 – Page 2 of products (page size = 5)
            // ══════════════════════════════════════════════════════════════

            //int pageSize   = 5;
            //int pageNumber = 2;           // 1-based

            //var result = ProductList
            //    .Skip((pageNumber - 1) * pageSize)
            //    .Take(pageSize);

            //Console.WriteLine("=== Q02: Page 2 (page size = 5) ===");
            //foreach (var p in result)
            //    Console.WriteLine(p);

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q03 – TakeWhile UnitPrice < $25 (list ordered by price)
            // ══════════════════════════════════════════════════════════════

            //var result = ProductList
            //    .OrderBy(p => p.UnitPrice)
            //    .TakeWhile(p => p.UnitPrice < 25m);

            //Console.WriteLine("=== Q03: Products While UnitPrice < $25 (ordered by price) ===");
            //foreach (var p in result)
            //    Console.WriteLine(p);

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q04 – Are ALL Seafood products in stock?
            // ══════════════════════════════════════════════════════════════

            //bool allSeafoodInStock = ProductList
            //    .Where(p => p.Category == "Seafood")
            //    .All(p => p.UnitsInStock > 0);

            //Console.WriteLine("=== Q04: All Seafood Products In Stock? ===");
            //Console.WriteLine(allSeafoodInStock ? "YES – every Seafood product is in stock."
            //                                    : "NO  – at least one Seafood product is out of stock.");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q05 – Does the ID list contain 9?
            // ══════════════════════════════════════════════════════════════

            //int[] ids = { 3, 9, 13, 18 };

            //bool containsNine = ids.Contains(9);

            //Console.WriteLine("=== Q05: Does ids[] Contain 9? ===");
            //Console.WriteLine($"ids = [{string.Join(", ", ids)}]");
            //Console.WriteLine($"Contains 9: {containsNine}");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q06 – Group all products by Category + product count
            // ══════════════════════════════════════════════════════════════

            //var groups = ProductList.GroupBy(p => p.Category);

            //Console.WriteLine("=== Q06: Products Grouped by Category ===");
            //foreach (var g in groups)
            //{
            //    Console.WriteLine($"\n[{g.Key}]  ({g.Count()} products)");
            //    foreach (var p in g)
            //        Console.WriteLine($"   {p.ProductName}");
            //}

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q07 – Group by Category, project only product names
            // ══════════════════════════════════════════════════════════════

            //var groups = ProductList
            //    .GroupBy(p => p.Category,
            //             p => p.ProductName);     // value selector → only names

            //Console.WriteLine("=== Q07: Product Names Grouped by Category ===");
            //foreach (var g in groups)
            //{
            //    Console.WriteLine($"\n[{g.Key}]");
            //    foreach (var name in g)
            //        Console.WriteLine($"   {name}");
            //}

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q08 – Categories with MORE THAN 3 products
            // ══════════════════════════════════════════════════════════════

            //var result = ProductList
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.Count() > 3)
            //    .Select(g => new { Category = g.Key, Count = g.Count() });

            //Console.WriteLine("=== Q08: Categories With More Than 3 Products ===");
            //foreach (var item in result)
            //    Console.WriteLine($"  {item.Category}  →  {item.Count} products");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q09 – QUERY SYNTAX: group customers by Country
            //             → { Country, Count, TotalOrderValue }
            // ══════════════════════════════════════════════════════════════

            //var result = from c in CustomerList
            //             group c by c.Country
            //             into countryGroup
            //             select new
            //             {
            //                 Country         = countryGroup.Key,
            //                 Count           = countryGroup.Count(),
            //                 TotalOrderValue = countryGroup
            //                                     .SelectMany(c => c.Orders)
            //                                     .Sum(o => o.Total)
            //             };

            //Console.WriteLine("=== Q09: Customers Grouped by Country (Query Syntax) ===");
            //Console.WriteLine($"{"Country",-20} {"Customers",10} {"Total Order Value",18}");
            //Console.WriteLine(new string('-', 52));
            //foreach (var item in result.OrderByDescending(x => x.TotalOrderValue))
            //    Console.WriteLine($"{item.Country,-20} {item.Count,10} {item.TotalOrderValue,18:C2}");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q10 – Total units in stock across ALL products
            // ══════════════════════════════════════════════════════════════

            //int totalUnitsInStock = ProductList.Sum(p => p.UnitsInStock);

            //Console.WriteLine("=== Q10: Total Units In Stock ===");
            //Console.WriteLine($"Total units in stock: {totalUnitsInStock}");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q11 – Cheapest and most expensive product prices
            // ══════════════════════════════════════════════════════════════

            //decimal cheapestPrice  = ProductList.Min(p => p.UnitPrice);
            //decimal expensivePrice = ProductList.Max(p => p.UnitPrice);

            //var cheapestProduct  = ProductList.MinBy(p => p.UnitPrice);
            //var expensiveProduct = ProductList.MaxBy(p => p.UnitPrice);

            //Console.WriteLine("=== Q11: Cheapest & Most Expensive Prices ===");
            //Console.WriteLine($"Cheapest  price: {cheapestPrice:C2}  →  {cheapestProduct?.ProductName}");
            //Console.WriteLine($"Most exp. price: {expensivePrice:C2}  →  {expensiveProduct?.ProductName}");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q12 – Distinct list of all product categories
            // ══════════════════════════════════════════════════════════════

            //var categories = ProductList
            //    .Select(p => p.Category)
            //    .Distinct()
            //    .OrderBy(c => c);

            //Console.WriteLine("=== Q12: Distinct Product Categories ===");
            //foreach (var cat in categories)
            //    Console.WriteLine($"  {cat}");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q13 – IDs in setA but NOT in setB
            // ══════════════════════════════════════════════════════════════

            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            //var onlyInA = setA.Except(setB);

            //Console.WriteLine("=== Q13: IDs in setA but NOT in setB ===");
            //Console.WriteLine($"setA = [{string.Join(", ", setA)}]");
            //Console.WriteLine($"setB = [{string.Join(", ", setB)}]");
            //Console.WriteLine($"setA \\ setB = [{string.Join(", ", onlyInA)}]");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q14 – Countries in list1 but NOT in list2 (case-insensitive)
            // ══════════════════════════════════════════════════════════════

            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var onlyInList1 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            //Console.WriteLine("=== Q14: Countries in list1 but NOT in list2 (case-insensitive) ===");
            //Console.WriteLine($"list1 = [{string.Join(", ", list1)}]");
            //Console.WriteLine($"list2 = [{string.Join(", ", list2)}]");
            //Console.WriteLine($"Result = [{string.Join(", ", onlyInList1)}]");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q15 – Build Dictionary<int, Product> keyed by ProductID
            //             then retrieve product with ID = 18
            // ══════════════════════════════════════════════════════════════

            //var productDict = ProductList.ToDictionary(p => p.ProductID);

            //Console.WriteLine("=== Q15: Dictionary<int, Product> — retrieve ID = 18 ===");
            //if (productDict.TryGetValue(18, out Product? found))
            //    Console.WriteLine($"Found: {found}");
            //else
            //    Console.WriteLine("Product with ID 18 not found.");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q16 – First product whose price is greater than $50
            // ══════════════════════════════════════════════════════════════

            //var result = ProductList.First(p => p.UnitPrice > 50m);

            //Console.WriteLine("=== Q16: First Product With Price > $50 ===");
            //Console.WriteLine(result);

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q17 – First product with price > $500  (returns null, no throw)
            // ══════════════════════════════════════════════════════════════

            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 500m);

            //Console.WriteLine("=== Q17: FirstOrDefault With Price > $500 ===");
            //if (result is null)
            //    Console.WriteLine("No product found with price > $500  →  returned null (no exception).");
            //else
            //    Console.WriteLine(result);

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q18 – Multiplication table row for 7
            // ══════════════════════════════════════════════════════════════

            //var tableOf7 = Enumerable.Range(1, 10)
            //    .Select(i => new { Factor = i, Result = 7 * i });

            //Console.WriteLine("=== Q18: Multiplication Table Row for 7 ===");
            //foreach (var row in tableOf7)
            //    Console.WriteLine($"  7  ×  {row.Factor,2}  =  {row.Result}");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q19 – Even numbers between 1 and 30
            // ══════════════════════════════════════════════════════════════

            //var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

            //Console.WriteLine("=== Q19: Even Numbers Between 1 and 30 ===");
            //Console.WriteLine(string.Join(", ", evens));

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q20 – Concat first 3 product names + first 3 company names
            // ══════════════════════════════════════════════════════════════

            //var combined = ProductList.Take(3).Select(p => p.ProductName)
            //    .Concat(CustomerList.Take(3).Select(c => c.CompanyName));

            //Console.WriteLine("=== Q20: First 3 Product Names + First 3 Company Names (Concat) ===");
            //int i = 1;
            //foreach (var name in combined)
            //    Console.WriteLine($"  {i++,2}. {name}");

            #endregion


            // ══════════════════════════════════════════════════════════════
            #region Q21 – Zip: pair each product with a customer by position
            //             → "ProductName sold to CompanyName"
            // ══════════════════════════════════════════════════════════════

            //var result = ProductList.Zip(CustomerList,
            //    (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

            //Console.WriteLine("=== Q21: Products Zipped With Customers ===");
            //foreach (var line in result)
            //    Console.WriteLine($"  {line}");

            #endregion
        }
    }
}