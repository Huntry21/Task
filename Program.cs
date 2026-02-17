using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("1 – Online Store Order 2 – Cinema Ticket 3 – Gym Membership");
        Console.Write("Select an option: ");
        string choice = Console.ReadLine();

        Console.Write("Enter Product Name: ");
        string productName = Console.ReadLine();

        Console.Write("Enter Quantity: ");
        int quantity = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Price per Item: ");
        double pricePerItem = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Discount Percentage: ");
        double discountPercent = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Delivery Distance in km: ");
        double distance = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter First Letter of Payment Method: ");
        char paymentLetter = Convert.ToChar(Console.ReadLine());

        Console.Write("Is Express Delivery (true/false): ");
        bool isExpress = Convert.ToBoolean(Console.ReadLine());

        double totalPrice = quantity * pricePerItem;
        double discountAmount = totalPrice * (discountPercent / 100);
        double finalPrice = totalPrice - discountAmount;

        Console.WriteLine("\n--- Order Summary ---");
        Console.WriteLine("Product: " + productName);
        Console.WriteLine("Quantity: " + quantity);
        Console.WriteLine("Price per Item: " + pricePerItem);
        Console.WriteLine("Discount: " + discountPercent + "%");
        Console.WriteLine("Distance: " + distance + " km");
        Console.WriteLine("Payment Method: " + paymentLetter);
        Console.WriteLine("Express Delivery: " + isExpress);

        Console.WriteLine("\n--- Calculations ---");
        Console.WriteLine("Total Price: " + totalPrice);
        Console.WriteLine("Discount Amount: " + discountAmount);
        Console.WriteLine("Final Price: " + finalPrice);

        Console.WriteLine("\n--- Data Types ---");
        Console.WriteLine("Quantity Type: " + quantity.GetType());
        Console.WriteLine("Price Type: " + pricePerItem.GetType());
        Console.WriteLine("Express Delivery Type: " + isExpress.GetType());

        Console.ReadLine();
    }
}