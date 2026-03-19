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
    }
}
