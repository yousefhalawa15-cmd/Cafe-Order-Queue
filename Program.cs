using System;
using System.Collections.Generic;

namespace cafe_sreves
{
    internal class Program
    {
        static Queue<string> orders = new Queue<string>();

        
        static void AddOrder(string customerName, string item)
        {
            if (string.IsNullOrWhiteSpace(customerName) ||
                string.IsNullOrWhiteSpace(item))
            {
                Console.WriteLine("Invalid Order!");
                return;
            }

            string order = customerName + " - " + item;

            orders.Enqueue(order);

            Console.WriteLine("Order Added: " + order);
        }

       
        static void ServeOrder()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("No Orders Waiting!");
                return;
            }

            string order = orders.Dequeue();

            Console.WriteLine("Serving: " + order);
        }

        
        static void DisplayOrders()
        {
            Console.WriteLine("\nWaiting Orders:");

            foreach (string order in orders)
            {
                Console.WriteLine(order);
            }

            Console.WriteLine("Total Orders: " + orders.Count);
        }

        static void Main(string[] args)
        {
            
            AddOrder("Ahmed", "Coffee");
            AddOrder("Mohamed", "Tea");
            AddOrder("Ali", "Juice");

            DisplayOrders();

            
            Console.WriteLine("\n--- Step 2 ---");

            ServeOrder();

            AddOrder("Omar", "Sandwich");

            DisplayOrders();

           
            Console.WriteLine("\n--- Step 3 ---");

            while (orders.Count > 0)
            {
                ServeOrder();
            }

            ServeOrder();

            
            Console.WriteLine("\n--- Step 4 ---");

            AddOrder("", "Coffee");
            AddOrder("Youssef", "");
        }
    }
}