using System;
using System.Collections.Generic;

namespace project01
{
    class Product
    {
        public int Id;
        public string Name;
        public double Price;
        public int Quantity;
    }

    class Program
    {
        static List<Product> products = new List<Product>();
        static List<Product> cart = new List<Product>();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\nMenu System");
                Console.WriteLine("=====================");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View All Products");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Add to Cart");
                Console.WriteLine("5. View Cart");
                Console.WriteLine("6. Checkout");
                Console.WriteLine("7. Exit");
                Console.WriteLine("=====================");

                Console.Write("Choose from 1 to 7: ");

                int choice;

                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());
                }
                catch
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
                    case 7:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        // Add Product
        static void AddProduct()
        {
            try
            {
                Product p = new Product();

                Console.Write("Enter Id: ");
                p.Id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Name: ");
                p.Name = Console.ReadLine() ?? "";

                Console.Write("Enter Price: ");
                p.Price = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Quantity: ");
                p.Quantity = Convert.ToInt32(Console.ReadLine());

                products.Add(p);
                Console.WriteLine("Product added!");
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }

        // View Products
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

        // Method Overloading
        static Product SearchProduct(int id)
        {
            foreach (var p in products)
            {
                if (p.Id == id)
                    return p;
            }
            return null;
        }

        static Product SearchProduct(string name)
        {
            foreach (var p in products)
            {
                if (p.Name.ToLower() == name.ToLower())
                    return p;
            }
            return null;
        }

        // Search Menu
        static void SearchMenu()
        {
            Console.WriteLine("1. Search by ID");
            Console.WriteLine("2. Search by Name");

            try
            {
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    var p = SearchProduct(id);

                    if (p == null)
                        Console.WriteLine("Product not found!");
                    else
                        Console.WriteLine($"Found: {p.Name}, Price: {p.Price}");
                }
                else if (choice == 2)
                {
                    Console.Write("Enter Name: ");
                    string name = Console.ReadLine() ?? "";

                    var p = SearchProduct(name);

                    if (p == null)
                        Console.WriteLine("Product not found!");
                    else
                        Console.WriteLine($"Found: {p.Name}, Price: {p.Price}");
                }
                else
                {
                    Console.WriteLine("Invalid option!");
                }
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }

        // Using ref
        static void UpdateQuantity(ref int stock, int qty)
        {
            stock -= qty;
        }

        // Add to Cart
        static void AddToCart(int productId, int quantity)
        {
            Product p = SearchProduct(productId);

            if (p == null)
            {
                Console.WriteLine("Product not found!");
                return;
            }

            if (p.Quantity < quantity)
            {
                Console.WriteLine("Insufficient quantity!");
                return;
            }

            UpdateQuantity(ref p.Quantity, quantity);

            cart.Add(new Product
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Quantity = quantity
            });

            Console.WriteLine("Added to cart!");
        }

        static void AddToCartMenu()
        {
            try
            {
                Console.Write("Enter Product Id: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Quantity: ");
                int qty = Convert.ToInt32(Console.ReadLine());

                AddToCart(id, qty);
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }

        // Recursion
        static void DisplayCartRecursive(int index)
        {
            if (index >= cart.Count)
                return;

            var item = cart[index];
            Console.WriteLine($"Product: {item.Name}, Qty: {item.Quantity}, Price: {item.Price}");

            DisplayCartRecursive(index + 1);
        }

        static void ViewCart()
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty.");
                return;
            }

            DisplayCartRecursive(0);
        }

        // Checkout
        static void Checkout()
        {
            double total = 0;

            foreach (var item in cart)
            {
                total += item.Price * item.Quantity;
            }
            Console.WriteLine("==================== ");
            Console.WriteLine($"Total Price: {total}");
            cart.Clear();
        }
    }
}