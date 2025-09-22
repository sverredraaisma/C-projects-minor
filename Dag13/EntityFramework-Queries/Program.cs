// See https://aka.ms/new-console-template for more information

using EntityFramework_Queries;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello, World!");

using (var context = new NorthwindContext())
{
    Console.WriteLine("Expensive products");
    var query = context.Products
        .Where(p => p.UnitPrice > 100);
    
    foreach (var product in query)
    {
        Console.WriteLine($"{product.ProductName} {product.UnitPrice:C}");
    }
    
    Console.WriteLine();
    Console.WriteLine("Beverages");
    
    var query2 = context.Categories
        .Where(c => c.CategoryName.StartsWith("Beverages"))
        .SelectMany(c => c.Products);

    foreach (var product in query2)
    {
        Console.WriteLine($"{product.ProductName} {product.QuantityPerUnit}");
    }
    
    Console.WriteLine();
    Console.WriteLine("Query 3");
    
    var query3 = context.Products.Include(product => product.Category)
        .Where(p => p.UnitPrice > 100);
    
    foreach (var product in query3)
    {
        Console.WriteLine($"{product.ProductName} price: {product.UnitPrice:C} Category: {product.Category?.CategoryName} Supplier: {product.Supplier?.CompanyName}");
    }
    
    Console.WriteLine();
    Console.WriteLine("Query 4");
    
    var query4 = context.Products
        .Where(p => p.UnitPrice > 100)
        .Select(p => new
            {
                p.ProductName,
                p.UnitPrice,
                CategoryName = p.Category == null ? null : p.Category.CategoryName,
                SupplierName = p.Supplier == null ? null : p.Supplier.CompanyName
            }
        );
    
    foreach (var product in query4)
    {
        Console.WriteLine($"{product.ProductName} price: {product.UnitPrice:C} Category: {product.CategoryName} Supplier: {product.SupplierName}");
    }
}