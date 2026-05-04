using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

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

        // BONUS: Dictionary for fast search
        static Dictionary<int, Product> productDict = new Dictionary<int, Product>();

        // BONUS: Stack to track orders
        static Stack<string> orderHistory = new Stack<string>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== E-COMMERCE SYSTEM =====");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View Products");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Add to Cart");
                Console.WriteLine("5. View Cart");
                Console.WriteLine("6. Checkout");
                Console.WriteLine("7. Save Products");
                Console.WriteLine("8. Load Products");
                Console.WriteLine("9. View Orders");
                Console.WriteLine("10. Exit");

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
                    case 7: SaveProducts(); break;
                    case 8: LoadProducts(); break;
                    case 9: ViewOrders(); break;
                    case 10: return;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }

        // ---------------- ADD PRODUCT ----------------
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

                // BONUS: add to dictionary
                productDict[p.Id] = p;

                Console.WriteLine("Product added successfully!");
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }

        // ---------------- VIEW PRODUCTS ----------------
        static void ViewProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products available.");
                return;
            }

            foreach (var p in products)
            {
                Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Qty: {p.Quantity}");
            }
        }

        // ---------------- SEARCH (OVERLOADING) ----------------
        static bool SearchProduct(int id, out Product found)
        {
            found = products.FirstOrDefault(p => p.Id == id);
            return found != null;
        }

        static bool SearchProduct(string name, out Product found)
        {
            found = products.FirstOrDefault(p =>
                p.Name != null &&
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            return found != null;
        }

        static void SearchMenu()
        {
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
                    Console.WriteLine("Not found");
            }
            else
            {
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                if (SearchProduct(name, out Product p))
                    Console.WriteLine($"Found: {p.Name}");
                else
                    Console.WriteLine("Not found");
            }
        }

        // ---------------- ADD TO CART ----------------
        static void AddToCart(int productId, int quantity)
        {
            if (SearchProduct(productId, out Product p))
            {
                if (p.Quantity >= quantity)
                {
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

        // ---------------- RECURSION CART ----------------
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

        // ---------------- DISCOUNT FUNCTION ----------------
        static double ApplyDiscount(double total)
        {
            if (total >= 100)
                return total * 0.9;

            if (total >= 50)
                return total * 0.95;

            return total;
        }

        // ---------------- CHECKOUT ----------------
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

            double finalTotal = ApplyDiscount(total);

            Console.WriteLine($"Total before discount: {total}");
            Console.WriteLine($"Total after discount: {finalTotal}");
            Console.WriteLine("Order completed successfully!");

            // BONUS: store order in stack
            orderHistory.Push($"Order completed - Total: {finalTotal}");

            cart.Clear();
        }

        // ---------------- FILE HANDLING SAVE ----------------
        static void SaveProducts()
        {
            using (StreamWriter sw = new StreamWriter("products.txt"))
            {
                foreach (var p in products)
                {
                    sw.WriteLine($"{p.Id},{p.Name},{p.Price},{p.Quantity}");
                }
            }

            Console.WriteLine("Products saved!");
        }

        // ---------------- FILE HANDLING LOAD ----------------
        static void LoadProducts()
        {
            if (!File.Exists("products.txt"))
            {
                Console.WriteLine("No file found!");
                return;
            }

            products.Clear();
            productDict.Clear();

            using (StreamReader sr = new StreamReader("products.txt"))
            {
                string line;

                while ((line = sr.ReadLine()) != null)
                {
                    var data = line.Split(',');

                    Product p = new Product
                    {
                        Id = int.Parse(data[0]),
                        Name = data[1],
                        Price = double.Parse(data[2]),
                        Quantity = int.Parse(data[3])
                    };

                    products.Add(p);
                    productDict[p.Id] = p;
                }
            }

            Console.WriteLine("Products loaded!");
        }

        // ---------------- VIEW ORDERS (STACK) ----------------
        static void ViewOrders()
        {
            if (orderHistory.Count == 0)
            {
                Console.WriteLine("No orders yet");
                return;
            }

            foreach (var order in orderHistory)
            {
                Console.WriteLine(order);
            }
        }
    }
}