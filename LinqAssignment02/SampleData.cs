public static class SampleData
{
    // The PDF names ProductList and customers but does not provide their data.
    public static List<Product> ProductList =>
    [
        new(1, "Chai", "Beverages", 18m, 39),
        new(2, "Chang", "Beverages", 19m, 17),
        new(3, "Aniseed Syrup", "Condiments", 10m, 13),
        new(4, "Cajun Seasoning", "Condiments", 22m, 53),
        new(5, "Gumbo Mix", "Condiments", 21.35m, 0),
        new(6, "Boysenberry Spread", "Condiments", 25m, 120),
        new(7, "Ikura", "Seafood", 31m, 20),
        new(8, "Konbu", "Seafood", 6m, 24),
        new(9, "Inlagd Sill", "Seafood", 19m, 112),
        new(10, "Gravad lax", "Seafood", 26m, 11),
        new(11, "Outback Lager", "Beverages", 15m, 0),
        new(12, "Tofu", "Produce", 23.25m, 35),
        new(18, "Carnarvon Tigers", "Seafood", 62.50m, 42)
    ];

    public static List<Customer> CustomerList =>
    [
        new("Company A", "Germany", [new(100m), new(50m)]),
        new("Company B", "France", [new(75m)]),
        new("Company C", "UK", [new(40m), new(60m)]),
        new("Company D", "Germany", [new(25m)]),
        new("Company E", "Spain", [new(90m)]),
        new("Company F", "France", [new(30m)]),
        new("Company G", "UK", [new(120m)]),
        new("Company H", "Italy", [new(55m)]),
        new("Company I", "Spain", [new(80m)]),
        new("Company J", "USA", [new(110m)]),
        new("Company K", "Germany", [new(45m)]),
        new("Company L", "Italy", [new(65m)]),
        new("Company M", "USA", [new(35m)])
    ];
}
