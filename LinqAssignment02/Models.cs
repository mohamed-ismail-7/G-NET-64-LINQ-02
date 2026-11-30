public sealed record Product(int ProductID, string ProductName, string Category, decimal UnitPrice, int UnitsInStock);

public sealed record Order(decimal TotalValue);

public sealed record Customer(string CompanyName, string Country, List<Order> Orders);
