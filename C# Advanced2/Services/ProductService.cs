using C__Advanced2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced2.Services
{
    public static class ProductService
    {
        // Q1: Smart Search (Func)
        // Func<Product, bool>
        // Used because we pass a condition that returns true/false to filter products
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            return products.Where(filter).ToList();
        }

        // Q3.1: Print Report (Action)
        // Action<Product>
        // Used because we perform an operation (printing) without returning a value
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var product in products)
                action(product);
        }

        // Q3.2: Transform (Func)
        // Func<Product, T>
        // Used because we transform a Product into another type and return a value
        public static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transformer)
        {
            return products.Select(transformer).ToList();
        }

        // Q3.3: Filter (Predicate)
        // Predicate<Product>
        // Used for filtering with a condition that returns true/false
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
            return products.Where(p => predicate(p)).ToList();
        }


    }
}
