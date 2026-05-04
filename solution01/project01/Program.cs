using System;
using System.Collections.Generic;
using System.Linq; // Used for searching (FirstOrDefault)

namespace project01
{
    #region Product Class
    // This class represents a product in the system
    // It stores product details like Id, Name, Price, and Quantity
    class Product
    {
        public int Id { get; set; }        // Unique product ID
        public string Name { get; set; }   // Product name
        public double Price { get; set; }  // Product price
        public int Quantity { get; set; }  // Available quantity in stock
    }
    #endregion

    internal class Program
    {
        // List to store all products in the system
        static List<Product> products = new List<Product>();

        // List to store items added to the shopping cart
        static List<Product> cart = new List<Product>();

        static void Main(string[] args)
        {
            // Infinite loop to keep the program running
            while (true)
            {
                // Display system menu
                Console.WriteLine("\n ###### E-Commerce System ######");
                Console.WriteLine("\n1. Add Product");
                Console.WriteLine("2. View Products");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Add to Cart");
                Console.WriteLine("5. View Cart");
                Console.WriteLine("6. Checkout");
                Console.WriteLine("7. Exit");

                Console.Write("Choose: ");

                // Validate user input
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                // Handle user choice
                switch (choice)
                {
                    case 1: AddProduct(); break;       // Add new product
                    case 2: ViewProducts(); break;     // Display all products
                    case 3: SearchMenu(); break;       // Search for a product
                    case 4: AddToCartMenu(); break;    // Add product to cart
                    case 5: ViewCart(); break;         // Show cart items
                    case 6: Checkout(); break;         // Complete purchase
                    case 7: return;                    // Exit program
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }

        // Method to add a new product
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

                products.Add(p); // Add product to list

                Console.WriteLine("Product added successfully!");
            }
            catch
            {
                // Handle invalid input
                Console.WriteLine("Invalid input!");
            }
        }

        // Method to display all products
        static void ViewProducts()
        {
            foreach (var p in products)
            {
                Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Qty: {p.Quantity}");
            }
        }

        // Overloaded method: search by ID
        static bool SearchProduct(int id, out Product found)
        {
            found = products.FirstOrDefault(p => p.Id == id);
            return found != null; // Return true if found
        }

        // Overloaded method: search by Name
        static bool SearchProduct(string name, out Product found)
        {
            found = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            return found != null;
        }

        // Menu for choosing search type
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

                // Search by ID
                if (SearchProduct(id, out Product p))
                    Console.WriteLine($"Found: {p.Name}");
                else
                    Console.WriteLine("Product not found");
            }
            else
            {
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                // Search by Name
                if (SearchProduct(name, out Product p))
                    Console.WriteLine($"Found: {p.Name}");
                else
                    Console.WriteLine("Product not found");
            }
        }

        // Add products to cart
        static void AddToCart(int productId, int quantity)
        {
            // Check if product exists
            if (SearchProduct(productId, out Product p))
            {
                // Check available quantity
                if (p.Quantity >= quantity)
                {
                    // Reduce stock quantity
                    p.Quantity -= quantity;

                    // Add product to cart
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

        // Menu to add product to cart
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

        // Recursive method to display cart items
        static void DisplayCartRecursive(int index)
        {
            if (index >= cart.Count) return;

            var item = cart[index];
            Console.WriteLine($"Name: {item.Name}, Qty: {item.Quantity}, Price: {item.Price}");

            // Call method again with next index
            DisplayCartRecursive(index + 1);
        }

        // Display cart contents
        static void ViewCart()
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            }

            DisplayCartRecursive(0); // Start recursion
        }

        // Checkout process
        static void Checkout()
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            }

            double total = 0;

            // Calculate total price
            foreach (var item in cart)
            {
                total += item.Price * item.Quantity;
            }

            Console.WriteLine($"Total: {total}");
            Console.WriteLine("Order completed successfully!");

            cart.Clear(); // Clear cart after checkout
        }
    }
}