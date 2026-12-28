using System;
using System.Collections.Generic;

// =====================================================
// Product Model
// =====================================================

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public double Price { get; set; }
    public int Stock { get; set; }
}


// =====================================================
// Product Catalog
// =====================================================

public static class Data
{
    public static List<Product> Catalog = new()
    {
        new() { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
        new() { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
        new() { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
        new() { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
        new() { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
        new() { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
        new() { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
        new() { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
        new() { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
        new() { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
    };
}


// =====================================================
// Task 01 - Smart Product Search
// =====================================================

public static class Search
{
    public static List<Product> SearchProducts(
        List<Product> products,
        Func<Product, bool> filter)
    {
        List<Product> result = new List<Product>();

        foreach (var p in products)
        {
            if (filter(p))
            {
                result.Add(p);
            }
        }

        return result;
    }

    public static void Run()
    {
        Show("Electronics",
            SearchProducts(Data.Catalog,
            p => p.Category == "Electronics"));

        Show("Under $50",
            SearchProducts(Data.Catalog,
            p => p.Price < 50));

        Show("In Stock",
            SearchProducts(Data.Catalog,
            p => p.Stock > 0));

        Show("Clothing Under $100",
            SearchProducts(Data.Catalog,
            p => p.Category == "Clothing" && p.Price < 100));
    }

    static void Show(string title, List<Product> list)
    {
        Console.WriteLine($"--- {title} ---");

        foreach (var p in list)
        {
            Console.WriteLine(
                $"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        }

        Console.WriteLine();
    }
}


// =====================================================
// Task 03.1 - Print Reports
// =====================================================

public static class Reports
{
    public static void PrintReport(
        List<Product> products,
        Action<Product> print)
    {
        foreach (var p in products)
        {
            print(p);
        }
    }


    // =================================================
    // Task 03.2 - Transform Products
    // =================================================

    public static List<TResult> TransformProducts<TResult>(
        List<Product> products,
        Func<Product, TResult> transform)
    {
        List<TResult> result = new List<TResult>();

        foreach (var p in products)
        {
            result.Add(transform(p));
        }

        return result;
    }


    // =================================================
    // Task 03.3 - Filter Products
    // =================================================

    public static List<Product> FilterProducts(
        List<Product> products,
        Predicate<Product> match)
    {
        List<Product> result = new List<Product>();

        foreach (var p in products)
        {
            if (match(p))
            {
                result.Add(p);
            }
        }

        return result;
    }
}


// =====================================================
// Main Method
// =====================================================

class Program
{
    static void Main()
    {
        var catalog = Data.Catalog;


        // =============================================
        // Task 01 - Smart Product Search
        // =============================================

        Search.Run();


        // =============================================
        // Task 03.1 - Short Report
        // =============================================

        Console.WriteLine("--- Short Report ---");

        Reports.PrintReport(catalog,
            p => Console.WriteLine($"{p.Name} - ${p.Price}"));


        // =============================================
        // Task 03.1 - Detailed Report
        // =============================================

        Console.WriteLine("\n--- Detailed Report ---");

        Reports.PrintReport(catalog,
            p => Console.WriteLine(
                $"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));


        // =============================================
        // Task 03.2 - Summary List
        // =============================================

        Console.WriteLine("\n--- Summary List ---");

        Reports.TransformProducts(
            catalog,
            p => $"{p.Name} (${p.Price})"
        ).ForEach(Console.WriteLine);


        // =============================================
        // Task 03.2 - Price Labels
        // =============================================

        Console.WriteLine("\n--- Price Labels ---");

        Reports.TransformProducts(
            catalog,
            p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}"
        ).ForEach(Console.WriteLine);


        // =============================================
        // Task 03.3 - Low-Stock Alert
        // =============================================

        Console.WriteLine("\n--- Low-Stock Alert ---");

        foreach (var p in Reports.FilterProducts(
            catalog,
            p => p.Stock < 20))
        {
            Console.WriteLine(
                $"[LOW STOCK] {p.Name}: only {p.Stock} left!");
        }


        // =============================================
        // Assignment Completed
        // =============================================

        Console.WriteLine("\nAssignment Completed!");
    }
}