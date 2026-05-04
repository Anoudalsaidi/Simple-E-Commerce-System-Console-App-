using System;
using System.Collections.Generic;
using System.Linq;

namespace project01
{
    #region Product Class
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
    #endregion

    internal class Program
    {
        static List<Product> products = new List<Product>();
        static List<Product> cart = new List<Product>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n ###### E-Commerce System ######");
                Console.WriteLine("\n1. Add Product");
                Console.WriteLine("2. View Products");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Add to Cart");
                Console.WriteLine("5. View Cart");
                Console.WriteLine("6. Checkout");
                Console.WriteLine("7. Exit");

                Console.Write("Choose: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1: AddProduct(); break;
                    case 2: ViewProducts(); break;
                    case 3: SearchMenu(); break;
                    case 4: AddToCartMenu(); break;
                    case 5: ViewCart(); break;
                    case 6: Checkout(); break;
                    case 7: return;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }

        static void AddProduct()
        {
            try
            {
                Product p = new Product();

                Console.Write("Id: ");
                p.Id = int.Parse(Console.ReadLine());

                Console.Write("Name: ");
                p.Name = Console.ReadLine();

                Console.Write("Price: ");
                p.Price = double.Parse(Console.ReadLine());

                Console.Write("Quantity: ");
                p.Quantity = int.Parse(Console.ReadLine());

                products.Add(p);

                Console.WriteLine("Product added successfully!");
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }

        static void ViewProducts()
        {
            foreach (var p in products)
            {
                Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Qty: {p.Quantity}");
            }
        }

        // Overloading
        static bool SearchProduct(int id, out Product found)
        {
            found = products.FirstOrDefault(p => p.Id == id);
            return found != null;
        }

        static bool SearchProduct(string name, out Product found)
        {
            found = products.FirstOrDefault(p =>p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            return found != null;
        }

        static void SearchMenu()
        {
            Console.WriteLine("\n Plz Select Search Method ");
            Console.WriteLine("1. By ID\n2. By Name");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            if (choice == 1)
            {
                Console.Write("Enter ID: ");
                int id = int.Parse(Console.ReadLine());

                if (SearchProduct(id, out Product p))
                    Console.WriteLine($"Found: {p.Name}");
                else
                    Console.WriteLine("Product not found");
            }
            else
            {
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                if (SearchProduct(name, out Product p))
                    Console.WriteLine($"Found: {p.Name}");
                else
                    Console.WriteLine("Product not found");
            }
        }

        static void AddToCart(int productId, int quantity)
        {
            if (SearchProduct(productId, out Product p))
            {
                if (p.Quantity >= quantity)
                {
                    // FIXED: no ref usage
                    p.Quantity -= quantity;

                    cart.Add(new Product
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        Quantity = quantity
                    });

                    Console.WriteLine("Added to cart!");
                }
                else
                {
                    Console.WriteLine("Not enough quantity!");
                }
            }
            else
            {
                Console.WriteLine("Product not found!");
            }
        }

        static void AddToCartMenu()
        {
            try
            {
                Console.Write("Product ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Quantity: ");
                int qty = int.Parse(Console.ReadLine());

                AddToCart(id, qty);
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }

        static void DisplayCartRecursive(int index)
        {
            if (index >= cart.Count) return;

            var item = cart[index];
            Console.WriteLine($"Name: {item.Name}, Qty: {item.Quantity}, Price: {item.Price}");

            DisplayCartRecursive(index + 1);
        }

        static void ViewCart()
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            }

            DisplayCartRecursive(0);
        }

        static void Checkout()
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            }

            double total = 0;

            foreach (var item in cart)
            {
                total += item.Price * item.Quantity;
            }

            Console.WriteLine($"Total: {total}");
            Console.WriteLine("Order completed successfully!");

            cart.Clear();
        }
    }
}