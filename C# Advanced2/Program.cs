using C__Advanced2.Data;
using C__Advanced2.Services;

namespace C__Advanced2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var catalog = ProductCatalog.GetProducts();

            #region Q1 - Smart Product Search
            /*
            Task: Create ONE search method using Func delegate
            and use it with different filters
            */

            //Console.WriteLine("\n--- Electronics ---");// Using Func delegate to filter by category
            //var electronics = ProductService.SearchProducts(catalog, p => p.Category == "Electronics");
            //electronics.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));

            //Console.WriteLine("\n--- Under $50 ---");// Using Func delegate to filter by price
            //var cheap = ProductService.SearchProducts(catalog, p => p.Price < 50);
            //cheap.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));

            //Console.WriteLine("\n--- In Stock ---"); // Using Func delegate to filter products that are in stock
            //var inStock = ProductService.SearchProducts(catalog, p => p.Stock > 0);
            //inStock.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));

            //Console.WriteLine("\n--- Clothing Under $100 ---"); // Using Func delegate with multiple conditions
            //var clothing = ProductService.SearchProducts(catalog,
            //    p => p.Category == "Clothing" && p.Price < 100);
            //clothing.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));

            #endregion
            #region Q3 - Custom Report Generator

            #region Q3.1 - Print Reports
            /*
             * task 3.1: print reports using Action delegate
            Using Action<Product>
            Because we perform an operation (printing) without returning a value
            */

            Console.WriteLine("\n--- Short Report ---");
            ProductService.PrintReport(catalog,
                p => Console.WriteLine($"{p.Name} - ${p.Price}")
            );

            Console.WriteLine("\n--- Detailed Report ---");
            ProductService.PrintReport(catalog,
                p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}")
            );
            #endregion

            #endregion
        }
    }
}
