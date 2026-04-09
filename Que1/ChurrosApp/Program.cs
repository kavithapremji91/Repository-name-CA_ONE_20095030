using System;
using System.Collections.Generic;

namespace ChurrosApp
{
    public class Churros
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Churros(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }

    public class Order
    {
        public int OrderNo { get; private set; }
        public string OrderDetails { get; set; }
        public int Quantity { get; set; }
        public decimal Bill { get; private set; }

        public Order(int orderNo, string orderDetails, int quantity)
        {
            OrderNo = orderNo;
            OrderDetails = orderDetails;
            Quantity = quantity;
            Bill = 0;
        }

        public void PlaceOrder()
        {
            Console.WriteLine("\nOrder placed successfully.");
            Console.WriteLine($"Order Number: {OrderNo}");
            Console.WriteLine($"Item: {OrderDetails}");
            Console.WriteLine($"Quantity: {Quantity}");
        }

        public decimal PayBill(decimal unitPrice)
        {
            Bill = unitPrice * Quantity;
            return Bill;
        }

        public void CollectOrder()
        {
            Console.WriteLine($"Order No. {OrderNo} has been collected.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Churros> menu = new List<Churros>
            {
                new Churros("Churros with plain sugar", 6.00m),
                new Churros("Churros with cinnamon sugar", 6.00m),
                new Churros("Churros with chocolate sauce", 8.00m),
                new Churros("Churros with Nutella", 8.00m)
            };

            Queue<Order> orderQueue = new Queue<Order>();
            int nextOrderNo = 1;
            int choice;

            do
            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine("Delicious Churros:");
                Console.WriteLine("1. Place order");
                Console.WriteLine("2. Deliver order");
                Console.WriteLine("3. Test pay_bill()");
                Console.WriteLine("0. Exit");
                Console.WriteLine("----------------------------------");
                Console.Write("Choose your option: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\nMenu:");
                        for (int i = 0; i < menu.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {menu[i].Name} - €{menu[i].Price:F2}");
                        }

                        Console.Write("Select item number: ");
                        if (!int.TryParse(Console.ReadLine(), out int itemChoice) ||
                            itemChoice < 1 || itemChoice > menu.Count)
                        {
                            Console.WriteLine("Invalid item choice.");
                            break;
                        }

                        Console.Write("Enter quantity: ");
                        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                        {
                            Console.WriteLine("Invalid quantity.");
                            break;
                        }

                        Churros selectedItem = menu[itemChoice - 1];
                        Order newOrder = new Order(nextOrderNo, selectedItem.Name, quantity);

                        newOrder.PlaceOrder();
                        decimal totalBill = newOrder.PayBill(selectedItem.Price);
                        Console.WriteLine($"Total Bill: €{totalBill:F2}");
                        Console.WriteLine($"Payment received. Please wait for Order No. {nextOrderNo}");

                        orderQueue.Enqueue(newOrder);
                        nextOrderNo++;
                        break;

                    case 2:
                        if (orderQueue.Count == 0)
                        {
                            Console.WriteLine("No pending orders in queue.");
                        }
                        else
                        {
                            Order deliveredOrder = orderQueue.Dequeue();
                            Console.WriteLine($"\nDelivering Order No: {deliveredOrder.OrderNo}");
                            Console.WriteLine($"Item: {deliveredOrder.OrderDetails}");
                            Console.WriteLine($"Quantity: {deliveredOrder.Quantity}");
                            Console.WriteLine($"Bill Paid: €{deliveredOrder.Bill:F2}");
                            deliveredOrder.CollectOrder();
                        }
                        break;

                    case 3:
                        RunPayBillTest();
                        break;

                    case 0:
                        Console.WriteLine("Exiting application...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

            } while (choice != 0);
        }

        static void RunPayBillTest()
        {
            Console.WriteLine("\nRunning pay_bill() test...");

            Order testOrder = new Order(1, "Churros with Nutella", 3);
            decimal result = testOrder.PayBill(8.00m);
            decimal expected = 24.00m;

            Console.WriteLine($"Expected: €{expected:F2}");
            Console.WriteLine($"Actual:   €{result:F2}");

            if (result == expected)
            {
                Console.WriteLine("Test Passed");
            }
            else
            {
                Console.WriteLine("Test Failed");
            }
        }
    }
}