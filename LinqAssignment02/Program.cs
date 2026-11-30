List<Product> products = SampleData.ProductList;
List<Customer> customers = SampleData.CustomerList;

Console.WriteLine("1. Top 3 most expensive products");
var topThree = products.OrderByDescending(product => product.UnitPrice).Take(3);
foreach (Product product in topThree)
    Console.WriteLine($"{product.ProductName}: ${product.UnitPrice:0.00}");

Console.WriteLine("2. Page 2 (page size 5)");
const int pageSize = 5;
const int pageNumber = 2;
var secondPage = products.Skip((pageNumber - 1) * pageSize).Take(pageSize);
foreach (Product product in secondPage)
    Console.WriteLine(product.ProductName);

Console.WriteLine("3. Products before the first price of $25 or more");
var underTwentyFive = products.OrderBy(product => product.UnitPrice)
                              .TakeWhile(product => product.UnitPrice < 25m);
foreach (Product product in underTwentyFive)
    Console.WriteLine($"{product.ProductName}: ${product.UnitPrice:0.00}");

Console.WriteLine("4. All Seafood products in stock");
bool seafoodInStock = products.Where(product => product.Category == "Seafood")
                              .All(product => product.UnitsInStock > 0);
Console.WriteLine(seafoodInStock);

Console.WriteLine("5. ID list contains 9");
int[] ids = [3, 9, 13, 18];
Console.WriteLine(ids.Contains(9));

Console.WriteLine("6. Product count by category");
var categoryCounts = products.GroupBy(product => product.Category);
foreach (var group in categoryCounts)
    Console.WriteLine($"{group.Key}: {group.Count()}");

Console.WriteLine("7. Product names by category");
var namesByCategory = products.GroupBy(product => product.Category)
                              .Select(group => new
                              {
                                  Category = group.Key,
                                  Names = group.Select(product => product.ProductName).ToList()
                              });
foreach (var group in namesByCategory)
    Console.WriteLine($"{group.Category}: {string.Join(", ", group.Names)}");

Console.WriteLine("8. Categories with more than 3 products");
var largeCategories = products.GroupBy(product => product.Category)
                              .Where(group => group.Count() > 3)
                              .Select(group => group.Key);
foreach (string category in largeCategories)
    Console.WriteLine(category);

Console.WriteLine("9. Customers grouped by country");
var countryReports = from customer in customers
                     group customer by customer.Country into countryGroup
                     select new
                     {
                         Country = countryGroup.Key,
                         Count = countryGroup.Count(),
                         TotalOrderValue = countryGroup.Sum(customer => customer.Orders.Sum(order => order.TotalValue))
                     };
foreach (var report in countryReports)
    Console.WriteLine($"{report.Country} | Count: {report.Count} | TotalOrderValue: ${report.TotalOrderValue:0.00}");

Console.WriteLine("10. Total units in stock");
Console.WriteLine(products.Sum(product => product.UnitsInStock));

Console.WriteLine("11. Cheapest and most expensive prices");
Console.WriteLine($"Cheapest: ${products.Min(product => product.UnitPrice):0.00}");
Console.WriteLine($"Most expensive: ${products.Max(product => product.UnitPrice):0.00}");

Console.WriteLine("12. Distinct categories");
foreach (string category in products.Select(product => product.Category).Distinct())
    Console.WriteLine(category);

Console.WriteLine("13. IDs in setA but not setB");
int[] setA = [1, 3, 5, 7, 9, 11, 13];
int[] setB = [3, 6, 9, 12, 15, 13];
Console.WriteLine(string.Join(", ", setA.Except(setB)));

Console.WriteLine("14. Countries in list1 but not list2 (ignore case)");
string[] list1 = ["Germany", "France", "UK", "Spain"];
string[] list2 = ["france", "SPAIN", "Italy"];
Console.WriteLine(string.Join(", ", list1.Except(list2, StringComparer.OrdinalIgnoreCase)));

Console.WriteLine("15. Product with ID 18");
Dictionary<int, Product> productsById = products.ToDictionary(product => product.ProductID);
Product product18 = productsById[18];
Console.WriteLine($"{product18.ProductID}: {product18.ProductName} (${product18.UnitPrice:0.00})");

Console.WriteLine("16. First product priced above $50");
Product aboveFifty = products.First(product => product.UnitPrice > 50m);
Console.WriteLine($"{aboveFifty.ProductName}: ${aboveFifty.UnitPrice:0.00}");

Console.WriteLine("17. First product priced above $500, or null");
Product? aboveFiveHundred = products.FirstOrDefault(product => product.UnitPrice > 500m);
Console.WriteLine(aboveFiveHundred is null ? "null" : aboveFiveHundred.ProductName);

Console.WriteLine("18. Multiplication table for 7");
var sevenTimesTable = Enumerable.Range(1, 10).Select(number => $"7 x {number} = {7 * number}");
foreach (string row in sevenTimesTable)
    Console.WriteLine(row);

Console.WriteLine("19. Even numbers from 1 to 30");
var evenNumbers = Enumerable.Range(1, 30).Where(number => number % 2 == 0);
Console.WriteLine(string.Join(", ", evenNumbers));

Console.WriteLine("20. First 3 product and company names");
var firstNames = products.Select(product => product.ProductName).Take(3)
                         .Concat(customers.Select(customer => customer.CompanyName).Take(3));
foreach (string name in firstNames)
    Console.WriteLine(name);

Console.WriteLine("21. Products paired with customers by position");
var pairs = products.Zip(customers,
    (product, customer) => $"{product.ProductName} sold to {customer.CompanyName}");
foreach (string pair in pairs)
    Console.WriteLine(pair);
